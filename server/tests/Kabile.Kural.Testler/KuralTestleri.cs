using System.Collections.Immutable;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Kabile.Kural.Testler;

public class AkanUretimTesti
{
    private static readonly Icerik Ic = TestKit.IcerikYukle();
    private static readonly KoyDurumu Koy = KoyDurumu.Yeni(TestKit.KoyA, TestKit.Oyuncu1, Ic, new An(0));

    [Fact]
    public void Verilen_anda_beklenen_miktar()
    {
        // 1000 birim başlangıç, saniyede 1 birim; miktar binde birdir.
        Assert.Equal(1_010_000, AkanUretim.MiktarAnda(Koy.Kaynaklar["kaynak-a"], new An(10_000)));
    }

    [Fact]
    public void Tavanda_durur()
    {
        Assert.Equal(10_000_000, AkanUretim.MiktarAnda(Koy.Kaynaklar["kaynak-a"], new An(20_000_000)));
    }

    [Fact]
    public void Yapi_bitince_oran_artar()
    {
        var dunya = Dunya.Kimden(Koy);
        var ekle = Kural.Uygula(dunya, new YapiEkle(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, "yapi-a"), Ic);
        Assert.True(ekle.KomutSonucu.Kabul);
        var bitis = Assert.IsType<YapiBitti>(Assert.Single(ekle.YeniOlaylar));
        Assert.Equal(new An(5000), bitis.An);

        dunya = dunya.Uygula(ekle);
        var bitti = Kural.Uygula(dunya, bitis, Ic);
        var koy = Assert.Single(bitti.DegisenKoyler);

        // 1000 - 100 bedel = 900; 5 sn sonra 905 ve oran saniyede 1'den 2'ye çıkar.
        Assert.Equal(905_000, koy.Kaynaklar["kaynak-a"].Miktar);
        Assert.Equal(7_200_000, koy.Kaynaklar["kaynak-a"].OranSaatte);
        Assert.Equal(1, koy.YapiSeviyeleri["yapi-a"]);
        // 10 sn sonra: 905 + 2 × 10
        Assert.Equal(925_000, AkanUretim.MiktarAnda(koy.Kaynaklar["kaynak-a"], new An(15_000)));
    }

    [Fact]
    public void Okuma_capayi_degistirmez()
    {
        var once = Koy.Kaynaklar["kaynak-a"];
        var gorunum = Gorunum.Olustur(Koy, new An(50_000), Ic);

        Assert.Same(once, Koy.Kaynaklar["kaynak-a"]);
        Assert.Equal(new An(0), Koy.Kaynaklar["kaynak-a"].SonHesap);
        Assert.Equal(1_050_000, gorunum.Miktarlar["kaynak-a"]);
        // Tavana varış: (10000 - 1000) birim, saniyede 1 → 9000 sn.
        Assert.Equal(new An(9_000_000), gorunum.GecerlilikSonu);
    }
}

public class SavasTesti
{
    private static readonly Icerik Ic = TestKit.IcerikYukle();
    private static readonly An Varis = new(100_000);

    private static OrduVardi Saldiri(long sira, Guid saldiranKoy, long sayi) =>
        new(Varis, sira, saldiranKoy, TestKit.KoyB, "birlik-a", sayi);

    private static Calistirici Kos(IEnumerable<Girdi> girdiler)
    {
        var c = new Calistirici(Ic, TestKit.UcKoy(Ic));
        foreach (var g in girdiler) c.Ekle(g);
        c.HazirOlanlariIsle(new An(1_000_000));
        return c;
    }

    [Fact]
    public void Ikinci_savas_birincinin_biraktigi_koye_karsi_cozulur_iki_rapor_cikar()
    {
        var c = Kos([Saldiri(7, TestKit.KoyA, 150), Saldiri(8, TestKit.KoyC, 80)]);
        var b = c.Dunya.Koyler[TestKit.KoyB];

        Assert.Equal(2, c.Raporlar.Count);
        // 150 - 100 = 50 kalır; ganimet min(1100 birim stok, 50 × 10 = 500 birim)
        Assert.Equal(50, c.Raporlar[0].SaldiranKalan);
        Assert.Equal(500_000, c.Raporlar[0].Ganimet["kaynak-a"]);
        // İkinci saldırı boş köye gelir: 80 kalır, ganimet kalan stok olan 600 birim
        Assert.Equal(0, c.Raporlar[1].Savunan);
        Assert.Equal(80, c.Raporlar[1].SaldiranKalan);
        Assert.Equal(600_000, c.Raporlar[1].Ganimet["kaynak-a"]);
        Assert.Equal(0, b.Birlikler["birlik-a"]);
        Assert.Equal(0, b.Kaynaklar["kaynak-a"].Miktar);
    }

