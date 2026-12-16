using System.Collections.Immutable;
using System.Text.Json;
using Dapper;
using Kabile.Kural;
using Kabile.Sunucu.Veri;
using Npgsql;

namespace Kabile.Sunucu.Isci;

/// <summary>İşçinin sıradaki girdisi: gelen kutusundan bir komut ya da vakti gelmiş bir olay.</summary>
public sealed record SiradakiGirdi(string Kaynak, long SiraNo, long AnMs, string Tur, string Govde, Guid? Oyuncu, Guid? IstekKimligi, short Bolum)
{
    public bool KomutMu => Kaynak == "komut";

    public Girdi Coz(An an) => KomutMu
        ? GirdiKodu.KomutuCoz(Tur, Govde, Oyuncu ?? throw new InvalidOperationException("Komutun oyuncusu yok."), an, SiraNo, IstekKimligi ?? Guid.Empty)
        : GirdiKodu.OlayiCoz(Tur, Govde, an, SiraNo);
}

/// <summary>Sıra: önce an, sonra sıra no (ZamanCizgisi ile aynı sıra; SQL burada, çekirdekteki karşılaştırıcı testte).</summary>
public sealed class GirdiDeposu
{
    private const string AnMs = "floor(extract(epoch FROM {0}) * 1000)::bigint";

    /// <summary>Bölüm başına son işlenen an (ms); hiç işlenmemiş bölüm sözlükte yoktur.</summary>
    public async Task<Dictionary<short, long>> SonIslenenAnlarAsync(NpgsqlDataSource vt, CancellationToken dur, short[] bolumler)
    {
        await using var baglanti = await vt.OpenConnectionAsync(dur);
        var satirlar = await baglanti.QueryAsync<(short Bolum, long An)>(new CommandDefinition(
            $"""
            SELECT bolum, max(m) FROM (
              SELECT bolum, {string.Format(AnMs, "etki_ani")} AS m FROM gelen_kutusu
              WHERE bolum = ANY(@Bolumler) AND islendi_ani IS NOT NULL AND etki_ani IS NOT NULL
              UNION ALL
              SELECT bolum, {string.Format(AnMs, "an")} FROM olay WHERE bolum = ANY(@Bolumler) AND islendi_ani IS NOT NULL AND hata IS NULL
            ) x GROUP BY bolum
            """,
            new { Bolumler = bolumler },
            cancellationToken: dur));
        return satirlar.ToDictionary(s => s.Bolum, s => s.An);
    }

    /// <summary>
    /// Sıradaki girdi: sıra (an, kok_sira_no, sira_no). Her bölüm için kısmi dizinden tek satır alınır (LATERAL, LIMIT 1),
    /// sonra en küçüğü seçilir; bu yüzden iş, birikimin boyuna değil bölüm sayısına bağlıdır (PostgreSQL 17'de dizin
    /// atlaması yok, düz <c>bolum = ANY</c> süzgeci tüm bölümleri toplayıp sıralardı).
    /// </summary>
    public const string SiradakiSql = """
        SELECT kaynak, sira_no AS SiraNo, an_ms AS AnMs, tur, govde, oyuncu, istek_kimligi AS IstekKimligi, bolum FROM (
          SELECT 'komut' AS kaynak, k.sira_no, k.kabul_ani AS an, k.kok_sira_no,
                 floor(extract(epoch FROM k.kabul_ani) * 1000)::bigint AS an_ms,
                 k.tur, k.govde::text AS govde, k.oyuncu, k.istek_kimligi, b.id::smallint AS bolum
          FROM unnest(@Bolumler) AS b(id) CROSS JOIN LATERAL (
            SELECT sira_no, kabul_ani, kok_sira_no, tur, govde, oyuncu, istek_kimligi FROM gelen_kutusu
            WHERE bolum = b.id AND islendi_ani IS NULL
            ORDER BY kabul_ani, kok_sira_no, sira_no LIMIT 1
          ) k
          UNION ALL
          SELECT 'olay', o.sira_no, o.an, o.kok_sira_no,
                 floor(extract(epoch FROM o.an) * 1000)::bigint,
                 o.tur, o.govde::text, NULL::uuid, NULL::uuid, b.id::smallint
          FROM unnest(@Bolumler) AS b(id) CROSS JOIN LATERAL (
            SELECT sira_no, an, kok_sira_no, tur, govde FROM olay
            WHERE bolum = b.id AND islendi_ani IS NULL AND an <= @Simdi
            ORDER BY an, kok_sira_no, sira_no LIMIT 1
          ) o
        ) g ORDER BY an, kok_sira_no, sira_no LIMIT 1
        """;

