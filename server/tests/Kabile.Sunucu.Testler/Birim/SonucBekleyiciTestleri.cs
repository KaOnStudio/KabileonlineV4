using Kabile.Sunucu.Api;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace Kabile.Sunucu.Testler.Birim;

[Trait("Tur", "Birim")]
public class SonucBekleyiciTestleri
{
    private static readonly TimeSpan Kisa = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan Uzun = TimeSpan.FromSeconds(5);

    // Hizmet başlatılmaz: veri kaynağına hiç dokunulmaz, yalnızca bellekteki kayıt sınanır.
    private static SonucBekleyici Yeni() =>
        new(new NpgsqlDataSourceBuilder("Host=127.0.0.1;Database=kullanilmaz").Build(), NullLogger<SonucBekleyici>.Instance);

    [Fact]
    public async Task Bildir_bekleyeni_uyandirir()
    {
        using var bekleyici = Yeni();
        using var bekleme = bekleyici.Kaydol(7);
        var bekle = bekleme.BekleAsync(Uzun, CancellationToken.None);

        bekleyici.Bildir("7");

        Assert.True(await bekle);
    }

    [Fact]
    public async Task Ayni_sira_nodaki_iki_bekleyenin_ikisi_de_uyanir()
    {
        using var bekleyici = Yeni();
        using var a = bekleyici.Kaydol(7);
        using var b = bekleyici.Kaydol(7);
        using var baskasi = bekleyici.Kaydol(8);

        bekleyici.Bildir("7");

        Assert.True(await a.BekleAsync(Uzun, CancellationToken.None));
        Assert.True(await b.BekleAsync(Uzun, CancellationToken.None));
        Assert.False(await baskasi.BekleAsync(Kisa, CancellationToken.None));
    }

    [Fact]
    public async Task Sure_dolunca_false_doner_ve_kayit_silinir()
    {
        using var bekleyici = Yeni();
        using (var bekleme = bekleyici.Kaydol(7))
        {
            Assert.Equal(1, bekleyici.BekleyenSayisi);
            Assert.False(await bekleme.BekleAsync(Kisa, CancellationToken.None));
        }

        Assert.Equal(0, bekleyici.BekleyenSayisi);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("7x")]
    public async Task Bozuk_yuk_yok_sayilir(string yuk)
    {
        using var bekleyici = Yeni();
        using var bekleme = bekleyici.Kaydol(7);

        bekleyici.Bildir(yuk);

        Assert.False(await bekleme.BekleAsync(Kisa, CancellationToken.None));
    }
}
