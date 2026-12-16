using Dapper;
using Kabile.Sunucu.Isci;

namespace Kabile.Sunucu.Testler.Entegrasyon;

/// <summary>K4, T7: bölüm sahipliği. İki işçi aynı bölümü tutamaz; düşen işçinin bölümleri en çok iki turda alınır.</summary>
[Trait("Tur", "Entegrasyon")]
public class SahiplikTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Theory]
    [InlineData(1, 256)]
    [InlineData(2, 128)]
    [InlineData(3, 86)]
    [InlineData(4, 64)]
    [InlineData(0, 256)]
    public void Kota_canli_isciye_gore_tavan_256_bolu_n(int canli, int beklenen) =>
        Assert.Equal(beklenen, BolumSahipligi.Kota(canli));

    [Fact]
    public void Dengeleme_araligi_bes_saniyedir() =>
        Assert.Equal(TimeSpan.FromSeconds(5), BolumSahipligi.VarsayilanAralik);

    [Fact]
    public async Task T7_iki_isci_ayni_bolumu_tutamaz_dengelenince_yariya_bolunur()
    {
        await using var a = await BolumSahipligi.AcAsync(ortam.Kaynak, CancellationToken.None);
        await a.DengeleAsync(CancellationToken.None);
        Assert.Equal(256, a.Sahip.Count);          // tek canlı işçi hepsini alır

        await using var b = await BolumSahipligi.AcAsync(ortam.Kaynak, CancellationToken.None);
        await b.DengeleAsync(CancellationToken.None);
        Assert.Empty(b.Sahip);                     // hepsi a'da: ikinci işçi hiçbirini alamaz
        Assert.Empty(a.Sahip.Intersect(b.Sahip));

        await a.DengeleAsync(CancellationToken.None);   // canlı 2: a fazlayı bırakır
        Assert.Equal(128, a.Sahip.Count);
        await b.DengeleAsync(CancellationToken.None);   // b bırakılanı alır
        Assert.Equal(128, b.Sahip.Count);
        Assert.Empty(a.Sahip.Intersect(b.Sahip));
        Assert.Equal(256, a.Sahip.Union(b.Sahip).Count());

        // Sunucu gözüyle de her bölümü tek bağlantı tutar.
        var tutanlar = await IkiIsci.TutanlarAsync(ortam);
        Assert.Equal(256, tutanlar.Count);
        Assert.Equal(2, tutanlar.Values.Distinct().Count());
    }

    [Fact]
    public async Task T7_dusen_isciin_bolumleri_en_cok_iki_turda_alinir_yarida_kalan_islem_yazilmaz()
    {
        await using var yedek = await BolumSahipligi.AcAsync(ortam.Kaynak, CancellationToken.None);
        var dusen = await BolumSahipligi.AcAsync(ortam.Kaynak, CancellationToken.None);
        for (var i = 0; i < 3; i++)
        {
            await dusen.DengeleAsync(CancellationToken.None);
            await yedek.DengeleAsync(CancellationToken.None);
        }

        Assert.Equal(128, yedek.Sahip.Count);
        Assert.Equal(128, dusen.Sahip.Count);

        // Düşen işçi bir işlemin ortasında: sahibin bağlantısında işlem açık, "işlendi" yazılmış ama kesinleşmemiş.
        var komut = await ortam.Skaler<long>(
            """
            INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti)
            VALUES (@O, @I, 'yapi-ekle', '{}'::jsonb, '\x00') RETURNING sira_no
            """,
            new { O = Guid.NewGuid(), I = Guid.NewGuid() });
        var tx = await dusen.Baglanti.BeginTransactionAsync();
        await dusen.Baglanti.ExecuteAsync("UPDATE gelen_kutusu SET islendi_ani = now() WHERE sira_no = @S", new { S = komut }, tx);

        // Süreç ölür: sunucu tarafında bağlantı sonlanır (kilitler ve açık işlem düşer).
        await ortam.Calistir("SELECT pg_terminate_backend(@Pid)", new { Pid = dusen.Baglanti.ProcessID });
        await Ortam.BekleAsync(async () => (await IkiIsci.TutanlarAsync(ortam)).Count == 128, TimeSpan.FromSeconds(5), "düşenin kilitlerinin kalkması");

        var tur = 0;
        while (yedek.Sahip.Count < 256 && tur < 2)
        {
            await yedek.DengeleAsync(CancellationToken.None);
            tur++;
        }

        Assert.Equal(256, yedek.Sahip.Count);
        Assert.True(tur <= 2, $"Bölümler {tur} turda alındı; en çok 2 tur (10 sn) beklenir.");
        Assert.Null(await ortam.Skaler<DateTime?>("SELECT islendi_ani FROM gelen_kutusu WHERE sira_no = @S", new { S = komut }));
        await dusen.DisposeAsync();   // kopmuş bağlantıda da hata atmaz
    }
}
