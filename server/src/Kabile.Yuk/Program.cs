// Kabile.Yuk: paket istemeyen yük konsolu (tarif bölüm 8). HttpClient ve ClientWebSocket kullanır; veritabanı ve
// docker ölçümlerini şirket klasöründen "docker" komutuyla alır. Sunucuyla aynı makinede koşar, sonuç kötümserdir.
// Kimlik formülü Kabile.Sunucu.Veri.Kimlikler ile aynıdır (tarif bölüm 5); sayılar ve eşikler komut satırından gelir.
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

if (args.Contains("--makine"))
{
    var bilgi = $"## Makine\n\n{await MakineBilgisi()}";
    Directory.CreateDirectory("server/yuk-sonuclari");
    File.AppendAllText($"server/yuk-sonuclari/{DateTime.Now:yyyy-MM-dd}.md", bilgi + Environment.NewLine, Encoding.UTF8);
    Console.WriteLine(bilgi);
    return 0;
}

var ayar = Ayar.Oku(args);
ThreadPool.SetMinThreads(400, 400);
var inv = CultureInfo.InvariantCulture;
using var http = new HttpClient(new SocketsHttpHandler { MaxConnectionsPerServer = 2000 }) { Timeout = TimeSpan.FromSeconds(30) };

var rapor = new StringBuilder();
var okumaGecikme = new Olcum();
var e2eGecikme = new Olcum();
var surekli = new KomutOlcumu();
var tepe = new KomutOlcumu();
var ayniAn = new KomutOlcumu();
var sayac = new Sayac();
var bitti = new CancellationTokenSource();
var genel = Stopwatch.StartNew();
var dockerOrnekleri = new ConcurrentBag<(string Ad, double Cpu, double BellekMiB, double T)>();
var beklemeOrnekleri = new ConcurrentBag<(double T, string Anahtar, long Sayi)>();
var bekleyenSeri = new ConcurrentQueue<(double T, long Bekleyen)>();
long skewMs = 0;
var rnd = new Random(20261216);
var kaydet = false;

// 1) Saat farkı: sunucu "şimdi"sini PostgreSQL'in saatinden verir (/koy gorunum.an); yerel saatle farkı bir kez ölçülür.
var farklar = new List<long>();
for (var i = 0; i < 5; i++)
{
    var t0 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    using var r = await Oku(1);
    var t1 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    var pg = JsonDocument.Parse(await r.Content.ReadAsStringAsync()).RootElement.GetProperty("gorunum").GetProperty("an").GetInt64();
    farklar.Add(pg - (t0 + t1) / 2);
}

farklar.Sort();
skewMs = farklar[farklar.Count / 2];

// 2) WebSocket bağlantıları
var soketler = new List<ClientWebSocket>();
var baglantiKapisi = new SemaphoreSlim(50);
var baglananlar = 0;
await Task.WhenAll(Enumerable.Range(1, ayar.Oyuncu).Select(async i =>
{
    await baglantiKapisi.WaitAsync();
    try
    {
        var ws = new ClientWebSocket();
        using var iptal = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await ws.ConnectAsync(new Uri($"{ayar.Gecit}/ws?oyuncu={OyuncuKimligi(i)}"), iptal.Token);
        lock (soketler) soketler.Add(ws);
        Interlocked.Increment(ref baglananlar);
        _ = Dinle(ws, i);
    }
    catch (Exception)
    {
        Interlocked.Increment(ref sayac.BaglantiHatasi);
    }
    finally
    {
        baglantiKapisi.Release();
    }
}));
Console.WriteLine($"Bağlanan: {baglananlar}/{ayar.Oyuncu}, hata: {sayac.BaglantiHatasi}");

var skewMin = skewMs;
var skewMax = skewMs;
_ = SaatFarkiIzle();
_ = DockerOrnekle();
if (ayar.Yakalama) _ = BekleyenIzle();

// 3) Isınma (ölçülmez), sonra ölçülen aşamalar
Console.WriteLine($"Isınma {ayar.Isinma} sn");
await Gonderim(ayar.KomutHizi, ayar.Isinma, null);
kaydet = true;
if (ayar.Rampa is not null) return await RampaKos();
var baslangicPg = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + skewMs) / 1000.0;
var ana = Stopwatch.StartNew();
Console.WriteLine($"Sürekli aşama {ayar.Sure} sn @ {ayar.KomutHizi}/sn");
await Gonderim(ayar.KomutHizi, ayar.Sure, surekli);
if (!ayar.Yakalama)
{
    Console.WriteLine($"Tepe aşaması 60 sn @ {ayar.TepeHizi}/sn");
    await Gonderim(ayar.TepeHizi, 60, tepe);
}

