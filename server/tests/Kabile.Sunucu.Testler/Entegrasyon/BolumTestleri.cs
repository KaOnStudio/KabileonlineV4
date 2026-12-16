using System.Diagnostics;
using Kabile.Sunucu.Isci;
using Kabile.Sunucu.Veri;
using Dapper;

namespace Kabile.Sunucu.Testler.Entegrasyon;

/// <summary>K1 (taşıma 0002, bölüm değeri) ve K2 (sıradaki girdi sorgusu) testleri; KAON-0034.</summary>
[Trait("Tur", "Entegrasyon")]
public class BolumTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    private const string GelenEkle = """
        INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti)
        VALUES (@Oyuncu, @Istek, 'yapi-ekle', '{}'::jsonb, '\x00') RETURNING sira_no
        """;

    [Fact]
    public async Task T8_Sql_ve_Csharp_bolum_degeri_1000_rastgele_kimlikte_esittir()
    {
        var kimlikler = Enumerable.Range(0, 1000).Select(_ => Guid.NewGuid()).ToArray();
        await using var baglanti = await ortam.Kaynak.OpenConnectionAsync();
        foreach (var id in kimlikler)
        {
            var sql = await baglanti.ExecuteScalarAsync<int>("SELECT get_byte(uuid_send(@Id), 15)", new { Id = id });
            Assert.Equal(sql, Bolumler.Hesapla(id));
        }

        var koyBolumu = await ortam.Skaler<short>("SELECT bolum FROM koy WHERE id = @Id", new { Id = Kimlikler.Koy(3) });
        Assert.Equal(Bolumler.Hesapla(Kimlikler.Oyuncu(3)), koyBolumu);
    }

    [Fact]
    public async Task Olayin_koku_neden_zincirinden_gelir_koksuz_olay_kendi_sirasini_kok_sayar()
    {
        var oyuncu = Guid.NewGuid();
        var komut = await ortam.Skaler<long>(GelenEkle, new { Oyuncu = oyuncu, Istek = Guid.NewGuid() });
        const string OlayEkle = """
            INSERT INTO olay (an, tur, govde, kural_surumu, neden_sira_no) VALUES (now(), 't', '{}'::jsonb, 'k', @Neden)
            RETURNING sira_no
            """;
        var olay1 = await ortam.Skaler<long>(OlayEkle, new { Neden = komut });
        var olay2 = await ortam.Skaler<long>(OlayEkle, new { Neden = olay1 });
        var yetim = await ortam.Skaler<long>(OlayEkle, new { Neden = -5L });

        Assert.Equal(komut, await ortam.Skaler<long>("SELECT kok_sira_no FROM olay WHERE sira_no = @S", new { S = olay2 }));
        Assert.Equal((short)Bolumler.Hesapla(oyuncu), await ortam.Skaler<short>("SELECT bolum FROM olay WHERE sira_no = @S", new { S = olay2 }));
        Assert.Equal(yetim, await ortam.Skaler<long>("SELECT kok_sira_no FROM olay WHERE sira_no = @S", new { S = yetim }));
        await ortam.Calistir("UPDATE olay SET islendi_ani = now() WHERE islendi_ani IS NULL; UPDATE gelen_kutusu SET islendi_ani = now() WHERE islendi_ani IS NULL");
    }

    [Fact]
    public async Task K2_sorgu_kismi_dizin_kullanir_siralama_an_kok_sira_ve_bolum_suzgeci_calisir()
    {
        var oyuncuA = Guid.NewGuid();
        var oyuncuB = Guid.NewGuid();
        const string Ekle = """
            INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti, kabul_ani)
            VALUES (@Oyuncu, @Istek, 'yapi-ekle', '{}'::jsonb, '\x00', @Kabul) RETURNING sira_no
            """;
        var a = await ortam.Skaler<long>(Ekle, new { Oyuncu = oyuncuA, Istek = Guid.NewGuid(), Kabul = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero) });
        var b = await ortam.Skaler<long>(Ekle, new { Oyuncu = oyuncuB, Istek = Guid.NewGuid(), Kabul = new DateTimeOffset(2000, 1, 2, 0, 0, 0, TimeSpan.Zero) });
        var depo = new GirdiDeposu();
        var simdi = DateTimeOffset.UtcNow.AddMinutes(1).ToUnixTimeMilliseconds();

        var yalnizB = await BolumOlcekTestleri.Siradaki(ortam, depo, simdi, [Bolumler.Hesapla(oyuncuB)]);
        Assert.Equal(b, yalnizB?.SiraNo);
        Assert.Null(await BolumOlcekTestleri.Siradaki(ortam, depo, simdi, []));
        // İkisi farklı bölümde ise (kabul_ani, kok_sira_no) belirler: a önce kabul edildi.
        var hepsi = await BolumOlcekTestleri.Siradaki(ortam, depo, simdi, Bolumler.Hepsi);
        Assert.Equal(a, hepsi?.SiraNo);
    }
}

