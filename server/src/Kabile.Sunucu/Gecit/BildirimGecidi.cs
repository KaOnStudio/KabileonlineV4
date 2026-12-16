using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Kabile.Sunucu.Veri;

namespace Kabile.Sunucu.Gecit;

/// <summary>Son N ileti kimliğini bellekte tutar; aynı kimliği ikinci kez gören "yeni değil" cevabı alır.</summary>
public sealed class SonKimlikler(int kapasite)
{
    private readonly HashSet<string> _gorulen = [];
    private readonly Queue<string> _sira = new();

    public bool YeniMi(string kimlik)
    {
        lock (_gorulen)
        {
            if (!_gorulen.Add(kimlik)) return false;
            _sira.Enqueue(kimlik);
            if (_sira.Count > kapasite) _gorulen.Remove(_sira.Dequeue());
            return true;
        }
    }
}

/// <summary>Giden kutusu iletisinden istemci bildirimi üretir. Sayı ya da durum taşımaz; gerçek, API okumasındadır.</summary>
public static class BildirimIletisi
{
    public static (IReadOnlyList<Guid> Oyuncular, string Json) Olustur(string iletiKimligi, string govde, long gecEsikMs)
    {
        using var belge = JsonDocument.Parse(govde);
        var k = belge.RootElement;
        var olayAni = k.GetProperty("olayAni").GetInt64();
        var islendiAni = k.GetProperty("islendiAni").GetInt64();

        var oyuncular = k.GetProperty("ilgiliOyuncular").EnumerateArray().Select(e => e.GetGuid()).ToList();
        var json = JsonSerializer.Serialize(
            new
            {
                olayKimligi = iletiKimligi,
                tur = k.GetProperty("tur").GetString(),
                koyId = k.GetProperty("koyId").GetGuid(),
                koySurumu = k.GetProperty("koySurumu").GetInt64(),
                olayAni,
                metinAnahtari = k.GetProperty("metinAnahtari").GetString(),
                gec = islendiAni - olayAni > gecEsikMs,
            },
            GirdiKodu.Secenek);
        return (oyuncular, json);
    }
}

/// <summary>
/// Oyuncu başına WebSocket bağlantı listesi. Geçit durum yazmaz: yalnızca yönlendirir. Bildirim kaybolabilir
/// sayılır; istemci kopunca ya da kaçırınca durumu API'den okur.
/// </summary>
public sealed class BildirimGecidi
{
    private sealed class Baglanti(WebSocket soket)
    {
        public WebSocket Soket { get; } = soket;

        public SemaphoreSlim Sira { get; } = new(1, 1);
    }

    private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<Guid, Baglanti>> _oyuncular = new();

    public async Task BaglantiYonetAsync(WebSocket soket, Guid oyuncu, CancellationToken dur)
    {
        var kimlik = Guid.NewGuid();
        var baglanti = new Baglanti(soket);
        _oyuncular.GetOrAdd(oyuncu, _ => new()).TryAdd(kimlik, baglanti);
        try
        {
            // İstemciden gelen bir şey işlenmez; okumak yalnızca kapanışı ve kopmayı fark etmek içindir.
            var tampon = new byte[256];
            while (soket.State == WebSocketState.Open)
            {
                var sonuc = await soket.ReceiveAsync(tampon, dur);
                if (sonuc.MessageType == WebSocketMessageType.Close) break;
            }
        }
        catch (Exception e) when (e is OperationCanceledException or WebSocketException)
        {
            // Kopma ya da kapanış: bağlantı listeden düşer.
        }
        finally
        {
            if (_oyuncular.TryGetValue(oyuncu, out var liste)) liste.TryRemove(kimlik, out _);
        }
    }

    public async Task GonderAsync(Guid oyuncu, string json, CancellationToken dur)
    {
        if (!_oyuncular.TryGetValue(oyuncu, out var liste)) return;

        var veri = Encoding.UTF8.GetBytes(json);
        foreach (var (kimlik, baglanti) in liste)
        {
            await baglanti.Sira.WaitAsync(dur);
            try
            {
                if (baglanti.Soket.State == WebSocketState.Open)
                {
                    await baglanti.Soket.SendAsync(veri, WebSocketMessageType.Text, true, dur);
                }
            }
            catch (Exception e) when (e is WebSocketException or ObjectDisposedException)
            {
                liste.TryRemove(kimlik, out _);
            }
            finally
            {
                baglanti.Sira.Release();
            }
        }
    }
}

public static class GecitUclari
{
    public static void MapGecit(this WebApplication app) =>
        app.Map("/ws", async (HttpContext http, BildirimGecidi gecit) =>
        {
            if (!http.WebSockets.IsWebSocketRequest)
            {
                http.Response.StatusCode = 400;
                return;
            }

            // İskelet oturumu: sorgudaki oyuncu kimliği (üretimde oturum çerezi, tarif 6.1).
            if (!Guid.TryParse(http.Request.Query["oyuncu"], out var oyuncu) || oyuncu == Guid.Empty)
            {
                http.Response.StatusCode = 401;
                return;
            }

            using var soket = await http.WebSockets.AcceptWebSocketAsync();
            await gecit.BaglantiYonetAsync(soket, oyuncu, http.RequestAborted);
        });
}