// 4) Aynı an yığını (yakalamada yok)
string ayniAnOzet = "ölçülmedi (bu koşuda istenmedi)";
if (!ayar.Yakalama && ayar.AyniAn > 0)
{
    await SusmayiBekle(60);
    var yigin = Math.Min(ayar.AyniAn, ayar.Oyuncu);
    var pgOnce = (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + skewMs) / 1000.0;
    var kapi = new TaskCompletionSource();
    var baslangiclar = new ConcurrentBag<long>();
    var gonderimler = Enumerable.Range(1, yigin).Select(p => Task.Run(async () =>
    {
        await kapi.Task;
        baslangiclar.Add(Stopwatch.GetTimestamp());
        var h = ayar.HedefKoy > 0 ? ayar.HedefKoy : (p % 50) + 1;
        if (h == p) h = h % 50 + 1;   // kendine saldırı olmaz; tek köy hedefiyse yalnız o oyuncu başka köye gider
        await KomutGonder(p, "ordu-gonder", new { koy = KoyKimligi(p), hedefKoy = KoyKimligi(h), birlik = "birlik-a", sayi = 1 }, ayniAn);
    })).ToArray();
    await Task.Delay(500);
    kapi.SetResult();
    await Task.WhenAll(gonderimler);
    var yayilmaMs = (baslangiclar.Max() - baslangiclar.Min()) * 1000.0 / Stopwatch.Frequency;
    var erime = await EritmeSuresi(pgOnce, 120);
    ayniAnOzet = $"gönderilen {yigin}, gönderimlerin yayılma süresi {yayilmaMs:F0} ms, kabul edilen {ayniAn.Kabul}; {erime}";
}

// 5) Yakalama: boşalmayı bekle
string yakalamaOzet = "ölçülmedi (bu koşuda istenmedi)";
if (ayar.Yakalama)
{
    await SusmayiBekle(240);
    yakalamaOzet = YakalamaOzeti();
}
else
{
    await SusmayiBekle(30);
}

await Task.Delay(2000);
bitti.Cancel();
var toplamSn = ana.Elapsed.TotalSeconds;

// 6) İşçi payı (tarif bölüm 9'daki SQL, yalnızca bu koşunun olayları)
var isciPayi = await Psql(
    $"SELECT percentile_cont(ARRAY[0.5,0.95,0.99]) WITHIN GROUP (ORDER BY extract(epoch FROM islendi_ani - an)) FROM olay WHERE islendi_ani IS NOT NULL AND an >= to_timestamp({baslangicPg.ToString("F3", inv)})");
var olaySayisi = await Psql($"SELECT count(*) FROM olay WHERE islendi_ani IS NOT NULL AND an >= to_timestamp({baslangicPg.ToString("F3", inv)})");

// 7) Rapor
var ad = (ayar.Yakalama ? "Yakalama ölçümü (işçi 2 dk kapalı)" : $"Ana koşu ({ayar.Oyuncu} bağlantı)") + (ayar.Isci is null ? "" : $", {ayar.Isci} işçi");
rapor.AppendLine($"## {ad}");
rapor.AppendLine();
rapor.AppendLine($"Komut: `dotnet run --project server/src/Kabile.Yuk -c Release -- {string.Join(' ', args)}`");
rapor.AppendLine($"Bitiş: {DateTime.Now:yyyy-MM-dd HH:mm:ss}; ölçülen süre {toplamSn:F0} sn (ısınma {ayar.Isinma} sn hariç); bağlanan WebSocket {baglananlar}/{ayar.Oyuncu}; yerel saat ile PostgreSQL saati farkı koşu boyunca {skewMin}..{skewMax} ms (2 sn'de bir yeniden ölçüldü; uçtan uca ölçüde anlık değerle düzeltildi; fark birkaç yüz ms oynuyorsa uçtan uca sayı o kadar güvenilmezdir).");
rapor.AppendLine();
rapor.AppendLine("| Ölçü | Ölçülen | Öneri eşik (Patron onaylamadı; yalnızca karşılaştırma) |");
rapor.AppendLine("| --- | --- | --- |");
rapor.AppendLine($"| Komut gecikmesi, sürekli aşama p50/p95/p99 (ms) | {surekli.Gecikme.Ozet()} (n={surekli.Gecikme.N}) | p95 < 500 ms |");
rapor.AppendLine($"| Komut gecikmesi, tepe aşaması p50/p95/p99 (ms) | {(ayar.Yakalama ? "ölçülmedi (yakalama koşusunda tepe yok)" : tepe.Gecikme.Ozet() + " (n=" + tepe.Gecikme.N + ")")} | p95 < 500 ms |");
rapor.AppendLine($"| 202 oranı (sürekli / tepe) | {surekli.Oran202()} / {(ayar.Yakalama ? "ölçülmedi" : tepe.Oran202())} | yok |");
rapor.AppendLine($"| Komut kabul oranı (kural reddi hata değildir) | {surekli.OranKabul()} | yok |");
rapor.AppendLine($"| Okuma gecikmesi p50/p95/p99 (ms), bildirim sonrası GET /koy | {okumaGecikme.Ozet()} (n={okumaGecikme.N}) | yok |");
rapor.AppendLine($"| Olay gecikmesi, uçtan uca (olay anı → WebSocket varışı) p50/p95/p99 (ms) | {e2eGecikme.Ozet()} (n={e2eGecikme.N}) | p95 < 2000 ms |");
rapor.AppendLine($"| Olay gecikmesi, işçi payı (`islendi_ani − an`) p50/p95/p99 (sn) | {SqlDizi(isciPayi)} (n={olaySayisi}) | yok |");
var toplamIstek = surekli.Toplam + tepe.Toplam + ayniAn.Toplam + okumaGecikme.N + ayar.Oyuncu;
var hataSayisi = sayac.Http5xx + sayac.ZamanAsimi + sayac.Diger + sayac.WsKopma + sayac.OkumaHatasi + sayac.BaglantiHatasi;
rapor.AppendLine($"| Hata oranı | {hataSayisi}/{toplamIstek} = {(toplamIstek == 0 ? 0 : 100.0 * hataSayisi / toplamIstek):F3} % | < %0,1 |");
rapor.AppendLine($"| Hata dökümü | 5xx {sayac.Http5xx}; 10 sn zaman aşımı {sayac.ZamanAsimi}; diğer istek hatası {sayac.Diger}; okuma hatası {sayac.OkumaHatasi}; beklenmedik WebSocket kopması {sayac.WsKopma}; WebSocket bağlantı hatası {sayac.BaglantiHatasi} | yok |");
rapor.AppendLine($"| Aynı an yığınının erime süresi | {ayniAnOzet} | 500'lük yığın 10 sn içinde erir |");
rapor.AppendLine($"| Yakalamanın erime süresi | {yakalamaOzet} | yok |");
rapor.AppendLine();
rapor.AppendLine("Servis başına bellek ve CPU (`docker stats --no-stream`, 15 sn'de bir; en yüksek / ortalama):");
rapor.AppendLine();
rapor.AppendLine("| Servis | Bellek en yüksek (MiB) | Bellek ort. (MiB) | CPU en yüksek (%) | CPU ort. (%) | Örnek |");
rapor.AppendLine("| --- | --- | --- | --- | --- | --- |");
foreach (var g in dockerOrnekleri.GroupBy(o => o.Ad).OrderBy(g => g.Key))
{
    rapor.AppendLine($"| {g.Key} | {g.Max(o => o.BellekMiB):F0} | {g.Average(o => o.BellekMiB):F0} | {g.Max(o => o.Cpu):F0} | {g.Average(o => o.Cpu):F0} | {g.Count()} |");
}

