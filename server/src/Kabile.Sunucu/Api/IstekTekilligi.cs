namespace Kabile.Sunucu.Api;

public enum IstekKarari
{
    /// <summary>Bu kimlikle kayıt yok: gelen kutusuna yaz.</summary>
    Yeni,

    /// <summary>Aynı kimlik, aynı gövde, işlenmiş: ilk sonucu döndür, ikinci etki doğmaz.</summary>
    IlkSonucuDon,

    /// <summary>Aynı kimlik, aynı gövde, henüz işlenmedi: "işleniyor" de.</summary>
    Isleniyor,

    /// <summary>Aynı kimlik, başka gövde: oyuncu hatası, 409.</summary>
    FarkliGovde,
}

/// <summary>Gelen kutusunda zaten bulunan satırın karar için gereken yüzü.</summary>
public sealed record GelenSatir(byte[] GovdeOzeti, bool Islendi);

/// <summary>
/// Kimlikli istek: aynı istek ağda iki kez gelse bile oyuncunun emeği iki kez harcanmaz. Karar saf bir işlevdir
/// (satır yoksa Yeni); satırı okumak ve yazmak API'nin işidir, böylece dört durum veritabansız sınanır.
/// </summary>
public static class IstekTekilligi
{
    public static IstekKarari Karar(GelenSatir? satir, byte[] gelenOzet)
    {
        if (satir is null) return IstekKarari.Yeni;
        if (!satir.GovdeOzeti.AsSpan().SequenceEqual(gelenOzet)) return IstekKarari.FarkliGovde;
        return satir.Islendi ? IstekKarari.IlkSonucuDon : IstekKarari.Isleniyor;
    }
}