    [Fact]
    public void Ordular_toplanmaz_her_biri_kendi_donus_olayiyla_doner()
    {
        var c = Kos([Saldiri(7, TestKit.KoyA, 150), Saldiri(8, TestKit.KoyC, 80)]);

        Assert.Equal(50, c.Dunya.Koyler[TestKit.KoyA].Birlikler["birlik-a"] - 100);
        Assert.Equal(80, c.Dunya.Koyler[TestKit.KoyC].Birlikler["birlik-a"] - 100);
    }

    [Fact]
    public void Girdiler_ters_verilse_de_zaman_cizgisi_ayni_sonucu_verir()
    {
        var duz = Kos([Saldiri(7, TestKit.KoyA, 150), Saldiri(8, TestKit.KoyC, 80)]);
        var ters = Kos([Saldiri(8, TestKit.KoyC, 80), Saldiri(7, TestKit.KoyA, 150)]);

        Assert.Equal(TestKit.Metin(duz.Dunya), TestKit.Metin(ters.Dunya));
        Assert.Equal(TestKit.Metin(duz.Raporlar), TestKit.Metin(ters.Raporlar));
    }

    [Fact]
    public void Sira_numarasi_sonucu_degistirir_yani_sirlama_gercekten_sinaniyor()
    {
        // Sıra numaraları değişirse önce 80'lik saldırı gelir ve ilk rapor farklı çıkar.
        var degismis = Kos([Saldiri(9, TestKit.KoyA, 150), Saldiri(8, TestKit.KoyC, 80)]);
        Assert.Equal(0, degismis.Raporlar[0].SaldiranKalan);
    }

    [Theory]
    [InlineData(150, 100, 50, 0)]
    [InlineData(100, 100, 0, 0)]
    [InlineData(80, 100, 0, 20)]
    public void Savas_kurali(long saldiran, long savunan, long saldiranKalan, long savunanKalan)
    {
        Assert.Equal(new SavasSonucu(saldiranKalan, savunanKalan), Savas.Coz(saldiran, savunan));
    }
}

public class KomutVeRetTesti
{
    private static readonly Icerik Ic = TestKit.IcerikYukle();

    [Fact]
    public void Kuyruk_doluyken_ikinci_yapi_ekle_reddedilmez_bekler_ve_hat_bosalinca_baslar()
    {
        var c = new Calistirici(Ic, TestKit.UcKoy(Ic));
        c.Ekle(new YapiEkle(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, "yapi-a"));
        c.Ekle(new YapiEkle(new An(1), 2, TestKit.Oyuncu1, TestKit.KoyA, "yapi-a"));
        c.HazirOlanlariIsle(new An(2));

        Assert.True(c.Sonuclar[0].Kabul);
        // Belge bekleyen-komut.md: komut reddedilmez, hak sırasına girer; beklerken kaynak ayrılmaz.
        Assert.Equal(new KomutSonucu(true, "hat", "bekliyor", 5000), c.Sonuclar[1]);
        Assert.Single(c.Dunya.Koyler[TestKit.KoyA].YapimKuyrugu);
        Assert.Single(c.Dunya.Koyler[TestKit.KoyA].Bekleyenler);

        c.HazirOlanlariIsle(new An(5000));
        Assert.Empty(c.Dunya.Koyler[TestKit.KoyA].Bekleyenler);
        Assert.Single(c.Dunya.Koyler[TestKit.KoyA].YapimKuyrugu);
    }

    [Fact]
    public void Baskasinin_koyune_komut_yetki_retidir_ve_durum_degismez()
    {
        var dunya = TestKit.UcKoy(Ic);
        var sonuc = Kural.Uygula(dunya, new YapiEkle(new An(0), 1, TestKit.Oyuncu2, TestKit.KoyA, "yapi-a"), Ic);

        Assert.Equal("yetki-yok", sonuc.KomutSonucu.Gerekce);
        Assert.Empty(sonuc.DegisenKoyler);
        Assert.Empty(sonuc.YeniOlaylar);
    }