if (!dockerOrnekleri.Any()) rapor.AppendLine("| ölçülmedi | | | | | 0 |");
rapor.AppendLine();
Directory.CreateDirectory("server/yuk-sonuclari");
var raporYolu = Array.IndexOf(args, "--rapor-dosya");
var dosya = raporYolu >= 0 && raporYolu + 1 < args.Length
    ? args[raporYolu + 1]
    : $"server/yuk-sonuclari/{DateTime.Now:yyyy-MM-dd}.md";
File.AppendAllText(dosya, rapor.ToString() + Environment.NewLine, Encoding.UTF8);
Console.WriteLine(rapor.ToString());
Console.WriteLine($"Rapor eklendi: {dosya}");

foreach (var ws in soketler)
{
    try { ws.Abort(); } catch (Exception) { /* kapanış */ }
}

return 0;

// ---------------- yerel işlevler ----------------

// Rampa profili (tarif K10): adım adım artan komut hızı. Her adımın sonucu koşudan sonra PostgreSQL'den okunur
// (tek saat: `islendi_ani - kabul_ani`); adım sınırları PostgreSQL saatine bir kez bağlanan yerel kronometreyle çizilir.
async Task<int> RampaKos()
{
    _ = BeklemeIzle();
    var s0 = genel.Elapsed.TotalSeconds;
    var pgS = double.Parse(await Psql("SELECT extract(epoch FROM clock_timestamp())"), inv);
    var s1 = genel.Elapsed.TotalSeconds;
    double PgAni(double t) => pgS + (t - (s0 + s1) / 2);

    var adimlar = new List<(double Hiz, double T0, double T1, KomutOlcumu Olcum, (long Toplam, long Bolum, long EnBuyuk) Birikim, bool Buyudu)>();
    var onceki = await BirikimOku();
    var ardisik = 0;
    var erken = false;
    foreach (var hiz in ayar.Rampa!)
    {
        var olcum = new KomutOlcumu();
        var t0 = genel.Elapsed.TotalSeconds;
        Console.WriteLine($"Rampa adımı {hiz}/sn, {ayar.AdimSure} sn");
        await Gonderim(hiz, ayar.AdimSure, olcum, bekle: false);
        var t1 = genel.Elapsed.TotalSeconds;
        var birikim = await BirikimOku();
        var buyudu = birikim.Toplam - onceki.Toplam > hiz;   // adımda bir saniyelik girdiden fazla büyüdü
        ardisik = buyudu ? ardisik + 1 : 0;
        adimlar.Add((hiz, t0, t1, olcum, birikim, buyudu));
        onceki = birikim;
        if (ardisik >= 3)
        {
            erken = true;
            break;
        }
    }

    var yukBitis = genel.Elapsed.TotalSeconds;
    await SusmayiBekle(20);
    await Task.Delay(1500);
    var kalan = await Psql("SELECT (SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NULL) + (SELECT count(*) FROM olay WHERE islendi_ani IS NULL)");
    bitti.Cancel();

    var calisan = (await Calistir("docker", "compose", "-f", "server/docker-compose.yml", "ps", "--status", "running", "-q", "isci"))
        .Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
    var r = new StringBuilder();
    r.AppendLine($"## Rampa koşusu, {ayar.Isci ?? "?"} işçi etiketi ({calisan} işçi kapsayıcısı çalışıyor{(ayar.Isci is { } e && e != calisan.ToString(inv) ? "; ETİKET UYUŞMUYOR" : "")})");
    r.AppendLine();
    r.AppendLine($"Komut: `dotnet run --project server/src/Kabile.Yuk -c Release -- {string.Join(' ', args)}`");
    r.AppendLine($"Bitiş: {DateTime.Now:yyyy-MM-dd HH:mm:ss}; yük süresi {yukBitis - s0:F0} sn (ısınma {ayar.Isinma} sn dahil değil; bağlanan WebSocket {baglananlar}/{ayar.Oyuncu}); adım {ayar.AdimSure} sn; {(erken ? "birikim üç adım üst üste büyüdüğü için koşu erken bitti" : "bütün adımlar koşuldu")}; yük bitiminden sonra boşalma beklemesi sonunda işlenmemiş girdi: {kalan.Trim()}. Bildirim sonrası okuma {(ayar.OkumaYok ? "yapılmadı (--okuma-yok)" : "yapıldı")}.");
    r.AppendLine();
    r.AppendLine("Adım ölçüleri (kabulden uygulamaya = `gelen_kutusu.islendi_ani − kabul_ani`, adımda kabul edilen komutlar; işlenmemiş kalan komut ölçüm anındaki yaşıyla sayılır, yani alt sınırdır). \"İşlenen girdi/sn\" adım penceresinde işlenen komut + olay sayısıdır. Birikim = işlenmemiş komut + vakti gelmiş olay (adım başı → sonu). Büyüdü = adım içinde birikim, o adımın komut hızından (bir sn'lik komut) fazla arttı.");
    r.AppendLine();
    r.AppendLine("| Komut/sn | İşlenen girdi/sn | Birikim (başı→sonu) | Büyüdü | Kabulden uygulamaya p50 / p95 / p99 (sn) | Adımda kabul edilen komut | Hâlâ işlenmemiş | 202 oranı (istemci) | 5xx / zaman aşımı / diğer |");
    r.AppendLine("| --- | --- | --- | --- | --- | --- | --- | --- | --- |");
    var oncekiBirikim = 0L;
    var kapasite = new List<(double Hiz, double Islenen)>();
    var kaynakSatirlari = new List<string>();
    var ilkBirikim = true;
    foreach (var a in adimlar)
    {
        var p = $"to_timestamp({PgAni(a.T0).ToString("F3", inv)})";
        var q = $"to_timestamp({PgAni(a.T1).ToString("F3", inv)})";
        const string Sure = "extract(epoch FROM coalesce(islendi_ani, clock_timestamp()) - kabul_ani)";
        var s = await Psql(
            $"SELECT ((SELECT count(*) FROM gelen_kutusu WHERE islendi_ani >= {p} AND islendi_ani < {q}) + (SELECT count(*) FROM olay WHERE islendi_ani >= {p} AND islendi_ani < {q})) || '|' || count(*) || '|' || count(*) FILTER (WHERE islendi_ani IS NULL) || '|' || coalesce(percentile_cont(0.5) WITHIN GROUP (ORDER BY {Sure}),-1) || '|' || coalesce(percentile_cont(0.95) WITHIN GROUP (ORDER BY {Sure}),-1) || '|' || coalesce(percentile_cont(0.99) WITHIN GROUP (ORDER BY {Sure}),-1) FROM gelen_kutusu WHERE kabul_ani >= {p} AND kabul_ani < {q}");
        var b = s.Trim().Split('|');
        var sn = a.T1 - a.T0;
        var islenen = double.Parse(b[0], inv) / sn;
        var p95 = double.Parse(b[4], inv);
        var basi = ilkBirikim ? 0 : oncekiBirikim;
        ilkBirikim = false;
        oncekiBirikim = a.Birikim.Toplam;
        r.AppendLine($"| {a.Hiz:F0} | {islenen:F0} | {basi} → {a.Birikim.Toplam} | {(a.Buyudu ? "evet" : "hayır")} | {Cift(b[3])} / {Cift(b[4])} / {Cift(b[5])} | {b[1]} | {b[2]} | {a.Olcum.Oran202()} | {a.Olcum.Hata5xx} / {a.Olcum.ZamanAsimi} / {a.Olcum.DigerHata} |");
        if (!a.Buyudu && p95 >= 0 && p95 < 2) kapasite.Add((a.Hiz, islenen));

        // Kaynak ve bekleme: bu adımın penceresine düşen örnekler.
        var pencere = dockerOrnekleri.Where(o => o.T >= a.T0 && o.T < a.T1).ToList();
        string Cpu(string anahtar)
        {
            var tikler = pencere.Where(o => o.Ad.Contains(anahtar, StringComparison.Ordinal)).GroupBy(o => o.T).Select(g => g.Sum(o => o.Cpu)).ToList();
            return tikler.Count == 0 ? "ölçülmedi" : $"{tikler.Average():F0} / {tikler.Max():F0}";
        }

        var isciOrnek = pencere.Where(o => o.Ad.Contains("-isci-", StringComparison.Ordinal)).GroupBy(o => o.T).Select(g => g.Average(o => o.Cpu)).ToList();
        var bek = beklemeOrnekleri.Where(o => o.T >= a.T0 && o.T < a.T1).GroupBy(o => o.Anahtar).Select(g => (Ad: g.Key, N: g.Sum(o => o.Sayi))).OrderByDescending(x => x.N).ToList();
        var bekToplam = bek.Sum(x => x.N);
        var bekOzet = bekToplam == 0 ? "ölçülmedi" : string.Join("; ", bek.Take(4).Select(x => $"{x.Ad} {100.0 * x.N / bekToplam:F0} %"));
        kaynakSatirlari.Add($"| {a.Hiz:F0} | {Cpu("-isci-")} | {(isciOrnek.Count == 0 ? "ölçülmedi" : $"{isciOrnek.Average():F0}")} | {Cpu("-postgres-")} | {Cpu("-api-")} | {Cpu("-gecit-")} | {Cpu("-rabbitmq-")} | {bekOzet} (n={bekToplam}) | {a.Birikim.Bolum} bölümde birikim, en büyük bölüm {a.Birikim.EnBuyuk} |");
    }

    r.AppendLine();
    r.AppendLine("Kaynak ve bekleme kanıtı (CPU: `docker stats`, 2 sn'de bir örnek, 100 = bir çekirdek, \"ortalama / en yüksek\"; işçi toplamı bütün işçi kapsayıcılarının toplamıdır; PostgreSQL bekleme: `pg_stat_activity`, boşta olmayan istemci bağlantıları, \"durum/bekleme olayı\" payı):");
    r.AppendLine();
    r.AppendLine("| Komut/sn | İşçi toplam CPU | İşçi başına CPU ort. | PostgreSQL CPU | api CPU | gecit CPU | rabbitmq CPU | PostgreSQL bekleme olayları (ilk 4) | Birikimin bölümlere dağılımı (adım sonu) |");
    r.AppendLine("| --- | --- | --- | --- | --- | --- | --- | --- | --- |");
    foreach (var k in kaynakSatirlari) r.AppendLine(k);
    r.AppendLine();
    r.AppendLine(kapasite.Count == 0
        ? "Kapasite K(N): ölçülemedi; hiçbir adımda birikim büyümeden ve p95 < 2 sn kalınmadı."
        : $"Kapasite K({ayar.Isci ?? "?"}): {kapasite.MaxBy(x => x.Hiz).Islenen:F0} girdi/sn (birikimin büyümediği ve p95 < 2 sn olan en yüksek adım: {kapasite.MaxBy(x => x.Hiz).Hiz:F0} komut/sn).");
    r.AppendLine();
    r.AppendLine(await MakineBilgisi());
    Directory.CreateDirectory("server/yuk-sonuclari");
    var yol = Array.IndexOf(args, "--rapor-dosya");
    var hedef = yol >= 0 && yol + 1 < args.Length ? args[yol + 1] : $"server/yuk-sonuclari/{DateTime.Now:yyyy-MM-dd}.md";
    File.AppendAllText(hedef, r + Environment.NewLine, Encoding.UTF8);
    Console.WriteLine(r.ToString());
    Console.WriteLine($"Rapor eklendi: {hedef}");
    foreach (var ws in soketler)
    {
        try { ws.Abort(); } catch (Exception) { /* kapanış */ }
    }

    return 0;
}

