using System.Collections.Immutable;

namespace Kabile.Kural;

/// <summary>
/// Ordu seferi: gönderme birliği düşer ve varış olayını kurar; varışta savaş hedef köyün O ANKİ stoğuna göre
/// çözülür; sağ kalanlar ganimetle dönüş olayını kurar. Üç adım üç ayrı girdi olduğu için araya başka
/// saldırılar girebilir ve her biri öncekinin bıraktığı duruma karşı çözülür.
/// </summary>
public static class Sefer
{
    public static Sonuc Gonder(OAnkiDunya d, OrduGonder g, Icerik icerik)
    {
        if (!d.Koy(g.Koy, out var koy)) return Sonuc.Ret("koy-yok");
        if (koy.Sahip != g.Oyuncu) return Sonuc.Ret("yetki-yok");
        if (!d.Koy(g.HedefKoy, out _) || g.HedefKoy == g.Koy) return Sonuc.Ret("hedef-gecersiz");
        if (!icerik.Birlikler.ContainsKey(g.Birlik)) return Sonuc.Ret("bilinmeyen-birlik");
        if (g.Sayi <= 0 || koy.Birlikler.GetValueOrDefault(g.Birlik) < g.Sayi) return Sonuc.Ret("yetersiz-birlik");

        var yeni = koy with { Birlikler = koy.Birlikler.SetItem(g.Birlik, koy.Birlikler[g.Birlik] - g.Sayi) };
        var varis = d.An.Ekle(icerik.YuruyusMs);

        return new Sonuc(
            [yeni],
            [new OrduVardi(varis, 0, g.Koy, g.HedefKoy, g.Birlik, g.Sayi)],
            [],
            [],
            KomutSonucu.Tamam);
    }

    public static Sonuc Var(OAnkiDunya d, OrduVardi g, Icerik icerik)
    {
        if (!d.Koy(g.SaldiranKoy, out var saldiranKoy) || !d.Koy(g.SavunanKoy, out var savunanKoy))
        {
            return Sonuc.Ret("koy-yok");
        }

        var tasima = icerik.Birlikler[g.Birlik].Tasima;
        var savunan = savunanKoy.Birlikler.GetValueOrDefault(g.Birlik);
        var sonuc = Savas.Coz(g.Sayi, savunan);

        // Ganimet, hedef köyün varış anındaki stoğundan alınır (sabit bir an için hesaplanmış, çapalanmış miktar).
        var kaynaklar = savunanKoy.Kaynaklar;
        var ganimet = Sirali.Bos<long>();
        if (sonuc.SaldiranKalan > 0)
        {
            foreach (var (ad, kaynak) in savunanKoy.Kaynaklar)
            {
                var alinan = Savas.Ganimet(AkanUretim.MiktarAnda(kaynak, d.An), sonuc.SaldiranKalan, tasima);
                if (alinan <= 0) continue;
                ganimet = ganimet.Add(ad, alinan);
                kaynaklar = kaynaklar.SetItem(ad, AkanUretim.Capala(kaynak, d.An, -alinan));
            }
        }

        var yeniSavunan = savunanKoy with
        {
            Kaynaklar = kaynaklar,
            Birlikler = savunanKoy.Birlikler.SetItem(g.Birlik, sonuc.SavunanKalan),
        };

        var rapor = new Rapor(
            d.An, g.SaldiranKoy, g.SavunanKoy, g.Birlik, g.Sayi, savunan, sonuc.SaldiranKalan, sonuc.SavunanKalan, ganimet);

        ImmutableList<Girdi> olaylar = sonuc.SaldiranKalan > 0
            ? [new OrduDondu(d.An.Ekle(icerik.YuruyusMs), 0, g.SaldiranKoy, g.Birlik, sonuc.SaldiranKalan, ganimet)]
            : [];

        var oyuncular = new[] { saldiranKoy.Sahip, savunanKoy.Sahip }.Distinct().Order().ToImmutableList();

        return new Sonuc(
            [yeniSavunan],
            olaylar,
            [new GidenOlay("savas", d.An, g.SavunanKoy, oyuncular)],
            [rapor],
            KomutSonucu.Tamam);
    }

    public static Sonuc Don(OAnkiDunya d, OrduDondu g)
    {
        if (!d.Koy(g.Koy, out var koy)) return Sonuc.Ret("koy-yok");

        var kaynaklar = koy.Kaynaklar;
        foreach (var (ad, miktar) in g.Ganimet)
        {
            if (kaynaklar.TryGetValue(ad, out var kaynak))
            {
                // Tavanı aşan ganimet tavanda kesilir: akan üretim formülü de zaten tavanla sınırlıdır.
                kaynaklar = kaynaklar.SetItem(ad, AkanUretim.Capala(kaynak, d.An, miktar));
            }
        }

        var yeni = koy with
        {
            Kaynaklar = kaynaklar,
            Birlikler = koy.Birlikler.SetItem(g.Birlik, koy.Birlikler.GetValueOrDefault(g.Birlik) + g.Sayi),
        };

        return new Sonuc(
            [yeni],
            [],
            [new GidenOlay("ordu-dondu", d.An, koy.Kimlik, [koy.Sahip])],
            [],
            KomutSonucu.Tamam);
    }
}
