using Dapper;
using Kabile.Sunucu.Veri;
using Microsoft.Extensions.DependencyInjection;

namespace Kabile.Sunucu.Testler.Entegrasyon;

/// <summary>K9: yük altında bir işçi durdurulunca kayıp ya da çift etki olmaz; kalan işçi bölümleri devralır.</summary>
[Trait("Tur", "Entegrasyon")]
public class KapanisTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    private const int Adet = 400;

    [Fact]
    public async Task K9_yuk_altinda_bir_isci_durdurulunca_kayip_ve_cift_etki_olmaz()
    {
        await using var a = IkiIsci.Isci(ortam);
        await using var b = IkiIsci.Isci(ortam);
        await Ortam.BekleAsync(
            async () => (await IkiIsci.TutanlarAsync(ortam)).Values.Distinct().Count() == 2,
            TimeSpan.FromSeconds(30), "iki işçinin bölümleri paylaşması");

        // Sekiz oyuncu (farklı bölümler) komut yağdırır.
        await ortam.Calistir(
            """
            INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti)
            SELECT o, gen_random_uuid(), 'ordu-gonder',
                   jsonb_build_object('koy', k, 'hedefKoy', h, 'birlik', 'birlik-a', 'sayi', 1), '\x00'
            FROM (SELECT (i % 8) + 1 AS n, i FROM generate_series(1, @Adet) i) s
            CROSS JOIN LATERAL (SELECT sahip AS o, id AS k FROM koy ORDER BY id OFFSET s.n - 1 LIMIT 1) kendi
            CROSS JOIN LATERAL (SELECT id AS h FROM koy ORDER BY id OFFSET (s.n % 8) LIMIT 1) hedef
            """,
            new { Adet });

        // İşçi a, yük sürerken durdurulur (ana bilgisayar kapanış sinyali: açık adımı bitirir, kilit bağlantısını kapatır).
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NOT NULL") > 20,
            TimeSpan.FromSeconds(30), "işlemenin başlaması");
        var pidler = await IkiIsci.TutanlarAsync(ortam);
        await a.DisposeAsync();

        // Kalan işçi bölümleri devralır ve her şeyi işler.
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NULL") == 0,
            TimeSpan.FromSeconds(60), "kalan işçinin birikimi bitirmesi");
        Assert.Single((await IkiIsci.TutanlarAsync(ortam)).Values.Distinct());
        Assert.True(pidler.Values.Distinct().Count() == 2);

        // Kayıp yok: Adet satırın hepsi işlendi, hata yok. Çift etki yok: aynı kökten aynı türde ikinci olay doğmaz.
        Assert.Equal(Adet, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NOT NULL AND tur = 'ordu-gonder'"));
        Assert.Equal(0L, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE hata IS NOT NULL"));
        Assert.Equal(0L, await ortam.Skaler<long>(
            "SELECT count(*) FROM (SELECT 1 FROM olay WHERE tur = 'ordu-vardi' GROUP BY kok_sira_no HAVING count(*) > 1) x"));

        // Her varış olayı (işlenmiş) tam bir rapor yazdı; olay işlenmeden test bitmesin.
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<long>("SELECT count(*) FROM olay WHERE islendi_ani IS NULL AND tur = 'ordu-vardi'") == 0,
            TimeSpan.FromSeconds(60), "varış olaylarının işlenmesi");
        Assert.True(await ortam.Skaler<long>("SELECT count(*) FROM olay WHERE tur = 'ordu-vardi'") > 0, "en az bir gönderim kabul edilmeliydi");
        Assert.Equal(
            await ortam.Skaler<long>("SELECT count(*) FROM olay WHERE tur = 'ordu-vardi' AND hata IS NULL"),
            await ortam.Skaler<long>("SELECT count(*) FROM rapor"));
    }
}
