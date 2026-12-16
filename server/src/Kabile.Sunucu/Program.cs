using Kabile.Kural;
using Kabile.Sunucu;
using Kabile.Sunucu.Api;
using Kabile.Sunucu.Gecit;
using Kabile.Sunucu.Isci;
using Kabile.Sunucu.Rabbit;
using Kabile.Sunucu.Veri;
using Npgsql;

// Komut kipi: tasi | geri-al <surum> | tohum <n> | saglik <url>. Başka bir şey verilirse sunucu olarak açılır.
var komutSonucu = await Komutlar.CalistirAsync(args, CancellationToken.None);
if (komutSonucu is { } cikis) return cikis;

var builder = WebApplication.CreateBuilder(args);
var ayarlar = Ayarlar.Oku(builder.Configuration);

var servisler = builder.Services;
servisler.AddSingleton(ayarlar);
servisler.AddSingleton(TimeProvider.System);
servisler.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromSeconds(ayarlar.KapanisSaniye));
servisler.AddSingleton(_ => NpgsqlDataSource.Create(
    new NpgsqlConnectionStringBuilder(ayarlar.Baglanti) { MaxPoolSize = ayarlar.HavuzSiniri }));
if (ayarlar.ApiAcik)
{
    servisler.AddSingleton<SonucBekleyici>();
    servisler.AddHostedService(sp => sp.GetRequiredService<SonucBekleyici>());
}

servisler.AddSingleton(_ => Icerik.JsondanOku(File.ReadAllText(
    Path.IsPathRooted(ayarlar.IcerikDosya) ? ayarlar.IcerikDosya : Path.Combine(AppContext.BaseDirectory, ayarlar.IcerikDosya))));
servisler.AddSingleton(sp => new Tasiyici(sp.GetRequiredService<NpgsqlDataSource>(), TasimaKaynaklari.Yukle(typeof(Program).Assembly)));
servisler.AddSingleton<RabbitBaglantisi>();
servisler.AddSingleton<BildirimGecidi>();

// Roller açılışta şemanın beklenen sürümde olduğunu denetler; değilse çıkar (taşıma ayrı kapsayıcıdır).
servisler.AddHostedService<SemaDenetimi>();

// Aktarıcı her rolde bir hizmet olarak çözülebilir (testler YayimlaAsync'i doğrudan çağırır); arka plan döngüsü yalnızca işçide çalışır.
servisler.AddSingleton(sp => new Aktarici(
    sp.GetRequiredService<NpgsqlDataSource>(),
    sp.GetRequiredService<RabbitBaglantisi>(),
    new Uyandirici(sp.GetRequiredService<NpgsqlDataSource>(), Anahtarlar.GidenKanali, sp.GetRequiredService<ILogger<Aktarici>>()),
    sp.GetRequiredService<ILogger<Aktarici>>()));
servisler.AddSingleton(sp => new GecitTuketici(
    sp.GetRequiredService<RabbitBaglantisi>(),
    sp.GetRequiredService<BildirimGecidi>(),
    ayarlar,
    sp.GetRequiredService<ILogger<GecitTuketici>>()));

if (ayarlar.IsciAcik)
{
    servisler.AddHostedService(sp =>
    {
        var vt = sp.GetRequiredService<NpgsqlDataSource>();
        return new ZamanliOlayDongusu(
            vt,
            int.TryParse(builder.Configuration["Isci:DengelemeMs"], out var ms) && ms > 0
                ? TimeSpan.FromMilliseconds(ms)
                : BolumSahipligi.VarsayilanAralik,
            new GirdiDeposu(),
            new KoyDeposu(),
            new SonucDeposu(),
            new Uyandirici(vt, Anahtarlar.GirdiKanali, sp.GetRequiredService<ILogger<ZamanliOlayDongusu>>()),
            sp.GetRequiredService<Icerik>(),
            sp.GetRequiredService<TimeProvider>(),
            sp.GetRequiredService<ILogger<ZamanliOlayDongusu>>());
    });
    servisler.AddHostedService(sp => sp.GetRequiredService<Aktarici>());
}

if (ayarlar.GecitAcik) servisler.AddHostedService(sp => sp.GetRequiredService<GecitTuketici>());

var app = builder.Build();

app.MapGet("/saglik", () => Results.Ok(new { durum = "ok", rol = ayarlar.Rol }));
if (ayarlar.ApiAcik)
{
    app.MapKomutUclari();
    app.MapOkumaUclari();
}

if (ayarlar.GecitAcik)
{
    app.UseWebSockets();
    app.MapGecit();
}

app.Run();
return 0;

public partial class Program;

/// <summary>Şema beklenenden eskiyse süreç açılmaz: yarım şemayla yazmak oyuncunun emeğini bozar.</summary>
public sealed class SemaDenetimi(Tasiyici tasiyici, ILogger<SemaDenetimi> log) : IHostedService
{
    public async Task StartAsync(CancellationToken dur)
    {
        if (!await tasiyici.SurumYeterliMiAsync(dur))
        {
            log.LogCritical("Veritabanı şeması beklenen sürümden eski. Önce `tasi` komutunu çalıştırın.");
            throw new InvalidOperationException("Şema sürümü yetersiz.");
        }
    }

    public Task StopAsync(CancellationToken dur) => Task.CompletedTask;
}