async Task<(long Toplam, long Bolum, long EnBuyuk)> BirikimOku()
{
    var s = await Psql("SELECT coalesce(sum(c),0) || '|' || count(*) || '|' || coalesce(max(c),0) FROM (SELECT bolum, count(*) c FROM (SELECT bolum FROM gelen_kutusu WHERE islendi_ani IS NULL UNION ALL SELECT bolum FROM olay WHERE islendi_ani IS NULL AND an <= now()) x GROUP BY bolum) y");
    var b = s.Trim().Split('|');
    return b.Length == 3 ? (long.Parse(b[0], inv), long.Parse(b[1], inv), long.Parse(b[2], inv)) : (0, 0, 0);
}

static string OyuncuKimligi(int i) => $"00000000-0000-0000-0000-{i:X12}";

static string KoyKimligi(int i) => $"00000000-0000-0000-0001-{i:X12}";

Task<HttpResponseMessage> Oku(int oyuncu)
{
    var istek = new HttpRequestMessage(HttpMethod.Get, $"{ayar.Api}/koy/{KoyKimligi(oyuncu)}");
    istek.Headers.Add("X-Oyuncu", OyuncuKimligi(oyuncu));
    return http.SendAsync(istek);
}

async Task Dinle(ClientWebSocket ws, int oyuncu)
{
    var tampon = new byte[8192];
    try
    {
        while (!bitti.IsCancellationRequested)
        {
            using var ms = new MemoryStream();
            WebSocketReceiveResult sonuc;
            do
            {
                sonuc = await ws.ReceiveAsync(tampon, bitti.Token);
                if (sonuc.MessageType == WebSocketMessageType.Close)
                {
                    Interlocked.Increment(ref sayac.WsKopma);
                    return;
                }

                ms.Write(tampon, 0, sonuc.Count);
            }
            while (!sonuc.EndOfMessage);

            var varis = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + skewMs;
            long olayAni;
            try
            {
                olayAni = JsonDocument.Parse(ms.ToArray()).RootElement.GetProperty("olayAni").GetInt64();
            }
            catch (Exception)
            {
                continue;
            }

            if (kaydet) e2eGecikme.Ekle(varis - olayAni);
            if (!ayar.OkumaYok) _ = KoyuOku(oyuncu);
        }
    }
    catch (OperationCanceledException) when (bitti.IsCancellationRequested)
    {
    }
    catch (Exception)
    {
        if (!bitti.IsCancellationRequested) Interlocked.Increment(ref sayac.WsKopma);
    }
}

