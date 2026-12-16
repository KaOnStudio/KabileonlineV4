using System.Collections.Immutable;
using System.Text.Json;

namespace Kabile.Kural;

public sealed record KaynakTanimi(long Baslangic, long OranSaatte, long Tavan);

public sealed record YapiTanimi(
    long SureMs,
    ImmutableSortedDictionary<string, long> Bedel,
    ImmutableSortedDictionary<string, long> OranArtisi);

public sealed record BirlikTanimi(long KoyBasinaBaslangic, long Tasima);

/// <summary>Bekleyen komut politikası (docs/bekleyen-komut.md, öneri sayıları): başlamış işin iadesi ve liste sınırı.</summary>
public sealed record BekleyenPolitika(long IadeYuzde, int ListeSiniri);

/// <summary>
/// Denge ve içerik sayıları. Koda gömülmez: sunucu JSON dosyasını okuyup metni buraya verir,
/// çekirdek yalnızca nesneyi görür (dosya okumak G/Ç olurdu). Miktarlar buraya binde bir birimde girer.
/// </summary>
public sealed record Icerik(
    string Not,
    string Surum,
    ImmutableSortedDictionary<string, KaynakTanimi> Kaynaklar,
    ImmutableSortedDictionary<string, YapiTanimi> Yapilar,
    ImmutableSortedDictionary<string, BirlikTanimi> Birlikler,
    int YapimKuyruguKapasitesi,
    long YuruyusMs,
    BekleyenPolitika Bekleyen)
{
    public static Icerik JsondanOku(string json)
    {
        using var belge = JsonDocument.Parse(json);
        var kok = belge.RootElement;

        var kaynaklar = Sirali.Olustur(kok.GetProperty("kaynaklar").EnumerateObject().Select(o =>
            KeyValuePair.Create(o.Name, new KaynakTanimi(
                o.Value.GetProperty("baslangic").GetInt64() * Olcu.Binde,
                o.Value.GetProperty("oranSaatte").GetInt64() * Olcu.Binde,
                o.Value.GetProperty("tavan").GetInt64() * Olcu.Binde))));

        var yapilar = Sirali.Olustur(kok.GetProperty("yapilar").EnumerateObject().Select(o =>
            KeyValuePair.Create(o.Name, new YapiTanimi(
                o.Value.GetProperty("sureSaniye").GetInt64() * 1000,
                Miktarlar(o.Value.GetProperty("bedel")),
                Miktarlar(o.Value.GetProperty("seviyeBasinaOranArtisi"))))));

        var birlikler = Sirali.Olustur(kok.GetProperty("birlikler").EnumerateObject().Select(o =>
            KeyValuePair.Create(o.Name, new BirlikTanimi(
                o.Value.GetProperty("koyBasinaBaslangic").GetInt64(),
                o.Value.GetProperty("tasima").GetInt64()))));

        return new Icerik(
            kok.GetProperty("_not").GetString() ?? "",
            kok.GetProperty("icerikSurumu").GetString() ?? "",
            kaynaklar,
            yapilar,
            birlikler,
            kok.GetProperty("yapimKuyruguKapasitesi").GetInt32(),
            kok.GetProperty("yuruyusSuresiSaniye").GetInt64() * 1000,
            new BekleyenPolitika(
                kok.GetProperty("bekleyenKomut").GetProperty("iadeYuzde").GetInt64(),
                kok.GetProperty("bekleyenKomut").GetProperty("listeSiniri").GetInt32()));
    }

    private static ImmutableSortedDictionary<string, long> Miktarlar(JsonElement nesne) =>
        Sirali.Olustur(nesne.EnumerateObject().Select(o =>
            KeyValuePair.Create(o.Name, o.Value.GetInt64() * Olcu.Binde)));
}
