using System.Net;
using System.Text.Json;
using Kabile.Sunucu.Veri;

namespace Kabile.Sunucu.Testler.Entegrasyon;

// Ayrı sınıf = ayrı veritabanı: bu testin artık olayları IsciTestleri'nin sayımlarına karışmasın.
[Trait("Tur", "Entegrasyon")]
public class OlayAniTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Gec_gorunen_komut_son_ani_iter_sonraki_olay_yine_kendi_aniyla_bulunur()
    {
        var koy = Kimlikler.Koy(6);
        var ilk = Guid.NewGuid();
        var gec = Guid.NewGuid();

        await using (var a = ortam.Sunucu("hepsi"))
        {
            using var istemci = Ortam.Istemci(a, 6);
            Assert.Equal(HttpStatusCode.OK, (await Ortam.KomutGonder(istemci, ilk, "yapi-ekle", new { koy, yapi = "yapi-a" })).StatusCode);
        }

        // Yapı bitişi olayı henüz vakti gelmeden (işçi kapalı) başka bir köyün komutu, olayın anından SONRAKİ bir kabul anıyla yazılır:
        // işlendiğinde son işlenen an olayın anının ilerisine geçer. Olay sonra gelince yine kendi anıyla çözülmelidir.
        await ortam.Calistir(
            """
            INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti, kabul_ani)
            VALUES (@Oyuncu, @Istek, 'yapi-ekle', @Govde::jsonb, '\x00',
                    (SELECT an + interval '1 second' FROM olay WHERE tur = 'yapi-bitti' AND neden_sira_no =
                       (SELECT sira_no FROM gelen_kutusu WHERE istek_kimligi = @Ilk)))
            """,
            new
            {
                Oyuncu = Kimlikler.Oyuncu(7), Istek = gec, Ilk = ilk,
                Govde = JsonSerializer.Serialize(new { koy = Kimlikler.Koy(7), yapi = "yapi-a" }, JsonSerializerOptions.Web),
            });

        await using var b = ortam.Sunucu("isci");
        using var _ = b.CreateClient();
        const string Olay = "(SELECT sira_no FROM gelen_kutusu WHERE istek_kimligi = @I)";
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<bool>($"SELECT islendi_ani IS NOT NULL FROM olay WHERE tur = 'yapi-bitti' AND neden_sira_no = {Olay}", new { I = ilk }),
            TimeSpan.FromSeconds(20), "yapı bitişi olayının işlenmesi");

        // Önkoşul: geç komut olaydan önce işlendi ve son anı olayın ilerisine itti; yoksa test bir şey sınamaz.
        Assert.True(await ortam.Skaler<bool>(
            $"""
            SELECT (SELECT etki_ani FROM gelen_kutusu WHERE istek_kimligi = @G) >
                   (SELECT an FROM olay WHERE tur = 'yapi-bitti' AND neden_sira_no = {Olay})
              AND (SELECT islendi_ani FROM gelen_kutusu WHERE istek_kimligi = @G) <
                  (SELECT islendi_ani FROM olay WHERE tur = 'yapi-bitti' AND neden_sira_no = {Olay})
            """, new { I = ilk, G = gec }));

        Assert.Null(await ortam.Skaler<string>($"SELECT hata FROM olay WHERE tur = 'yapi-bitti' AND neden_sira_no = {Olay}", new { I = ilk }));
        // Olay kuyrukta bulundu (kuyrukta-yok değil): yapi-bitti bildirimi çıktı ve olay anı, olayın KENDİ anıdır.
        Assert.True(await ortam.Skaler<bool>(
            $"""
            SELECT (SELECT count(*) FROM giden_kutusu WHERE tur = 'yapi-bitti' AND govde->>'koyId' = @K
                      AND (govde->>'olayAni')::bigint = (SELECT floor(extract(epoch FROM an) * 1000)::bigint FROM olay
                                                         WHERE tur = 'yapi-bitti' AND neden_sira_no = {Olay})) = 1
            """, new { I = ilk, K = koy.ToString() }));
    }
}
