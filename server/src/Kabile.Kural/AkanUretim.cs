namespace Kabile.Kural;

/// <summary>
/// Akan bir kaynak: son hesap anındaki miktar, saatlik oran ve tavan. Miktar bir zamanlayıcıyla artmaz;
/// ihtiyaç duyulan anda "çapadan bu yana geçen süre × oran" ile hesaplanır. Böylece sunucu
/// kapalıyken de üretim kaybolmaz ve her an için tek bir doğru cevap vardır.
/// </summary>
public sealed record AkanKaynak(long Miktar, long OranSaatte, long Tavan, An SonHesap);

/// <summary>
/// miktar(an) = min(tavan, miktar + oran × (an − sonHesap) / saat), tam sayı, aşağı yuvarlama.
/// Çapa (sonHesap) yalnızca oran ya da miktar değişince yenilenir; okuma çapayı oynatmaz.
/// </summary>
public static class AkanUretim
{
    public static long MiktarAnda(AkanKaynak kaynak, An an)
    {
        // Zaman geriye akmaz: çapadan önceki bir an çapadaki miktarı verir.
        var gecenMs = Math.Max(0, an.Ms - kaynak.SonHesap.Ms);
        var artis = (long)((Int128)kaynak.OranSaatte * gecenMs / Olcu.SaatMs);
        return Math.Min(kaynak.Tavan, kaynak.Miktar + artis);
    }

    /// <summary>Çapayı verilen ana taşır: o ana kadarki üretimi miktara katar, sonra değişikliği uygular.</summary>
    public static AkanKaynak Capala(AkanKaynak kaynak, An an, long miktarDegisimi = 0, long oranDegisimi = 0)
    {
        var simdiki = MiktarAnda(kaynak, an);
        var yeni = Math.Clamp(simdiki + miktarDegisimi, 0, kaynak.Tavan);
        return kaynak with { Miktar = yeni, OranSaatte = kaynak.OranSaatte + oranDegisimi, SonHesap = an };
    }

    /// <summary>Gösterilen sayının doğru kalacağı son an: tavana varış anı (oran sıfırsa sonsuz).</summary>
    public static An? TavanaVarisAni(AkanKaynak kaynak)
    {
        if (kaynak.OranSaatte <= 0 || kaynak.Miktar >= kaynak.Tavan)
        {
            return null;
        }

        var eksik = (Int128)(kaynak.Tavan - kaynak.Miktar) * Olcu.SaatMs;
        var ms = (long)((eksik + kaynak.OranSaatte - 1) / kaynak.OranSaatte);
        return new An(kaynak.SonHesap.Ms + ms);
    }
}
