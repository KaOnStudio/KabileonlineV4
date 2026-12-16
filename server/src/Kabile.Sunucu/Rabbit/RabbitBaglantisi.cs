using RabbitMQ.Client;

namespace Kabile.Sunucu.Rabbit;

/// <summary>
/// RabbitMQ'ya tek bağlantı ve yayıncı onaylı tek yayın kanalı. Bağlantı ilk kullanımda kurulur; kurulamazsa
/// çağıran istisna alır ve oyun yine de sürer (olay giden kutusunda bekler). Hata sonrası her şey sıfırdan kurulur.
/// </summary>
public sealed class RabbitBaglantisi(Ayarlar ayarlar, ILogger<RabbitBaglantisi> log) : IAsyncDisposable
{
    private readonly SemaphoreSlim _kilit = new(1, 1);
    private IConnection? _baglanti;
    private IChannel? _yayinKanali;

    public string Degisim => ayarlar.Degisim;

    public async Task<IConnection> BaglantiAsync(CancellationToken dur)
    {
        await _kilit.WaitAsync(dur);
        try
        {
            return await BaglantiKurAsync(dur);
        }
        finally
        {
            _kilit.Release();
        }
    }

    public async Task YayimlaAsync(string yonlendirmeAnahtari, string iletiKimligi, ReadOnlyMemory<byte> govde, CancellationToken dur)
    {
        IChannel kanal;
        await _kilit.WaitAsync(dur);
        try
        {
            if (_yayinKanali is not { IsOpen: true })
            {
                var baglanti = await BaglantiKurAsync(dur);
                _yayinKanali = await baglanti.CreateChannelAsync(
                    new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
                    dur);
                await DegisimTanimlaAsync(_yayinKanali, dur);
            }

            kanal = _yayinKanali;
        }
        finally
        {
            _kilit.Release();
        }

        try
        {
            // Yayıncı onayı BasicPublishAsync içinde beklenir: dönmesi, aracının iletiyi aldığı demektir.
            await kanal.BasicPublishAsync(
                Degisim,
                yonlendirmeAnahtari,
                mandatory: false,
                new BasicProperties { Persistent = true, MessageId = iletiKimligi, ContentType = "application/json" },
                govde,
                dur);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            log.LogWarning("RabbitMQ yayını başarısız, bağlantı sıfırlanıyor: {Mesaj}", e.Message);
            await SifirlaAsync();
            throw;
        }
    }

    /// <summary>Topic, kalıcı değişim. Yayıncı ve tüketici aynı tanımı kullanır (yeniden tanımlama zararsızdır).</summary>
    public Task DegisimTanimlaAsync(IChannel kanal, CancellationToken dur) =>
        kanal.ExchangeDeclareAsync(Degisim, ExchangeType.Topic, durable: true, autoDelete: false, cancellationToken: dur);

    private async Task<IConnection> BaglantiKurAsync(CancellationToken dur)
    {
        if (_baglanti is { IsOpen: true }) return _baglanti;

        var fabrika = new ConnectionFactory
        {
            Uri = new Uri(ayarlar.RabbitUri),
            RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
        };
        _baglanti = await fabrika.CreateConnectionAsync(dur);
        return _baglanti;
    }

    private async Task SifirlaAsync()
    {
        await _kilit.WaitAsync(CancellationToken.None);
        try
        {
            var kanal = _yayinKanali;
            var baglanti = _baglanti;
            _yayinKanali = null;
            _baglanti = null;
            if (kanal is not null) await Yut(kanal.DisposeAsync().AsTask());
            if (baglanti is not null) await Yut(baglanti.DisposeAsync().AsTask());
        }
        finally
        {
            _kilit.Release();
        }
    }

    private static async Task Yut(Task gorev)
    {
        try
        {
            await gorev;
        }
        catch (Exception)
        {
            // Zaten kopmuş bağlantının kapatılması başarısız olabilir; yapılacak bir şey yok.
        }
    }

    public async ValueTask DisposeAsync() => await SifirlaAsync();
}
