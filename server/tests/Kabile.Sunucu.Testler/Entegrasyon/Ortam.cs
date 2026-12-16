using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Dapper;
using Kabile.Kural;
using Kabile.Sunucu.Veri;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;
using RabbitMQ.Client;

namespace Kabile.Sunucu.Testler.Entegrasyon;

/// <summary>
/// Her test sınıfı için kendi veritabanı (kabile_test_&lt;guid&gt;) ve kendi RabbitMQ değişimi: sınıflar birbirini
/// göremez, paralel koşabilir. Veritabanı taşınır, köyler tohumlanır; sonda ikisi de silinir. Bağlantı bilgisi
/// önce KABILE_TEST_PG / KABILE_TEST_RABBIT ortam değişkeninden, yoksa server/.env dosyasından (compose ile aynı
/// KABILE_* değişkenleri) kurulur; ikisi de yoksa açık bir mesajla düşer. Kodda parola yoktur.
/// </summary>
public sealed class Ortam : IAsyncLifetime
{
    public const int KoySayisi = 8;

    private static readonly Lazy<IReadOnlyDictionary<string, string>> EnvDosyasi = new(EnvOku);

    /// <summary>Ortam değişkeni, yoksa çalışma dizininden yukarı aranan server/.env içindeki değer.</summary>
    private static string? Ayar(string ad) =>
        Environment.GetEnvironmentVariable(ad) ?? (EnvDosyasi.Value.TryGetValue(ad, out var d) ? d : null);

    private static IReadOnlyDictionary<string, string> EnvOku()
    {
        for (var dizin = new DirectoryInfo(AppContext.BaseDirectory); dizin is not null; dizin = dizin.Parent)
        {
            var yol = Path.Combine(dizin.FullName, ".env");
            if (!File.Exists(yol)) yol = Path.Combine(dizin.FullName, "server", ".env");
            if (!File.Exists(yol)) continue;

            return File.ReadAllLines(yol)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0 && !s.StartsWith('#') && s.Contains('='))
                .Select(s => s.Split('=', 2))
                .ToDictionary(p => p[0].Trim(), p => p[1].Trim());
        }

