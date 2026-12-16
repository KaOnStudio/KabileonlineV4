using System.Collections.Immutable;
using Kabile.Kural;
using Kabile.Sunucu.Veri;

namespace Kabile.Sunucu.Testler.Birim;

/// <summary>Inceleme 3: ödenen bedel köy durumuyla yazılıp okunur; bu alanı taşımayan eski kayıt null okunur (içerik bedeline düşer).</summary>
[Trait("Tur", "Birim")]
public class OdenenBedelKodlamaTestleri
{
    private static readonly Guid Koy = Guid.Parse("00000000-0000-0000-0001-000000000001");

    [Fact]
    public void Odenen_bedel_yazilip_okununca_korunur()
    {
        var odenen = ImmutableSortedDictionary<string, long>.Empty.Add("odun", 600_000);
        var koy = new KoyDurumu(Koy, Guid.NewGuid(), 0, Sirali.Bos<AkanKaynak>(), Sirali.Bos<int>(),
            [new YapimKaydi("ambar", new An(5), Guid.NewGuid(), odenen)], Sirali.Bos<long>());

        var okunan = KoyKodu.Oku(KoyKodu.Yaz(koy), 3);

        Assert.Equal(600_000, Assert.Single(okunan.YapimKuyrugu).Odenen!["odun"]);
    }

    [Fact]
    public void Odenen_bedeli_olmayan_eski_kayit_null_okunur()
    {
        var eski = $$$"""
            {"Kimlik":"{{{Koy}}}","Sahip":"{{{Guid.NewGuid()}}}","Surum":0,"Kaynaklar":{},"YapiSeviyeleri":{},
             "YapimKuyrugu":[{"Yapi":"ambar","BitisAni":{"Ms":5},"IstekKimligi":"{{{Guid.NewGuid()}}}"}],"Birlikler":{}}
            """;

        var okunan = KoyKodu.Oku(eski, 1);

        Assert.Null(Assert.Single(okunan.YapimKuyrugu).Odenen);
    }
}
