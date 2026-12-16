using System.Collections.Immutable;
using System.Text.Json;
using Kabile.Kural;

namespace Kabile.Sunucu.Veri;

public sealed record YapiEkleGovde(Guid Koy, string? Yapi);

public sealed record OrduGonderGovde(Guid Koy, Guid HedefKoy, string? Birlik, long Sayi);

/// <summary>Bekleyen (ya da başlamış) komutun iptali; hedef, o komutun istek kimliğidir.</summary>
public sealed record BekleyeniIptalGovde(Guid Koy, Guid HedefIstek);

/// <summary>
/// Kural girdilerinin veritabanındaki ve istekteki yazılışı. Komutun biçimi burada denetlenir (kural değil, biçim);
/// "yetki var mı, kaynak yeter mi" kuralın işidir. Köy durumu varsayılan (Pascal) seçenekle, bunlar web seçeneğiyle yazılır.
/// </summary>
public static class GirdiKodu
{
    public const string YapiEkleTuru = "yapi-ekle";
    public const string OrduGonderTuru = "ordu-gonder";
    public const string BekleyeniIptalTuru = "bekleyeni-iptal";

    public static readonly JsonSerializerOptions Secenek = new(JsonSerializerDefaults.Web);

    /// <summary>İstek gövdesini biçim açısından denetler; kanonik yazılışı özet için verir.</summary>
    public static bool KomutuBicimle(string? tur, JsonElement govde, out string kanonik, out string hata)
    {
        kanonik = "";
        hata = "";
        if (govde.ValueKind != JsonValueKind.Object)
        {
            hata = "govde-nesne-degil";
            return false;
        }

        try
        {
            switch (tur)
            {
                case YapiEkleTuru:
                    var y = govde.Deserialize<YapiEkleGovde>(Secenek);
                    if (y is null || y.Koy == Guid.Empty || string.IsNullOrWhiteSpace(y.Yapi))
                    {
                        hata = "govde-eksik";
                        return false;
                    }

                    kanonik = JsonSerializer.Serialize(y, Secenek);
                    return true;

                case OrduGonderTuru:
                    var o = govde.Deserialize<OrduGonderGovde>(Secenek);
                    if (o is null || o.Koy == Guid.Empty || o.HedefKoy == Guid.Empty
                        || string.IsNullOrWhiteSpace(o.Birlik) || o.Sayi <= 0)
                    {
                        hata = "govde-eksik";
                        return false;
                    }

                    kanonik = JsonSerializer.Serialize(o, Secenek);
                    return true;

                case BekleyeniIptalTuru:
                    var b = govde.Deserialize<BekleyeniIptalGovde>(Secenek);
                    if (b is null || b.Koy == Guid.Empty || b.HedefIstek == Guid.Empty)
                    {
                        hata = "govde-eksik";
                        return false;
                    }

                    kanonik = JsonSerializer.Serialize(b, Secenek);
                    return true;

                default:
                    hata = "bilinmeyen-tur";
                    return false;
            }
        }
        catch (JsonException)
        {
            hata = "govde-bicimi-bozuk";
            return false;
        }
    }

    /// <summary>Gelen kutusu satırından kural komutu. Biçim bozuksa istisna atar (işçide zehirli girdi sayılır).</summary>
    public static Girdi KomutuCoz(string tur, string govde, Guid oyuncu, An an, long siraNo, Guid istekKimligi = default)
    {
        using var belge = JsonDocument.Parse(govde);
        if (!KomutuBicimle(tur, belge.RootElement.Clone(), out _, out var hata))
        {
            throw new InvalidOperationException($"Komut biçimi geçersiz ({tur}): {hata}");
        }

        if (tur == YapiEkleTuru)
        {
            var y = Coz<YapiEkleGovde>(govde);
            return new YapiEkle(an, siraNo, oyuncu, y.Koy, y.Yapi!, istekKimligi);
        }

        if (tur == BekleyeniIptalTuru)
        {
            var b = Coz<BekleyeniIptalGovde>(govde);
            return new BekleyeniIptal(an, siraNo, oyuncu, b.Koy, b.HedefIstek);
        }

        var o = Coz<OrduGonderGovde>(govde);
        return new OrduGonder(an, siraNo, oyuncu, o.Koy, o.HedefKoy, o.Birlik!, o.Sayi);
    }

    public static (string Tur, string Govde) OlayiYaz(Girdi olay) => olay switch
    {
        YapiBitti g => ("yapi-bitti", JsonSerializer.Serialize(g, Secenek)),
        OrduVardi g => ("ordu-vardi", JsonSerializer.Serialize(g, Secenek)),
        OrduDondu g => ("ordu-dondu", JsonSerializer.Serialize(g, Secenek)),
        BekleyenKontrol g => ("bekleyen-kontrol", JsonSerializer.Serialize(g, Secenek)),
        _ => throw new InvalidOperationException($"Olay olarak yazılamayan girdi: {olay.GetType().Name}"),
    };

    public static Girdi OlayiCoz(string tur, string govde, An an, long siraNo) => tur switch
    {
        "yapi-bitti" => Coz<YapiBitti>(govde) with { An = an, SiraNo = siraNo },
        "ordu-vardi" => Coz<OrduVardi>(govde) with { An = an, SiraNo = siraNo },
        "ordu-dondu" => Dondu(Coz<OrduDondu>(govde)) with { An = an, SiraNo = siraNo },
        "bekleyen-kontrol" => Coz<BekleyenKontrol>(govde) with { An = an, SiraNo = siraNo },
        _ => throw new InvalidOperationException($"Bilinmeyen olay türü: {tur}"),
    };

    // Sözlük okununca karşılaştırıcı varsayılana düşer; çekirdeğin sırası Ordinal olduğundan yeniden kurulur.
    private static OrduDondu Dondu(OrduDondu g) => g with { Ganimet = Sirali.Olustur(g.Ganimet) };

    private static T Coz<T>(string json) =>
        JsonSerializer.Deserialize<T>(json, Secenek) ?? throw new InvalidOperationException($"{typeof(T).Name} okunamadı.");
}

/// <summary>Köy durumunun JSONB yazılışı (tohum ile aynı varsayılan seçenek).</summary>
public static class KoyKodu
{
    public static string Yaz(KoyDurumu koy) => JsonSerializer.Serialize(koy);

    public static KoyDurumu Oku(string json, long surum)
    {
        var koy = JsonSerializer.Deserialize<KoyDurumu>(json) ?? throw new InvalidOperationException("Köy durumu okunamadı.");
        return koy with
        {
            Surum = surum,
            Kaynaklar = Sirali.Olustur(koy.Kaynaklar),
            YapiSeviyeleri = Sirali.Olustur(koy.YapiSeviyeleri),
            Birlikler = Sirali.Olustur(koy.Birlikler),
            Bekleyenler = koy.Bekleyenler ?? [],   // taşıma 0003 öncesi yazılmış durumlar bu alanı taşımaz
            YapimKuyrugu = koy.YapimKuyrugu.Select(y => y.Odenen is null ? y : y with { Odenen = Sirali.Olustur(y.Odenen) }).ToImmutableList(),
        };
    }
}
