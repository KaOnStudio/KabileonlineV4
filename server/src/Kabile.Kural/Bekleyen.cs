using System.Collections.Immutable;

namespace Kabile.Kural;

/// <summary>Bir bekleyen komutun bildirimdeki yeri: eski ve yeni tahmini başlama (null: yok) ve eksik kalem.</summary>
public sealed record EtkilenenKomut(
    string Kuyruk,
    string Ad,
    Guid IstekKimligi,
    long? EskiTahminiBaslamaMs,
    long? YeniTahminiBaslamaMs,
    ImmutableSortedDictionary<string, long> Eksik);

/// <summary>"bekleyen.etkilendi": bir olay, bekleyen komutların tahmini başlamasını ileri attı. Olay başına tek ileti.</summary>
public sealed record BekleyenEtkilendi(string Neden, ImmutableList<EtkilenenKomut> Komutlar);

/// <summary>"bekleyen.basladi": beklemekte olan komut kaynağı yetince kendiliğinden başladı.</summary>
public sealed record BekleyenBasladi(string Kuyruk, string Ad, Guid IstekKimligi, long BaslamaAniMs);

/// <summary>"bekleyen.iptal": oyuncu komutu iptal etti. Baslamisti ise Iade depoya giren miktardır.</summary>
public sealed record BekleyenIptali(
    string Kuyruk, string Ad, Guid IstekKimligi, bool Baslamisti, ImmutableSortedDictionary<string, long> Iade);

/// <summary>
/// Bekleyen komut kural seti (docs/bekleyen-komut.md; sayılar içerikten). Komut reddedilmez: köyün tek hak sırasına girer.
/// Kaynak komut başlarken düşer, beklerken ayrılmaz. Sıradaki başlayamazsa istediği kalemleri arkadakilerden saklar
/// (belge 2. bölüm). Değerlendirme her işleyiciden sonra çalışır; yeterlilik anı akan üretimle hesaplanır ve tek bir
/// <see cref="BekleyenKontrol"/> olayı olarak kurulur (yoklama yok).
/// Kuyruk kalıbı: yalnızca kodda var olan kuyruk (yapım) bağlıdır; bilim, kültür, birlik eğitimi ve saldırı
/// kuyrukları henüz yok, her biri aşağıdaki dört küçük işlevle (hat, kapasite, ihtiyaç, başlat) bağlanır.
/// </summary>
public static class Bekleyen
{
    public const string YapimKuyrugu = "yapim";

    private const int EnFazlaAdim = 64;

    // ---- kuyruk kalıbı ----

    private static int HatDolulugu(KoyDurumu koy, string kuyruk) =>
        kuyruk == YapimKuyrugu ? koy.YapimKuyrugu.Count : throw new InvalidOperationException($"Bilinmeyen kuyruk: {kuyruk}");

    private static int HatKapasitesi(Icerik ic, string kuyruk) =>
        kuyruk == YapimKuyrugu ? ic.YapimKuyruguKapasitesi : throw new InvalidOperationException($"Bilinmeyen kuyruk: {kuyruk}");

    private static ImmutableSortedDictionary<string, long> Ihtiyac(BekleyenKomut k, Icerik ic) =>
        k.Kuyruk == YapimKuyrugu ? ic.Yapilar[k.Ad].Bedel : throw new InvalidOperationException($"Bilinmeyen kuyruk: {k.Kuyruk}");

    private static (KoyDurumu Koy, Girdi Bitis) Baslat(KoyDurumu koy, BekleyenKomut k, An an, Icerik ic)
    {
        var (yeni, bitis) = Yapim.Baslat(koy, k.Ad, k.IstekKimligi, an, ic);
        return (yeni, bitis);
    }

    // ---- değerlendirme ----

    private sealed record Gecis(
        KoyDurumu Koy,
        bool[] Basladi,
        int[] KalanIndeksler,
        ImmutableSortedDictionary<string, long>[] Eksik,
        ImmutableList<Girdi> Olaylar);

