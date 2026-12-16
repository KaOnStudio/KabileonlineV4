using Kabile.Kural;
using Npgsql;

namespace Kabile.Sunucu.Isci;

// Bu kalıp neden var: oyunda zaman, sunucu açık da olsa kapalı da olsa olayların KENDİ anlarının sırasıyla akmalıdır;
// bu döngü komutları ve vakti gelen olayları tek bir zaman çizgisinde, birer birer ve kendi anlarıyla çözer.
// Dünyada tek yazıcı (P8) vardır: kilidi alan işçi yazar, ikinci işçi bekler; köy kilidi ve yarış gerekmez.
public sealed class ZamanliOlayDongusu(
    NpgsqlDataSource vt,
    YaziciKilidi yaziciKilidi,
    GirdiDeposu girdiler,
    KoyDeposu koyler,
    SonucDeposu depo,
    Uyandirici uyandirici,
    Icerik icerik,
    TimeProvider saat,
    ILogger<ZamanliOlayDongusu> log) : BackgroundService
{
    private static readonly TimeSpan EnUzunBekleme = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan HataBeklemesi = TimeSpan.FromSeconds(1);

    protected override async Task ExecuteAsync(CancellationToken dur)
    {
        _ = uyandirici.BaslatAsync(dur);

        while (!dur.IsCancellationRequested)
        {
            try
            {
                await DonAsync(dur);
            }
            catch (OperationCanceledException) when (dur.IsCancellationRequested)
            {
                return;
            }
            catch (Exception e)
            {
                // Altyapı hatası (bağlantı, çakışma): yarım kalan işlem geri alınmıştır; kilidi bırakıp yeniden başlarız.
                log.LogError(e, "Olay döngüsü düştü, yeniden deneniyor.");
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

    private async Task DonAsync(CancellationToken dur)
    {
        await using var kilit = await yaziciKilidi.AlAsync(dur);      // pg_advisory_lock: dünyada tek yazıcı
        var sonAn = new An(await girdiler.SonIslenenAnAsync(vt, dur));
        while (!dur.IsCancellationRequested)
        {
            var sonraki = await BirAdimAsync(kilit, sonAn, dur);
            if (sonraki is { } an)
            {
                sonAn = an;
                continue;
            }

            // Sırada girdi yok: bildirim gelene ya da sonraki olayın vaktine (en çok bir saniye) kadar bekle.
            var simdi = An.Kimden(saat.GetUtcNow());
            var sonrakiOlay = await girdiler.SonrakiOlayAniAsync(vt, dur);
            var bekle = sonrakiOlay is { } o ? TimeSpan.FromMilliseconds(Math.Clamp(o - simdi.Ms, 5, 1000)) : EnUzunBekleme;
            await uyandirici.BekleAsync(bekle, dur);
        }
    }

    /// <summary>Bir girdiyi işler. Sırada girdi yoksa null, aksi halde yeni son işlenen an.</summary>
    private async Task<An?> BirAdimAsync(KilitTutucu kilit, An sonAn, CancellationToken dur)
    {
        var simdiSaat = An.Kimden(saat.GetUtcNow());
        var simdi = simdiSaat < sonAn ? sonAn : simdiSaat;             // saat geri giderse an geri akmaz

        // İşlem, yazıcı kilidini tutan bağlantıda açılır (çit): kilit düşerse bağlantı ve işlem de düşer, eski işçi yazamaz.
        await using var tx = await kilit.Baglanti.BeginTransactionAsync(dur);
        var girdi = await girdiler.SiradakiAsync(tx, simdi.Ms, dur);   // komut ya da vakti gelen olay; (an, sira_no) en küçüğü
        if (girdi is null)
        {
            await tx.RollbackAsync(dur);
            return null;
        }

        // Kaydırma yalnızca geç görünen KOMUTA uygulanır (mimari 5.1); zamanlı olay her zaman kendi anıyla çözülür.
        var kendiAni = new An(girdi.AnMs);
        if (!girdi.KomutMu && kendiAni < sonAn)
        {
            log.LogWarning("Olay son işlenen andan eski göründü, kendi anıyla işleniyor: {SiraNo} {Tur} an={An} sonAn={SonAn}",
                girdi.SiraNo, girdi.Tur, kendiAni.Ms, sonAn.Ms);
        }

        var an = girdi.KomutMu ? ZamanCizgisi.EtkiAni(kendiAni, sonAn) : kendiAni;
        Girdi cozulen;
        Dunya dunya;
        Sonuc sonuc;
        try
        {
            cozulen = girdi.Coz(an);
            dunya = await koyler.OkuAsync(tx, cozulen.IlgiliKoyler, dur);
            sonuc = Kabile.Kural.Kural.Uygula(dunya, cozulen, icerik);
        }
        catch (Exception e) when (e is not OperationCanceledException and not NpgsqlException)
        {
            await tx.RollbackAsync(dur);
            log.LogError(e, "Zehirli girdi atlandı: {Kaynak} {SiraNo} {Tur}", girdi.Kaynak, girdi.SiraNo, girdi.Tur);
            await depo.ZehirliIsaretleAsync(kilit.Baglanti, girdi, e.Message, dur);
            return sonAn;
        }

        await depo.YazAsync(tx, girdi, an, dunya, sonuc, icerik.Surum, simdi, dur);   // köyler (sürüm+1), olaylar, raporlar, "işlendi", giden kutusu
        await tx.CommitAsync(dur);                                                    // hepsi ya da hiçbiri
        return an < sonAn ? sonAn : an;                                               // son işlenen an geri gitmez
    }
}
