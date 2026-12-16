using System.Reflection;
using System.Text.RegularExpressions;
using Npgsql;

namespace Kabile.Sunucu.Veri;

/// <summary>Bir taşıma: ileri ve geri SQL metni. Numara 1'den başlar, boşluksuz artar.</summary>
public sealed record Tasima(int Surum, string Ad, string Ileri, string Geri);

/// <summary>Gömülü SQL dosyalarını (NNNN_ad.sql ve NNNN_ad.geri.sql) çiftleyip sıralayan saf kısım.</summary>
public static partial class TasimaKaynaklari
{
    private const string Onek = "tasima/";

    [GeneratedRegex(@"^(\d{4})_([a-z0-9_]+?)(\.geri)?\.sql$")]
    private static partial Regex DosyaAdi();

    public static IReadOnlyList<Tasima> Ayikla(IEnumerable<(string Dosya, string Sql)> dosyalar)
    {
        var ileri = new SortedDictionary<int, (string Ad, string Sql)>();
        var geri = new SortedDictionary<int, string>();

        foreach (var (dosya, sql) in dosyalar)
        {
            var e = DosyaAdi().Match(dosya);
            if (!e.Success) throw new InvalidOperationException($"Taşıma dosya adı geçersiz: {dosya}");

            var surum = int.Parse(e.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            if (e.Groups[3].Success)
            {
                if (!geri.TryAdd(surum, sql)) throw new InvalidOperationException($"Yinelenen geri dosyası: {dosya}");
            }
            else if (!ileri.TryAdd(surum, (e.Groups[2].Value, sql)))
            {
                throw new InvalidOperationException($"Yinelenen taşıma: {dosya}");
            }
        }

        var sonuc = new List<Tasima>();
        var beklenen = 1;
        foreach (var (surum, (ad, sql)) in ileri)
        {
            if (surum != beklenen) throw new InvalidOperationException($"Taşıma numarasında boşluk: {beklenen} beklenirken {surum}");
            if (!geri.TryGetValue(surum, out var geriSql)) throw new InvalidOperationException($"{surum:D4}_{ad} için geri dosyası yok");
            sonuc.Add(new Tasima(surum, ad, sql, geriSql));
            beklenen++;
        }

        var yetim = geri.Keys.Except(ileri.Keys).ToList();
        if (yetim.Count > 0) throw new InvalidOperationException($"İleri dosyası olmayan geri dosyası: {yetim[0]:D4}");
        return sonuc;
    }

    /// <summary>Derlemeye gömülü taşımaları okur.</summary>
    public static IReadOnlyList<Tasima> Yukle(Assembly derleme)
    {
        var dosyalar = new List<(string, string)>();
        foreach (var ad in derleme.GetManifestResourceNames().Where(a => a.StartsWith(Onek, StringComparison.Ordinal)))
        {
            using var akim = derleme.GetManifestResourceStream(ad)!;
            using var okuyucu = new StreamReader(akim);
            dosyalar.Add((ad[Onek.Length..], okuyucu.ReadToEnd()));
        }

        return Ayikla(dosyalar);
    }
}

/// <summary>
/// Şema taşıyıcısı. Eksik taşımaları sırayla, her birini kendi işleminde ve danışma kilidi altında uygular
/// (iki süreç aynı anda taşımaz); geri-al, geri dosyalarını tersten çalıştırır. Sürüm tablosuna yazma
/// taşımayla aynı işlemdedir: yarım kalan taşıma "uygulandı" görünmez.
/// </summary>
public sealed class Tasiyici(NpgsqlDataSource kaynak, IReadOnlyList<Tasima> tasimalar)
{
    private const long KilitAnahtari = 7_001_001;

    public int BeklenenSurum => tasimalar.Count == 0 ? 0 : tasimalar[^1].Surum;

    public async Task<IReadOnlyList<Tasima>> TasiAsync(CancellationToken dur)
    {
        await using var baglanti = await kaynak.OpenConnectionAsync(dur);
        await KilitAlAsync(baglanti, dur);
        try
        {
            var uygulanan = await UygulananlariOkuAsync(baglanti, dur);
            var yapilan = new List<Tasima>();
            foreach (var t in tasimalar.Where(t => !uygulanan.Contains(t.Surum)))
            {
                await using var tx = await baglanti.BeginTransactionAsync(dur);
                await Calistir(baglanti, tx, t.Ileri, dur);
                await using (var kayit = new NpgsqlCommand(
                    "INSERT INTO sema_surumu (surum, ad, uygulandi) VALUES ($1, $2, now())", baglanti, tx))
                {
                    kayit.Parameters.AddWithValue(t.Surum);
                    kayit.Parameters.AddWithValue(t.Ad);
                    await kayit.ExecuteNonQueryAsync(dur);
                }

                await tx.CommitAsync(dur);
                yapilan.Add(t);
            }

            return yapilan;
        }
        finally
        {
            await KilitBirakAsync(baglanti);
        }
    }