    /// <summary>Hak sırasında dolaşır (belge 2. bölüm): başlayabilenler başlar, başlayamayanlar kalemlerini saklar.</summary>
    private static Gecis Dolas(KoyDurumu ilk, An an, Icerik ic)
    {
        var koy = ilk;
        var kalan = new SortedDictionary<string, long>(StringComparer.Ordinal);
        long Kalan(string ad)
        {
            if (!kalan.TryGetValue(ad, out var v))
            {
                v = ilk.Kaynaklar.TryGetValue(ad, out var ak) ? AkanUretim.MiktarAnda(ak, an) : 0;
                kalan[ad] = v;
            }

            return v;
        }

        var n = ilk.Bekleyenler.Count;
        var basladi = new bool[n];
        var eksik = new ImmutableSortedDictionary<string, long>[n];
        var kalanlar = ImmutableList.CreateBuilder<BekleyenKomut>();
        var kalanIdx = new List<int>();
        var olaylar = ImmutableList.CreateBuilder<Girdi>();

        for (var i = 0; i < n; i++)
        {
            var k = ilk.Bekleyenler[i];
            eksik[i] = Sirali.Bos<long>();
            if (HatDolulugu(koy, k.Kuyruk) >= HatKapasitesi(ic, k.Kuyruk))
            {
                kalanlar.Add(k);
                kalanIdx.Add(i);
                continue;   // hattı dolu olan, kaynak saklamaz
            }

            var ihtiyac = Ihtiyac(k, ic);
            var yeter = ihtiyac.All(x => Kalan(x.Key) >= x.Value);
            if (!yeter)
            {
                eksik[i] = Sirali.Olustur(ihtiyac.Where(x => x.Value > Kalan(x.Key)).Select(x => KeyValuePair.Create(x.Key, x.Value - Kalan(x.Key))));
            }

            foreach (var x in ihtiyac) kalan[x.Key] = Math.Max(0, Kalan(x.Key) - x.Value);

            if (yeter)
            {
                var (yeni, bitis) = Baslat(koy, k, an, ic);
                koy = yeni;
                olaylar.Add(bitis);
                basladi[i] = true;
            }
            else
            {
                kalanlar.Add(k);
                kalanIdx.Add(i);
            }
        }

        return new Gecis(koy with { Bekleyenler = kalanlar.ToImmutable() }, basladi, [.. kalanIdx], eksik, olaylar.ToImmutable());
    }

    /// <summary>Üretim bu ana kadarki sınırda hedef miktara varır mı; varırsa ilk an (yoksa null: tavan aşılıyor ya da üretim yok).</summary>
    private static An? EnErkenAn(KoyDurumu koy, string ad, long hedef, An t)
    {
        if (!koy.Kaynaklar.TryGetValue(ad, out var ak) || hedef > ak.Tavan) return null;
        if (AkanUretim.MiktarAnda(ak, t) >= hedef) return t;
        if (ak.OranSaatte <= 0) return null;
        var ms = ((Int128)(hedef - ak.Miktar) * Olcu.SaatMs + ak.OranSaatte - 1) / ak.OranSaatte;
        return new An(ak.SonHesap.Ms + (long)ms);
    }

    /// <summary>
    /// Sonraki "bir şey değişebilir" anı: bir yapımın bitişi (hat boşalır, üretim oranı artar) ya da hak sırasındaki
    /// bir bekleyenin kaynağının üretimle yetişi. Yalnızca köyün üretimi hesaba girer; yoldaki kervan girmez.
    /// </summary>
    private static An? SonrakiAn(KoyDurumu sim, An t, Icerik ic)
    {
        An? en = null;
        void Aday(An a)
        {
            if (a > t && (en is null || a < en)) en = a;
        }

        foreach (var y in sim.YapimKuyrugu) Aday(y.BitisAni);

        var istekler = new SortedDictionary<string, long>(StringComparer.Ordinal);
        foreach (var k in sim.Bekleyenler)
        {
            if (HatDolulugu(sim, k.Kuyruk) >= HatKapasitesi(ic, k.Kuyruk)) continue;

            var an = t;
            var varir = true;
            foreach (var x in Ihtiyac(k, ic))
            {
                istekler[x.Key] = istekler.GetValueOrDefault(x.Key) + x.Value;
                if (EnErkenAn(sim, x.Key, istekler[x.Key], t) is not { } a)
                {
                    varir = false;
                    continue;
                }

                if (a > an) an = a;
            }

            if (varir) Aday(an > t ? an : new An(t.Ms + 1));
        }

        return en;
    }

    /// <summary>Tahmini başlama anları (giriş sırasına göre; null: üretimle hiç başlayamaz). Sanal koşuyla hesaplanır.</summary>
    private static long?[] Tahminle(KoyDurumu koy, An an, Icerik ic)
    {
        var sonuc = new long?[koy.Bekleyenler.Count];
        var harita = Enumerable.Range(0, sonuc.Length).ToList();
        var sim = koy;
        var t = an;

        for (var adim = 0; adim < EnFazlaAdim && sim.Bekleyenler.Count > 0; adim++)
        {
            if (SonrakiAn(sim, t, ic) is not { } sonraki) break;
            t = sonraki;

            // Bu ana kadar biten yapımlar (sırayla): hat boşalır, üretim oranı artar.
            while (sim.YapimKuyrugu.Select((y, i) => (y, i)).Where(p => p.y.BitisAni <= t).OrderBy(p => p.y.BitisAni.Ms).Select(p => ((YapimKaydi y, int i)?)p).FirstOrDefault() is { } biten)
            {
                sim = Yapim.Bitisi(sim, biten.i, biten.y.BitisAni, ic);
            }

            var g = Dolas(sim, t, ic);
            var yeniHarita = new List<int>();
            for (var i = 0; i < harita.Count; i++)
            {
                if (g.Basladi[i]) sonuc[harita[i]] = t.Ms;
                else yeniHarita.Add(harita[i]);
            }

            harita = yeniHarita;
            sim = g.Koy;
        }

        return sonuc;
    }

