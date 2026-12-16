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
    var gc = GC.GetGCMemoryInfo();
    var bilgi = $"## Makine\n\nAna makine: {Environment.ProcessorCount} mantıksal çekirdek, {gc.TotalAvailableMemoryBytes / (1024.0 * 1024 * 1024):F1} GiB bellek (.NET'in gördüğü); işletim sistemi {System.Runtime.InteropServices.RuntimeInformation.OSDescription}.\n"
        + $"Docker (kapsayıcıların koştuğu sanal makine): {await Calistir("docker", "info", "--format", "{{.NCPU}} çekirdek, {{.MemTotal}} bayt bellek")}.\nYuk, API, işçi, geçit, PostgreSQL ve RabbitMQ aynı makinede koştu.\n";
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
var dockerOrnekleri = new ConcurrentBag<(string Ad, double Cpu, double BellekMiB)>();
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
        var h = (p % 50) + 1;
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
var ad = ayar.Yakalama ? "Yakalama ölçümü (işçi 2 dk kapalı)" : $"Ana koşu ({ayar.Oyuncu} bağlantı)";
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

static string OyuncuKimligi(int i) => $"00000000-0000-0000-0000-{i:D12}";

static string KoyKimligi(int i) => $"00000000-0000-0000-0001-{i:D12}";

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
            _ = KoyuOku(oyuncu);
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

async Task Gonderim(double hiz, int saniye, KomutOlcumu? olcum)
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
                var h = rnd.Next(1, 51);
                if (h == p) h = h % 50 + 1;
                gorevler.Add(KomutGonder(p, "ordu-gonder", new { koy = KoyKimligi(p), hedefKoy = KoyKimligi(h), birlik = "birlik-a", sayi = 1 }, olcum));
            }
        }

        gorevler.RemoveAll(g => g.IsCompleted);
        await Task.Delay(5);
    }

    await Task.WhenAll(gorevler);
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
        else if (kod >= 500) Interlocked.Increment(ref sayac.Http5xx);
        else if (kod != 200) Interlocked.Increment(ref sayac.Diger);
        else if (metin.Contains("\"kabul\":true", StringComparison.Ordinal)) Interlocked.Increment(ref olcum.Kabul);
    }
    catch (OperationCanceledException)
    {
        if (olcum is not null && kaydet)
        {
            Interlocked.Increment(ref olcum.Toplam);
            Interlocked.Increment(ref sayac.ZamanAsimi);
        }
    }
    catch (Exception)
    {
        if (olcum is not null && kaydet)
        {
            Interlocked.Increment(ref olcum.Toplam);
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
                dockerOrnekleri.Add((b[0], cpu, mib));
            }
        }
        catch (Exception)
        {
            // örnek alınamadı: atlanır, tahminle doldurulmaz
        }

        try { await Task.Delay(15000, bitti.Token); } catch (OperationCanceledException) { return; }
    }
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

sealed record Ayar(int Oyuncu, double KomutHizi, double TepeHizi, int Sure, int AyniAn, bool Yakalama, int Isinma, string Api, string Gecit)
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
            Deger("--gecit") ?? "ws://127.0.0.1:18081");
    }
}
