using System.Text.Json;
using Dapper;
using Kabile.Kural;
using Kabile.Sunucu.Veri;
using Npgsql;

namespace Kabile.Sunucu.Api;

public sealed record KoyOzeti(Guid Sahip, string Durum, long Surum, string KuralSurumu, long AnMs);

public sealed record RaporSatiri(long Id, long AnMs, Guid SaldiranKoy, Guid SavunanKoy, string Govde);

/// <summary>Okuma uçları hiçbir şey yazmaz: köyün çapası bile yerinde kalır (Gorunum.Olustur saftır).</summary>
public static class OkumaUclari
{
    public static void MapOkumaUclari(this WebApplication app)
    {
        app.MapGet("/koy/{id:guid}", KoyAsync);
        app.MapGet("/koy/{id:guid}/raporlar", RaporlarAsync);
    }

    private static async Task<IResult> KoyAsync(HttpContext http, Guid id, NpgsqlDataSource vt, Icerik icerik)
    {
        if (Oyuncu.Oku(http) is not { } oyuncu) return Results.Json(new { hata = "oyuncu-yok" }, statusCode: 401);

        await using var baglanti = await vt.OpenConnectionAsync(http.RequestAborted);
        var koy = await KoyOzetiAsync(baglanti, id, http.RequestAborted);
        if (koy is null) return Results.Json(new { hata = "koy-yok" }, statusCode: 404);
        if (koy.Sahip != oyuncu) return Results.Json(new { hata = "yetki-yok" }, statusCode: 403);

        var gorunum = Gorunum.Olustur(KoyKodu.Oku(koy.Durum, koy.Surum), new An(koy.AnMs), icerik);
        return Results.Ok(new
        {
            koyId = id,
            surum = koy.Surum,
            kuralSurumu = koy.KuralSurumu,
            gorunum = new
            {
                an = gorunum.An.Ms,
                miktarlar = gorunum.Miktarlar,
                oranlarSaatte = gorunum.OranlarSaatte,
                yapiSeviyeleri = gorunum.YapiSeviyeleri,
                yapimKuyrugu = gorunum.YapimKuyrugu.Select(k => new { yapi = k.Yapi, bitisAni = k.BitisAni.Ms }),
                gecerlilikSonu = gorunum.GecerlilikSonu?.Ms,
            },
        });
    }

    private static async Task<IResult> RaporlarAsync(HttpContext http, Guid id, NpgsqlDataSource vt)
    {
        if (Oyuncu.Oku(http) is not { } oyuncu) return Results.Json(new { hata = "oyuncu-yok" }, statusCode: 401);

        await using var baglanti = await vt.OpenConnectionAsync(http.RequestAborted);
        var koy = await KoyOzetiAsync(baglanti, id, http.RequestAborted);
        if (koy is null) return Results.Json(new { hata = "koy-yok" }, statusCode: 404);
        if (koy.Sahip != oyuncu) return Results.Json(new { hata = "yetki-yok" }, statusCode: 403);

        var satirlar = await baglanti.QueryAsync<RaporSatiri>(new CommandDefinition(
            """
            SELECT id AS Id, floor(extract(epoch FROM an) * 1000)::bigint AS AnMs,
                   saldiran_koy AS SaldiranKoy, savunan_koy AS SavunanKoy, govde::text AS Govde
            FROM rapor WHERE saldiran_koy = @Id OR savunan_koy = @Id ORDER BY id
            """,
            new { Id = id },
            cancellationToken: http.RequestAborted));

        return Results.Ok(satirlar.Select(r => new
        {
            id = r.Id,
            an = r.AnMs,
            saldiranKoy = r.SaldiranKoy,
            savunanKoy = r.SavunanKoy,
            govde = JsonDocument.Parse(r.Govde).RootElement.Clone(),
        }));
    }

    // "Şimdi" PostgreSQL'in saatidir (tek saat): komutların kabul anıyla aynı kaynak.
    private static Task<KoyOzeti?> KoyOzetiAsync(NpgsqlConnection baglanti, Guid id, CancellationToken dur) =>
        baglanti.QueryFirstOrDefaultAsync<KoyOzeti>(new CommandDefinition(
            """
            SELECT sahip AS Sahip, durum::text AS Durum, surum AS Surum, kural_surumu AS KuralSurumu,
                   floor(extract(epoch FROM now()) * 1000)::bigint AS AnMs
            FROM koy WHERE id = @Id
            """,
            new { Id = id },
            cancellationToken: dur));
}