    // ---- işleyiciler ----

    public static Sonuc Kontrol(OAnkiDunya d, BekleyenKontrol g)
    {
        if (!d.Koy(g.Koy, out var koy)) return Sonuc.Ret("koy-yok");
        if (g.PlanNo != koy.PlanNo) return Sonuc.Ret("plan-eskidi");   // plan değişmiş: olay etkisiz

        return new Sonuc([koy], [], [], [], KomutSonucu.Tamam);       // ortak son adım değerlendirir
    }

    public static Sonuc Iptal(OAnkiDunya d, BekleyeniIptal g, Icerik ic)
    {
        if (!d.Koy(g.Koy, out var koy)) return Sonuc.Ret("koy-yok");
        if (koy.Sahip != g.Oyuncu) return Sonuc.Ret("yetki-yok");

        var sira = koy.Bekleyenler.FindIndex(b => b.IstekKimligi == g.HedefIstek);
        if (sira >= 0)
        {
            // Bekleyen: hiçbir şey düşülmemiştir, kayıp yok. Hak sırasından çıkar, arkadakiler hemen değerlendirilir.
            var b = koy.Bekleyenler[sira];
            return new Sonuc(
                [koy with { Bekleyenler = koy.Bekleyenler.RemoveAt(sira) }],
                [],
                [new GidenOlay("bekleyen.iptal", d.An, koy.Kimlik, [koy.Sahip],
                    new BekleyenIptali(b.Kuyruk, b.Ad, b.IstekKimligi, false, Sirali.Bos<long>()))],
                [],
                new KomutSonucu(true, null, "iptal"));
        }

        var yapim = koy.YapimKuyrugu.FindIndex(y => y.IstekKimligi == g.HedefIstek);
        if (yapim >= 0)
        {
            // Başlamış iş: ÖDENEN bedelin içerikteki yüzdesi depoya döner (içerik bedeli sonradan değişse de), sığmayan kısım
            // kaybolur. Ödenen bedeli taşımayan eski kayıtta içerik bedeli kullanılır.
            var kayit = koy.YapimKuyrugu[yapim];
            var kaynaklar = koy.Kaynaklar;
            var iade = Sirali.Bos<long>();
            foreach (var bedel in kayit.Odenen ?? ic.Yapilar[kayit.Yapi].Bedel)
            {
                if (!kaynaklar.TryGetValue(bedel.Key, out var ak)) continue;
                var once = AkanUretim.MiktarAnda(ak, d.An);
                var sonra = AkanUretim.Capala(ak, d.An, bedel.Value * ic.Bekleyen.IadeYuzde / 100);
                kaynaklar = kaynaklar.SetItem(bedel.Key, sonra);
                iade = iade.Add(bedel.Key, sonra.Miktar - once);
            }

            return new Sonuc(
                [koy with { Kaynaklar = kaynaklar, YapimKuyrugu = koy.YapimKuyrugu.RemoveAt(yapim) }],
                [],
                [new GidenOlay("bekleyen.iptal", d.An, koy.Kimlik, [koy.Sahip],
                    new BekleyenIptali(YapimKuyrugu, kayit.Yapi, kayit.IstekKimligi, true, iade))],
                [],
                new KomutSonucu(true, null, "iptal"));
        }

        // Daha önce iptal edilmiş, bitmiş ya da hiç olmamış: etkisiz.
        return new Sonuc([], [], [], [], new KomutSonucu(false, "yok", "yok"));
    }

    // ---- ortak son adım ----

    private static string NedenAdi(Girdi g) => g switch
    {
        YapiEkle => "yapi-ekle",
        YapiBitti => "yapi-bitti",
        BekleyeniIptal => "bekleyeni-iptal",
        BekleyenKontrol => "bekleyen-kontrol",
        OrduGonder => "ordu-gonder",
        OrduVardi => "ordu-vardi",
        OrduDondu => "ordu-dondu",
        _ => g.GetType().Name,
    };