async Task KoyuOku(int oyuncu)
{
    var sw = Stopwatch.StartNew();
    try
    {
        using var iptal = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var istek = new HttpRequestMessage(HttpMethod.Get, $"{ayar.Api}/koy/{KoyKimligi(oyuncu)}");
        istek.Headers.Add("X-Oyuncu", OyuncuKimligi(oyuncu));
        using var yanit = await http.SendAsync(istek, iptal.Token);
        await yanit.Content.ReadAsStringAsync(iptal.Token);
        sw.Stop();
        if ((int)yanit.StatusCode >= 500) Interlocked.Increment(ref sayac.OkumaHatasi);
        else if (kaydet) okumaGecikme.Ekle(sw.Elapsed.TotalMilliseconds);
    }
    catch (Exception)
    {
        Interlocked.Increment(ref sayac.OkumaHatasi);
    }
}

async Task Gonderim(double hiz, int saniye, KomutOlcumu? olcum, bool bekle = true)
{
    var sw = Stopwatch.StartNew();
    long gonderilen = 0;
    var gorevler = new List<Task>();
    while (sw.Elapsed.TotalSeconds < saniye)
    {
        var hedef = (long)(sw.Elapsed.TotalSeconds * hiz);
        while (gonderilen < hedef)
        {
            gonderilen++;
            var p = rnd.Next(1, ayar.Oyuncu + 1);
            if (rnd.NextDouble() < 0.7)
            {
                gorevler.Add(KomutGonder(p, "yapi-ekle", new { koy = KoyKimligi(p), yapi = "yapi-a" }, olcum));
            }
            else
            {
                // 50 hedef köy; --hedef-aralik K ile hedefler K'şer aralıklı seçilir (1, 1+K, ...). Tohumlanan kimlikler ardışık
                // olduğundan bölüm baytı da ardışıktır: K=1'de 50 hedef bölüm 1..50'ye yığılır, K=20'de 256 bölüme yayılır.
                var h = 1 + (rnd.Next(1, 51) - 1) * ayar.HedefAralik;
                if (h == p) h = h + ayar.HedefAralik > ayar.Oyuncu ? 1 : h + ayar.HedefAralik;
                gorevler.Add(KomutGonder(p, "ordu-gonder", new { koy = KoyKimligi(p), hedefKoy = KoyKimligi(h), birlik = "birlik-a", sayi = 1 }, olcum));
            }
        }

        gorevler.RemoveAll(g => g.IsCompleted);
        await Task.Delay(5);
    }

    // Rampada adım sınırı zamandır: bitmemiş istekler beklenmez, sonraki adım başlar (kendi adımının ölçümüne yazarlar).
    if (bekle) await Task.WhenAll(gorevler);
}

