using System.Collections.Immutable;

namespace Kabile.Kural.Testler;

/// <summary>
/// KAON-0034 K8: bekleyen komut kural seti (docs/bekleyen-komut.md). Zaman dışarıdan verilir; A, B, C örnekleri
/// belgenin 6. bölümündeki sayılarla birebir girdidir. Miktarlar binde bir birimde (odun 450 = 450_000).
/// </summary>
public static class BekleyenKit
{
    // Politika sayıları (iade yüzdesi, liste sınırı) içerik dosyasından gelir; burada belge değerleri verilir.
    private const string IcerikMetni = """
        {
          "_not": "TEST ICERIGI, KURAL DEGIL. Sayilar docs/bekleyen-komut.md ornekleridir.",
          "icerikSurumu": "bekleyen-test",
          "kaynaklar": { "odun": { "baslangic": 0, "oranSaatte": 100, "tavan": 100000 } },
          "yapilar": {
            "ambar":       { "sureSaniye": 7200, "bedel": { "odun": 600 }, "seviyeBasinaOranArtisi": {} },
            "yay-govdesi": { "sureSaniye": 3600, "bedel": { "odun": 200 }, "seviyeBasinaOranArtisi": {} },
            "buyuk-ambar": { "sureSaniye": 7200, "bedel": { "odun": 800 }, "seviyeBasinaOranArtisi": {} },
            "orta-ambar":  { "sureSaniye": 7200, "bedel": { "odun": 500 }, "seviyeBasinaOranArtisi": {} }
          },
          "yapimKuyruguKapasitesi": 5,
          "birlikler": { "birlik-a": { "koyBasinaBaslangic": 100, "tasima": 10 } },
          "yuruyusSuresiSaniye": 3,
          "bekleyenKomut": { "iadeYuzde": 50, "listeSiniri": 10 }
        }
        """;

    public static readonly Icerik Ic = Icerik.JsondanOku(IcerikMetni);

    /// <summary>Aynı içerik, yalnız ambarın bedeli sonradan 600 yerine 900 olmuş (denge verisi canlı değişir).</summary>
    public static readonly Icerik DegismisIc = Icerik.JsondanOku(
        IcerikMetni.Replace("\"bedel\": { \"odun\": 600 }", "\"bedel\": { \"odun\": 900 }"));

    public static readonly Guid K1 = Guid.Parse("00000000-0000-0000-0009-000000000001");
    public static readonly Guid K2 = Guid.Parse("00000000-0000-0000-0009-000000000002");

    public static An Saat(int saat, int dakika = 0) => new(saat * Olcu.SaatMs + dakika * 60_000L);

    /// <summary>Köy A (oyuncu 1, saldıran), köy B (oyuncu 2, odunu <paramref name="odun"/> birim, <paramref name="an"/> anında çapalı, askeri yok).</summary>
    public static Dunya Dunyasi(long odun, An an, long tavan = 100_000)
    {
        var a = KoyDurumu.Yeni(TestKit.KoyA, TestKit.Oyuncu1, Ic, an);
        var b = KoyDurumu.Yeni(TestKit.KoyB, TestKit.Oyuncu2, Ic, an);
        b = b with
        {
            Kaynaklar = b.Kaynaklar.SetItem("odun", new AkanKaynak(odun * Olcu.Binde, 100 * Olcu.Binde, tavan * Olcu.Binde, an)),
            Birlikler = b.Birlikler.SetItem("birlik-a", 0),
        };
        return Dunya.Kimden(a, b);
    }

    public static YapiEkle Ekle(An an, long sira, Guid istek, string yapi) =>
        new(an, sira, TestKit.Oyuncu2, TestKit.KoyB, yapi, istek);

    public static long Odun(Calistirici c, An an) =>
        AkanUretim.MiktarAnda(c.Dunya.Koyler[TestKit.KoyB].Kaynaklar["odun"], an) / Olcu.Binde;

    public static IEnumerable<GidenOlay> Giden(Calistirici c, string tur) => c.Giden.Where(g => g.Tur == tur);
}

public class BekleyenKomutTestleri
{
    private static readonly Icerik Ic = BekleyenKit.Ic;
    private static An Saat(int s, int d = 0) => BekleyenKit.Saat(s, d);

    private static string Durum(Calistirici c) => TestKit.Metin(c.Dunya);

    // ---- T1 ----