/// <summary>K2 ölçeği: 100 000 işlenmemiş satır; ayrı sınıf (ayrı veritabanı), sıralama testlerini bozmasın.</summary>
[Trait("Tur", "Entegrasyon")]
public class BolumOlcekTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task K2_yuz_bin_islenmemis_satirda_adim_suresi_birikimle_buyumez_ve_iki_dal_kismi_dizin_kullanir()
    {
        var depo = new GirdiDeposu();
        var simdi = DateTimeOffset.UtcNow.AddMinutes(1).ToUnixTimeMilliseconds();
        var bos = await Olc(ortam, depo, simdi);

        await ortam.Calistir(
            """
            INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti, kabul_ani)
            SELECT ('00000000-0000-0000-0000-' || lpad(i::text, 12, '0'))::uuid, gen_random_uuid(), 'yapi-ekle', '{}'::jsonb, '\x00',
                   now() - i * interval '1 millisecond'
            FROM generate_series(1, 50000) i
            """);
        await ortam.Calistir(
            """
            INSERT INTO olay (an, tur, govde, kural_surumu, neden_sira_no, bolum)
            SELECT now() - i * interval '1 millisecond', 't', '{}'::jsonb, 'k', 0, (i % 256)::smallint
            FROM generate_series(1, 50000) i
            """);
        await ortam.Calistir("ANALYZE gelen_kutusu; ANALYZE olay");

        var yuzBin = await Olc(ortam, depo, simdi);
        await using var baglanti = await ortam.Kaynak.OpenConnectionAsync();
        var plan = string.Join('\n', await baglanti.QueryAsync<string>(
            "EXPLAIN " + GirdiDeposu.SiradakiSql, new { Bolumler = Bolumler.Hepsi, Simdi = DateTimeOffset.UtcNow.AddMinutes(1) }));
        Assert.Contains("Index Scan using gelen_kutusu_islenmemis", plan);
        Assert.Contains("Index Scan using olay_islenmemis", plan);
        Assert.DoesNotContain("Seq Scan", plan);

        // Eski sorgu 100 000 satırda satırların hepsini sıralardı (on kat ve üstü); burada birkaç kat payla yetinilir.
        Assert.True(yuzBin <= bos * 4 + 25, $"Adım süresi birikimle büyüdü: boş {bos:F2} ms, 100 000 satır {yuzBin:F2} ms.");
    }

    internal static async Task<SiradakiGirdi?> Siradaki(Ortam ortam, GirdiDeposu depo, long simdi, short[] bolumler)
    {
        await using var baglanti = await ortam.Kaynak.OpenConnectionAsync();
        await using var tx = await baglanti.BeginTransactionAsync();
        return await depo.SiradakiAsync(tx, simdi, CancellationToken.None, bolumler);
    }

    /// <summary>Adım süresinin ortancası (ms); ilk iki çağrı ısınmadır.</summary>
    private static async Task<double> Olc(Ortam ortam, GirdiDeposu depo, long simdi)
    {
        var sureler = new List<double>();
        for (var i = 0; i < 25; i++)
        {
            var sw = Stopwatch.StartNew();
            await Siradaki(ortam, depo, simdi, Bolumler.Hepsi);
            sw.Stop();
            if (i >= 2) sureler.Add(sw.Elapsed.TotalMilliseconds);
        }

        sureler.Sort();
        return sureler[sureler.Count / 2];
    }
}

/// <summary>Taşıma 0002'nin ileri ve geri yolu: kendi veritabanında (sınıf başına fixture).</summary>
[Trait("Tur", "Entegrasyon")]
public class TasimaBolumTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Tasima_0002_geri_alinir_ve_yeniden_uygulanir_veri_korunur()
    {
        var oyuncu = Guid.NewGuid();
        var sira = await ortam.Skaler<long>(
            """
            INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti)
            VALUES (@Oyuncu, @Istek, 'yapi-ekle', '{}'::jsonb, '\x00') RETURNING sira_no
            """,
            new { Oyuncu = oyuncu, Istek = Guid.NewGuid() });

        var tasiyici = new Tasiyici(ortam.Kaynak, TasimaKaynaklari.Yukle(typeof(Tasiyici).Assembly));
        var geri = await tasiyici.GeriAlAsync(1, CancellationToken.None);   // 1 sürümüne iner: 0003 ve 0002 geri alınır
        Assert.Equal([3, 2], geri.Select(t => t.Surum));
        Assert.Equal(0, await ortam.Skaler<int>(
            "SELECT count(*) FROM information_schema.columns WHERE column_name IN ('bolum','kok_sira_no') AND table_name IN ('koy','gelen_kutusu','olay')"));
        Assert.Equal(1, await ortam.Skaler<int>("SELECT count(*) FROM gelen_kutusu WHERE sira_no = @S", new { S = sira }));

        var ileri = await tasiyici.TasiAsync(CancellationToken.None);
        Assert.Equal([2, 3], ileri.Select(t => t.Surum));
        Assert.Equal((short)Bolumler.Hesapla(oyuncu), await ortam.Skaler<short>("SELECT bolum FROM gelen_kutusu WHERE sira_no = @S", new { S = sira }));
        Assert.Equal(sira, await ortam.Skaler<long>("SELECT kok_sira_no FROM gelen_kutusu WHERE sira_no = @S", new { S = sira }));
    }
}
