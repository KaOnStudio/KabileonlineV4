using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Kabile.Sunucu.Gecit;
using Kabile.Sunucu.Veri;
using Microsoft.Extensions.DependencyInjection;

namespace Kabile.Sunucu.Testler.Entegrasyon;

[Trait("Tur", "Entegrasyon")]
public class UcTanUcaTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    private static readonly TimeSpan Sure = TimeSpan.FromSeconds(20);

    private static async Task<JsonElement> OkuAsync(HttpClient istemci, string yol)
    {
        var y = await istemci.GetAsync(yol);
        Assert.Equal(HttpStatusCode.OK, y.StatusCode);
        return await y.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Fact]
    public async Task Yapi_ekle_websockete_yapi_bitti_getirir_okumada_seviye_1_olur()
    {
        await using var sunucu = ortam.Sunucu("hepsi");
        using var istemci = Ortam.Istemci(sunucu, 1);
        await sunucu.Services.GetRequiredService<GecitTuketici>().HazirAsync.WaitAsync(Sure);
        using var soket = await Ortam.SoketAsync(sunucu, 1);
        var koyYolu = $"/koy/{Kimlikler.Koy(1)}";

        var once = (await OkuAsync(istemci, koyYolu)).GetProperty("gorunum");
        Assert.False(once.GetProperty("yapiSeviyeleri").TryGetProperty("yapi-a", out var s0) && s0.GetInt32() > 0);
        var oranOnce = once.GetProperty("oranlarSaatte").GetProperty("kaynak-a").GetInt64();

        var yanit = await Ortam.KomutGonder(istemci, Guid.NewGuid(), "yapi-ekle", new { koy = Kimlikler.Koy(1), yapi = "yapi-a" });
        Assert.Equal(HttpStatusCode.OK, yanit.StatusCode);
        Assert.True((await yanit.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("kabul").GetBoolean());

        var bildirim = await Ortam.BildirimBekleAsync(soket, "yapi-bitti", Sure);
        Assert.Equal(Kimlikler.Koy(1).ToString(), bildirim.GetProperty("koyId").GetString());

        // Bildirim kaybolabilir, gerçeğin kaynağı kayıtlı durumdur: okuma seviyeyi ve yeni oranı verir.
        var sonra = (await OkuAsync(istemci, koyYolu)).GetProperty("gorunum");
        Assert.Equal(1, sonra.GetProperty("yapiSeviyeleri").GetProperty("yapi-a").GetInt32());
        Assert.True(sonra.GetProperty("oranlarSaatte").GetProperty("kaynak-a").GetInt64() > oranOnce);
        Assert.Empty(sonra.GetProperty("yapimKuyrugu").EnumerateArray());
    }

    [Fact]
    public async Task Ordu_gonder_iki_oyuncuya_savas_bildirimi_rapor_ve_donus_getirir()
    {
        // Savunan köyün askeri sıfırlanır: saldıran kazanır, ganimet ve dönüş görülür.
        await ortam.Calistir("UPDATE koy SET durum = jsonb_set(durum, '{Birlikler,birlik-a}', '0') WHERE id = @K", new { K = Kimlikler.Koy(2) });
        var saldiranBirlik = await ortam.Skaler<long>("SELECT (durum->'Birlikler'->>'birlik-a')::bigint FROM koy WHERE id = @K", new { K = Kimlikler.Koy(1) });

        await using var sunucu = ortam.Sunucu("hepsi");
        using var saldiran = Ortam.Istemci(sunucu, 1);
        using var savunan = Ortam.Istemci(sunucu, 2);
        await sunucu.Services.GetRequiredService<GecitTuketici>().HazirAsync.WaitAsync(Sure);
        using var soket1 = await Ortam.SoketAsync(sunucu, 1);
        using var soket2 = await Ortam.SoketAsync(sunucu, 2);

        var yanit = await Ortam.KomutGonder(saldiran, Guid.NewGuid(), "ordu-gonder",
            new { koy = Kimlikler.Koy(1), hedefKoy = Kimlikler.Koy(2), birlik = "birlik-a", sayi = 50 });
        Assert.Equal(HttpStatusCode.OK, yanit.StatusCode);
        Assert.True((await yanit.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("kabul").GetBoolean());

        var b1 = await Ortam.BildirimBekleAsync(soket1, "savas", Sure);
        var b2 = await Ortam.BildirimBekleAsync(soket2, "savas", Sure);
        Assert.Equal(Kimlikler.Koy(2).ToString(), b1.GetProperty("koyId").GetString());
        Assert.Equal(b1.GetProperty("olayKimligi").GetString(), b2.GetProperty("olayKimligi").GetString());

        var raporlar = await OkuAsync(saldiran, $"/koy/{Kimlikler.Koy(1)}/raporlar");
        Assert.Equal(1, raporlar.GetArrayLength());
        Assert.Equal(Kimlikler.Koy(2).ToString(), raporlar[0].GetProperty("savunanKoy").GetString());
        var savunanRapor = await OkuAsync(savunan, $"/koy/{Kimlikler.Koy(2)}/raporlar");
        Assert.Equal(1, savunanRapor.GetArrayLength());

        await Ortam.BildirimBekleAsync(soket1, "ordu-dondu", Sure);
        var birlik = await ortam.Skaler<long>("SELECT (durum->'Birlikler'->>'birlik-a')::bigint FROM koy WHERE id = @K", new { K = Kimlikler.Koy(1) });
        Assert.True(birlik > saldiranBirlik - 50, $"Dönüşten sonra birlik {birlik}, yola çıkıştan sonrası {saldiranBirlik - 50} olmalıydı ki asker dönmüş olsun.");
    }
}
