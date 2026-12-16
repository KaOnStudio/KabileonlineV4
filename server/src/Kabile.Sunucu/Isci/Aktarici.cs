using System.Globalization;
using System.Text;
using Dapper;
using Kabile.Sunucu.Rabbit;
using Npgsql;

namespace Kabile.Sunucu.Isci;

public sealed record GidenSatir(long Id, string Tur, string Govde);

/// <summary>
/// Giden kutusunu RabbitMQ'ya aktarır: gönderilmemiş satırları id sırasıyla, yayıncı onayıyla yayımlar, sonra
/// işaretler. Teslim en az bir kezdir (yayımlandı ama işaretlenmedi ise satır yeniden gider); iletinin kimliği satır
/// kimliğidir, tüketiciler tekrarı bununla atar. RabbitMQ kapalıysa oyun sürer: satırlar kutuda birikir.
/// </summary>
public sealed class Aktarici(
    NpgsqlDataSource vt,
    RabbitBaglantisi rabbit,
    Uyandirici uyandirici,
    ILogger<Aktarici> log) : BackgroundService
{
    private const int PartiBuyuklugu = 100;
    private static readonly TimeSpan YoklamaAraligi = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan HataBeklemesi = TimeSpan.FromSeconds(2);

    /// <summary>Satırı yayımlar ve aracının onayını bekler. İşaretlemez (çift teslim testi için ayrı yöntem).</summary>
    public Task YayimlaAsync(GidenSatir satir, CancellationToken dur) =>
        rabbit.YayimlaAsync(
            $"olay.{satir.Tur}",
            satir.Id.ToString(CultureInfo.InvariantCulture),
            Encoding.UTF8.GetBytes(satir.Govde),
            dur);

    public async Task IsaretleAsync(long id, CancellationToken dur)
    {
        await using var baglanti = await vt.OpenConnectionAsync(dur);
        await baglanti.ExecuteAsync(new CommandDefinition(
            "UPDATE giden_kutusu SET gonderildi_ani = now() WHERE id = @Id AND gonderildi_ani IS NULL",
            new { Id = id },
            cancellationToken: dur));
    }

    /// <summary>Bir parti aktarır; aktarılan satır sayısını döner.</summary>
    public async Task<int> BirPartiAsync(CancellationToken dur)
    {
        IReadOnlyList<GidenSatir> satirlar;
        await using (var baglanti = await vt.OpenConnectionAsync(dur))
        {
            satirlar = (await baglanti.QueryAsync<GidenSatir>(new CommandDefinition(
                "SELECT id AS Id, tur AS Tur, govde::text AS Govde FROM giden_kutusu WHERE gonderildi_ani IS NULL ORDER BY id LIMIT @Parti",
                new { Parti = PartiBuyuklugu },
                cancellationToken: dur))).AsList();
        }

        foreach (var satir in satirlar)
        {
            await YayimlaAsync(satir, dur);
            await IsaretleAsync(satir.Id, dur);
        }

        return satirlar.Count;
    }

    protected override async Task ExecuteAsync(CancellationToken dur)
    {
        _ = uyandirici.BaslatAsync(dur);
        var kilit = new YaziciKilidi(vt, Anahtarlar.AktariciKilidi);

        while (!dur.IsCancellationRequested)
        {
            try
            {
                await using var tutucu = await kilit.AlAsync(dur);
                while (!dur.IsCancellationRequested)
                {
                    if (await BirPartiAsync(dur) == 0) await uyandirici.BekleAsync(YoklamaAraligi, dur);
                }
            }
            catch (OperationCanceledException) when (dur.IsCancellationRequested)
            {
                return;
            }
            catch (Exception e)
            {
                log.LogWarning("Aktarıcı duraksadı (RabbitMQ ya da veritabanı), satırlar kutuda bekliyor: {Mesaj}", e.Message);
                try
                {
                    await Task.Delay(HataBeklemesi, dur);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }
        }
    }
}
