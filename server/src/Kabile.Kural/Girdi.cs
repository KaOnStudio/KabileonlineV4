using System.Collections.Immutable;

namespace Kabile.Kural;

/// <summary>
/// Kurala giren her şey: oyuncunun komutu ya da vakti gelen bir olay. SiraNo aynı anda gelenleri
/// sıralar (kabul sırası); olay girdilerinde 0 gelirse kaydı yazan taraf gerçek sıra numarasını atar.
/// </summary>
public abstract record Girdi(An An, long SiraNo)
{
    public abstract IReadOnlyList<Guid> IlgiliKoyler { get; }
}

// Komutlar (oyuncudan gelir, kural ret edebilir)
public sealed record YapiEkle(An An, long SiraNo, Guid Oyuncu, Guid Koy, string Yapi) : Girdi(An, SiraNo)
{
    public override IReadOnlyList<Guid> IlgiliKoyler => [Koy];
}

public sealed record OrduGonder(An An, long SiraNo, Guid Oyuncu, Guid Koy, Guid HedefKoy, string Birlik, long Sayi)
    : Girdi(An, SiraNo)
{
    public override IReadOnlyList<Guid> IlgiliKoyler => [Koy, HedefKoy];
}

// Olaylar (kuralın kendi kurduğu zamanlı olaylar)
public sealed record YapiBitti(An An, long SiraNo, Guid Koy, string Yapi) : Girdi(An, SiraNo)
{
    public override IReadOnlyList<Guid> IlgiliKoyler => [Koy];
}

public sealed record OrduVardi(An An, long SiraNo, Guid SaldiranKoy, Guid SavunanKoy, string Birlik, long Sayi)
    : Girdi(An, SiraNo)
{
    public override IReadOnlyList<Guid> IlgiliKoyler => [SaldiranKoy, SavunanKoy];
}

public sealed record OrduDondu(
    An An, long SiraNo, Guid Koy, string Birlik, long Sayi, ImmutableSortedDictionary<string, long> Ganimet)
    : Girdi(An, SiraNo)
{
    public override IReadOnlyList<Guid> IlgiliKoyler => [Koy];
}

public sealed record KomutSonucu(bool Kabul, string? Gerekce)
{
    public static KomutSonucu Tamam { get; } = new(true, null);
}

/// <summary>İstemciye giden ince bildirimin kaynağı. Oyuncu listesi yalnızca yönlendirme içindir.</summary>
public sealed record GidenOlay(string Tur, An An, Guid KoyId, ImmutableList<Guid> IlgiliOyuncular);

public sealed record Rapor(
    An An,
    Guid SaldiranKoy,
    Guid SavunanKoy,
    string Birlik,
    long Saldiran,
    long Savunan,
    long SaldiranKalan,
    long SavunanKalan,
    ImmutableSortedDictionary<string, long> Ganimet);

public sealed record Sonuc(
    ImmutableList<KoyDurumu> DegisenKoyler,
    ImmutableList<Girdi> YeniOlaylar,
    ImmutableList<GidenOlay> GidenOlaylar,
    ImmutableList<Rapor> YeniRaporlar,
    KomutSonucu KomutSonucu)
{
    /// <summary>Durumu değiştirmeyen, gerekçeli ret.</summary>
    public static Sonuc Ret(string gerekce) => new(
        [], [], [], [], new KomutSonucu(false, gerekce));
}
