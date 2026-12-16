using System.Collections.Immutable;

namespace Kabile.Kural;

public sealed record YapimKaydi(string Yapi, An BitisAni);

/// <summary>Bir köyün tüm durumu. Değişmezdir: kural yeni bir köy döner, eskisine dokunmaz.</summary>
public sealed record KoyDurumu(
    Guid Kimlik,
    Guid Sahip,
    long Surum,
    ImmutableSortedDictionary<string, AkanKaynak> Kaynaklar,
    ImmutableSortedDictionary<string, int> YapiSeviyeleri,
    ImmutableList<YapimKaydi> YapimKuyrugu,
    ImmutableSortedDictionary<string, long> Birlikler)
{
    /// <summary>İçeriğin başlangıç sayılarıyla yeni köy (tohum ve testler için).</summary>
    public static KoyDurumu Yeni(Guid kimlik, Guid sahip, Icerik icerik, An an) => new(
        kimlik,
        sahip,
        0,
        Sirali.Olustur(icerik.Kaynaklar.Select(k => KeyValuePair.Create(
            k.Key, new AkanKaynak(k.Value.Baslangic, k.Value.OranSaatte, k.Value.Tavan, an)))),
        Sirali.Bos<int>(),
        ImmutableList<YapimKaydi>.Empty,
        Sirali.Olustur(icerik.Birlikler.Select(b => KeyValuePair.Create(b.Key, b.Value.KoyBasinaBaslangic))));
}

/// <summary>Bir kuralın baktığı köyler: yalnızca girdinin ilgili köyleri yüklenir.</summary>
public sealed record Dunya(ImmutableSortedDictionary<Guid, KoyDurumu> Koyler)
{
    public static Dunya Bos { get; } = new(ImmutableSortedDictionary<Guid, KoyDurumu>.Empty);

    public static Dunya Kimden(params KoyDurumu[] koyler) =>
        new(ImmutableSortedDictionary.CreateRange(koyler.Select(k => KeyValuePair.Create(k.Kimlik, k))));

    /// <summary>Verilen ana göre bakış açısı. Hiçbir şey yazmaz; miktarlar istendiğinde hesaplanır.</summary>
    public OAnkiDunya Ilerlet(An an) => new(this, an);

    public Dunya Uygula(Sonuc sonuc) =>
        this with { Koyler = Koyler.SetItems(sonuc.DegisenKoyler.Select(k => KeyValuePair.Create(k.Kimlik, k))) };
}

/// <summary>Dünyanın tek bir andaki görüntüsü: kuralın saat yerine kullandığı "şimdi" budur.</summary>
public readonly record struct OAnkiDunya(Dunya Dunya, An An)
{
    public bool Koy(Guid kimlik, out KoyDurumu koy) => Dunya.Koyler.TryGetValue(kimlik, out koy!);

    public long Miktar(KoyDurumu koy, string kaynak) =>
        koy.Kaynaklar.TryGetValue(kaynak, out var k) ? AkanUretim.MiktarAnda(k, An) : 0;
}
