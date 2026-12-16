using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Kabile.Sunucu.Veri;
using Npgsql;

namespace Kabile.Sunucu.Testler.Entegrasyon;

// Bu sınıf neden var (inceleme E1): API, sonucu beklerken PostgreSQL bağlantısını tutmamalı; yoksa yığın anında
// bekleyen istek sayısı kadar bağlantı harcanır ve "too many clients" 5xx'e döner.
[Trait("Tur", "Entegrasyon")]
public class KomutBaglantiTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Beklerken_baglanti_tutulmaz()
    {
        // İşçi yok: hiçbir komut işlenmez, hepsi 2 sn'lik bekleme süresini doldurur. Havuz 3 bağlantı, bağlantı zaman aşımı 1 sn.
        // Beklerken bağlantı tutulsaydı 3 istekten sonrası 1 sn'de havuz zaman aşımıyla 5xx alırdı.
        await using var sunucu = ortam.Sunucu("api", ek: b =>
        {
            b.UseSetting("Vt:HavuzSiniri", "3");
            b.UseSetting("ConnectionStrings:Vt", new NpgsqlConnectionStringBuilder(ortam.Baglanti) { Timeout = 1, MaxPoolSize = 3 }.ConnectionString);
        });
        using var istemci = Ortam.Istemci(sunucu, 1);

        var istekler = Enumerable.Range(0, 20)
            .Select(_ => Ortam.KomutGonder(istemci, Guid.NewGuid(), "yapi-ekle", new { koy = Kimlikler.Koy(1), yapi = "yapi-a" }))
            .ToList();

        await Task.Delay(500);   // istekler bekleme aşamasında
        var okuma = await istemci.GetAsync($"/koy/{Kimlikler.Koy(1)}");

        var yanitlar = await Task.WhenAll(istekler);
        Assert.All(yanitlar, y => Assert.Equal(HttpStatusCode.Accepted, y.StatusCode));
        Assert.Equal(HttpStatusCode.OK, okuma.StatusCode);
    }

    [Fact]
    public async Task Isci_sonucu_bildirir()
    {
        await using var sunucu = ortam.Sunucu("hepsi");
        using var istemci = Ortam.Istemci(sunucu, 2);

        await using var dinleyici = new NpgsqlConnection(ortam.Baglanti);
        await dinleyici.OpenAsync();
        var gelen = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        dinleyici.Notification += (_, e) =>
        {
            if (e.Channel == Anahtarlar.SonucKanali) gelen.TrySetResult(e.Payload);
        };
        await using (var dinle = new NpgsqlCommand($"LISTEN {Anahtarlar.SonucKanali}", dinleyici))
        {
            await dinle.ExecuteNonQueryAsync();
        }

        var kimlik = Guid.NewGuid();
        var yanit = await Ortam.KomutGonder(istemci, kimlik, "yapi-ekle", new { koy = Kimlikler.Koy(2), yapi = "yapi-a" });
        Assert.Equal(HttpStatusCode.OK, yanit.StatusCode);
        Assert.True((await yanit.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("kabul").GetBoolean());

        using var bitis = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var beklenen = await ortam.Skaler<long>("SELECT sira_no FROM gelen_kutusu WHERE istek_kimligi = @K", new { K = kimlik });
        while (!gelen.Task.IsCompleted)
        {
            await dinleyici.WaitAsync(bitis.Token);
        }

        Assert.Equal(beklenen.ToString(), await gelen.Task);
    }
}
