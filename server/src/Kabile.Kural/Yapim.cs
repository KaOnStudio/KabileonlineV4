using System.Collections.Immutable;

namespace Kabile.Kural;

/// <summary>
/// Yapı yapımı. Komut reddedilmez, köyün hak sırasına girer (<see cref="Bekleyen"/>); kaynak komut başlarken düşer ve
/// bitiş olayı kurulur, olay gelince seviye ve üretim oranı artar.
/// </summary>
public static class Yapim
{
    public static Sonuc Ekle(OAnkiDunya d, YapiEkle g, Icerik icerik)
    {
        if (!d.Koy(g.Koy, out var koy)) return Sonuc.Ret("koy-yok");
        if (koy.Sahip != g.Oyuncu) return Sonuc.Ret("yetki-yok");
        if (!icerik.Yapilar.ContainsKey(g.Yapi)) return Sonuc.Ret("bilinmeyen-yapi");

        // Her komut "bekliyor" doğar; o anda başlayabiliyorsa ortak son adım aynı olayda başlatır.
        var yeni = koy with { Bekleyenler = koy.Bekleyenler.Add(new BekleyenKomut(Bekleyen.YapimKuyrugu, g.IstekKimligi, g.Yapi, null)) };
        return new Sonuc([yeni], [], [], [], KomutSonucu.Tamam);
    }

    /// <summary>Hat boşken kaynağı düşüp komutu başlatır; bitiş olayını döner. Kaynak yeterliliği çağıranın işidir.</summary>
    public static (KoyDurumu Koy, YapiBitti Bitis) Baslat(KoyDurumu koy, string yapi, Guid istek, An an, Icerik icerik)
    {
        var tanim = icerik.Yapilar[yapi];
        var kaynaklar = koy.Kaynaklar;
        foreach (var bedel in tanim.Bedel)
        {
            kaynaklar = kaynaklar.SetItem(bedel.Key, AkanUretim.Capala(kaynaklar[bedel.Key], an, -bedel.Value));
        }

        // Sıradaki yapı öncekinin bittiği andan başlar (kuyruk boşsa başlangıç girdinin anıdır).
        var baslangic = koy.YapimKuyrugu.Count == 0 || koy.YapimKuyrugu[^1].BitisAni < an ? an : koy.YapimKuyrugu[^1].BitisAni;
        var bitis = baslangic.Ekle(tanim.SureMs);

        return (
            koy with { Kaynaklar = kaynaklar, YapimKuyrugu = koy.YapimKuyrugu.Add(new YapimKaydi(yapi, bitis, istek, tanim.Bedel)) },
            new YapiBitti(bitis, 0, koy.Kimlik, yapi));
    }

    public static Sonuc Bitir(OAnkiDunya d, YapiBitti g, Icerik icerik)
    {
        if (!d.Koy(g.Koy, out var koy)) return Sonuc.Ret("koy-yok");

        // Aynı olay iki kez gelirse (ya da iş iptal edildiyse) ikinci etki doğmaz: kuyrukta yoksa yapılacak iş yoktur.
        var sira = koy.YapimKuyrugu.FindIndex(k => k.Yapi == g.Yapi && k.BitisAni == g.An);
        if (sira < 0 || !icerik.Yapilar.ContainsKey(g.Yapi)) return Sonuc.Ret("kuyrukta-yok");

        return new Sonuc(
            [Bitisi(koy, sira, d.An, icerik)],
            [],
            [new GidenOlay("yapi-bitti", d.An, koy.Kimlik, [koy.Sahip])],
            [],
            KomutSonucu.Tamam);
    }

    /// <summary>Kuyruktaki işin bitişi: üretim oranı artar, seviye artar, iş kuyruktan çıkar.</summary>
    public static KoyDurumu Bitisi(KoyDurumu koy, int sira, An an, Icerik icerik)
    {
        var yapi = koy.YapimKuyrugu[sira].Yapi;
        var kaynaklar = koy.Kaynaklar;
        foreach (var artis in icerik.Yapilar[yapi].OranArtisi)
        {
            if (kaynaklar.TryGetValue(artis.Key, out var kaynak))
            {
                kaynaklar = kaynaklar.SetItem(artis.Key, AkanUretim.Capala(kaynak, an, 0, artis.Value));
            }
        }

        return koy with
        {
            Kaynaklar = kaynaklar,
            YapiSeviyeleri = koy.YapiSeviyeleri.SetItem(yapi, koy.YapiSeviyeleri.GetValueOrDefault(yapi) + 1),
            YapimKuyrugu = koy.YapimKuyrugu.RemoveAt(sira),
        };
    }
}