    public Task<SiradakiGirdi?> SiradakiAsync(NpgsqlTransaction tx, long simdiMs, CancellationToken dur, short[]? bolumler = null) =>
        tx.Connection!.QueryFirstOrDefaultAsync<SiradakiGirdi>(new CommandDefinition(
            SiradakiSql,
            new { Bolumler = bolumler ?? Bolumler.Hepsi, Simdi = DateTimeOffset.FromUnixTimeMilliseconds(simdiMs) },
            tx,
            cancellationToken: dur));

    /// <summary>İşlenmemiş olayların en yakın anı (bekleme süresini kısaltmak için); yoksa null.</summary>
    public async Task<long?> SonrakiOlayAniAsync(NpgsqlDataSource vt, CancellationToken dur, short[]? bolumler = null)
    {
        await using var baglanti = await vt.OpenConnectionAsync(dur);
        return await baglanti.ExecuteScalarAsync<long?>(new CommandDefinition(
            $"""
            SELECT min({string.Format(AnMs, "o.an")}) FROM unnest(@Bolumler) AS b(id) CROSS JOIN LATERAL (
              SELECT an FROM olay WHERE bolum = b.id AND islendi_ani IS NULL ORDER BY an LIMIT 1
            ) o
            """,
            new { Bolumler = bolumler ?? Bolumler.Hepsi },
            cancellationToken: dur));
    }
}

public sealed record KoyKaydi(string Durum, long Surum);

public sealed class KoyDeposu
{
    /// <summary>Girdinin ilgili köylerini yükler. Olmayan köy dünyada yer almaz; kural "koy-yok" ile reddeder.</summary>
    public async Task<Dunya> OkuAsync(NpgsqlTransaction tx, IReadOnlyList<Guid> kimlikler, CancellationToken dur)
    {
        var koyler = new List<KoyDurumu>();
        foreach (var id in kimlikler.Distinct())
        {
            var satir = await tx.Connection!.QueryFirstOrDefaultAsync<KoyKaydi>(new CommandDefinition(
                "SELECT durum::text AS Durum, surum AS Surum FROM koy WHERE id = @Id",
                new { Id = id },
                tx,
                cancellationToken: dur));
            if (satir is not null) koyler.Add(KoyKodu.Oku(satir.Durum, satir.Surum));
        }

        return Dunya.Kimden([.. koyler]);
    }
}

/// <summary>Köy başka yazar tarafından değiştirilmiş (bölüm kilidi kaybı): bilerek düşürülür, girdi zehirli sayılmaz.</summary>
public sealed class SurumCakismasiException(Guid koy) : InvalidOperationException($"Köy sürümü çakıştı: {koy}");

/// <summary>
/// Bir girdinin bütün etkisi tek işlemde yazılır: köyler (sürüm+1), yeni olaylar, raporlar, giden kutusu ve
/// girdinin "işlendi" işareti. Yarısı yazılmış bir hamle olamaz; kayıt yarıda kalırsa hepsi geri alınır.
/// </summary>
public sealed class SonucDeposu
{
    private const string AnSql = "(timestamptz 'epoch' + @AnMs * interval '1 millisecond')";

