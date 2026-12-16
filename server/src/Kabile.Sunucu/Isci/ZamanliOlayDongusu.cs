using Kabile.Kural;
using Npgsql;

namespace Kabile.Sunucu.Isci;

// Bu kalıp neden var: oyunda zaman, sunucu açık da olsa kapalı da olsa olayların KENDİ anlarının sırasıyla akmalıdır;
// bu döngü komutları ve vakti gelen olayları tek bir zaman çizgisinde, birer birer ve kendi anlarıyla çözer.
// Dünya 256 bölüme ayrılır (ADR-0012): her bölümü aynı anda tek işçi tutar (BolumSahipligi), işçi yalnız sahip olduğu
// bölümlerin girdilerini işler; köy kilidi ve yarış gerekmez. Tek işçi varsa hepsi onundur.
public sealed class ZamanliOlayDongusu(
    NpgsqlDataSource vt,
    TimeSpan dengelemeAraligi,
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

    /// <summary>Sonlandırma sinyalinde açık adımın bitmesi için üst sınır; kapsayıcı bekleme süresi (45 sn) altında kalır.</summary>
    private static readonly TimeSpan BitirmeSuresi = TimeSpan.FromSeconds(25);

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
        await using var sahiplik = await BolumSahipligi.AcAsync(vt, dur, dengelemeAraligi, saat);   // kilit bağlantısı + işçi kilidi
        var sonAnlar = new Dictionary<short, long>();                                                // bölüm başına son işlenen an
        await DengeleAsync(sahiplik, sonAnlar, dur);
        while (!dur.IsCancellationRequested)
        {
            if (sahiplik.DengelemeVakti) await DengeleAsync(sahiplik, sonAnlar, dur);   // yalnız girdiler arasında
            if (await BirAdimAsync(sahiplik, sonAnlar, dur)) continue;

            // Sırada girdi yok: bildirim gelene ya da sonraki olayın vaktine (en çok bir saniye) kadar bekle.
            var simdi = An.Kimden(saat.GetUtcNow());
            var sonrakiOlay = await girdiler.SonrakiOlayAniAsync(vt, dur, sahiplik.SahipDizisi);
            var bekle = sonrakiOlay is { } o ? TimeSpan.FromMilliseconds(Math.Clamp(o - simdi.Ms, 5, 1000)) : EnUzunBekleme;
            await uyandirici.BekleAsync(bekle, dur);
        }
    }

    /// <summary>Bölüm alıp bırakır; alınan bölümün son anı veritabanından okunur, bırakılanınki unutulur.</summary>
    private async Task DengeleAsync(BolumSahipligi sahiplik, Dictionary<short, long> sonAnlar, CancellationToken dur)
    {
        var (alinan, birakilan) = await sahiplik.DengeleAsync(dur);
        foreach (var b in birakilan) sonAnlar.Remove(b);
        var okumaMs = 0.0;
        if (alinan.Length > 0)
        {
            var basla = saat.GetTimestamp();
            var okunan = await girdiler.SonIslenenAnlarAsync(vt, dur, alinan);
            okumaMs = saat.GetElapsedTime(basla).TotalMilliseconds;
            foreach (var b in alinan) sonAnlar[b] = okunan.GetValueOrDefault(b);
        }

        if (alinan.Length > 0 || birakilan.Length > 0)
        {
            // Açılış süresi (yük aracı K10 bu satırı okur): alınan bölümlerin son işlenen anını okumak.
            log.LogInformation("Bölüm sahipliği: +{Alinan} -{Birakilan} (toplam {Toplam}); son işlenen an okuması {OkumaMs:F0} ms",
                alinan.Length, birakilan.Length, sahiplik.Sahip.Count, okumaMs);
        }
    }

    /// <summary>Bir girdiyi işler. Sırada girdi yoksa false.</summary>
    private async Task<bool> BirAdimAsync(BolumSahipligi sahiplik, Dictionary<short, long> sonAnlar, CancellationToken dur)
    {
        if (sahiplik.SahipDizisi.Length == 0) return false;

        // Sorgu süzgeci için en yüksek bilinen an: saat geri giderse vakti gelmiş olay görünmez olmasın.
        var enYuksek = new An(sonAnlar.Count == 0 ? 0 : sonAnlar.Values.Max());
        var simdiSaat = An.Kimden(saat.GetUtcNow());
        var simdi = simdiSaat < enYuksek ? enYuksek : simdiSaat;

        // İşlem, bölüm kilitlerini tutan bağlantıda açılır (çit): kilit düşerse bağlantı ve işlem de düşer, eski işçi yazamaz.
        await using var tx = await sahiplik.Baglanti.BeginTransactionAsync(dur);
        var girdi = await girdiler.SiradakiAsync(tx, simdi.Ms, dur, sahiplik.SahipDizisi);   // (an, kök sıra no, sıra no) en küçüğü
        if (girdi is null)
        {
            await tx.RollbackAsync(dur);
            return false;
        }

        var sonAn = new An(sonAnlar.GetValueOrDefault(girdi.Bolum));                          // bölümün kendi son anı
        // Kaydırma yalnızca geç görünen KOMUTA uygulanır (mimari 5.1); zamanlı olay her zaman kendi anıyla çözülür.
        var kendiAni = new An(girdi.AnMs);
        if (!girdi.KomutMu && kendiAni < sonAn)
        {
            log.LogWarning("Olay son işlenen andan eski göründü, kendi anıyla işleniyor: {SiraNo} {Tur} an={An} sonAn={SonAn}",
                girdi.SiraNo, girdi.Tur, kendiAni.Ms, sonAn.Ms);
        }

        // Kapanış (K9): girdi alındıktan sonra adım sonlandırma sinyaliyle yarıda kesilmez, bitirilir (en çok BitirmeSuresi);
        // sinyalden sonra yeni girdi alınmaz (döngü ve SiradakiAsync yukarıda `dur` ile durur).
        using var bitirmeKaynagi = new CancellationTokenSource(BitirmeSuresi);
        dur = bitirmeKaynagi.Token;

        var an = girdi.KomutMu ? ZamanCizgisi.EtkiAni(kendiAni, sonAn) : kendiAni;
        Girdi cozulen;
        Dunya dunya;
        Sonuc sonuc;
        try
        {
            cozulen = girdi.Coz(an);
            dunya = await koyler.OkuAsync(tx, cozulen.IlgiliKoyler, dur);
            sonuc = Kabile.Kural.Kural.Uygula(dunya, cozulen, icerik);

            // Tek bölüme yazma (K3): girdinin bölümü dışındaki köyü yazan sonuç yazılmaz; başka bölümün köyüne dokunulmaz.
            if (BolumKurali.DisaYazilan(sonuc, girdi.Bolum) is { } disKoy)
            {
                throw new InvalidOperationException($"Sonuç girdinin bölümü ({girdi.Bolum}) dışındaki köyü yazıyor: {disKoy}");
            }
        }
        catch (Exception e) when (e is not OperationCanceledException and not NpgsqlException)
        {
            await tx.RollbackAsync(dur);
            log.LogError(e, "Zehirli girdi atlandı: {Kaynak} {SiraNo} {Tur}", girdi.Kaynak, girdi.SiraNo, girdi.Tur);
            await depo.ZehirliIsaretleAsync(sahiplik.Baglanti, girdi, e.Message, dur);
            return true;
        }

        try
        {
            await depo.YazAsync(tx, girdi, an, dunya, sonuc, icerik.Surum, simdi, dur);   // köyler (sürüm+1), olaylar, raporlar, "işlendi", giden kutusu
            await tx.CommitAsync(dur);                                                    // hepsi ya da hiçbiri
        }
        catch (Exception e) when (KaliciYazmaHatasiMi(e) && ArdisikDusmeSayisi(girdi) >= EnFazlaArdisikDusme)
        {
            // Aynı girdi üst üste düştü ve sunucu her seferinde hata yanıtı verdi: girdide kalıcı bir sorun var.
            // Zehirli say ve döngüyü sürdür; yoksa işçinin bütün bölümleri bu tek girdide takılır ("dünya donmaz").
            try { await tx.RollbackAsync(CancellationToken.None); }
            catch (Exception) { /* işlem zaten sunucuda iptal edilmiş olabilir */ }
            log.LogError(e, "Kalıcı yazma hatası, zehirli girdi atlandı: {Kaynak} {SiraNo} {Tur}", girdi.Kaynak, girdi.SiraNo, girdi.Tur);
            await depo.ZehirliIsaretleAsync(sahiplik.Baglanti, girdi, e.Message, dur);
            _dusenGirdi = null;
            return true;
        }

        _dusenGirdi = null;
        sonAnlar[girdi.Bolum] = Math.Max(sonAn.Ms, an.Ms);                            // bölümün son işlenen anı geri gitmez
        return true;
    }

    /// <summary>Yazma sırasında bir girdi üst üste bu kadar düşerse (sunucu hata yanıtıyla) zehirli sayılır.</summary>
    private const int EnFazlaArdisikDusme = 3;

    private (string Kaynak, long SiraNo)? _dusenGirdi;
    private int _dusmeSayisi;

    /// <summary>Kalıcı sayılabilecek hata: veritabanı hata yanıtı verdi (geçici değil) ya da yazılacak veri üretilemedi.
    /// Bağlantı kopması, iptal ve sürüm çakışması sayılmaz; bunlar yeniden denenir.</summary>
    private static bool KaliciYazmaHatasiMi(Exception e) => e switch
    {
        OperationCanceledException or SurumCakismasiException => false,
        PostgresException pg => !pg.IsTransient,
        NpgsqlException => false,
        _ => true,
    };

    /// <summary>Bu girdinin yazımda art arda düşme sayısını bir artırır ve döner (başka girdiye geçildiyse sıfırdan başlar).</summary>
    private int ArdisikDusmeSayisi(SiradakiGirdi girdi)
    {
        var anahtar = (girdi.Kaynak, girdi.SiraNo);
        _dusmeSayisi = _dusenGirdi == anahtar ? _dusmeSayisi + 1 : 1;
        _dusenGirdi = anahtar;
        return _dusmeSayisi;
    }
}
