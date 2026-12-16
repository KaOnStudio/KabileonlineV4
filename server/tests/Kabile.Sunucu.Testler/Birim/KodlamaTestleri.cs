using System.Text.Json;
using Kabile.Kural;
using Kabile.Sunucu.Gecit;
using Kabile.Sunucu.Veri;

namespace Kabile.Sunucu.Testler.Birim;

[Trait("Tur", "Birim")]
public class GirdiKoduTesti
{
    private static JsonElement Json(string metin) => JsonDocument.Parse(metin).RootElement.Clone();

    [Fact]
    public void Gecerli_komut_kanonik_yazilir_ve_alan_sirasi_ozeti_degistirmez()
    {
        var koy = Guid.NewGuid();
        Assert.True(GirdiKodu.KomutuBicimle("yapi-ekle", Json($$"""{"koy":"{{koy}}","yapi":"yapi-a"}"""), out var a, out _));
        Assert.True(GirdiKodu.KomutuBicimle("yapi-ekle", Json($$"""{ "yapi": "yapi-a", "koy": "{{koy}}" }"""), out var b, out _));
        Assert.Equal(a, b);
    }

    [Theory]
    [InlineData("yapi-ekle", """{"yapi":"yapi-a"}""", "govde-eksik")]
    [InlineData("ordu-gonder", """{"koy":"00000000-0000-0000-0001-000000000001","hedefKoy":"00000000-0000-0000-0001-000000000002","birlik":"birlik-a","sayi":0}""", "govde-eksik")]
    [InlineData("yapi-yik", """{}""", "bilinmeyen-tur")]
    [InlineData("yapi-ekle", """[1]""", "govde-nesne-degil")]
    public void Gecersiz_komut_gerekceyle_reddedilir(string tur, string govde, string beklenen)
    {
        Assert.False(GirdiKodu.KomutuBicimle(tur, Json(govde), out _, out var hata));
        Assert.Equal(beklenen, hata);
    }

    [Fact]
    public void Bozuk_komut_satiri_islemde_istisna_atar_zehirli_girdi_olur()
    {
        Assert.Throws<InvalidOperationException>(() =>
            GirdiKodu.KomutuCoz("yapi-ekle", "{}", Guid.NewGuid(), new An(1), 1));
    }

    [Fact]
    public void Olay_yazilip_okununca_ayni_olur_ve_sira_no_satirdan_gelir()
    {
        var koy = Guid.NewGuid();
        var ganimet = Sirali.Olustur([KeyValuePair.Create("kaynak-a", 5000L)]);
        var (tur, govde) = GirdiKodu.OlayiYaz(new OrduDondu(new An(5), 0, koy, "birlik-a", 3, ganimet));

        var okunan = Assert.IsType<OrduDondu>(GirdiKodu.OlayiCoz(tur, govde, new An(9), 77));

        Assert.Equal("ordu-dondu", tur);
        Assert.Equal(new An(9), okunan.An);
        Assert.Equal(77, okunan.SiraNo);
        Assert.Equal(koy, okunan.Koy);
        Assert.Equal(5000L, okunan.Ganimet["kaynak-a"]);
    }
}

[Trait("Tur", "Birim")]
public class GecitTestleri
{
    [Fact]
    public void Ayni_ileti_kimligi_ikinci_kez_yeni_sayilmaz_ve_kapasite_asinca_eskisi_unutulur()
    {
        var kimlikler = new SonKimlikler(2);

        Assert.True(kimlikler.YeniMi("1"));
        Assert.False(kimlikler.YeniMi("1"));
        Assert.True(kimlikler.YeniMi("2"));
        Assert.True(kimlikler.YeniMi("3"));
        Assert.True(kimlikler.YeniMi("1"));
    }

    [Theory]
    [InlineData(1_000L, 1_500L, false)]
    [InlineData(1_000L, 61_000L, false)]
    [InlineData(1_000L, 61_001L, true)]
    public void Bildirim_ince_olur_ve_gec_isareti_esige_gore_konur(long olayAni, long islendiAni, bool gec)
    {
        var oyuncu = Guid.NewGuid();
        var koy = Guid.NewGuid();
        var govde = $$"""
            {"tur":"yapi-bitti","koyId":"{{koy}}","koySurumu":4,"olayAni":{{olayAni}},"islendiAni":{{islendiAni}},
             "ilgiliOyuncular":["{{oyuncu}}"],"metinAnahtari":"bildirim.yapi-bitti"}
            """;

        var (oyuncular, json) = BildirimIletisi.Olustur("42", govde, 60_000);

        Assert.Equal([oyuncu], oyuncular);
        using var belge = JsonDocument.Parse(json);
        var k = belge.RootElement;
        Assert.Equal("42", k.GetProperty("olayKimligi").GetString());
        Assert.Equal(4, k.GetProperty("koySurumu").GetInt64());
        Assert.Equal(gec, k.GetProperty("gec").GetBoolean());
        Assert.False(k.TryGetProperty("miktarlar", out _));
    }
}
