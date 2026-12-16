namespace Kabile.Sunucu.Isci;

/// <summary>
/// Bölüm: oyuncu kimliğinin son baytı (0-255). SQL tarafındaki karşılığı <c>get_byte(uuid_send(sahip), 15)</c>;
/// <c>Guid.ToByteArray()</c> ilk üç grubu ters sıralar ama 15. bayt aynı kalır. <c>GetHashCode</c> kullanılmaz,
/// süreçten sürece değişir.
/// </summary>
public static class Bolumler
{
    public const int Sayi = 256;

    /// <summary>Tüm bölümler; sahiplik (K4) gelene kadar işçinin süzgeci.</summary>
    public static readonly short[] Hepsi = [.. Enumerable.Range(0, Sayi).Select(i => (short)i)];

    public static short Hesapla(Guid sahip) => sahip.ToByteArray()[15];
}
