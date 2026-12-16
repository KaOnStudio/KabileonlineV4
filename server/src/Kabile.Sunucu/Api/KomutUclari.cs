using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Dapper;
using Kabile.Sunucu.Veri;
using Npgsql;

namespace Kabile.Sunucu.Api;

public sealed record KomutIstegi(Guid IstekKimligi, string? Tur, JsonElement Govde);

/// <summary>Gelen kutusu satırının API'nin baktığı yüzü.</summary>
public sealed record GelenOzeti(long SiraNo, byte[] GovdeOzeti, bool Islendi, string? Sonuc, string? Hata);

public static class Oyuncu
{
    /// <summary>
    /// İskelet oturumu: X-Oyuncu başlığı. Üretimde oturum çerezi gelecek (tarif 6.1); sunucu her durumda
    /// başlıktaki kimliğe değil kural içindeki sahipliğe güvenir (yetki-yok reddi).
    /// </summary>
    public static Guid? Oku(HttpContext http) =>
        Guid.TryParse(http.Request.Headers["X-Oyuncu"].ToString(), out var g) && g != Guid.Empty ? g : null;
}

public static class KomutUclari
{
    private static readonly TimeSpan SonucBeklemeSuresi = TimeSpan.FromSeconds(2);

    public static void MapKomutUclari(this WebApplication app)
    {
        app.MapPost("/komut", KomutAlAsync);
        app.MapGet("/komut/{istekKimligi:guid}", KomutOkuAsync);
    }

    private static async Task<IResult> KomutAlAsync(HttpContext http, KomutIstegi istek, NpgsqlDataSource vt, SonucBekleyici bekleyici)
    {
        if (Oyuncu.Oku(http) is not { } oyuncu) return Hata(401, "oyuncu-yok");
        if (istek.IstekKimligi == Guid.Empty) return Hata(400, "istek-kimligi-yok");
        if (!GirdiKodu.KomutuBicimle(istek.Tur, istek.Govde, out var govde, out var bicimHatasi)) return Hata(400, bicimHatasi);

        var ozet = SHA256.HashData(Encoding.UTF8.GetBytes($"{istek.Tur}\n{govde}"));
        var dur = http.RequestAborted;

        // Bağlantı yalnızca yazma ve okuma için açık kalır; sonucu beklerken HİÇBİR bağlantı tutulmaz (inceleme E1).
        // Kayıt her zaman son okumadan önce yapılır: işçi arada bitirirse ya bildirim kaydı uyandırır ya son okuma sonucu görür.
        SonucBekleyici.Bekleme? bekleme = null;
        try
        {
            await using (var baglanti = await vt.OpenConnectionAsync(dur))
            {
                // Bölüm köyden okunur (ADR-0012 K7): komutun köyü oyuncunun değilse alt sorgu boş döner, bölüm boş kalır ve
                // tetikleyici oyuncunun kendi bölümünü yazar; komut yine kaydedilir, kural "yetki-yok" ile reddeder.
                // Kök sıra no kendi sıra numarasıdır (tetikleyici); nedensiz bir girdinin kökü kendisidir.
                var yeniSira = await baglanti.ExecuteScalarAsync<long?>(new CommandDefinition(
                    """
                    INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti, bolum)
                    VALUES (@Oyuncu, @Istek, @Tur, @Govde::jsonb, @Ozet,
                            (SELECT bolum FROM koy WHERE id = @Koy AND sahip = @Oyuncu))
                    ON CONFLICT (oyuncu, istek_kimligi) DO NOTHING
                    RETURNING sira_no
                    """,
                    new { Oyuncu = oyuncu, Istek = istek.IstekKimligi, istek.Tur, Govde = govde, Ozet = ozet, Koy = KomutKoyu(istek.Govde) },
                    cancellationToken: dur));

                GelenOzeti? satir;
                if (yeniSira is { } sira)
                {
                    bekleme = bekleyici.Kaydol(sira);
                    await baglanti.ExecuteAsync(new CommandDefinition("SELECT pg_notify('girdi', '')", cancellationToken: dur));
                    satir = await SatirAsync(baglanti, oyuncu, istek.IstekKimligi, dur);
                }
                else
                {
                    satir = await SatirAsync(baglanti, oyuncu, istek.IstekKimligi, dur);
                    var karar = IstekTekilligi.Karar(satir is null ? null : new GelenSatir(satir.GovdeOzeti, satir.Islendi), ozet);
                    switch (karar)
                    {
                        case IstekKarari.FarkliGovde:
                            return Hata(409, "istek-kimligi-farkli-govde");
                        case IstekKarari.IlkSonucuDon:
                            return Yanit(istek.IstekKimligi, satir);
                    }

                    if (satir is null) return Yanit(istek.IstekKimligi, null);
                    bekleme = bekleyici.Kaydol(satir.SiraNo);
                    satir = await SatirAsync(baglanti, oyuncu, istek.IstekKimligi, dur);
                }

                if (satir is { Islendi: true }) return Yanit(istek.IstekKimligi, satir);
            }

            // Yeni ya da işleniyor: işçinin sonucu kısa süre beklenir, gelmezse 202 ("işleniyor"), emek yitmez.
            await bekleme!.BekleAsync(SonucBeklemeSuresi, dur);
            await using var okuma = await vt.OpenConnectionAsync(dur);
            return Yanit(istek.IstekKimligi, await SatirAsync(okuma, oyuncu, istek.IstekKimligi, dur));
        }
        finally
        {
            bekleme?.Dispose();
        }
    }

