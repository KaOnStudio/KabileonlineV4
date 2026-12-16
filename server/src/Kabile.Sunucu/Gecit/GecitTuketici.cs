using System.Text;
using Kabile.Sunucu.Rabbit;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Kabile.Sunucu.Gecit;

/// <summary>
/// RabbitMQ tüketicisi: sunucu adlı, özel, kendiliğinden silinen kuyruktan (olay.#) alır, son 5000 ileti kimliğiyle
/// tekrarı atar, bağlı oyunculara iletir. RabbitMQ yoksa yeniden dener; geçit hiçbir durum yazmaz.
/// </summary>
public sealed class GecitTuketici(
    RabbitBaglantisi rabbit,
    BildirimGecidi gecit,
    Ayarlar ayarlar,
    ILogger<GecitTuketici> log) : BackgroundService
{
    private readonly SonKimlikler _gorulen = new(5000);
    private readonly TaskCompletionSource _hazir = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Kuyruk bağlandı ve tüketim başladı. Testler bundan önce olay yayımlamaz.</summary>
    public Task HazirAsync => _hazir.Task;

    protected override async Task ExecuteAsync(CancellationToken dur)
    {
        while (!dur.IsCancellationRequested)
        {
            try
            {
                var baglanti = await rabbit.BaglantiAsync(dur);
                await using var kanal = await baglanti.CreateChannelAsync(cancellationToken: dur);
                await rabbit.DegisimTanimlaAsync(kanal, dur);
                await kanal.BasicQosAsync(0, 100, false, dur);

                var kuyruk = await kanal.QueueDeclareAsync(
                    queue: "", durable: false, exclusive: true, autoDelete: true, cancellationToken: dur);
                await kanal.QueueBindAsync(kuyruk.QueueName, rabbit.Degisim, "olay.#", cancellationToken: dur);

                var tuketici = new AsyncEventingBasicConsumer(kanal);
                tuketici.ReceivedAsync += (_, e) => AlindiAsync(kanal, e, dur);
                await kanal.BasicConsumeAsync(kuyruk.QueueName, autoAck: false, consumer: tuketici, cancellationToken: dur);

                _hazir.TrySetResult();
                log.LogInformation("Geçit tüketicisi hazır: {Kuyruk}", kuyruk.QueueName);

                while (kanal.IsOpen) await Task.Delay(TimeSpan.FromSeconds(1), dur);
                log.LogWarning("Geçit kanalı kapandı, yeniden bağlanılıyor.");
            }
            catch (OperationCanceledException) when (dur.IsCancellationRequested)
            {
                return;
            }
            catch (Exception e)
            {
                log.LogWarning("Geçit RabbitMQ'ya bağlanamadı, yeniden denenecek: {Mesaj}", e.Message);
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), dur);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }
    }

    private async Task AlindiAsync(IChannel kanal, BasicDeliverEventArgs e, CancellationToken dur)
    {
        try
        {
            var iletiKimligi = e.BasicProperties.MessageId ?? "";
            if (_gorulen.YeniMi(iletiKimligi))
            {
                var (oyuncular, json) = BildirimIletisi.Olustur(
                    iletiKimligi, Encoding.UTF8.GetString(e.Body.Span), ayarlar.GecEsikMs);
                foreach (var oyuncu in oyuncular) await gecit.GonderAsync(oyuncu, json, dur);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Bozuk ya da iletilemeyen bildirim yeniden teslim döngüsüne sokulmaz: bildirim kaybolabilir sayılır.
            log.LogWarning(ex, "Bildirim iletilemedi ve atlandı.");
        }

        await kanal.BasicAckAsync(e.DeliveryTag, false, dur);
    }
}