    /// <summary>
    /// Her işleyiciden sonra çalışır: değişen köylerin bekleyenleri aynı ana göre yeniden değerlendirilir; başlayanlar
    /// başlar, gecikenler bildirilir, tahmin değiştiyse yeni BekleyenKontrol kurulur. Ret ve etkisiz sonuca dokunmaz.
    /// </summary>
    public static Sonuc SonAdim(OAnkiDunya d, Girdi girdi, Sonuc s, Icerik ic)
    {
        if (!s.KomutSonucu.Kabul || s.DegisenKoyler.IsEmpty) return s;

        var koyler = s.DegisenKoyler;
        var olaylar = s.YeniOlaylar;
        var giden = s.GidenOlaylar;
        var komutSonucu = s.KomutSonucu;

        for (var ki = 0; ki < koyler.Count; ki++)
        {
            var girisKoy = koyler[ki];
            if (girisKoy.Bekleyenler.IsEmpty) continue;

            var eski = d.Koy(girisKoy.Kimlik, out var e) ? e : girisKoy;
            var yeniIdx = girdi is YapiEkle && girisKoy.Bekleyenler.Count > eski.Bekleyenler.Count ? girisKoy.Bekleyenler.Count - 1 : -1;

            var g = Dolas(girisKoy, d.An, ic);
            var tahmin = Tahminle(g.Koy, d.An, ic);
            var koy = g.Koy with
            {
                Bekleyenler = g.Koy.Bekleyenler.Select((b, i) => b with { TahminiBaslamaMs = tahmin[i] }).ToImmutableList(),
            };

            if (yeniIdx >= 0 && koy.Bekleyenler.Count > ic.Bekleyen.ListeSiniri) return Sonuc.Ret("bekleyen-listesi-dolu");

            // Bildirimler: kendiliğinden başlayanlar (yeni verilen komut hariç: sonucu zaten söyler) ve gecikenler.
            var oyuncular = ImmutableList.Create(koy.Sahip);
            for (var i = 0; i < g.Basladi.Length; i++)
            {
                if (!g.Basladi[i] || i == yeniIdx) continue;
                var b = girisKoy.Bekleyenler[i];
                giden = giden.Add(new GidenOlay("bekleyen.basladi", d.An, koy.Kimlik, oyuncular,
                    new BekleyenBasladi(b.Kuyruk, b.Ad, b.IstekKimligi, d.An.Ms)));
            }

            var etkilenen = ImmutableList.CreateBuilder<EtkilenenKomut>();
            for (var j = 0; j < g.KalanIndeksler.Length; j++)
            {
                var i = g.KalanIndeksler[j];
                if (i == yeniIdx) continue;
                var b = girisKoy.Bekleyenler[i];
                if (b.TahminiBaslamaMs is { } eskiMs && (tahmin[j] is not { } yeniMs || yeniMs > eskiMs))
                {
                    etkilenen.Add(new EtkilenenKomut(b.Kuyruk, b.Ad, b.IstekKimligi, eskiMs, tahmin[j], g.Eksik[i]));
                }
            }

            if (etkilenen.Count > 0)
            {
                giden = giden.Add(new GidenOlay("bekleyen.etkilendi", d.An, koy.Kimlik, oyuncular,
                    new BekleyenEtkilendi(NedenAdi(girdi), etkilenen.ToImmutable())));
            }

            // Yeni verilen komutun sonucu: başladı ya da bekliyor (neden ve tahmini başlama ile).
            if (yeniIdx >= 0)
            {
                var j = Array.IndexOf(g.KalanIndeksler, yeniIdx);
                var y = girisKoy.Bekleyenler[yeniIdx];
                komutSonucu = j < 0
                    ? new KomutSonucu(true, null, "basladi")
                    : new KomutSonucu(
                        true,
                        HatDolulugu(g.Koy, y.Kuyruk) >= HatKapasitesi(ic, y.Kuyruk) ? "hat" : "kaynak",
                        "bekliyor",
                        tahmin[j]);
            }

            olaylar = olaylar.AddRange(g.Olaylar);

            // Plan: en yakın tahmin değiştiyse yeni numara ve tek bir BekleyenKontrol. Kontrol'ün kendisi tükendiği için yeniden kurulur.
            var eskiEnYakin = Enumerable.Range(0, girisKoy.Bekleyenler.Count)
                .Where(i => i != yeniIdx).Select(i => girisKoy.Bekleyenler[i].TahminiBaslamaMs).Min();
            var yeniEnYakin = tahmin.Min();
            if (yeniEnYakin is { } m && (girdi is BekleyenKontrol || eskiEnYakin != m))
            {
                koy = koy with { PlanNo = koy.PlanNo + 1 };
                olaylar = olaylar.Add(new BekleyenKontrol(new An(Math.Max(m, d.An.Ms + 1)), 0, koy.Kimlik, koy.PlanNo));
            }

            koyler = koyler.SetItem(ki, koy);
        }

        return new Sonuc(koyler, olaylar, giden, s.YeniRaporlar, komutSonucu);
    }
}