    /// <summary>Komutun köyü (biçim denetiminden geçmiş gövdede <c>koy</c>); yoksa null.</summary>
    private static Guid? KomutKoyu(JsonElement govde) =>
        govde.ValueKind == JsonValueKind.Object && govde.TryGetProperty("koy", out var k) && k.TryGetGuid(out var id) ? id : null;

    private static async Task<IResult> KomutOkuAsync(HttpContext http, Guid istekKimligi, NpgsqlDataSource vt)
    {
        if (Oyuncu.Oku(http) is not { } oyuncu) return Hata(401, "oyuncu-yok");

        await using var baglanti = await vt.OpenConnectionAsync(http.RequestAborted);
        var satir = await SatirAsync(baglanti, oyuncu, istekKimligi, http.RequestAborted);
        return satir is null ? Hata(404, "istek-yok") : Yanit(istekKimligi, satir);
    }

    private static Task<GelenOzeti?> SatirAsync(NpgsqlConnection baglanti, Guid oyuncu, Guid istek, CancellationToken dur) =>
        baglanti.QueryFirstOrDefaultAsync<GelenOzeti>(new CommandDefinition(
            """
            SELECT sira_no AS SiraNo, govde_ozeti AS GovdeOzeti, islendi_ani IS NOT NULL AS Islendi, sonuc::text AS Sonuc, hata AS Hata
            FROM gelen_kutusu WHERE oyuncu = @Oyuncu AND istek_kimligi = @Istek
            """,
            new { Oyuncu = oyuncu, Istek = istek },
            cancellationToken: dur));

    private static IResult Yanit(Guid istekKimligi, GelenOzeti? satir)
    {
        if (satir is null || !satir.Islendi) return Results.Json(new { istekKimligi, durum = "isleniyor" }, statusCode: 202);
        if (satir.Hata is not null) return Results.Json(new { istekKimligi, durum = "hata" }, statusCode: 500);

        using var sonuc = JsonDocument.Parse(satir.Sonuc ?? "{}");
        var kok = sonuc.RootElement;
        var kabul = kok.TryGetProperty("kabul", out var k) && k.GetBoolean();
        var gerekce = kok.TryGetProperty("gerekce", out var g) && g.ValueKind == JsonValueKind.String ? g.GetString() : null;
        var komutDurumu = kok.TryGetProperty("komutDurumu", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() : null;
        long? tahmin = kok.TryGetProperty("tahminiBaslamaMs", out var t) && t.ValueKind == JsonValueKind.Number ? t.GetInt64() : null;
        return Results.Ok(new { istekKimligi, durum = "islendi", kabul, gerekce, komutDurumu, tahminiBaslamaMs = tahmin });
    }

    private static IResult Hata(int kod, string hata) => Results.Json(new { hata }, statusCode: kod);
}
