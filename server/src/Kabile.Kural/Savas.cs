using System.Collections.Immutable;

namespace Kabile.Kural;

public readonly record struct SavasSonucu(long SaldiranKalan, long SavunanKalan);

/// <summary>
/// İskelet için en basit belirlenimli savaş (tarif bölüm 6); gerçek savaş kuralı game-design-systems'ındır.
/// Saldıran sayısı büyükse savunan sıfırlanır, saldıran savunan kadar kaybeder. Değilse (eşitlik dahil)
/// saldıranın hepsi düşer, savunan saldıran kadar kaybeder.
/// </summary>
public static class Savas
{
    public static SavasSonucu Coz(long saldiran, long savunan) =>
        saldiran > savunan
            ? new SavasSonucu(saldiran - savunan, 0)
            : new SavasSonucu(0, savunan - saldiran);

    /// <summary>Ganimet = min(stok, kalan × taşıma), kaynak başına; birimler binde birdir.</summary>
    public static long Ganimet(long stok, long kalan, long tasima) =>
        Math.Min(stok, kalan * tasima * Olcu.Binde);
}
