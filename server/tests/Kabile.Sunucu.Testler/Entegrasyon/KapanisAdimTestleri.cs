using Dapper;

namespace Kabile.Sunucu.Testler.Entegrasyon;

/// <summary>
/// K9 ayırt edici test. Köy yazımına test tetikleyicisiyle gecikme konur (adım uzar); adım sürerken işçi durdurulur.
/// Kapanış davranışı varken: açık adım biter (işlendi), yeni girdi alınmaz, kilitler düşer, ikinci işçi kalanı tam bir kez işler.
/// Davranış kaldırılırsa (adım sonlandırma belirtecine bağlanırsa) açık adım geri alınır ve test kırmızı olur.
/// Veritabanı fikstür başınadır; tetikleyici başka testi etkilemez.
/// </summary>
[Trait("Tur", "Entegrasyon")]
public class KapanisAdimTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    private const int Adet = 5;

    [Fact]
    public async Task K9_adim_surerken_sinyal_adimi_bitirir_yeni_girdi_almaz_ikinci_isci_kalani_tek_kez_isler()
    {
        await ortam.Calistir(
            """
            CREATE FUNCTION test_yavaslat() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN PERFORM pg_sleep(3); RETURN NEW; END $$;
            CREATE TRIGGER test_yavas BEFORE UPDATE ON koy FOR EACH ROW EXECUTE FUNCTION test_yavaslat();
            """);

        Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program>? a = IkiIsci.Isci(ortam);
        try
        {
            await Ortam.BekleAsync(
                async () => (await IkiIsci.TutanlarAsync(ortam)).Count == 256,
                TimeSpan.FromSeconds(30), "tek işçinin 256 bölümü alması");
            var tutanA = (await IkiIsci.TutanlarAsync(ortam)).Values.Distinct().Single();

            // Aynı köyden beş komut (aynı bölüm, sırayla işlenir); her adım köy yazımında 3 sn bekler.
            await ortam.Calistir(
                """
                INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti)
                SELECT kendi.o, gen_random_uuid(), 'ordu-gonder',
                       jsonb_build_object('koy', kendi.k, 'hedefKoy', hedef.h, 'birlik', 'birlik-a', 'sayi', 1), '\x00'
                FROM generate_series(1, @Adet) i
                CROSS JOIN LATERAL (SELECT sahip AS o, id AS k FROM koy ORDER BY id OFFSET 0 LIMIT 1) kendi
                CROSS JOIN LATERAL (SELECT id AS h FROM koy ORDER BY id OFFSET 1 LIMIT 1) hedef
                """,
                new { Adet });

            // Adım sürüyor: veritabanı oturumu pg_sleep'te bekliyor.
            await Ortam.BekleAsync(
                async () => await ortam.Skaler<long>(
                    "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND wait_event = 'PgSleep'") > 0,
                TimeSpan.FromSeconds(30), "açık adımın sürmesi");
            Assert.Equal(0L, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NOT NULL"));

            // Sonlandırma sinyali: adım sürerken işçi durdurulur.
            await a.DisposeAsync();
            a = null;

            // 1) Açık adım bitirildi (geri alınmadı); 2) yeni girdi alınmadı; 3) durmuş işçinin kilidi kalmadı.
            var islenen = await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NOT NULL");
            Assert.Equal(1L, islenen);
            Assert.Equal(0L, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE hata IS NOT NULL"));
            Assert.Empty(await IkiIsci.TutanlarAsync(ortam));
            Assert.Equal(0L, await ortam.Skaler<long>(
                "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND pid = @P", new { P = tutanA }));
            await Task.Delay(TimeSpan.FromSeconds(4));
            Assert.Equal(1L, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NOT NULL"));
        }
        finally
        {
            if (a is not null) await a.DisposeAsync();
        }

        // İkinci işçi bölümleri devralır; kalan dört komut tam bir kez işlenir, kayıp ve çift etki yok.
        await ortam.Calistir("DROP TRIGGER test_yavas ON koy");
        await using var b = IkiIsci.Isci(ortam);
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NULL") == 0,
            TimeSpan.FromSeconds(60), "ikinci işçinin kalanı bitirmesi");
        Assert.Equal(Adet, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NOT NULL AND tur = 'ordu-gonder'"));
        Assert.Equal(0L, await ortam.Skaler<long>("SELECT count(*) FROM gelen_kutusu WHERE hata IS NOT NULL"));
        Assert.Equal(0L, await ortam.Skaler<long>(
            "SELECT count(*) FROM (SELECT 1 FROM olay GROUP BY kok_sira_no, tur HAVING count(*) > 1) x"));
    }
}