    [Fact]
    public void T1_kaynak_yetmeyen_komut_bekliyor_doner_ve_yeterlilik_aninda_baslar()
    {
        var dunya = BekleyenKit.Dunyasi(300, Saat(10));

        var verilen = Kural.Uygula(dunya, BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "ambar"), Ic);

        // Reddedilmez: durum "bekliyor", neden "kaynak", tahmini başlama 300 + 3 × 100 → 13.00.
        Assert.Equal(new KomutSonucu(true, "kaynak", "bekliyor", Saat(13).Ms), verilen.KomutSonucu);
        var koy = verilen.DegisenKoyler.Single();
        Assert.Equal(300_000, AkanUretim.MiktarAnda(koy.Kaynaklar["odun"], Saat(10)));   // beklerken kaynak ayrılmaz
        Assert.Single(koy.Bekleyenler);
        Assert.Empty(koy.YapimKuyrugu);

        // Yoklama yok: yeterlilik anı için tek bir BekleyenKontrol olayı kurulmuştur.
        var kontrol = Assert.IsType<BekleyenKontrol>(Assert.Single(verilen.YeniOlaylar));
        Assert.Equal(Saat(13), kontrol.An);
        Assert.Equal(koy.PlanNo, kontrol.PlanNo);

        var dunya2 = dunya.Uygula(verilen);
        var erken = Kural.Uygula(dunya2, kontrol with { An = new An(Saat(13).Ms - 1) }, Ic);
        Assert.Empty(erken.YeniOlaylar.OfType<YapiBitti>());   // bir ms erken: başlamaz

