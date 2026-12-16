using System.Collections.Immutable;

namespace Kabile.Kural;

/// <summary>Yapı yapımı: komut kaynağı düşer ve bitiş olayını kurar; olay gelince seviye ve üretim oranı artar.</summary>
public static class Yapim
{
    public static Sonuc Ekle(OAnkiDunya d, YapiEkle g, Icerik icerik)
    {
        if (!d.Koy(g.Koy, out var koy)) return Sonuc.Ret("koy-yok");
        if (koy.Sahip != g.Oyuncu) return Sonuc.Ret("yetki-yok");
        if (!icerik.Yapilar.TryGetValue(g.Yapi, out var tanim)) return Sonuc.Ret("bilinmeyen-yapi");
        if (koy.YapimKuyrugu.Count >= icerik.YapimKuyruguKapasitesi) return Sonuc.Ret("kuyruk-dolu");

        foreach (var bedel in tanim.Bedel)
        {
            if (d.Miktar(koy, bedel.Key) < bedel.Value) return Sonuc.Ret("yetersiz-kaynak");
        }

        var kaynaklar = koy.Kaynaklar;
        foreach (var bedel in tanim.Bedel)
        {
            kaynaklar = kaynaklar.SetItem(bedel.Key, AkanUretim.Capala(kaynaklar[bedel.Key], d.An, -bedel.Value));
        }

        // Sıradaki yapı öncekinin bittiği andan başlar (kapasite 1'de kuyruk boştur, başlangıç girdinin anıdır).
        var baslangic = koy.YapimKuyrugu.Count == 0 ? d.An : koy.YapimKuyrugu[^1].BitisAni;
        var bitis = baslangic.Ekle(tanim.SureMs);

        var yeni = koy with
        {
            Kaynaklar = kaynaklar,
            YapimKuyrugu = koy.YapimKuyrugu.Add(new YapimKaydi(g.Yapi, bitis)),
        };

        return new Sonuc(
            [yeni],
            [new YapiBitti(bitis, 0, koy.Kimlik, g.Yapi)],
            [],
            [],
            KomutSonucu.Tamam);
    }

    public static Sonuc Bitir(OAnkiDunya d, YapiBitti g, Icerik icerik)
    {
        if (!d.Koy(g.Koy, out var koy)) return Sonuc.Ret("koy-yok");

        // Aynı olay iki kez gelirse ikinci etki doğmaz: kuyrukta yoksa yapılacak iş yoktur.
        var sira = koy.YapimKuyrugu.FindIndex(k => k.Yapi == g.Yapi && k.BitisAni == g.An);
        if (sira < 0 || !icerik.Yapilar.TryGetValue(g.Yapi, out var tanim)) return Sonuc.Ret("kuyrukta-yok");

        var kaynaklar = koy.Kaynaklar;
        foreach (var artis in tanim.OranArtisi)
        {
            if (kaynaklar.TryGetValue(artis.Key, out var kaynak))
            {
                kaynaklar = kaynaklar.SetItem(artis.Key, AkanUretim.Capala(kaynak, d.An, 0, artis.Value));
            }
        }

        var seviye = koy.YapiSeviyeleri.GetValueOrDefault(g.Yapi) + 1;
        var yeni = koy with
        {
            Kaynaklar = kaynaklar,
            YapiSeviyeleri = koy.YapiSeviyeleri.SetItem(g.Yapi, seviye),
            YapimKuyrugu = koy.YapimKuyrugu.RemoveAt(sira),
        };

        return new Sonuc(
            [yeni],
            [],
            [new GidenOlay("yapi-bitti", d.An, koy.Kimlik, [koy.Sahip])],
            [],
            KomutSonucu.Tamam);
    }
}