async Task KomutGonder(int oyuncu, string tur, object govde, KomutOlcumu? olcum)
{
    var sw = Stopwatch.StartNew();
    try
    {
        using var iptal = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{ayar.Api}/komut")
        {
            Content = JsonContent.Create(new { istekKimligi = Guid.NewGuid(), tur, govde }),
        };
        istek.Headers.Add("X-Oyuncu", OyuncuKimligi(oyuncu));
        using var yanit = await http.SendAsync(istek, iptal.Token);
        var metin = await yanit.Content.ReadAsStringAsync(iptal.Token);
        sw.Stop();
        if (olcum is null || !kaydet) return;
        var kod = (int)yanit.StatusCode;
        olcum.Gecikme.Ekle(sw.Elapsed.TotalMilliseconds);
        Interlocked.Increment(ref olcum.Toplam);
        if (kod == 202) Interlocked.Increment(ref olcum.Iki02);
        else if (kod >= 500) { Interlocked.Increment(ref sayac.Http5xx); Interlocked.Increment(ref olcum.Hata5xx); }
        else if (kod != 200) { Interlocked.Increment(ref sayac.Diger); Interlocked.Increment(ref olcum.DigerHata); }
        else if (metin.Contains("\"kabul\":true", StringComparison.Ordinal)) Interlocked.Increment(ref olcum.Kabul);
    }
    catch (OperationCanceledException)
    {
        if (olcum is not null && kaydet)
        {
            Interlocked.Increment(ref olcum.Toplam);
            Interlocked.Increment(ref olcum.ZamanAsimi);
            Interlocked.Increment(ref sayac.ZamanAsimi);
        }
    }
    catch (Exception)
    {
        if (olcum is not null && kaydet)
        {
            Interlocked.Increment(ref olcum.Toplam);
            Interlocked.Increment(ref olcum.DigerHata);
            Interlocked.Increment(ref sayac.Diger);
        }
    }
}

static async Task<string> Calistir(string dosyaAdi, params string[] argumanlar)
{
    var psi = new ProcessStartInfo(dosyaAdi) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
    foreach (var a in argumanlar) psi.ArgumentList.Add(a);
    using var p = Process.Start(psi) ?? throw new InvalidOperationException($"{dosyaAdi} başlamadı.");
    var cikti = p.StandardOutput.ReadToEndAsync();
    var hata = p.StandardError.ReadToEndAsync();
    await p.WaitForExitAsync();
    await hata;
    return (await cikti).Trim();
}

static Task<string> Psql(string sql) =>
    Calistir("docker", "compose", "-f", "server/docker-compose.yml", "exec", "-T", "postgres", "psql", "-U", "kabile", "-d", "kabile", "-t", "-A", "-c", sql);

