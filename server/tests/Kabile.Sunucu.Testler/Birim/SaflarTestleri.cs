using Kabile.Sunucu.Api;
using Kabile.Sunucu.Veri;

namespace Kabile.Sunucu.Testler.Birim;

[Trait("Tur", "Birim")]
public class IstekTekilligiTesti
{
    private static readonly byte[] Ozet = [1, 2, 3];

    [Fact]
    public void Kayit_yoksa_yeni() =>
        Assert.Equal(IstekKarari.Yeni, IstekTekilligi.Karar(null, Ozet));

    [Fact]
    public void Ayni_govde_islenmisse_ilk_sonucu_don() =>
        Assert.Equal(IstekKarari.IlkSonucuDon, IstekTekilligi.Karar(new GelenSatir([1, 2, 3], true), Ozet));

    [Fact]
    public void Ayni_govde_islenmediyse_isleniyor() =>
        Assert.Equal(IstekKarari.Isleniyor, IstekTekilligi.Karar(new GelenSatir([1, 2, 3], false), Ozet));

    [Fact]
    public void Farkli_govde_catisma_olur_islenmis_olsa_bile() =>
        Assert.Equal(IstekKarari.FarkliGovde, IstekTekilligi.Karar(new GelenSatir([9, 9, 9], true), Ozet));
}

[Trait("Tur", "Birim")]
public class TasimaKaynaklariTesti
{
    [Fact]
    public void Gomulu_tasimalar_yuklenir_ve_ciftlidir()
    {
        var tasimalar = TasimaKaynaklari.Yukle(typeof(Tasiyici).Assembly);

        Assert.Equal([1, 2, 3], tasimalar.Select(t => t.Surum));   // 0002: bölüm (K1), 0003: bekleyen komut (K8)
        var ilk = tasimalar[0];
        Assert.Equal(1, ilk.Surum);
        Assert.Equal("baslangic", ilk.Ad);
        Assert.Contains("CREATE TABLE koy", ilk.Ileri, StringComparison.Ordinal);
        Assert.Contains("DROP TABLE koy", ilk.Geri, StringComparison.Ordinal);
    }

    [Fact]
    public void Siralar_ve_ciftler()
    {
        var sonuc = TasimaKaynaklari.Ayikla([
            ("0002_b.geri.sql", "gb"), ("0001_a.sql", "a"), ("0002_b.sql", "b"), ("0001_a.geri.sql", "ga"),
        ]);

        Assert.Equal([1, 2], sonuc.Select(t => t.Surum));
        Assert.Equal("gb", sonuc[1].Geri);
    }

    [Fact]
    public void Geri_dosyasi_eksikse_hata()
    {
        var hata = Assert.Throws<InvalidOperationException>(() => TasimaKaynaklari.Ayikla([("0001_a.sql", "a")]));
        Assert.Contains("geri dosyası yok", hata.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Numara_boslugu_ve_gecersiz_ad_hata()
    {
        Assert.Throws<InvalidOperationException>(() =>
            TasimaKaynaklari.Ayikla([("0002_a.sql", "a"), ("0002_a.geri.sql", "g")]));
        Assert.Throws<InvalidOperationException>(() => TasimaKaynaklari.Ayikla([("x.sql", "a")]));
        Assert.Throws<InvalidOperationException>(() => TasimaKaynaklari.Ayikla([("0001_a.geri.sql", "g")]));
    }
}
