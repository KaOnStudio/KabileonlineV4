using Npgsql;

namespace Kabile.Sunucu.Isci;

/// <summary>
/// Veritabanı başına tek yazıcı: PostgreSQL danışma kilidini tutan bağlantı. Kilit bağlantıya bağlıdır; süreç
/// ölürse bağlantı kopar ve kilit kendiliğinden düşer. Kilidi alamayan ikinci işçi bekler (yoklar), işlem yapmaz.
/// </summary>
public sealed class YaziciKilidi(NpgsqlDataSource kaynak, long anahtar)
{
    private static readonly TimeSpan YoklamaAraligi = TimeSpan.FromMilliseconds(200);

    public async Task<KilitTutucu> AlAsync(CancellationToken dur)
    {
        var baglanti = await kaynak.OpenConnectionAsync(dur);
        try
        {
            while (true)
            {
                await using var komut = new NpgsqlCommand("SELECT pg_try_advisory_lock($1)", baglanti);
                komut.Parameters.AddWithValue(anahtar);
                if (await komut.ExecuteScalarAsync(dur) is true) return new KilitTutucu(baglanti, anahtar);
                await Task.Delay(YoklamaAraligi, dur);
            }
        }
        catch
        {
            await baglanti.DisposeAsync();
            throw;
        }
    }
}

public sealed class KilitTutucu(NpgsqlConnection baglanti, long anahtar) : IAsyncDisposable
{
    /// <summary>
    /// Kilidi tutan bağlantı. Yazıcının işlemleri bunun üzerinde açılır: kilit sessizce düşerse bağlantı da düşer
    /// ve yazma sürmez (inceleme Ö1). Bağlantıyı yalnızca kilit sahibi döngü kullanır; eşzamanlı kullanılmaz, kapatılmaz.
    /// </summary>
    public NpgsqlConnection Baglanti => baglanti;

    public async ValueTask DisposeAsync()
    {
        try
        {
            await using var komut = new NpgsqlCommand("SELECT pg_advisory_unlock($1)", baglanti);
            komut.Parameters.AddWithValue(anahtar);
            await komut.ExecuteNonQueryAsync(CancellationToken.None);
        }
        catch (NpgsqlException)
        {
            // Bağlantı zaten kopmuşsa kilit sunucuda düşmüştür.
        }

        await baglanti.DisposeAsync();
    }
}
