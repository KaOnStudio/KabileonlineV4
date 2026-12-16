using Npgsql;

namespace Kabile.Sunucu.Api;

// Bu sınıf neden var (inceleme E1): komutun sonucunu beklerken PostgreSQL bağlantısı tutulmaz. Bekleyen istek yalnızca
// bellekte bir işaret bırakır; süreç başına tek `LISTEN sonuc` bağlantısı işçinin bildirimini alıp o işareti uyandırır.
// Bildirim kaybolabilir sayılır: bekleme üst süreyle biter, çağıran satırı bir kez daha okur; kanal (yeniden) bağlanınca
// bekleyenlerin hepsi uyandırılır, kaçan bildirim varsa onlar da satırı okur.
public sealed class SonucBekleyici(NpgsqlDataSource kaynak, ILogger<SonucBekleyici> log) : BackgroundService
{
    private readonly object _kilit = new();
    private readonly Dictionary<long, List<TaskCompletionSource<bool>>> _bekleyenler = new();

    public int BekleyenSayisi
    {
        get
        {
            lock (_kilit) return _bekleyenler.Values.Sum(l => l.Count);
        }
    }

    /// <summary>Verilen gelen kutusu sırası için bekleme kaydı açar; sonucu okumadan ÖNCE çağrılmalıdır (yarış böyle kapanır).</summary>
    public Bekleme Kaydol(long siraNo)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (_kilit)
        {
            if (!_bekleyenler.TryGetValue(siraNo, out var liste)) _bekleyenler[siraNo] = liste = [];
            liste.Add(tcs);
        }

        return new Bekleme(this, siraNo, tcs);
    }

    /// <summary>Bildirim yükü gelen kutusu sıra numarasıdır; okunamazsa yok sayılır.</summary>
    public void Bildir(string yuk)
    {
        if (!long.TryParse(yuk, out var siraNo)) return;

        List<TaskCompletionSource<bool>> uyanacak;
        lock (_kilit)
        {
            if (!_bekleyenler.TryGetValue(siraNo, out var liste)) return;
            uyanacak = [.. liste];
        }

        foreach (var t in uyanacak) t.TrySetResult(true);
    }

    private void HepsiniUyandir()
    {
        List<TaskCompletionSource<bool>> uyanacak;
        lock (_kilit) uyanacak = [.. _bekleyenler.Values.SelectMany(l => l)];
        foreach (var t in uyanacak) t.TrySetResult(true);
    }

    private void Birak(long siraNo, TaskCompletionSource<bool> tcs)
    {
        lock (_kilit)
        {
            if (!_bekleyenler.TryGetValue(siraNo, out var liste)) return;
            liste.Remove(tcs);
            if (liste.Count == 0) _bekleyenler.Remove(siraNo);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken dur)
    {
        while (!dur.IsCancellationRequested)
        {
            try
            {
                await using var baglanti = await kaynak.OpenConnectionAsync(dur);
                baglanti.Notification += (_, e) => Bildir(e.Payload);
                await using (var dinle = new NpgsqlCommand($"LISTEN {Anahtarlar.SonucKanali}", baglanti))
                {
                    await dinle.ExecuteNonQueryAsync(dur);
                }

                HepsiniUyandir();   // (yeniden) bağlanmadan önce kaçan bildirim olabilir
                while (!dur.IsCancellationRequested) await baglanti.WaitAsync(dur);
            }
            catch (OperationCanceledException) when (dur.IsCancellationRequested)
            {
                return;
            }
            catch (Exception e)
            {
                log.LogWarning("LISTEN {Kanal} koptu, bekleyenler süre dolunca satırı okuyacak: {Mesaj}", Anahtarlar.SonucKanali, e.Message);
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

    public sealed class Bekleme : IDisposable
    {
        private readonly SonucBekleyici _sahip;
        private readonly long _siraNo;
        private readonly TaskCompletionSource<bool> _tcs;

        internal Bekleme(SonucBekleyici sahip, long siraNo, TaskCompletionSource<bool> tcs)
        {
            _sahip = sahip;
            _siraNo = siraNo;
            _tcs = tcs;
        }

        /// <summary>Bildirim gelirse true, süre dolarsa false. İstek iptal edilirse OperationCanceledException.</summary>
        public async Task<bool> BekleAsync(TimeSpan enCok, CancellationToken dur)
        {
            try
            {
                return await _tcs.Task.WaitAsync(enCok, dur);
            }
            catch (TimeoutException)
            {
                return false;
            }
        }

        public void Dispose() => _sahip.Birak(_siraNo, _tcs);
    }
}