    [Fact]
    public void Yetersiz_kaynak_bekler_yetersiz_birlik_reddedilir()
    {
        var dunya = TestKit.UcKoy(Ic);
        var fakir = dunya.Koyler[TestKit.KoyA] with
        {
            Kaynaklar = dunya.Koyler[TestKit.KoyA].Kaynaklar.SetItem("kaynak-a", new AkanKaynak(50_000, 0, 10_000_000, new An(0))),
        };
        // Üretim oranı 0: hiç yetmeyecek, tahmini başlama yok; yine de komut reddedilmez, listede bekler.
        Assert.Equal(new KomutSonucu(true, "kaynak", "bekliyor", null),
            Kural.Uygula(dunya.Uygula(new Sonuc([fakir], [], [], [], KomutSonucu.Tamam)),
                new YapiEkle(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, "yapi-a"), Ic).KomutSonucu);
        Assert.Equal("yetersiz-birlik",
            Kural.Uygula(dunya, new OrduGonder(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, TestKit.KoyB, "birlik-a", 101), Ic)
                .KomutSonucu.Gerekce);
    }

    [Fact]
    public void Ayni_bitis_olayi_iki_kez_gelirse_ikinci_etki_dogmaz()
    {
        var c = new Calistirici(Ic, TestKit.UcKoy(Ic));
        c.Ekle(new YapiEkle(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, "yapi-a"));
        c.Ekle(new YapiBitti(new An(5000), 99, TestKit.KoyA, "yapi-a"));
        c.HazirOlanlariIsle(new An(60_000));

        Assert.Equal(1, c.Dunya.Koyler[TestKit.KoyA].YapiSeviyeleri["yapi-a"]);
    }
}

public class KapaliSunucuTesti
{
    private static readonly Icerik Ic = TestKit.IcerikYukle();

    // B köyünün savunması 10 birliğe indirilir ki 30'luk ordu sağ kalıp dönsün.
    private static Dunya Baslangic()
    {
        var dunya = TestKit.UcKoy(Ic);
        var zayif = dunya.Koyler[TestKit.KoyB] with { Birlikler = Sirali.Olustur([KeyValuePair.Create("birlik-a", 10L)]) };
        return dunya.Uygula(new Sonuc([zayif], [], [], [], KomutSonucu.Tamam));
    }

    // Üç olay (yapı bitişi, varış, dönüş) ve araya düşen bir komut (6. sn).
    private static readonly Girdi[] Komutlar =
    [
        new YapiEkle(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, "yapi-a"),
        new OrduGonder(new An(1000), 2, TestKit.Oyuncu1, TestKit.KoyA, TestKit.KoyB, "birlik-a", 30),
        new YapiEkle(new An(6000), 3, TestKit.Oyuncu1, TestKit.KoyA, "yapi-a"),
    ];

    [Fact]
    public void Toplu_isleme_her_girdinin_kendi_aninda_islendigi_kosuyla_bayt_bayt_aynidir()
    {
        // A: sunucu kapalıydı, bir gün sonra açıldı, her şey tek seferde işlendi.
        var toplu = new Calistirici(Ic, Baslangic());
        foreach (var k in Komutlar) toplu.Ekle(k);
        toplu.HazirOlanlariIsle(new An(86_400_000));

        // B: sunucu hep açıktı; komutlar geldikleri anda alındı, saat yarım saniyelik adımlarla ilerledi.
        var canli = new Calistirici(Ic, Baslangic());
        for (var t = 0L; t <= 20_000; t += 500)
        {
            foreach (var k in Komutlar.Where(k => k.An.Ms > t - 500 && k.An.Ms <= t)) canli.Ekle(k);
            canli.HazirOlanlariIsle(new An(t));
        }

        canli.HazirOlanlariIsle(new An(86_400_000));

        Assert.Equal(TestKit.Metin(canli.Dunya), TestKit.Metin(toplu.Dunya));
        Assert.Equal(TestKit.Metin(canli.Raporlar), TestKit.Metin(toplu.Raporlar));
        Assert.Equal(TestKit.Metin(canli.IslenenAnlar), TestKit.Metin(toplu.IslenenAnlar));
        // Sıra gerçekten (an, sıra) ile: 0, 1000, 4000 (varış), 5000 (bitiş), 6000 (komut), 7000 (dönüş), 11000 (ikinci bitiş)
        Assert.Equal(new long[] { 0, 1000, 4000, 5000, 6000, 7000, 11000 }, toplu.IslenenAnlar.Select(a => a.Ms));
        Assert.All(toplu.Sonuclar, s => Assert.True(s.Kabul));
    }

    [Fact]
    public void Etki_ani_geriye_akmaz()
    {
        Assert.Equal(new An(200), ZamanCizgisi.EtkiAni(new An(100), new An(200)));
        Assert.Equal(new An(300), ZamanCizgisi.EtkiAni(new An(300), new An(200)));
    }
}

