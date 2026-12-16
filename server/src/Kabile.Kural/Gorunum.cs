using System.Collections.Immutable;

namespace Kabile.Kural;

/// <summary>
/// API'nin okuma cevabı: bir köyün istenen andaki sayıları. İstemci bu sayıyı ve oranı alıp kendi saatiyle
/// akıtır; "geçerlilikSonu" geldiğinde sunucudan yeniden okur.
/// </summary>
public sealed record GorunumKaydi(
    An An,
    ImmutableSortedDictionary<string, long> Miktarlar,
    ImmutableSortedDictionary<string, long> OranlarSaatte,
    ImmutableSortedDictionary<string, int> YapiSeviyeleri,
    ImmutableList<YapimKaydi> YapimKuyrugu,
    An? GecerlilikSonu);

public static class Gorunum
{
    /// <summary>Hiçbir şey yazmaz: köyün çapası da yerinde kalır.</summary>
    public static GorunumKaydi Olustur(KoyDurumu koy, An an, Icerik icerik)
    {
        var miktarlar = Sirali.Olustur(koy.Kaynaklar.Select(k =>
            KeyValuePair.Create(k.Key, AkanUretim.MiktarAnda(k.Value, an))));
        var oranlar = Sirali.Olustur(koy.Kaynaklar.Select(k => KeyValuePair.Create(k.Key, k.Value.OranSaatte)));

        // Sayıların değişeceği ilk an: bir yapının bitişi ya da bir kaynağın tavana varışı.
        An? son = null;
        foreach (var bitis in koy.YapimKuyrugu.Select(k => k.BitisAni))
        {
            if (son is null || bitis < son) son = bitis;
        }

        foreach (var kaynak in koy.Kaynaklar.Values)
        {
            var tavan = AkanUretim.TavanaVarisAni(kaynak);
            if (tavan is { } t && (son is null || t < son)) son = t;
        }

        return new GorunumKaydi(an, miktarlar, oranlar, koy.YapiSeviyeleri, koy.YapimKuyrugu, son);
    }
}
