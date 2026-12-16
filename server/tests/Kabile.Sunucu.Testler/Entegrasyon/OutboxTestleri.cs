using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Kabile.Sunucu.Gecit;
using Kabile.Sunucu.Isci;
using Kabile.Sunucu.Rabbit;
using Kabile.Sunucu.Veri;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Kabile.Sunucu.Testler.Entegrasyon;

[Trait("Tur", "Entegrasyon")]
public class OutboxTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Ayni_ileti_iki_kez_teslim_edilir_ama_websocket_tek_bildirim_alir()
    {
        await using var sunucu = ortam.Sunucu("gecit");
        using var _ = sunucu.CreateClient();
        await sunucu.Services.GetRequiredService<GecitTuketici>().HazirAsync.WaitAsync(TimeSpan.FromSeconds(15));

        var govde = JsonSerializer.Serialize(new
        {
            tur = "yapi-bitti",
            koyId = Kimlikler.Koy(6),
            koySurumu = 2,
            olayAni = 1_000,
            islendiAni = 1_500,
            ilgiliOyuncular = new[] { Kimlikler.Oyuncu(6) },
            metinAnahtari = "bildirim.yapi-bitti",
        });
        var id = await ortam.Skaler<long>(
            "INSERT INTO giden_kutusu (tur, govde) VALUES ('yapi-bitti', @G::jsonb) RETURNING id", new { G = govde });

        // Bağımsız bir tüketici: aracının aynı MessageId'yi kaç kez teslim ettiğini sayar.
        var rabbit = sunucu.Services.GetRequiredService<RabbitBaglantisi>();
        var baglanti = await rabbit.BaglantiAsync(CancellationToken.None);
        await using var kanal = await baglanti.CreateChannelAsync();
        await rabbit.DegisimTanimlaAsync(kanal, CancellationToken.None);
        var kuyruk = await kanal.QueueDeclareAsync(queue: "", durable: false, exclusive: true, autoDelete: true);
        await kanal.QueueBindAsync(kuyruk.QueueName, rabbit.Degisim, "olay.#");
        var gorulen = new ConcurrentBag<string>();
        var tuketici = new AsyncEventingBasicConsumer(kanal);
        tuketici.ReceivedAsync += (_, e) =>
        {
            gorulen.Add(e.BasicProperties.MessageId ?? "");
            return Task.CompletedTask;
        };
        await kanal.BasicConsumeAsync(kuyruk.QueueName, autoAck: true, consumer: tuketici);

        using var soket = await Ortam.SoketAsync(sunucu, 6);

        // Aktarıcı yayımladı ama işaretlemeden çöktü: satır yeniden gider (en az bir kez teslim).
        var aktarici = sunucu.Services.GetRequiredService<Aktarici>();
        var satir = new GidenSatir(id, "yapi-bitti", govde);
        await aktarici.YayimlaAsync(satir, CancellationToken.None);
        await aktarici.YayimlaAsync(satir, CancellationToken.None);
        await aktarici.IsaretleAsync(id, CancellationToken.None);

        var bildirim = await Ortam.BildirimBekleAsync(soket, "yapi-bitti", TimeSpan.FromSeconds(10));
        Assert.Equal(id.ToString(), bildirim.GetProperty("olayKimligi").GetString());

        await Ortam.BekleAsync(() => Task.FromResult(gorulen.Count >= 2), TimeSpan.FromSeconds(10), "test tüketicisinin iki teslimi");
        Assert.Equal(2, gorulen.Count(g => g == id.ToString()));

        // İkinci kopya geçitten geçti ve atıldı: soketten ikinci bildirim gelmez.
        using var iptal = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        var ikinci = await Assert.ThrowsAnyAsync<Exception>(() => Ortam.MesajOkuAsync(soket, iptal.Token));
        Assert.True(ikinci is OperationCanceledException or WebSocketException);
        Assert.NotNull(await ortam.Skaler<DateTime?>("SELECT gonderildi_ani FROM giden_kutusu WHERE id = @I", new { I = id }));
    }

    [Fact]
    public async Task RabbitMQ_dururken_oyun_surer_acilinca_birikim_gider()
    {
        var olu = "amqp://kabile:yok@127.0.0.1:1";
        var oncekiSon = await ortam.Skaler<long>("SELECT coalesce(max(id), 0) FROM giden_kutusu"); // sınıfın öbür testinin satırları sayılmaz
        await using (var sunucu = ortam.Sunucu("hepsi", olu))
        {
            using var istemci = Ortam.Istemci(sunucu, 7);
            var yanit = await Ortam.KomutGonder(istemci, Guid.NewGuid(), "yapi-ekle", new { koy = Kimlikler.Koy(7), yapi = "yapi-a" });

            Assert.Equal(HttpStatusCode.OK, yanit.StatusCode);
            Assert.True((await yanit.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("kabul").GetBoolean());
            Assert.Equal(1L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = Kimlikler.Koy(7) }));

            // Yapı bitişi de RabbitMQ yokken çözülür; giden kutusunda birikir, hiçbiri gönderilmiş sayılmaz.
            await Ortam.BekleAsync(
                async () => await ortam.Skaler<long>("SELECT count(*) FROM giden_kutusu WHERE id > @S", new { S = oncekiSon }) >= 1,
                TimeSpan.FromSeconds(15), "giden kutusunda birikim");
            await Task.Delay(TimeSpan.FromSeconds(3)); // aktarıcı en az bir kez denemiş olsun
            Assert.Equal(0, await ortam.Skaler<long>("SELECT count(*) FROM giden_kutusu WHERE id > @S AND gonderildi_ani IS NOT NULL", new { S = oncekiSon }));
        }

        await using var iyi = ortam.Sunucu("isci");
        using var _ = iyi.CreateClient();
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<long>("SELECT count(*) FROM giden_kutusu WHERE gonderildi_ani IS NULL") == 0,
            TimeSpan.FromSeconds(20), "birikimin RabbitMQ açılınca gitmesi");
    }
}