static string SqlDizi(string s)
{
    var parcalar = s.Trim('{', '}', ' ', '\n', '\r').Split(',', StringSplitOptions.RemoveEmptyEntries);
    return parcalar.Length == 3 ? string.Join(" / ", parcalar.Select(x => double.Parse(x, CultureInfo.InvariantCulture).ToString("F3", CultureInfo.InvariantCulture))) : "ölçülmedi";
}

// Docker Desktop sanal makinesinin saati ana makineden kayabilir: fark koşu boyunca 2 sn'de bir yeniden ölçülür.
async Task SaatFarkiIzle()
{
    while (!bitti.IsCancellationRequested)
    {
        try
        {
            var t0 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            using var r = await Oku(1);
            var t1 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var pg = JsonDocument.Parse(await r.Content.ReadAsStringAsync()).RootElement.GetProperty("gorunum").GetProperty("an").GetInt64();
            skewMs = pg - (t0 + t1) / 2;
            skewMin = Math.Min(skewMin, skewMs);
            skewMax = Math.Max(skewMax, skewMs);
        }
        catch (Exception)
        {
        }

        try { await Task.Delay(2000, bitti.Token); } catch (OperationCanceledException) { return; }
    }
}

async Task DockerOrnekle()
{
    while (!bitti.IsCancellationRequested)
    {
        try
        {
            var cikti = await Calistir("docker", "stats", "--no-stream", "--format", "{{.Name}}|{{.CPUPerc}}|{{.MemUsage}}");
            var tik = genel.Elapsed.TotalSeconds;
            foreach (var satir in cikti.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var b = satir.Trim().Split('|');
                if (b.Length < 3) continue;
                var cpu = double.Parse(b[1].TrimEnd('%'), CultureInfo.InvariantCulture);
                var bellek = b[2].Split('/')[0].Trim();
                var mib = bellek.EndsWith("GiB", StringComparison.Ordinal) ? double.Parse(bellek[..^3], CultureInfo.InvariantCulture) * 1024
                    : bellek.EndsWith("MiB", StringComparison.Ordinal) ? double.Parse(bellek[..^3], CultureInfo.InvariantCulture)
                    : bellek.EndsWith("KiB", StringComparison.Ordinal) ? double.Parse(bellek[..^3], CultureInfo.InvariantCulture) / 1024
                    : 0;
                dockerOrnekleri.Add((b[0], cpu, mib, tik));
            }
        }
        catch (Exception)
        {
            // örnek alınamadı: atlanır, tahminle doldurulmaz
        }

        try { await Task.Delay(ayar.Rampa is null ? 15000 : 2000, bitti.Token); } catch (OperationCanceledException) { return; }
    }
}

// Rampa koşusunda PostgreSQL bekleme olayları saniyede bir örneklenir (pg_stat_activity, boşta olmayan istemci bağlantıları).
async Task BeklemeIzle()
{
    while (!bitti.IsCancellationRequested)
    {
        try
        {
            var s = await Psql(
                "SELECT k || '|' || count(*) FROM (SELECT coalesce(state,'?') || '/' || coalesce(wait_event_type || ':' || wait_event, 'bekleme yok') AS k FROM pg_stat_activity WHERE datname = 'kabile' AND backend_type = 'client backend' AND pid <> pg_backend_pid() AND state <> 'idle') x GROUP BY k");
            var t = genel.Elapsed.TotalSeconds;
            foreach (var satir in s.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var b = satir.Trim().Split('|');
                if (b.Length == 2 && long.TryParse(b[1], out var n)) beklemeOrnekleri.Add((t, b[0], n));
            }
        }
        catch (Exception)
        {
        }

        try { await Task.Delay(300, bitti.Token); } catch (OperationCanceledException) { return; }
    }
}

async Task<string> MakineBilgisi()
{
    var gc = GC.GetGCMemoryInfo();
    return $"Ana makine: {Environment.ProcessorCount} mantıksal çekirdek, {gc.TotalAvailableMemoryBytes / (1024.0 * 1024 * 1024):F1} GiB bellek (.NET'in gördüğü); işletim sistemi {System.Runtime.InteropServices.RuntimeInformation.OSDescription}.\n"
        + $"Docker (kapsayıcıların koştuğu sanal makine): {await Calistir("docker", "info", "--format", "{{.NCPU}} çekirdek, {{.MemTotal}} bayt bellek")}.\nYuk, API, işçi, geçit, PostgreSQL ve RabbitMQ aynı makinede koştu.\n";
}

async Task BekleyenIzle()
{
    var sw = Stopwatch.StartNew();
    while (!bitti.IsCancellationRequested)
    {
        try
        {
            var s = await Psql("SELECT (SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NULL) + (SELECT count(*) FROM olay WHERE islendi_ani IS NULL AND an <= now())");
            if (long.TryParse(s, out var n)) bekleyenSeri.Enqueue((sw.Elapsed.TotalSeconds, n));
        }
        catch (Exception)
        {
        }

        try { await Task.Delay(500, bitti.Token); } catch (OperationCanceledException) { return; }
    }
}

async Task SusmayiBekle(int enFazlaSn)
{
    var sw = Stopwatch.StartNew();
    var sifir = 0;
    while (sw.Elapsed.TotalSeconds < enFazlaSn)
    {
        // Vakti henüz gelmemiş olaylar da bekleyen sayılır (varış olayları yığın gönderiminden 3 sn sonra doğar).
        var s = await Psql("SELECT (SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NULL) + (SELECT count(*) FROM olay WHERE islendi_ani IS NULL)");
        sifir = long.TryParse(s, out var n) && n == 0 ? sifir + 1 : 0;
        if (sifir >= 2) return;
        await Task.Delay(1000);
    }
}