    public async Task YazAsync(
        NpgsqlTransaction tx, SiradakiGirdi girdi, An etkiAni, Dunya okunan, Sonuc sonuc, string kuralSurumu, An simdi, CancellationToken dur)
    {
        var baglanti = tx.Connection!;

        foreach (var koy in sonuc.DegisenKoyler)
        {
            var yeni = koy with { Surum = koy.Surum + 1 };
            var etkilenen = await baglanti.ExecuteAsync(new CommandDefinition(
                "UPDATE koy SET durum = @Durum::jsonb, surum = @Yeni WHERE id = @Id AND surum = @Eski",
                new { Durum = KoyKodu.Yaz(yeni), Yeni = yeni.Surum, Id = koy.Kimlik, Eski = koy.Surum },
                tx,
                cancellationToken: dur));
            if (etkilenen != 1) throw new SurumCakismasiException(koy.Kimlik);
        }

        foreach (var olay in sonuc.YeniOlaylar)
        {
            var (tur, govde) = GirdiKodu.OlayiYaz(olay);
            await baglanti.ExecuteAsync(new CommandDefinition(
                $"""
                INSERT INTO olay (an, tur, govde, kural_surumu, neden_sira_no, bolum)
                VALUES ({AnSql}, @Tur, @Govde::jsonb, @KuralSurumu, @Neden, @Bolum)
                """,
                new
                {
                    AnMs = olay.An.Ms,
                    Tur = tur,
                    Govde = govde,
                    KuralSurumu = kuralSurumu,
                    Neden = girdi.SiraNo,
                    Bolum = BolumKurali.OlayBolumu(olay, okunan),   // yazacağı köyün bölümü; kök sıra no nedenden devralınır (tetikleyici)
                },
                tx,
                cancellationToken: dur));
        }

        foreach (var rapor in sonuc.YeniRaporlar)
        {
            await baglanti.ExecuteAsync(new CommandDefinition(
                $"INSERT INTO rapor (an, saldiran_koy, savunan_koy, govde) VALUES ({AnSql}, @Saldiran, @Savunan, @Govde::jsonb)",
                new
                {
                    AnMs = rapor.An.Ms,
                    Saldiran = rapor.SaldiranKoy,
                    Savunan = rapor.SavunanKoy,
                    Govde = JsonSerializer.Serialize(rapor, GirdiKodu.Secenek),
                },
                tx,
                cancellationToken: dur));
        }

        foreach (var giden in sonuc.GidenOlaylar)
        {
            var koySurumu = sonuc.DegisenKoyler.FirstOrDefault(k => k.Kimlik == giden.KoyId) is { } d
                ? d.Surum + 1
                : okunan.Koyler.TryGetValue(giden.KoyId, out var o) ? o.Surum : 0;

            await baglanti.ExecuteAsync(new CommandDefinition(
                "INSERT INTO giden_kutusu (tur, govde) VALUES (@Tur, @Govde::jsonb)",
                new
                {
                    giden.Tur,
                    Govde = JsonSerializer.Serialize(
                        new
                        {
                            tur = giden.Tur,
                            koyId = giden.KoyId,
                            koySurumu,
                            olayAni = giden.An.Ms,
                            islendiAni = simdi.Ms,
                            ilgiliOyuncular = giden.IlgiliOyuncular,
                            metinAnahtari = $"bildirim.{giden.Tur}",
                            ayrinti = giden.Ayrinti,
                        },
                        GirdiKodu.Secenek),
                },
                tx,
                cancellationToken: dur));
        }

        if (!sonuc.GidenOlaylar.IsEmpty)
        {
            await baglanti.ExecuteAsync(new CommandDefinition("SELECT pg_notify('giden', '')", transaction: tx, cancellationToken: dur));
        }

        if (girdi.KomutMu)
        {
            await baglanti.ExecuteAsync(new CommandDefinition(
                $"""
                UPDATE gelen_kutusu
                SET islendi_ani = clock_timestamp(), etki_ani = {AnSql}, sonuc = @Sonuc::jsonb
                WHERE sira_no = @SiraNo
                """,
                new
                {
                    AnMs = etkiAni.Ms,
                    Sonuc = JsonSerializer.Serialize(
                        new
                        {
                            kabul = sonuc.KomutSonucu.Kabul,
                            gerekce = sonuc.KomutSonucu.Gerekce,
                            komutDurumu = sonuc.KomutSonucu.Durum,
                            tahminiBaslamaMs = sonuc.KomutSonucu.TahminiBaslamaMs,
                        }, GirdiKodu.Secenek),
                    girdi.SiraNo,
                },
                tx,
                cancellationToken: dur));

            // Bekleyen API isteğini uyandırır; işlem kesinleşince gider, bildirim kaybolsa da istek süre dolunca satırı okur.
            await baglanti.ExecuteAsync(new CommandDefinition(
                $"SELECT pg_notify('{Anahtarlar.SonucKanali}', @SiraNo::text)", new { girdi.SiraNo }, tx, cancellationToken: dur));
        }
        else
        {
            await baglanti.ExecuteAsync(new CommandDefinition(
                "UPDATE olay SET islendi_ani = clock_timestamp() WHERE sira_no = @SiraNo",
                new { girdi.SiraNo },
                tx,
                cancellationToken: dur));
        }
    }

    /// <summary>Zehirli girdi: kural atlatılamadı. Ayrı işlemde hata metniyle işlenmiş sayılır; dünya donmaz.</summary>
    public async Task ZehirliIsaretleAsync(NpgsqlConnection baglanti, SiradakiGirdi girdi, string hata, CancellationToken dur)
    {
        var tablo = girdi.KomutMu ? "gelen_kutusu" : "olay";
        await baglanti.ExecuteAsync(new CommandDefinition(
            $"UPDATE {tablo} SET islendi_ani = clock_timestamp(), hata = @Hata WHERE sira_no = @SiraNo",
            new { Hata = hata.Length > 500 ? hata[..500] : hata, girdi.SiraNo },
            cancellationToken: dur));

        if (girdi.KomutMu)
        {
            await baglanti.ExecuteAsync(new CommandDefinition(
                $"SELECT pg_notify('{Anahtarlar.SonucKanali}', @SiraNo::text)", new { girdi.SiraNo }, cancellationToken: dur));
        }
    }
}
