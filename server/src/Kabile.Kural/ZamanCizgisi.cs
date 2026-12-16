namespace Kabile.Kural;

/// <summary>
/// KALIP 2, sıra ve etki anı. Olaylar kabul sırasına değil gerçekleşme anına göre çözülür; aynı andakiler
/// kabul numarasına göre. Böylece çevrimdışı oyuncunun kuyruğu, başkasının girişini beklemez ve iki saldırı
/// her zaman aynı sırada çözülür. Zaman geriye akmaz: geç gelen girdi en son işlenen andan önce sayılmaz.
/// </summary>
public static class ZamanCizgisi
{
    public static int Karsilastir(Girdi a, Girdi b)
    {
        var an = a.An.CompareTo(b.An);
        return an != 0 ? an : a.SiraNo.CompareTo(b.SiraNo);
    }

    public static IReadOnlyList<Girdi> Sirala(IEnumerable<Girdi> girdiler) =>
        girdiler.Order(Comparer<Girdi>.Create(Karsilastir)).ToList();

    /// <summary>Etki anı = max(kabul anı, son işlenen an).</summary>
    public static An EtkiAni(An kabulAni, An sonIslenenAn) => kabulAni < sonIslenenAn ? sonIslenenAn : kabulAni;
}
