namespace Kabile.Sunucu;

/// <summary>
/// Sürecin ayarları. Rol hangi parçaların açılacağını belirler: api, isci, gecit ya da hepsi (yerel geliştirme ve test).
/// Bağlantı bilgisi koda gömülmez; ortam değişkeni ya da appsettings.Development.json ile gelir.
/// </summary>
public sealed record Ayarlar(
    string Rol,
    string Baglanti,
    string RabbitUri,
    string Degisim,
    string IcerikDosya,
    long GecEsikMs,
    int HavuzSiniri,
    int KapanisSaniye = Ayarlar.VarsayilanKapanisSaniye)
{
    /// <summary>
    /// Süreç içi kapanış payı (HostOptions.ShutdownTimeout): kapsayıcı bekleme süresi (45 sn, docker-compose
    /// stop_grace_period) altında kalır; işçinin 25 sn'lik bitirme payı bunun içindedir.
    /// </summary>
    public const int VarsayilanKapanisSaniye = 40;

    public bool ApiAcik => Rol is "api" or "hepsi";

    public bool IsciAcik => Rol is "isci" or "hepsi";

    public bool GecitAcik => Rol is "gecit" or "hepsi";

    public static Ayarlar Oku(IConfiguration ayar)
    {
        var rol = ayar["Rol"] ?? "hepsi";
        if (rol is not ("api" or "isci" or "gecit" or "hepsi"))
        {
            throw new InvalidOperationException($"Geçersiz rol: {rol} (api, isci, gecit ya da hepsi olmalı).");
        }

        return new Ayarlar(
            rol,
            ayar.GetConnectionString("Vt") ?? throw new InvalidOperationException("ConnectionStrings__Vt ayarlanmamış."),
            ayar["Rabbit:Uri"] ?? throw new InvalidOperationException("Rabbit__Uri ayarlanmamış."),
            ayar["Rabbit:Degisim"] ?? "kabile.olaylar",
            ayar["Icerik:Dosya"] ?? "icerik/iskelet-yer-tutucu.json",
            long.TryParse(ayar["Gecit:GecEsikSaniye"], out var sn) ? sn * 1000 : 60_000,
            int.TryParse(ayar["Vt:HavuzSiniri"], out var havuz) && havuz > 0 ? havuz : VarsayilanHavuz(rol),
            int.TryParse(ayar["Host:KapanisSaniye"], out var kapanis) && kapanis > 0 ? kapanis : VarsayilanKapanisSaniye);
    }

    // Havuz sınırı ayırma değil tavandır; roller toplamı PostgreSQL max_connections (100) altında kalır (inceleme E1).
    private static int VarsayilanHavuz(string rol) => rol switch
    {
        "api" => 30,
        "isci" => 5,
        "gecit" => 5,
        _ => 30,
    };
}

/// <summary>Danışma kilidi anahtarları ve bildirim kanalları: bir yerde tanımlı, iki yerde kullanılır.</summary>
public static class Anahtarlar
{
    public const long AktariciKilidi = 7_002_002;

    /// <summary>
    /// Bölüm sahipliği (K4) iki tamsayılı danışma kilidi biçimini kullanır; tek bigint anahtarlarla çakışmaz.
    /// İşçi kilidi (önek, 0) paylaşımlıdır, canlı işçi sayısı buradan sayılır; bölüm kilidi (önek, bölüm) özeldir.
    /// </summary>
    public const int IsciOnek = 7_003;
    public const int BolumOnek = 7_004;
    public const string GirdiKanali = "girdi";
    public const string GidenKanali = "giden";
    public const string SonucKanali = "sonuc";
}
