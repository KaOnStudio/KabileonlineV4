using Kabile.Kural;

namespace Kabile.Sunucu.Isci;

/// <summary>
/// Tek bölüme yazma kuralı (ADR-0012 K3): her girdi tek bir köyü yazar ve o köyün bölümünde çözülür. Varış savunanın,
/// dönüş saldıranın köyünü yazar; bu yüzden varış savunanın bölümüne, dönüş saldıranın bölümüne yerleşir. Çekirdek
/// kural değişmez; yerleşim ve denetim sunucu tarafındadır.
/// </summary>
public static class BolumKurali
{
    /// <summary>Girdinin sonucunda yazılması beklenen köy.</summary>
    public static Guid YazilanKoy(Girdi girdi) => girdi switch
    {
        OrduVardi v => v.SavunanKoy,
        OrduDondu d => d.Koy,
        YapiBitti y => y.Koy,
        _ => girdi.IlgiliKoyler[0],
    };

    /// <summary>Yeni olayın bölümü; köy okunmadıysa null (veritabanı nedeninin bölümünü devralır).</summary>
    public static short? OlayBolumu(Girdi olay, Dunya okunan) =>
        okunan.Koyler.TryGetValue(YazilanKoy(olay), out var koy) ? Bolumler.Hesapla(koy.Sahip) : null;

    /// <summary>
    /// Sonuç, girdinin kendi bölümünün dışında bir köyü değiştiriyorsa o köyün kimliği; yoksa null. Denetim girdinin
    /// bölümüne göredir (işçinin bütün bölümlerine değil): tek işçi her bölümü tutsa da yanlış bölümlü girdi geçmez.
    /// </summary>
    public static Guid? DisaYazilan(Sonuc sonuc, short girdiBolumu)
    {
        foreach (var koy in sonuc.DegisenKoyler)
        {
            if ((short)Bolumler.Hesapla(koy.Sahip) != girdiBolumu) return koy.Kimlik;
        }

        return null;
    }
}
