using Npgsql;

namespace Kabile.Sunucu.Isci;

/// <summary>
/// PostgreSQL LISTEN kanalını dinler ve bekleyeni uyandırır. Bildirim kaybolabilir sayılır: bekleme her zaman bir
/// üst süreyle biter, bu yüzden bağlantı kopsa da işçi yoklamayla yoluna devam eder.
/// </summary>
public sealed class Uyandirici(NpgsqlDataSource kaynak, string kanal, ILogger log)
{
    private readonly SemaphoreSlim _isaret = new(0);

    /// <summary>Arka planda dinlemeyi başlatır; iptalde biter.</summary>
    public Task BaslatAsync(CancellationToken dur) => Task.Run(() => DinleAsync(dur), CancellationToken.None);

    public async Task BekleAsync(TimeSpan enCok, CancellationToken dur)
    {
        await _isaret.WaitAsync(enCok, dur);
        while (_isaret.CurrentCount > 0) _isaret.Wait(0, CancellationToken.None);
    }

    private async Task DinleAsync(CancellationToken dur)
    {
        while (!dur.IsCancellationRequested)
        {
            try
            {
                await using var baglanti = await kaynak.OpenConnectionAsync(dur);
                baglanti.Notification += (_, _) => _isaret.Release();
                await using (var dinle = new NpgsqlCommand($"LISTEN {kanal}", baglanti))
                {
                    await dinle.ExecuteNonQueryAsync(dur);
                }

                while (!dur.IsCancellationRequested) await baglanti.WaitAsync(dur);
            }
            catch (OperationCanceledException) when (dur.IsCancellationRequested)
            {
                return;
            }
            catch (Exception e)
            {
                log.LogWarning("LISTEN {Kanal} koptu, yoklamayla sürüyor: {Mesaj}", kanal, e.Message);
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(1), dur);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }
    }
}
