using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Kabile.Sunucu.Veri;

namespace Kabile.Sunucu.Testler.Entegrasyon;

[Trait("Tur", "Entegrasyon")]
public class CiftIstekTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Ayni_kimlikle_iki_eszamanli_istek_tek_satir_ve_tek_etki_dogurur()
    {
        await using var sunucu = ortam.Sunucu("hepsi");
        using var istemci = Ortam.Istemci(sunucu, 1);
        var kimlik = Guid.NewGuid();
        var govde = new { koy = Kimlikler.Koy(1), yapi = "yapi-a" };

        var yanitlar = await Task.WhenAll(
            Ortam.KomutGonder(istemci, kimlik, "yapi-ekle", govde),
            Ortam.KomutGonder(istemci, kimlik, "yapi-ekle", govde));

        Assert.All(yanitlar, y => Assert.Equal(HttpStatusCode.OK, y.StatusCode));
        foreach (var y in yanitlar)
        {
            var k = await y.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(k.GetProperty("kabul").GetBoolean());
        }

        Assert.Equal(1, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE istek_kimligi = @K", new { K = kimlik }));
        Assert.Equal(1, await ortam.Skaler<long>("SELECT count(*) FROM olay WHERE neden_sira_no = (SELECT sira_no FROM gelen_kutusu WHERE istek_kimligi = @K)", new { K = kimlik }));
        Assert.Equal(1L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = Kimlikler.Koy(1) }));

        // Üçüncü, geç gelen kopya da aynı sonucu alır; yeni etki doğmaz.
        var gec = await Ortam.KomutGonder(istemci, kimlik, "yapi-ekle", govde);
        Assert.Equal(HttpStatusCode.OK, gec.StatusCode);
        Assert.Equal(1L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = Kimlikler.Koy(1) }));
    }

    [Fact]
    public async Task Ayni_kimlik_farkli_govde_409_doner_ve_ilk_etki_bozulmaz()
    {
        await using var sunucu = ortam.Sunucu("hepsi");
        using var istemci = Ortam.Istemci(sunucu, 2);
        var kimlik = Guid.NewGuid();

        var ilk = await Ortam.KomutGonder(istemci, kimlik, "yapi-ekle", new { koy = Kimlikler.Koy(2), yapi = "yapi-a" });
        var farkli = await Ortam.KomutGonder(istemci, kimlik, "yapi-ekle", new { koy = Kimlikler.Koy(2), yapi = "yapi-b" });

        Assert.Equal(HttpStatusCode.OK, ilk.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, farkli.StatusCode);
        Assert.Equal(1, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE istek_kimligi = @K", new { K = kimlik }));
    }

    [Fact]
    public async Task Okuma_uclari_hicbir_sey_yazmaz()
    {
        await using var sunucu = ortam.Sunucu("api");
        using var istemci = Ortam.Istemci(sunucu, 3);
        const string imza = """
            SELECT (SELECT xmin::text FROM koy WHERE id = @K) || '|' || (SELECT count(*) FROM gelen_kutusu) || '|' ||
                   (SELECT count(*) FROM olay) || '|' || (SELECT count(*) FROM rapor) || '|' || (SELECT count(*) FROM giden_kutusu)
            """;
        var once = await ortam.Skaler<string>(imza, new { K = Kimlikler.Koy(3) });

        var okuma = await istemci.GetAsync($"/koy/{Kimlikler.Koy(3)}");
        var raporlar = await istemci.GetAsync($"/koy/{Kimlikler.Koy(3)}/raporlar");
        var baskasinin = await istemci.GetAsync($"/koy/{Kimlikler.Koy(4)}");

        Assert.Equal(HttpStatusCode.OK, okuma.StatusCode);
        Assert.Equal(HttpStatusCode.OK, raporlar.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, baskasinin.StatusCode);
        Assert.Equal(once, await ortam.Skaler<string>(imza, new { K = Kimlikler.Koy(3) }));
    }
}
