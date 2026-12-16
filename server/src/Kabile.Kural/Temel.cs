using System.Collections.Immutable;

namespace Kabile.Kural;

/// <summary>
/// Zamanın tek birimi: Unix milisaniyesi. Çekirdek saate bakmaz; "şimdi" her zaman bir girdinin
/// kendi anıdır. Bu yüzden an düz bir sayıdır ve testte elle yazılır.
/// </summary>
public readonly record struct An(long Ms) : IComparable<An>
{
    public static An Kimden(DateTimeOffset zaman) => new(zaman.ToUnixTimeMilliseconds());

    public An Ekle(long ms) => new(Ms + ms);

    public int CompareTo(An diger) => Ms.CompareTo(diger.Ms);

    public static bool operator <(An a, An b) => a.Ms < b.Ms;
    public static bool operator >(An a, An b) => a.Ms > b.Ms;
    public static bool operator <=(An a, An b) => a.Ms <= b.Ms;
    public static bool operator >=(An a, An b) => a.Ms >= b.Ms;
}

/// <summary>
/// Birim sabitleri (kural değil, ölçü): miktar binde bir birimde tam sayıdır, oran saat başınadır.
/// Kayan nokta kaynak hesabında kullanılmaz; böylece aynı girdi her makinede aynı sonucu verir.
/// </summary>
public static class Olcu
{
    public const long Binde = 1000;
    public const long SaatMs = 3_600_000;
}

/// <summary>Anahtarı dize olan sıralı sözlük: sıra belirlidir, bu yüzden çıktı bayt bayt tekrarlanır.</summary>
public static class Sirali
{
    public static ImmutableSortedDictionary<string, T> Bos<T>() =>
        ImmutableSortedDictionary.Create<string, T>(StringComparer.Ordinal);

    public static ImmutableSortedDictionary<string, T> Olustur<T>(IEnumerable<KeyValuePair<string, T>> ciftler) =>
        ImmutableSortedDictionary.CreateRange(StringComparer.Ordinal, ciftler);
}
