using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Kabile.Sunucu.Isci;
using Kabile.Sunucu.Veri;

namespace Kabile.Sunucu.Testler.Entegrasyon;

[Trait("Tur", "Entegrasyon")]
public class IsciTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    private const string GelenEkle = """
        INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti)
        VALUES (@Oyuncu, @Istek, @Tur, @Govde::jsonb, '\x00')
        """;

    [Fact]
    public async Task Ikinci_isci_kilidi_alamaz_birincisi_birakinca_alir()
    {
        var kilit = new YaziciKilidi(ortam.Kaynak, 7_999_001);
        var birinci = await kilit.AlAsync(CancellationToken.None);

        var ikinci = kilit.AlAsync(CancellationToken.None);
        await Task.Delay(800);
        Assert.False(ikinci.IsCompleted, "Kilit tutulurken ikinci işçi çalışmaya başlamamalı.");

        await birinci.DisposeAsync();
        var tutucu = await ikinci.WaitAsync(TimeSpan.FromSeconds(5));
        await tutucu.DisposeAsync();
    }

    [Fact]
    public async Task Zehirli_girdi_atlanir_sonraki_komut_islenir()
    {
        await using var sunucu = ortam.Sunucu("hepsi");
        using var istemci = Ortam.Istemci(sunucu, 1);
        var zehirli = Guid.NewGuid();
        await ortam.Calistir(GelenEkle, new { Oyuncu = Kimlikler.Oyuncu(1), Istek = zehirli, Tur = "yapi-ekle", Govde = "{}" });

        var saglam = await Ortam.KomutGonder(istemci, Guid.NewGuid(), "yapi-ekle", new { koy = Kimlikler.Koy(1), yapi = "yapi-a" });
        Assert.Equal(HttpStatusCode.OK, saglam.StatusCode);
        Assert.True((await saglam.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("kabul").GetBoolean());

        var okuma = await istemci.GetAsync($"/komut/{zehirli}");
        Assert.Equal(HttpStatusCode.InternalServerError, okuma.StatusCode);
        Assert.Equal("hata", (await okuma.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("durum").GetString());
        Assert.NotNull(await ortam.Skaler<string>("SELECT hata FROM gelen_kutusu WHERE istek_kimligi = @K", new { K = zehirli }));
    }

    [Fact]
    public async Task Kapali_isci_acilinca_birikim_olay_aninin_sirasiyla_cozulur()
    {
        var oyuncu = Kimlikler.Oyuncu(5);
        var koy = Kimlikler.Koy(5);
        var ilk = Guid.NewGuid();
        var ikinci = Guid.NewGuid();

        await using (var a = ortam.Sunucu("hepsi"))
        {
            using var istemci = Ortam.Istemci(a, 5);
            var y = await Ortam.KomutGonder(istemci, ilk, "yapi-ekle", new { koy, yapi = "yapi-a" });
            Assert.Equal(HttpStatusCode.OK, y.StatusCode);
        }

        // İşçi kapalıyken yapı süresi (5 sn) dolar; oyuncu bu arada ikinci komutu yazar. Kuyruk kapasitesi 1
        // olduğundan, ikinci komut yalnızca yapi-bitti olayı ondan ÖNCE çözülürse kabul edilebilir.
        await Task.Delay(TimeSpan.FromSeconds(6));
        await ortam.Calistir(GelenEkle, new
        {
            Oyuncu = oyuncu, Istek = ikinci, Tur = "yapi-ekle",
            Govde = JsonSerializer.Serialize(new { koy, yapi = "yapi-a" }, JsonSerializerOptions.Web),
        });

        await using var b = ortam.Sunucu("isci");
        using var _ = b.CreateClient(); // fabrika sunucuyu ilk kullanımda kurar; işçi ancak böyle açılır
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<bool>("SELECT islendi_ani IS NOT NULL FROM gelen_kutusu WHERE istek_kimligi = @K", new { K = ikinci }),
            TimeSpan.FromSeconds(15), "ikinci komutun işlenmesi");

        Assert.True(await ortam.Skaler<bool>("SELECT (sonuc->>'kabul')::boolean FROM gelen_kutusu WHERE istek_kimligi = @K", new { K = ikinci }));

        // Olay, ikinci komuttan önce işlendi; komutun etki anı kendi kabul anıdır (zaman milisaniye ile tutulur;işçinin geç kalması hak kaybettirmez).
        Assert.True(await ortam.Skaler<bool>(
            """
            SELECT (SELECT islendi_ani FROM olay WHERE tur = 'yapi-bitti' AND neden_sira_no =
                      (SELECT sira_no FROM gelen_kutusu WHERE istek_kimligi = @I)) <
                   (SELECT islendi_ani FROM gelen_kutusu WHERE istek_kimligi = @K)
            """, new { I = ilk, K = ikinci }));
        Assert.True(await ortam.Skaler<bool>("SELECT etki_ani = date_trunc('milliseconds', kabul_ani) FROM gelen_kutusu WHERE istek_kimligi = @K", new { K = ikinci }));
    }

}
