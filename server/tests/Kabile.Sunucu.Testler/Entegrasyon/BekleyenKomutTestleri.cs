using System.Net.Http.Json;
using System.Text.Json;
using Kabile.Sunucu.Gecit;
using Kabile.Sunucu.Veri;
using Microsoft.Extensions.DependencyInjection;

namespace Kabile.Sunucu.Testler.Entegrasyon;

/// <summary>Bekleyen komut uçtan uca (K8): API, işçi, giden kutusu ve taşıma birlikte.</summary>
[Trait("Tur", "Entegrasyon")]
public class BekleyenKomutTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    private static readonly TimeSpan Sure = TimeSpan.FromSeconds(30);

    private static async Task<JsonElement> GonderAsync(HttpClient istemci, Guid istek, string tur, object govde)
    {
        var yanit = await Ortam.KomutGonder(istemci, istek, tur, govde);
        Assert.Equal(System.Net.HttpStatusCode.OK, yanit.StatusCode);
        return await yanit.Content.ReadFromJsonAsync<JsonElement>();
    }

    private async Task<int> GidenSayisiAsync(string tur, Guid? istek = null) =>
        await ortam.Skaler<int>(
            "SELECT count(*) FROM giden_kutusu WHERE tur = @Tur AND (@Istek::text IS NULL OR govde->'ayrinti'->>'istekKimligi' = @Istek::text)",
            new { Tur = tur, Istek = istek?.ToString() });

    [Fact]
    public async Task Hat_doluyken_komut_bekler_iptal_kayipsizdir_siradaki_kendiliginden_baslar()
    {
        await using var sunucu = ortam.Sunucu("hepsi");
        using var istemci = Ortam.Istemci(sunucu, 1);
        await sunucu.Services.GetRequiredService<GecitTuketici>().HazirAsync.WaitAsync(Sure);
        var koy = Kimlikler.Koy(1);

        var i1 = Guid.NewGuid();
        var i2 = Guid.NewGuid();
        var i3 = Guid.NewGuid();
        var y1 = await GonderAsync(istemci, i1, "yapi-ekle", new { koy, yapi = "yapi-a" });
        var y2 = await GonderAsync(istemci, i2, "yapi-ekle", new { koy, yapi = "yapi-a" });
        var y3 = await GonderAsync(istemci, i3, "yapi-ekle", new { koy, yapi = "yapi-a" });

        Assert.Equal("basladi", y1.GetProperty("komutDurumu").GetString());
        foreach (var y in new[] { y2, y3 })
        {
            Assert.True(y.GetProperty("kabul").GetBoolean());          // komut reddedilmez
            Assert.Equal("bekliyor", y.GetProperty("komutDurumu").GetString());
            Assert.Equal("hat", y.GetProperty("gerekce").GetString());
            Assert.True(y.GetProperty("tahminiBaslamaMs").GetInt64() > 0);
        }

        // Beklerken kaynak ayrılmaz: yalnız birinci komutun bedeli düşmüştür (başlangıç 1000, bedel 100; üretim eklenir).
        var depo = await ortam.Skaler<long>("SELECT (durum->'Kaynaklar'->'kaynak-a'->>'Miktar')::bigint FROM koy WHERE id = @K", new { K = koy });
        Assert.True(depo > 800_000, $"Depo {depo}: ikinci ve üçüncü komut kaynak ayırmamalıydı.");

        // Üçüncüyü iptal: kayıpsız; aynı komutu yeniden iptal etmek etkisizdir ("yok").
        var iptal = await GonderAsync(istemci, Guid.NewGuid(), "bekleyeni-iptal", new { koy, hedefIstek = i3 });
        Assert.True(iptal.GetProperty("kabul").GetBoolean());
        Assert.Equal("iptal", iptal.GetProperty("komutDurumu").GetString());
        var ikinci = await GonderAsync(istemci, Guid.NewGuid(), "bekleyeni-iptal", new { koy, hedefIstek = i3 });
        Assert.False(ikinci.GetProperty("kabul").GetBoolean());
        Assert.Equal("yok", ikinci.GetProperty("gerekce").GetString());
        Assert.Equal(1, await GidenSayisiAsync("bekleyen.iptal", i3));

        // Birinci yapı bitince ikinci kendiliğinden başlar ve bildirimi giden kutusuna yazılır.
        var bitis = DateTime.UtcNow + Sure;
        while (await GidenSayisiAsync("bekleyen.basladi", i2) == 0 && DateTime.UtcNow < bitis) await Task.Delay(200);
        Assert.Equal(1, await GidenSayisiAsync("bekleyen.basladi", i2));
        Assert.Equal(0, await GidenSayisiAsync("bekleyen.basladi", i3));   // iptal edilen hiç başlamadı
    }
}

/// <summary>Taşıma 0003: veri korunur, geri alma ve yeniden uygulama çalışır.</summary>
[Trait("Tur", "Entegrasyon")]
public class TasimaBekleyenTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Tasima_0003_geri_alinir_yeniden_uygulanir_mevcut_durum_korunur()
    {
        var koy = Kimlikler.Koy(1);
        var oncekiSeviye = await ortam.Skaler<string>("SELECT (durum - 'Bekleyenler' - 'PlanNo')::text FROM koy WHERE id = @K", new { K = koy });

        var tasiyici = new Tasiyici(ortam.Kaynak, TasimaKaynaklari.Yukle(typeof(Tasiyici).Assembly));
        var geri = await tasiyici.GeriAlAsync(2, CancellationToken.None);   // hedef sürüm 2: yalnız 0003 geri alınır
        Assert.Equal([3], geri.Select(t => t.Surum));
        Assert.Equal(0, await ortam.Skaler<int>("SELECT count(*) FROM koy WHERE durum ? 'Bekleyenler' OR durum ? 'PlanNo' OR durum_sema <> 1"));
        Assert.Equal(oncekiSeviye, await ortam.Skaler<string>("SELECT durum::text FROM koy WHERE id = @K", new { K = koy }));

        var ileri = await tasiyici.TasiAsync(CancellationToken.None);
        Assert.Equal([3], ileri.Select(t => t.Surum));
        Assert.Equal(0, await ortam.Skaler<int>("SELECT count(*) FROM koy WHERE NOT (durum ? 'Bekleyenler') OR NOT (durum ? 'PlanNo') OR durum_sema <> 2"));
        Assert.Equal(oncekiSeviye, await ortam.Skaler<string>("SELECT (durum - 'Bekleyenler' - 'PlanNo')::text FROM koy WHERE id = @K", new { K = koy }));
    }
}