        var vaktinde = Kural.Uygula(dunya2, kontrol, Ic);
        var baslayan = vaktinde.DegisenKoyler.Single();
        Assert.Empty(baslayan.Bekleyenler);
        var kayit = Assert.Single(baslayan.YapimKuyrugu);
        Assert.Equal(("ambar", Saat(15), BekleyenKit.K1), (kayit.Yapi, kayit.BitisAni, kayit.IstekKimligi));
        Assert.Equal(600_000, kayit.Odenen!["odun"]);   // ödenen bedel kayda yazılır (binde bir birim)
        Assert.Equal(0, AkanUretim.MiktarAnda(baslayan.Kaynaklar["odun"], Saat(13)));
        Assert.Equal(Saat(15), Assert.Single(vaktinde.YeniOlaylar.OfType<YapiBitti>()).An);
        Assert.Equal("bekleyen.basladi", Assert.Single(vaktinde.GidenOlaylar).Tur);
    }

    [Fact]
    public void Kaynagi_yeten_komut_ayni_olayda_baslar_bekleyen_dogmaz()
    {
        var sonuc = Kural.Uygula(BekleyenKit.Dunyasi(1000, Saat(10)), BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "ambar"), Ic);

        Assert.Equal("basladi", sonuc.KomutSonucu.Durum);
        Assert.Empty(sonuc.DegisenKoyler.Single().Bekleyenler);
        Assert.Empty(sonuc.GidenOlaylar);   // yeni verilen komut için "başladı" iletisi yok; sonuç zaten bunu söyler
    }

    [Fact]
    public void Bilinmeyen_yapi_ret_olmaya_devam_eder_ve_liste_sinirini_asan_komut_reddedilir()
    {
        var dunya = BekleyenKit.Dunyasi(0, Saat(10));
        Assert.Equal("bilinmeyen-yapi", Kural.Uygula(dunya, BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "yok"), Ic).KomutSonucu.Gerekce);

        var c = new Calistirici(Ic, dunya);
        for (var i = 1; i <= 11; i++) c.Ekle(BekleyenKit.Ekle(Saat(10), i, Guid.NewGuid(), "ambar"));
        c.HazirOlanlariIsle(Saat(10));

        Assert.Equal(10, c.Dunya.Koyler[TestKit.KoyB].Bekleyenler.Count);   // sınır içerik dosyasındaki 10
        Assert.Equal("bekleyen-listesi-dolu", c.Sonuclar[10].Gerekce);
    }

    // ---- T2 ----

    [Fact]
    public void T2_kervan_varisi_bekleyen_komutu_erken_baslatir_eski_kontrol_etkisiz_kalir()
    {
        var c = new Calistirici(Ic, BekleyenKit.Dunyasi(300, Saat(10)));
        c.Ekle(BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "ambar"));
        // Kervan (içerikte ayrı bir tür yok): kaynak getiren varış olarak OrduDondu ganimeti. 11.00'de 300 odun gelir.
        c.Ekle(new OrduDondu(Saat(11), 2, TestKit.KoyB, "birlik-a", 0, Sirali.Olustur([KeyValuePair.Create("odun", 300_000L)])));
        c.HazirOlanlariIsle(Saat(14));

        // 300 + 1 saat × 100 + 300 = 700 ≥ 600: 13.00'ü beklemeden 11.00'de başlar.
        var basladi = Assert.Single(BekleyenKit.Giden(c, "bekleyen.basladi"));
        Assert.Equal(Saat(11), basladi.An);
        // 13.00'teki eski BekleyenKontrol plan numarası eskidiği için etkisizdir: tek yapı, tek harcama.
        var koy = c.Dunya.Koyler[TestKit.KoyB];
        Assert.Empty(koy.Bekleyenler);
        Assert.Equal(1, koy.YapiSeviyeleri.Sum(s => s.Value) + koy.YapimKuyrugu.Count);
        Assert.Equal(700 - 600 + 3 * 100, BekleyenKit.Odun(c, Saat(14)));
    }

    // ---- T3 ----

    [Fact]
    public void T3_iptal_bekleyeni_listeden_cikarir_kayipsiz_arkadakiler_hemen_degerlendirilir()
    {
        var c = new Calistirici(Ic, BekleyenKit.Dunyasi(300, Saat(10)));
        c.Ekle(BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "ambar"));
        c.Ekle(BekleyenKit.Ekle(Saat(10), 2, BekleyenKit.K2, "yay-govdesi"));
        c.Ekle(new BekleyeniIptal(Saat(11), 3, TestKit.Oyuncu2, TestKit.KoyB, BekleyenKit.K1));
        c.HazirOlanlariIsle(Saat(11));

        Assert.Equal("iptal", c.Sonuclar[2].Durum);
        Assert.Equal(300 + 100 - 200, BekleyenKit.Odun(c, Saat(11)));   // K2 (200) başladı; K1 hiçbir şey almadı (kayıp yok)
        var koy = c.Dunya.Koyler[TestKit.KoyB];
        Assert.Empty(koy.Bekleyenler);
        Assert.Equal("yay-govdesi", Assert.Single(koy.YapimKuyrugu).Yapi);   // K1'in önündeki hak kalktı, K2 hemen başladı
        Assert.Equal(Saat(11), Assert.Single(BekleyenKit.Giden(c, "bekleyen.basladi")).An);
        Assert.Single(BekleyenKit.Giden(c, "bekleyen.iptal"));

        // İkinci iptal etkisizdir: durum değişmez, iletiler çoğalmaz.
        var once = Durum(c);
        c.Ekle(new BekleyeniIptal(Saat(11), 4, TestKit.Oyuncu2, TestKit.KoyB, BekleyenKit.K1));
        c.HazirOlanlariIsle(Saat(11));
        Assert.Equal(new KomutSonucu(false, "yok", "yok"), c.Sonuclar[3]);
        Assert.Equal(once, Durum(c));
        Assert.Single(BekleyenKit.Giden(c, "bekleyen.iptal"));
    }

    [Fact]
    public void T3_baslamis_isin_iptali_harcananin_yarisini_iade_eder_ikinci_iptal_yok_doner()
    {
        var c = new Calistirici(Ic, BekleyenKit.Dunyasi(1000, Saat(10)));
        c.Ekle(BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "ambar"));                       // 10.00'da başlar: 1000 → 400
        c.Ekle(new BekleyeniIptal(Saat(11), 2, TestKit.Oyuncu2, TestKit.KoyB, BekleyenKit.K1)); // 11.00: 500 var + 300 iade
        c.HazirOlanlariIsle(Saat(11));

        Assert.Equal("basladi", c.Sonuclar[0].Durum);
        Assert.Equal("iptal", c.Sonuclar[1].Durum);
        Assert.Equal(500 + 300, BekleyenKit.Odun(c, Saat(11)));
        Assert.Empty(c.Dunya.Koyler[TestKit.KoyB].YapimKuyrugu);

        // İptal edilen işin bitiş olayı gelince yapı seviyesi artmaz.
        c.HazirOlanlariIsle(Saat(13));
        Assert.Empty(c.Dunya.Koyler[TestKit.KoyB].YapiSeviyeleri);

        c.Ekle(new BekleyeniIptal(Saat(13), 9, TestKit.Oyuncu2, TestKit.KoyB, BekleyenKit.K1));
        c.HazirOlanlariIsle(Saat(13));
        Assert.Equal("yok", c.Sonuclar[^1].Gerekce);
    }

    [Fact]
    public void T3_iade_odenen_bedelin_yarisidir_icerik_bedeli_sonradan_degisse_de()
    {
        var c = new Calistirici(Ic, BekleyenKit.Dunyasi(1000, Saat(10)));
        c.Ekle(BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "ambar"));   // 10.00'da 600 ödenerek başlar: 1000 → 400
        c.HazirOlanlariIsle(Saat(10));
        Assert.Equal("basladi", c.Sonuclar[0].Durum);

        // Bedel 900 olmuş içerikle iptal: iade ödenen 600'ün yarısı (300) olmalı, 900'ün yarısı (450) değil.
        var c2 = new Calistirici(BekleyenKit.DegismisIc, c.Dunya);
        c2.Ekle(new BekleyeniIptal(Saat(11), 2, TestKit.Oyuncu2, TestKit.KoyB, BekleyenKit.K1));
        c2.HazirOlanlariIsle(Saat(11));

        Assert.Equal("iptal", c2.Sonuclar[0].Durum);
        Assert.Equal(500 + 300, BekleyenKit.Odun(c2, Saat(11)));
    }

    [Fact]
    public void T3_iade_depoya_sigmayan_kismi_kaybolur_baskasinin_komutu_iptal_edemez()
    {
        var dunya = BekleyenKit.Dunyasi(700, Saat(10), tavan: 700);
        var koy = dunya.Koyler[TestKit.KoyB];
        dunya = dunya.Uygula(new Sonuc(   // üretim saatte 400: iade için depoda yer kalmasın
            [koy with { Kaynaklar = koy.Kaynaklar.SetItem("odun", new AkanKaynak(700_000, 400_000, 700_000, Saat(10))) }],
            [], [], [], KomutSonucu.Tamam));
        var c = new Calistirici(Ic, dunya);
        c.Ekle(BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "ambar"));                          // 700 → 100
        c.Ekle(new BekleyeniIptal(Saat(10), 2, TestKit.Oyuncu1, TestKit.KoyB, BekleyenKit.K1));    // başkasının köyü
        c.HazirOlanlariIsle(Saat(10));
        Assert.Equal("yetki-yok", c.Sonuclar[1].Gerekce);

        c.Ekle(new BekleyeniIptal(Saat(11), 3, TestKit.Oyuncu2, TestKit.KoyB, BekleyenKit.K1));
        c.HazirOlanlariIsle(Saat(11));
        // 11.00'de depo 100 + 400 = 500; iade 300 → 800 tavan 700'de kesilir, 100 kaybolur.
        Assert.Equal(700, BekleyenKit.Odun(c, Saat(11)));
    }

    // ---- T4 + örnek B ----

    [Fact]
    public void T4_B_yagma_bekleyenin_tahminini_ileri_atar_etkilendi_gider_sonra_basladi_gider()
    {
        // 14.00'te depoda 500 odun; başlamış iş (yay gövdesi, 16.00'da biter) köyde zaten var.
        var dunya = BekleyenKit.Dunyasi(500, Saat(14));
        var b = dunya.Koyler[TestKit.KoyB];
        dunya = dunya.Uygula(new Sonuc([b with { YapimKuyrugu = [new YapimKaydi("yay-govdesi", Saat(16), BekleyenKit.K2)] }], [], [], [], KomutSonucu.Tamam));

        var c = new Calistirici(Ic, dunya);
        c.Ekle(BekleyenKit.Ekle(Saat(14), 1, BekleyenKit.K1, "buyuk-ambar"));   // 800 odun; tahmini başlama 17.00
        // 15.00'te yağma: 25 birlik × taşıma 10 = 250 odun alır (depo 600 → 350).
        c.Ekle(new OrduVardi(Saat(15), 2, TestKit.KoyA, TestKit.KoyB, "birlik-a", 25));
        c.HazirOlanlariIsle(Saat(15));

        Assert.Equal(Saat(17).Ms, c.Sonuclar[0].TahminiBaslamaMs);
        Assert.Equal(350, BekleyenKit.Odun(c, Saat(15)));
        var etkilendi = Assert.Single(BekleyenKit.Giden(c, "bekleyen.etkilendi"));
        var ayrinti = Assert.IsType<BekleyenEtkilendi>(etkilendi.Ayrinti);
        var komut = Assert.Single(ayrinti.Komutlar);
        Assert.Equal("buyuk-ambar", komut.Ad);
        Assert.Equal(Saat(17).Ms, komut.EskiTahminiBaslamaMs);
        Assert.Equal(Saat(19, 30).Ms, komut.YeniTahminiBaslamaMs);          // "17.00 → 19.30"
        Assert.Equal(450_000, komut.Eksik["odun"]);                          // "eksik 450 odun"
        Assert.Equal([TestKit.Oyuncu2], etkilendi.IlgiliOyuncular);
        Assert.Equal(Saat(15), etkilendi.An);
        Assert.Equal("yay-govdesi", Assert.Single(c.Dunya.Koyler[TestKit.KoyB].YapimKuyrugu).Yapi);   // başlamış işe dokunulmadı
        Assert.Single(c.Raporlar);

        // Olay gerçekleşince komut kendiliğinden, tahmini anda başlar.
        c.HazirOlanlariIsle(Saat(20));
        Assert.Equal(Saat(19, 30), Assert.Single(BekleyenKit.Giden(c, "bekleyen.basladi")).An);
    }

    [Fact]
    public void Gecikmeyen_komut_bildirilmez_kaynak_gelisi_tahmini_one_alsa_da_etkilendi_gitmez()
    {
        var c = new Calistirici(Ic, BekleyenKit.Dunyasi(100, Saat(12)));
        c.Ekle(BekleyenKit.Ekle(Saat(12), 1, BekleyenKit.K1, "orta-ambar"));   // 500 odun, tahmin 16.00
        c.Ekle(new OrduDondu(Saat(12, 30), 2, TestKit.KoyB, "birlik-a", 0, Sirali.Olustur([KeyValuePair.Create("odun", 100_000L)])));
        c.HazirOlanlariIsle(Saat(12, 30));

        Assert.Empty(BekleyenKit.Giden(c, "bekleyen.etkilendi"));
    }

    // ---- örnek A ----

    [Fact]
    public void A_once_buyuk_komut_verilir_hak_sirasi_korunur_k1_13_00_k2_15_00()
    {
        var c = new Calistirici(Ic, BekleyenKit.Dunyasi(300, Saat(10)));
        c.Ekle(BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K1, "ambar"));        // 600 odun
        c.Ekle(BekleyenKit.Ekle(Saat(10), 2, BekleyenKit.K2, "yay-govdesi"));  // 200 odun
        c.HazirOlanlariIsle(Saat(10));

        Assert.Equal(Saat(13).Ms, c.Sonuclar[0].TahminiBaslamaMs);
        Assert.Equal(Saat(15).Ms, c.Sonuclar[1].TahminiBaslamaMs);   // K2 kalan'da odun bulamaz ve bekler
        Assert.All(c.Sonuclar, s => Assert.Equal("bekliyor", s.Durum));

        c.HazirOlanlariIsle(Saat(16));
        var basladi = BekleyenKit.Giden(c, "bekleyen.basladi").Select(g => (Istek: ((BekleyenBasladi)g.Ayrinti!).IstekKimligi, g.An)).ToList();
        Assert.Equal([(BekleyenKit.K1, Saat(13)), (BekleyenKit.K2, Saat(15))], basladi);
    }

    [Fact]
    public void A_oyuncu_sirayi_degistirirse_k2_10_00da_baslar_depoda_100_kalir_k1_15_00te_baslar()
    {
        var c = new Calistirici(Ic, BekleyenKit.Dunyasi(300, Saat(10)));
        c.Ekle(BekleyenKit.Ekle(Saat(10), 1, BekleyenKit.K2, "yay-govdesi"));
        c.Ekle(BekleyenKit.Ekle(Saat(10), 2, BekleyenKit.K1, "ambar"));
        c.HazirOlanlariIsle(Saat(10));

        Assert.Equal("basladi", c.Sonuclar[0].Durum);
        Assert.Equal(100, BekleyenKit.Odun(c, Saat(10)));
        Assert.Equal(Saat(15).Ms, c.Sonuclar[1].TahminiBaslamaMs);

        c.HazirOlanlariIsle(Saat(16));
        Assert.Equal(Saat(15), Assert.Single(BekleyenKit.Giden(c, "bekleyen.basladi")).An);
    }

    // ---- örnek C ----

    private static Calistirici C(long kervanSira, long yagmaSira)
    {
        var c = new Calistirici(Ic, BekleyenKit.Dunyasi(100, Saat(12)));
        c.Ekle(BekleyenKit.Ekle(Saat(12), 1, BekleyenKit.K1, "orta-ambar"));   // 500 odun bekliyor, tahmin 16.00
        c.Ekle(new OrduDondu(Saat(12), kervanSira, TestKit.KoyB, "birlik-a", 0, Sirali.Olustur([KeyValuePair.Create("odun", 400_000L)])));
        c.Ekle(new OrduVardi(Saat(12), yagmaSira, TestKit.KoyA, TestKit.KoyB, "birlik-a", 30));   // 30 × 10 = 300 odun alacak
        c.HazirOlanlariIsle(Saat(12));
        return c;
    }

    [Fact]
    public void C_kervan_emri_once_verildiyse_kervan_once_islenir_k1_hemen_baslar_yagma_bos_depo_bulur()
    {
        var c = C(kervanSira: 10, yagmaSira: 20);

        Assert.Equal(Saat(16).Ms, c.Sonuclar[0].TahminiBaslamaMs);
        Assert.Equal(Saat(12), Assert.Single(BekleyenKit.Giden(c, "bekleyen.basladi")).An);
        Assert.Equal(0, BekleyenKit.Odun(c, Saat(12)));
        Assert.Empty(c.Raporlar.Single().Ganimet);
        Assert.Empty(BekleyenKit.Giden(c, "bekleyen.etkilendi"));
    }

    [Fact]
    public void C_emirler_tersse_yagma_100_odunu_alir_bildirim_16_00_17_00_der_sonra_kervanla_k1_13_00te_baslar()
    {
        var c = C(kervanSira: 20, yagmaSira: 10);

        Assert.Equal(100_000, c.Raporlar.Single().Ganimet["odun"]);
        var komut = Assert.Single(Assert.IsType<BekleyenEtkilendi>(Assert.Single(BekleyenKit.Giden(c, "bekleyen.etkilendi")).Ayrinti).Komutlar);
        Assert.Equal(Saat(16).Ms, komut.EskiTahminiBaslamaMs);
        Assert.Equal(Saat(17).Ms, komut.YeniTahminiBaslamaMs);
        Assert.Empty(BekleyenKit.Giden(c, "bekleyen.basladi"));   // kervan 400 getirdi, K1 şimdi 13.00'te yetiyor

        c.HazirOlanlariIsle(Saat(14));
        Assert.Equal(Saat(13), Assert.Single(BekleyenKit.Giden(c, "bekleyen.basladi")).An);
    }

    // ---- T5 ----

    [Fact]
    public void T5_ayni_milisaniyede_varan_iki_saldirida_kucuk_sira_no_once_cozulur_tekrar_oynatma_ayni_durumu_verir()
    {
        Calistirici Kos(bool ters)
        {
            var c = new Calistirici(Ic, BekleyenKit.Dunyasi(400, Saat(11)));
            var ilk = new OrduVardi(Saat(12), 1, TestKit.KoyA, TestKit.KoyB, "birlik-a", 30);    // 300 alır
            var ikinci = new OrduVardi(Saat(12), 2, TestKit.KoyA, TestKit.KoyB, "birlik-a", 10); // kalan 100'ü alır
            c.Ekle(BekleyenKit.Ekle(Saat(11), 0, BekleyenKit.K1, "buyuk-ambar"));               // 800 odun bekleyen: sonuç sıraya bağlı etkilensin
            foreach (var g in ters ? new Girdi[] { ikinci, ilk } : [ilk, ikinci]) c.Ekle(g);
            c.HazirOlanlariIsle(Saat(12));
            return c;
        }

        var a = Kos(ters: false);
        var b = Kos(ters: true);

        Assert.Equal([30L, 10L], a.Raporlar.Select(r => r.Saldiran));   // küçük sıra no önce
        Assert.Equal([30L, 10L], b.Raporlar.Select(r => r.Saldiran));   // ekleme sırası fark etmez
        Assert.Equal(Durum(a), Durum(b));                                // tekrar oynatma aynı durum
        Assert.Equal(TestKit.Metin(a.Giden), TestKit.Metin(b.Giden));
    }
}
