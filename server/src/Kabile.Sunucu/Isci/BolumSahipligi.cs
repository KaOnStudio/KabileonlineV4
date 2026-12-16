using Dapper;
using Npgsql;

namespace Kabile.Sunucu.Isci;

/// <summary>
/// Bölüm sahipliği (ADR-0012 K4). Bir işçi tek bir kilit bağlantısı tutar: bağlantıda (önek, 0) paylaşımlı işçi kilidi
/// ve sahip olunan bölümlerin (önek, bölüm) özel kilitleri durur. Canlı işçi sayısı <c>pg_locks</c> üzerinden sayılır,
/// kota <c>ceil(256 / canlı)</c> olur. Eksik kotada boş bölüm <c>pg_try_advisory_lock</c> ile alınır, fazla kotada iki
/// girdi arasında bırakılır. Kilit bağlantıya bağlıdır: süreç ölürse bağlantı, kilitler ve açık işlem birlikte düşer.
/// Sınıf tek iş parçacığı içindir: yalnız işçi döngüsü kullanır, girdi işlemleri de bu bağlantıda açılır (çit).
/// </summary>
public sealed class BolumSahipligi : IAsyncDisposable
{
    public static readonly TimeSpan VarsayilanAralik = TimeSpan.FromSeconds(1);

    private readonly NpgsqlConnection _baglanti;
    private readonly TimeSpan _aralik;
    private readonly TimeProvider _saat;
    private readonly SortedSet<short> _sahip = [];
    private long _sonDengeleme;

    private BolumSahipligi(NpgsqlConnection baglanti, TimeSpan aralik, TimeProvider saat)
    {
        _baglanti = baglanti;
        _aralik = aralik;
        _saat = saat;
        _sonDengeleme = saat.GetTimestamp();
        SahipDizisi = [];
    }

    /// <summary>Kilit bağlantısı; girdi işlemleri bunda açılır.</summary>
    public NpgsqlConnection Baglanti => _baglanti;

    public IReadOnlyCollection<short> Sahip => _sahip;

    /// <summary>Sorgularda süzgeç olarak kullanılan anlık görüntü; her dengelemede yenilenir.</summary>
    public short[] SahipDizisi { get; private set; }

    /// <summary>Kota: <c>ceil(256 / canlı)</c>. Canlı sayı hiç görünmezse (kendi kilidimiz de yoksa) tek işçi varsayılır.</summary>
    public static int Kota(int canli)
    {
        var n = Math.Max(canli, 1);
        return (Bolumler.Sayi + n - 1) / n;
    }

    public bool DengelemeVakti => _saat.GetElapsedTime(_sonDengeleme) >= _aralik;

    public static async Task<BolumSahipligi> AcAsync(
        NpgsqlDataSource kaynak, CancellationToken dur, TimeSpan? aralik = null, TimeProvider? saat = null)
    {
        var baglanti = await kaynak.OpenConnectionAsync(dur);
        try
        {
            await baglanti.ExecuteAsync(new CommandDefinition(
                "SELECT pg_advisory_lock_shared(@Onek, 0)", new { Onek = Anahtarlar.IsciOnek }, cancellationToken: dur));
            return new BolumSahipligi(baglanti, aralik ?? VarsayilanAralik, saat ?? TimeProvider.System);
        }
        catch
        {
            await baglanti.DisposeAsync();
            throw;
        }
    }

    /// <summary>Bir dengeleme turu. Alınan ve bırakılan bölümleri döner; bırakma kilit bağlantısında açık işlem yokken yapılır.</summary>
    public async Task<(short[] Alinan, short[] Birakilan)> DengeleAsync(CancellationToken dur)
    {
        _sonDengeleme = _saat.GetTimestamp();
        var canli = await _baglanti.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT count(DISTINCT pid)::int FROM pg_locks
            WHERE locktype = 'advisory' AND granted AND objsubid = 2 AND objid = 0 AND classid::bigint = @Onek
              AND database = (SELECT oid FROM pg_database WHERE datname = current_database())
            """,
            new { Onek = (long)Anahtarlar.IsciOnek },
            cancellationToken: dur));
        var kota = Kota(canli);

        var alinan = new List<short>();
        var birakilan = new List<short>();
        if (_sahip.Count > kota)
        {
            var fazla = _sahip.Reverse().Take(_sahip.Count - kota).Select(b => (int)b).ToArray();
            await _baglanti.ExecuteAsync(new CommandDefinition(
                "SELECT pg_advisory_unlock(@Onek, b) FROM unnest(@Fazla) AS b",
                new { Onek = Anahtarlar.BolumOnek, Fazla = fazla },
                cancellationToken: dur));
            foreach (var b in fazla)
            {
                _sahip.Remove((short)b);
                birakilan.Add((short)b);
            }
        }
        else if (_sahip.Count < kota)
        {
            var serbest = Bolumler.Hepsi.Where(b => !_sahip.Contains(b)).Select(b => (int)b).ToArray();
            var eksik = kota - _sahip.Count;
            var sira = 0;
            while (eksik > 0 && sira < serbest.Length)
            {
                // Her aday satırı bir kez denenir (LIMIT yok): alınamayan başkasındadır, atlanır.
                var adaylar = serbest.Skip(sira).Take(eksik).ToArray();
                sira += adaylar.Length;
                var alindi = await _baglanti.QueryAsync<int>(new CommandDefinition(
                    "SELECT b FROM unnest(@Adaylar) AS b WHERE pg_try_advisory_lock(@Onek, b)",
                    new { Onek = Anahtarlar.BolumOnek, Adaylar = adaylar },
                    cancellationToken: dur));
                foreach (var b in alindi)
                {
                    _sahip.Add((short)b);
                    alinan.Add((short)b);
                    eksik--;
                }
            }
        }

        if (alinan.Count > 0 || birakilan.Count > 0) SahipDizisi = [.. _sahip];
        return ([.. alinan], [.. birakilan]);
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            await _baglanti.ExecuteAsync("SELECT pg_advisory_unlock_all()");
        }
        catch (NpgsqlException)
        {
            // Bağlantı zaten kopmuşsa kilitler sunucuda düşmüştür.
        }
        catch (InvalidOperationException)
        {
            // Bağlantı kapalı.
        }

        await _baglanti.DisposeAsync();
    }
}
