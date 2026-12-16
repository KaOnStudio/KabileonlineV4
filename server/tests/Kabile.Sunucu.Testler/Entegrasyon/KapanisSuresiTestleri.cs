using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Kabile.Sunucu.Testler.Entegrasyon;

/// <summary>Inceleme 4: süreç içi kapanış süresi, kapsayıcının 45 sn bekleme süresinin altında ve işçinin 25 sn bitirme payının üstündedir.</summary>
[Trait("Tur", "Entegrasyon")]
public class KapanisSuresiTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Host_kapanis_suresi_45_sn_kapsayici_payi_icinde_kalir()
    {
        await using var sunucu = ortam.Sunucu("isci");
        using var _ = sunucu.CreateClient();

        var sure = sunucu.Services.GetRequiredService<IOptions<HostOptions>>().Value.ShutdownTimeout;
        Assert.Equal(TimeSpan.FromSeconds(40), sure);
        Assert.InRange(sure, TimeSpan.FromSeconds(26), TimeSpan.FromSeconds(44));
    }
}