    public async Task<IReadOnlyList<Tasima>> GeriAlAsync(int hedef, CancellationToken dur)
    {
        if (hedef < 0) throw new ArgumentOutOfRangeException(nameof(hedef));

        await using var baglanti = await kaynak.OpenConnectionAsync(dur);
        await KilitAlAsync(baglanti, dur);
        try
        {
            var uygulanan = await UygulananlariOkuAsync(baglanti, dur);
            var yapilan = new List<Tasima>();
            foreach (var t in tasimalar.Where(t => t.Surum > hedef && uygulanan.Contains(t.Surum)).OrderByDescending(t => t.Surum))
            {
                await using var tx = await baglanti.BeginTransactionAsync(dur);
                await Calistir(baglanti, tx, t.Geri, dur);
                await using (var sil = new NpgsqlCommand("DELETE FROM sema_surumu WHERE surum = $1", baglanti, tx))
                {
                    sil.Parameters.AddWithValue(t.Surum);
                    await sil.ExecuteNonQueryAsync(dur);
                }

                await tx.CommitAsync(dur);
                yapilan.Add(t);
            }

            return yapilan;
        }
        finally
        {
            await KilitBirakAsync(baglanti);
        }
    }

    /// <summary>Roller açılışta çağırır: veritabanı beklenen şema sürümünde ya da daha ilerideyse true.</summary>
    public async Task<bool> SurumYeterliMiAsync(CancellationToken dur)
    {
        await using var baglanti = await kaynak.OpenConnectionAsync(dur);
        try
        {
            await using var komut = new NpgsqlCommand("SELECT coalesce(max(surum), 0) FROM sema_surumu", baglanti);
            var surum = (int)(await komut.ExecuteScalarAsync(dur) ?? 0);
            return surum >= BeklenenSurum;
        }
        catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UndefinedTable)
        {
            return BeklenenSurum == 0;
        }
    }

    private static async Task KilitAlAsync(NpgsqlConnection baglanti, CancellationToken dur)
    {
        await using var kilit = new NpgsqlCommand("SELECT pg_advisory_lock($1)", baglanti);
        kilit.Parameters.AddWithValue(KilitAnahtari);
        await kilit.ExecuteNonQueryAsync(dur);
    }

    private static async Task KilitBirakAsync(NpgsqlConnection baglanti)
    {
        await using var kilit = new NpgsqlCommand("SELECT pg_advisory_unlock($1)", baglanti);
        kilit.Parameters.AddWithValue(KilitAnahtari);
        await kilit.ExecuteNonQueryAsync(CancellationToken.None);
    }

    private static async Task<HashSet<int>> UygulananlariOkuAsync(NpgsqlConnection baglanti, CancellationToken dur)
    {
        // Sürüm tablosu taşımaların kendisi değil taşıyıcının defteridir; kilit altında oluşturulur.
        await using (var tablo = new NpgsqlCommand(
            "CREATE TABLE IF NOT EXISTS sema_surumu (surum int PRIMARY KEY, ad text NOT NULL, uygulandi timestamptz NOT NULL)",
            baglanti))
        {
            await tablo.ExecuteNonQueryAsync(dur);
        }

        var sonuc = new HashSet<int>();
        await using var oku = new NpgsqlCommand("SELECT surum FROM sema_surumu", baglanti);
        await using var okuyucu = await oku.ExecuteReaderAsync(dur);
        while (await okuyucu.ReadAsync(dur)) sonuc.Add(okuyucu.GetInt32(0));
        return sonuc;
    }

    private static async Task Calistir(NpgsqlConnection baglanti, NpgsqlTransaction tx, string sql, CancellationToken dur)
    {
        await using var komut = new NpgsqlCommand(sql, baglanti, tx);
        await komut.ExecuteNonQueryAsync(dur);
    }
}