async Task<string> EritmeSuresi(double pgOnce, int enFazlaSn)
{
    await SusmayiBekle(enFazlaSn);
    var s = await Psql(
        $"SELECT count(*) || '|' || extract(epoch FROM max(an) - min(an)) || '|' || extract(epoch FROM max(islendi_ani) - min(an)) || '|' || count(*) FILTER (WHERE islendi_ani IS NULL) FROM olay WHERE an >= to_timestamp({pgOnce.ToString("F3", CultureInfo.InvariantCulture)})");
    var b = s.Split('|');
    if (b.Length < 4 || b[0] == "0") return "ölçülmedi (yığından olay doğmadı)";
    return $"doğan olay {b[0]}, olay anlarının yayılması {Cift(b[1])} sn, ilk olay anından son işlenmeye {Cift(b[2])} sn (işlenmemiş kalan {b[3]})";
}

static string Cift(string s) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d.ToString("F2", CultureInfo.InvariantCulture) : "ölçülmedi";

string YakalamaOzeti()
{
    var seri = bekleyenSeri.OrderBy(x => x.T).ToList();
    if (seri.Count == 0) return "ölçülmedi (bekleyen sayısı okunamadı)";
    var tepeNokta = seri.MaxBy(x => x.Bekleyen);
    var bos = seri.Where(x => x.T >= tepeNokta.T && x.Bekleyen == 0).Cast<(double T, long Bekleyen)?>().FirstOrDefault();
    var ozet = string.Join(", ", seri.Where((_, i) => i % 20 == 0).Select(x => $"{x.T:F0}s:{x.Bekleyen}"));
    var erime = bos is { } b ? $"{b.T - tepeNokta.T:F1} sn (tepe {tepeNokta.Bekleyen} bekleyen girdi, t={tepeNokta.T:F0} sn; boşalma t={b.T:F0} sn)" : $"ölçülmedi (kuyruk boşalmadı; tepe {tepeNokta.Bekleyen})";
    return $"{erime}. Bekleyen girdi serisi (10 sn'de bir): {ozet}";
}

sealed class Sayac
{
    public long Http5xx;
    public long ZamanAsimi;
    public long Diger;
    public long OkumaHatasi;
    public long WsKopma;
    public long BaglantiHatasi;
}

sealed class KomutOlcumu
{
    public readonly Olcum Gecikme = new();
    public long Toplam;
    public long Iki02;
    public long Kabul;
    public long Hata5xx;
    public long ZamanAsimi;
    public long DigerHata;

    public string Oran202() => Toplam == 0 ? "ölçülmedi" : $"{Iki02}/{Toplam} = {100.0 * Iki02 / Toplam:F2} %";

    public string OranKabul() => Toplam == 0 ? "ölçülmedi" : $"{Kabul}/{Toplam} = {100.0 * Kabul / Toplam:F1} %";
}

sealed class Olcum
{
    private readonly List<double> _d = [];

    public int N
    {
        get { lock (_d) return _d.Count; }
    }

    public void Ekle(double ms)
    {
        lock (_d) _d.Add(ms);
    }

    public string Ozet()
    {
        double[] k;
        lock (_d) k = [.. _d];
        if (k.Length == 0) return "ölçülmedi";
        Array.Sort(k);
        string P(double p) => k[Math.Max(0, (int)Math.Ceiling(p * k.Length) - 1)].ToString("F1", CultureInfo.InvariantCulture);
        return $"{P(0.5)} / {P(0.95)} / {P(0.99)}";
    }
}

sealed record Ayar(int Oyuncu, double KomutHizi, double TepeHizi, int Sure, int AyniAn, bool Yakalama, int Isinma, string Api, string Gecit,
    double[]? Rampa, int AdimSure, string? Isci, bool OkumaYok, int HedefKoy, int HedefAralik)
{
    public static Ayar Oku(string[] a)
    {
        string? Deger(string ad) => Array.IndexOf(a, ad) is var i and >= 0 && i + 1 < a.Length ? a[i + 1] : null;
        return new Ayar(
            int.Parse(Deger("--oyuncu") ?? "500", CultureInfo.InvariantCulture),
            double.Parse(Deger("--komut-hizi") ?? "50", CultureInfo.InvariantCulture),
            double.Parse(Deger("--tepe-hizi") ?? "100", CultureInfo.InvariantCulture),
            int.Parse(Deger("--sure") ?? "300", CultureInfo.InvariantCulture),
            int.Parse(Deger("--ayni-an") ?? "500", CultureInfo.InvariantCulture),
            a.Contains("--yakalama"),
            int.Parse(Deger("--isinma") ?? "20", CultureInfo.InvariantCulture),
            Deger("--api") ?? "http://127.0.0.1:18080",
            Deger("--gecit") ?? "ws://127.0.0.1:18081",
            Deger("--rampa")?.Split(',').Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray(),
            int.Parse(Deger("--adim-sure") ?? "30", CultureInfo.InvariantCulture),
            Deger("--isci"),
            a.Contains("--okuma-yok"),
            int.Parse(Deger("--hedef-koy") ?? "0", CultureInfo.InvariantCulture),
            int.Parse(Deger("--hedef-aralik") ?? "1", CultureInfo.InvariantCulture));
    }
}
