using System.Globalization;
using Kabile.Kural;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Kabile.Sunucu.Veri;

/// <summary>Komut satırı komutları: tasi, geri-al &lt;surum&gt;, tohum &lt;n&gt;. Bilinmeyen komut için null döner.</summary>
public static class Komutlar
{
    public static async Task<int?> CalistirAsync(string[] args, CancellationToken dur)
    {
        if (args.Length == 0 || args[0] is not ("tasi" or "geri-al" or "tohum" or "saglik")) return null;

        // Kapsayıcı sağlık denetimi: imajda curl yok; süreç kendi uç noktasına sorar (0 sağlıklı, 1 değil).
        if (args[0] == "saglik")
        {
            try
            {
                using var istemci = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
                using var yanit = await istemci.GetAsync(args.Length > 1 ? args[1] : "http://127.0.0.1:8080/saglik", dur);
                return yanit.IsSuccessStatusCode ? 0 : 1;
            }
            catch (HttpRequestException)
            {
                return 1;
            }
            catch (TaskCanceledException)
            {
                return 1;
            }
        }

        var ayar = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development"}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var baglanti = ayar.GetConnectionString("Vt");
        if (string.IsNullOrEmpty(baglanti))
        {
            Console.Error.WriteLine("Bağlantı yok: ConnectionStrings__Vt ortam değişkenini ayarlayın.");
            return 2;
        }

        await using var kaynak = NpgsqlDataSource.Create(baglanti);
        var tasiyici = new Tasiyici(kaynak, TasimaKaynaklari.Yukle(typeof(Komutlar).Assembly));

        switch (args[0])
        {
            case "tasi":
                var yapilan = await tasiyici.TasiAsync(dur);
                Console.WriteLine(yapilan.Count == 0
                    ? "Taşınacak bir şey yok."
                    : $"Uygulandı: {string.Join(", ", yapilan.Select(t => $"{t.Surum:D4}_{t.Ad}"))}");
                return 0;

            case "geri-al":
                if (args.Length < 2 || !int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out var hedef))
                {
                    Console.Error.WriteLine("Kullanım: geri-al <hedef sürüm>");
                    return 2;
                }

                var geri = await tasiyici.GeriAlAsync(hedef, dur);
                Console.WriteLine($"Geri alındı: {geri.Count} taşıma, sürüm {hedef}.");
                return 0;

            default:
                if (args.Length < 2 || !int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out var n) || n <= 0)
                {
                    Console.Error.WriteLine("Kullanım: tohum <köy sayısı>");
                    return 2;
                }

                var yol = ayar["Icerik:Dosya"] ?? "icerik/iskelet-yer-tutucu.json";
                var icerik = Icerik.JsondanOku(await System.IO.File.ReadAllTextAsync(
                    Path.IsPathRooted(yol) ? yol : Path.Combine(AppContext.BaseDirectory, yol), dur));
                var yazilan = await Tohum.YazAsync(kaynak, icerik, n, An.Kimden(TimeProvider.System.GetUtcNow()), dur);
                Console.WriteLine($"Tohum: {yazilan} yeni köy yazıldı (istenen {n}).");
                return 0;
        }
    }
}