        return new Dictionary<string, string>();
    }

    private static string Gerekli(string ad) =>
        Ayar(ad) ?? throw new InvalidOperationException(
            $"{ad} ayarlanmamış: server/.env.example dosyasını server/.env olarak kopyalayın ya da KABILE_TEST_PG ve KABILE_TEST_RABBIT ortam değişkenlerini verin.");

    private static string PgBaglantisi() =>
        $"Host=127.0.0.1;Port={Ayar("KABILE_PG_PORT") ?? "15432"};Database=kabile;Username={Gerekli("KABILE_PG_KULLANICI")};Password={Gerekli("KABILE_PG_PAROLA")}";

    private static string RabbitAdresi() =>
        $"amqp://{Uri.EscapeDataString(Gerekli("KABILE_RABBIT_KULLANICI"))}:{Uri.EscapeDataString(Gerekli("KABILE_RABBIT_PAROLA"))}@127.0.0.1:{Ayar("KABILE_RABBIT_PORT") ?? "25672"}";

    private readonly string _yonetim = Environment.GetEnvironmentVariable("KABILE_TEST_PG") ?? PgBaglantisi();

    public string VtAdi { get; } = $"kabile_test_{Guid.NewGuid():N}";

    public string Degisim { get; } = $"kabile.olaylar.test.{Guid.NewGuid():N}";

    public string RabbitUri { get; } = Environment.GetEnvironmentVariable("KABILE_TEST_RABBIT") ?? RabbitAdresi();

    public string Baglanti => new NpgsqlConnectionStringBuilder(_yonetim) { Database = VtAdi }.ConnectionString;

    public NpgsqlDataSource Kaynak { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await using (var yonetim = new NpgsqlConnection(_yonetim))
        {
            await yonetim.OpenAsync();
            await yonetim.ExecuteAsync($"CREATE DATABASE \"{VtAdi}\"");
        }

        Kaynak = NpgsqlDataSource.Create(Baglanti);
        await new Tasiyici(Kaynak, TasimaKaynaklari.Yukle(typeof(Tasiyici).Assembly)).TasiAsync(CancellationToken.None);

        var icerik = Icerik.JsondanOku(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "icerik", "iskelet-yer-tutucu.json")));
        await Tohum.YazAsync(Kaynak, icerik, KoySayisi, An.Kimden(DateTimeOffset.UtcNow), CancellationToken.None);
    }

    public async Task DisposeAsync()
    {
        if (Kaynak is null) return; // InitializeAsync daha veritabanını kurmadan düştü; silinecek bir şey yok.
        await Kaynak.DisposeAsync();
        NpgsqlConnection.ClearAllPools();
        await using (var yonetim = new NpgsqlConnection(_yonetim))
        {
            await yonetim.OpenAsync();
            await yonetim.ExecuteAsync($"DROP DATABASE IF EXISTS \"{VtAdi}\" WITH (FORCE)");
        }

        try
        {
            var fabrika = new ConnectionFactory { Uri = new Uri(RabbitUri), RequestedConnectionTimeout = TimeSpan.FromSeconds(3) };
            await using var baglanti = await fabrika.CreateConnectionAsync();
            await using var kanal = await baglanti.CreateChannelAsync();
            await kanal.ExchangeDeleteAsync(Degisim);
        }
        catch (Exception)
        {
            // Değişim hiç açılmadıysa ya da RabbitMQ yoksa silinecek bir şey yoktur.
        }
    }

    /// <summary>Rolü seçilmiş sunucu. "Testing" ortamı geliştirme appsettings dosyasının gerçek veritabanını yüklemesini engeller.</summary>
    public WebApplicationFactory<Program> Sunucu(string rol, string? rabbitUri = null, Action<IWebHostBuilder>? ek = null) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment("Testing");
            b.UseSetting("Rol", rol);
            b.UseSetting("ConnectionStrings:Vt", Baglanti);
            b.UseSetting("Rabbit:Uri", rabbitUri ?? RabbitUri);
            b.UseSetting("Rabbit:Degisim", Degisim);
            ek?.Invoke(b);
        });

    public static HttpClient Istemci(WebApplicationFactory<Program> sunucu, int oyuncuNo)
    {
        var istemci = sunucu.CreateClient();
        istemci.DefaultRequestHeaders.Add("X-Oyuncu", Kimlikler.Oyuncu(oyuncuNo).ToString());
        return istemci;
    }

    public static Task<HttpResponseMessage> KomutGonder(HttpClient istemci, Guid istekKimligi, string tur, object govde) =>
        istemci.PostAsJsonAsync("/komut", new { istekKimligi, tur, govde });

    public async Task<T?> Skaler<T>(string sql, object? parametre = null)
    {
        await using var baglanti = await Kaynak.OpenConnectionAsync();
        return await baglanti.ExecuteScalarAsync<T>(sql, parametre);
    }

    public async Task Calistir(string sql, object? parametre = null)
    {
        await using var baglanti = await Kaynak.OpenConnectionAsync();
        await baglanti.ExecuteAsync(sql, parametre);
    }

    public static async Task BekleAsync(Func<Task<bool>> kosul, TimeSpan sure, string aciklama)
    {
        var bitis = DateTime.UtcNow + sure;
        while (DateTime.UtcNow < bitis)
        {
            if (await kosul()) return;
            await Task.Delay(100);
        }

        throw new TimeoutException($"Zaman aşımı ({sure.TotalSeconds} sn): {aciklama}");
    }

    public static async Task<WebSocket> SoketAsync(WebApplicationFactory<Program> sunucu, int oyuncuNo) =>
        await sunucu.Server.CreateWebSocketClient().ConnectAsync(
            new Uri($"ws://localhost/ws?oyuncu={Kimlikler.Oyuncu(oyuncuNo)}"), CancellationToken.None);

    /// <summary>İstenen türde bildirim gelene kadar okur; gelmezse zaman aşımı.</summary>
    public static async Task<JsonElement> BildirimBekleAsync(WebSocket soket, string tur, TimeSpan sure)
    {
        using var iptal = new CancellationTokenSource(sure);
        try
        {
            while (true)
            {
                var k = await MesajOkuAsync(soket, iptal.Token);
                if (k.GetProperty("tur").GetString() == tur) return k;
            }
        }
        catch (OperationCanceledException)
        {
            throw new TimeoutException($"'{tur}' bildirimi {sure.TotalSeconds} sn içinde gelmedi.");
        }
    }

    public static async Task<JsonElement> MesajOkuAsync(WebSocket soket, CancellationToken dur)
    {
        var tampon = new byte[4096];
        var toplam = new MemoryStream();
        WebSocketReceiveResult sonuc;
        do
        {
            sonuc = await soket.ReceiveAsync(tampon, dur);
            toplam.Write(tampon, 0, sonuc.Count);
        }
        while (!sonuc.EndOfMessage);

        return JsonDocument.Parse(Encoding.UTF8.GetString(toplam.ToArray())).RootElement.Clone();
    }
}
