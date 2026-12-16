using System.Text.Json;
using Dapper;
using Kabile.Kural;
using Npgsql;

namespace Kabile.Sunucu.Veri;

/// <summary>Belirlenimli kimlikler: Kabile.Yuk aynı formülü kullanır (tarif bölüm 5).</summary>
public static class Kimlikler
{
    // On altılık biçim: son bayt (bölüm) i % 256 olur, tohumlanan oyuncular 256 bölüme eşit yayılır.
    // Onluk biçim son bayta yalnız 00-99 basamaklarını verirdi (en çok 100 bölüm, ADR-0012 K10 ölçümünde görüldü).
    public static Guid Oyuncu(int i) => Guid.Parse($"00000000-0000-0000-0000-{i:X12}");

    public static Guid Koy(int i) => Guid.Parse($"00000000-0000-0000-0001-{i:X12}");
}

/// <summary>
/// Deneme verisi: oyuncu başına bir köy, içeriğin başlangıç sayılarıyla. Tekrar çalıştırmak zararsızdır
/// (var olan köye dokunmaz) ve hepsi tek işlemdedir: ya n köy yazılır ya hiçbiri.
/// </summary>
public static class Tohum
{
    private const short DurumSemasi = 2;

    public static async Task<int> YazAsync(NpgsqlDataSource kaynak, Icerik icerik, int n, An an, CancellationToken dur)
    {
        await using var baglanti = await kaynak.OpenConnectionAsync(dur);
        await using var tx = await baglanti.BeginTransactionAsync(dur);

        var yazilan = 0;
        for (var i = 1; i <= n; i++)
        {
            var koy = KoyDurumu.Yeni(Kimlikler.Koy(i), Kimlikler.Oyuncu(i), icerik, an);
            yazilan += await baglanti.ExecuteAsync(
                new CommandDefinition(
                    """
                    INSERT INTO koy (id, sahip, surum, durum, durum_sema, kural_surumu)
                    VALUES (@Id, @Sahip, 0, @Durum::jsonb, @Sema, @KuralSurumu)
                    ON CONFLICT (id) DO NOTHING
                    """,
                    new
                    {
                        Id = koy.Kimlik,
                        Sahip = koy.Sahip,
                        Durum = JsonSerializer.Serialize(koy),
                        Sema = DurumSemasi,
                        KuralSurumu = icerik.Surum,
                    },
                    tx,
                    cancellationToken: dur));
        }

        await tx.CommitAsync(dur);
        return yazilan;
    }
}