public class TumGirdiTurleriTesti
{
    private sealed record Bilinmeyen(An An, long SiraNo) : Girdi(An, SiraNo)
    {
        public override IReadOnlyList<Guid> IlgiliKoyler => [];
    }

    private static readonly Dictionary<Type, Girdi> Ornekler = new()
    {
        [typeof(YapiEkle)] = new YapiEkle(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, "yapi-a"),
        [typeof(OrduGonder)] = new OrduGonder(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, TestKit.KoyB, "birlik-a", 1),
        [typeof(YapiBitti)] = new YapiBitti(new An(0), 1, TestKit.KoyA, "yapi-a"),
        [typeof(OrduVardi)] = new OrduVardi(new An(0), 1, TestKit.KoyA, TestKit.KoyB, "birlik-a", 1),
        [typeof(OrduDondu)] = new OrduDondu(new An(0), 1, TestKit.KoyA, "birlik-a", 1, Sirali.Bos<long>()),
        [typeof(BekleyeniIptal)] = new BekleyeniIptal(new An(0), 1, TestKit.Oyuncu1, TestKit.KoyA, Guid.Empty),
        [typeof(BekleyenKontrol)] = new BekleyenKontrol(new An(0), 1, TestKit.KoyA, 0),
    };

    [Fact]
    public void Her_girdi_alt_turunun_kural_dali_vardir()
    {
        var ic = TestKit.IcerikYukle();
        var turler = typeof(Girdi).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Girdi)) && !t.IsAbstract).ToList();

        Assert.NotEmpty(turler);
        foreach (var tur in turler)
        {
            Assert.True(Ornekler.TryGetValue(tur, out var ornek), $"{tur.Name} için örnek yok; Kural.Uygula'ya dal ve örnek ekle");
            // Dal varsa istisna atmaz (ret olabilir, ama bilinmeyen tür değildir).
            var sonuc = Kural.Uygula(TestKit.UcKoy(ic), ornek!, ic);
            Assert.NotNull(sonuc.KomutSonucu);
        }
    }

    [Fact]
    public void Bilinmeyen_tur_istisna_atar()
    {
        Assert.Throws<InvalidOperationException>(() =>
            Kural.Uygula(Dunya.Bos, new Bilinmeyen(new An(0), 1), TestKit.IcerikYukle()));
    }
}

public class KuralSafligiTesti
{
    private static readonly string[] YasakliKaliplar =
    [
        @"DateTime\.Now", @"\bUtcNow\b", @"\bTimeProvider\b", @"\bRandom\b", @"Guid\.NewGuid", @"\bStopwatch\b",
        @"Environment\.TickCount", @"\bTask\b", @"\bFile\.", @"\bDictionary<",
    ];

    [Fact]
    public void Derleme_yalnizca_System_ve_netstandard_derlemelerine_basvurur()
    {
        var basvurular = typeof(Kural).Assembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

        Assert.NotEmpty(basvurular);
        Assert.All(basvurular, ad => Assert.True(
            ad.StartsWith("System.", StringComparison.Ordinal) || ad == "System" || ad == "netstandard",
            $"Çekirdek şu derlemeye başvuruyor: {ad}"));
    }

    [Fact]
    public void Kaynakta_saat_rastgelelik_ve_gi_yoktur()
    {
        var kok = Path.Combine(AppContext.BaseDirectory, "kaynak");
        var dosyalar = Directory.GetFiles(kok, "*.cs", SearchOption.AllDirectories);
        Assert.True(dosyalar.Length >= 8, "Çekirdek kaynağı test çıktısına kopyalanmadı");

        foreach (var dosya in dosyalar)
        {
            var metin = File.ReadAllText(dosya);
            foreach (var kalip in YasakliKaliplar)
            {
                Assert.False(Regex.IsMatch(metin, kalip), $"{Path.GetFileName(dosya)} yasaklı kalıp içeriyor: {kalip}");
            }
        }
    }
}

public class IcerikTesti
{
    [Fact]
    public void Icerik_yuklenir_ve_not_alani_vardir()
    {
        var ic = TestKit.IcerikYukle();

        Assert.StartsWith("ISKELET ICIN YER TUTUCU", ic.Not, StringComparison.Ordinal);
        Assert.Equal("iskelet-0", ic.Surum);
        Assert.Equal(1, ic.YapimKuyruguKapasitesi);
        Assert.Equal(3000, ic.YuruyusMs);
        Assert.Equal(5000, ic.Yapilar["yapi-a"].SureMs);
        Assert.Equal(100_000, ic.Yapilar["yapi-a"].Bedel["kaynak-a"]);
        Assert.Equal(10, ic.Birlikler["birlik-a"].Tasima);
    }
}
