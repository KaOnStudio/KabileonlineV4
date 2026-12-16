using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Dapper;
using Kabile.Kural;
using Kabile.Sunucu.Isci;
using Kabile.Sunucu.Rabbit;
using Kabile.Sunucu.Veri;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Kabile.Sunucu.Testler.Entegrasyon;

/// <summary>İki gerçek işçi (ayrı sunucu, ayrı bağlantı) ve bölüm sahipliğini gözleyen yardımcılar; KAON-0034 K3-K7.</summary>
internal static class IkiIsci
{
    /// <summary>Yüksek sahip baytı: ilk işçi alt yarıyı korur, ikincisi üst yarıyı alır.</summary>
    public static readonly Guid SaldiranSahip = Guid.Parse("00000000-0000-0000-0002-00000000000a");   // bölüm 10
    public static readonly Guid SavunanSahip = Guid.Parse("00000000-0000-0000-0002-0000000000c8");    // bölüm 200
    public static readonly Guid SaldiranKoy = Guid.Parse("00000000-0000-0000-0003-00000000000a");
    public static readonly Guid SavunanKoy = Guid.Parse("00000000-0000-0000-0003-0000000000c8");

    public static async Task KoylariKurAsync(Ortam ortam, long savunanBirlik)
    {
        const string Ekle = """
            INSERT INTO koy (id, sahip, surum, durum, durum_sema, kural_surumu)
            SELECT @Id, @Sahip, 0, jsonb_set(jsonb_set(durum, '{Kimlik}', to_jsonb(@Id::text)), '{Sahip}', to_jsonb(@Sahip::text)), durum_sema, kural_surumu
            FROM koy WHERE id = @Kopya
            """;
        await ortam.Calistir(Ekle, new { Id = SaldiranKoy, Sahip = SaldiranSahip, Kopya = Kimlikler.Koy(1) });
        await ortam.Calistir(Ekle, new { Id = SavunanKoy, Sahip = SavunanSahip, Kopya = Kimlikler.Koy(1) });
        await ortam.Calistir("UPDATE koy SET durum = jsonb_set(durum, '{Birlikler,birlik-a}', to_jsonb(@N)) WHERE id = @K", new { N = savunanBirlik, K = SavunanKoy });
    }

    public static WebApplicationFactory<Program> Isci(Ortam ortam)
    {
        var sunucu = ortam.Sunucu("isci", ek: b => b.UseSetting("Isci:DengelemeMs", "300"));
        using var _ = sunucu.CreateClient();   // hosted servisleri açar
        return sunucu;
    }

    /// <summary>bölüm -> bölümü tutan bağlantının pid'i (yalnız bu veritabanı).</summary>
    public static async Task<Dictionary<int, int>> TutanlarAsync(Ortam ortam)
    {
        await using var baglanti = await ortam.Kaynak.OpenConnectionAsync();
        var satirlar = await baglanti.QueryAsync<(int Bolum, int Pid)>(
            """
            SELECT objid::bigint::int AS Bolum, pid AS Pid FROM pg_locks
            WHERE locktype = 'advisory' AND granted AND objsubid = 2 AND classid::bigint = @Onek
              AND database = (SELECT oid FROM pg_database WHERE datname = current_database())
            """,
            new { Onek = (long)Anahtarlar.BolumOnek });
        return satirlar.ToDictionary(s => s.Bolum, s => s.Pid);
    }

    public static Task AyriIsciBekleAsync(Ortam ortam) => Ortam.BekleAsync(
        async () =>
        {
            var t = await TutanlarAsync(ortam);
            return t.TryGetValue(10, out var a) && t.TryGetValue(200, out var b) && a != b;
        },
        TimeSpan.FromSeconds(30), "bölüm 10 ve 200'ün iki ayrı işçide olması");
}

/// <summary>K3, T6: saldıran ve savunan farklı bölümde, iki işçi. Varış yalnız savunanı, dönüş yalnız saldıranı yazar.</summary>
[Trait("Tur", "Entegrasyon")]
public class TekBolumeYazmaTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task T6_varis_savunanin_donus_saldiranin_bolumune_yazilir_birlik_korunur_ayni_ileti_tek_etki()
    {
        await IkiIsci.KoylariKurAsync(ortam, savunanBirlik: 0);
        await using var a = IkiIsci.Isci(ortam);
        await using var b = IkiIsci.Isci(ortam);
        await IkiIsci.AyriIsciBekleAsync(ortam);

        var baslangic = await ortam.Skaler<long>("SELECT (durum->'Birlikler'->>'birlik-a')::bigint FROM koy WHERE id = @K", new { K = IkiIsci.SaldiranKoy });
        var istek = Guid.NewGuid();
        var govde = JsonSerializer.Serialize(new { koy = IkiIsci.SaldiranKoy, hedefKoy = IkiIsci.SavunanKoy, birlik = "birlik-a", sayi = 50 });
        const string Ekle = """
            INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti)
            VALUES (@Oyuncu, @Istek, 'ordu-gonder', @Govde::jsonb, '\x00') ON CONFLICT (oyuncu, istek_kimligi) DO NOTHING RETURNING sira_no
            """;
        var komut = await ortam.Skaler<long>(Ekle, new { Oyuncu = IkiIsci.SaldiranSahip, Istek = istek, Govde = govde });

        await Ortam.BekleAsync(
            async () => await ortam.Skaler<long>(
                "SELECT count(*) FROM olay WHERE kok_sira_no = @K AND tur = 'ordu-dondu' AND islendi_ani IS NOT NULL", new { K = komut }) == 1,
            TimeSpan.FromSeconds(40), "dönüş olayının işlenmesi");

        // Yerleşim: varış savunanın bölümünde (200), dönüş saldıranın bölümünde (10); ikisi de komutun kökünü taşır.
        Assert.Equal((short)200, await ortam.Skaler<short>("SELECT bolum FROM olay WHERE kok_sira_no = @K AND tur = 'ordu-vardi'", new { K = komut }));
        Assert.Equal((short)10, await ortam.Skaler<short>("SELECT bolum FROM olay WHERE kok_sira_no = @K AND tur = 'ordu-dondu'", new { K = komut }));

        // Her köy yalnız kendi bölümünün adımında yazıldı: saldıran gönderme + dönüş = 2, savunan yalnız varış = 1.
        Assert.Equal(2L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = IkiIsci.SaldiranKoy }));
        Assert.Equal(1L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = IkiIsci.SavunanKoy }));

        // Birlik korunur: giden (50) = dönen + kayıp.
        var kalan = await ortam.Skaler<long>("SELECT (govde->>'saldiranKalan')::bigint FROM rapor WHERE saldiran_koy = @K", new { K = IkiIsci.SaldiranKoy });
        var donen = await ortam.Skaler<long>("SELECT (govde->>'sayi')::bigint FROM olay WHERE kok_sira_no = @K AND tur = 'ordu-dondu'", new { K = komut });
        Assert.Equal(kalan, donen);
        Assert.Equal(50, donen + (50 - kalan));
        Assert.Equal(baslangic - 50 + donen, await ortam.Skaler<long>("SELECT (durum->'Birlikler'->>'birlik-a')::bigint FROM koy WHERE id = @K", new { K = IkiIsci.SaldiranKoy }));

        // Aynı istek yeniden gelirse yeni satır doğmaz, etki de doğmaz.
        Assert.Null(await ortam.Skaler<long?>(Ekle, new { Oyuncu = IkiIsci.SaldiranSahip, Istek = istek, Govde = govde }));
        await Task.Delay(1500);
        Assert.Equal(2L, await ortam.Skaler<long>("SELECT count(*) FROM olay WHERE kok_sira_no = @K", new { K = komut }));
        Assert.Equal(1L, await ortam.Skaler<long>("SELECT count(*) FROM rapor WHERE saldiran_koy = @K", new { K = IkiIsci.SaldiranKoy }));
    }
}

/// <summary>K3, T9: kendi bölümünün dışındaki köyü yazan sonuç zehirli sayılır.</summary>
[Trait("Tur", "Entegrasyon")]
public class DisBolumeYazmaTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task T9_baska_bolume_yazmaya_calisan_sonuc_zehirli_sayilir_hicbir_sey_yazilmaz()
    {
        await IkiIsci.KoylariKurAsync(ortam, savunanBirlik: 0);
        await using var a = IkiIsci.Isci(ortam);
        await using var b = IkiIsci.Isci(ortam);
        await IkiIsci.AyriIsciBekleAsync(ortam);

        // Eski biçimde yerleşmiş bir varış: bölüm saldıranınki (10), ama kural savunanın (bölüm 200) köyünü yazar.
        var (tur, govde) = GirdiKodu.OlayiYaz(new OrduVardi(An.Kimden(DateTimeOffset.UtcNow.AddSeconds(-5)), 0, IkiIsci.SaldiranKoy, IkiIsci.SavunanKoy, "birlik-a", 50));
        var olay = await ortam.Skaler<long>(
            """
            INSERT INTO olay (an, tur, govde, kural_surumu, neden_sira_no, bolum)
            VALUES (now() - interval '5 seconds', @Tur, @Govde::jsonb, 'k', 0, 10) RETURNING sira_no
            """,
            new { Tur = tur, Govde = govde });

        await Ortam.BekleAsync(
            async () => await ortam.Skaler<bool>("SELECT islendi_ani IS NOT NULL FROM olay WHERE sira_no = @S", new { S = olay }),
            TimeSpan.FromSeconds(20), "girdinin işlenmiş (zehirli) sayılması");

        Assert.NotNull(await ortam.Skaler<string>("SELECT hata FROM olay WHERE sira_no = @S", new { S = olay }));
        Assert.Equal(0L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = IkiIsci.SavunanKoy }));
        Assert.Equal(0L, await ortam.Skaler<long>("SELECT count(*) FROM rapor WHERE saldiran_koy = @K", new { K = IkiIsci.SaldiranKoy }));
    }
}

/// <summary>K3 (inceleme 1): denetim girdinin bölümüne göre yapılır; tek işçi her bölümü tutsa da yanlış bölümlü girdi zehirlidir.</summary>
[Trait("Tur", "Entegrasyon")]
public class TekIsciDisBolumTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Tek_iscide_girdinin_bolumu_disindaki_koyu_yazan_sonuc_zehirli_sayilir()
    {
        await IkiIsci.KoylariKurAsync(ortam, savunanBirlik: 0);
        await using var tek = IkiIsci.Isci(ortam);   // tek işçi iki bölümü de tutar (10 ve 200)

        // Yanlış yerleşmiş varış: girdinin bölümü 10 (saldıranınki) ama kural bölüm 200'deki savunanı yazar.
        var (tur, govde) = GirdiKodu.OlayiYaz(new OrduVardi(An.Kimden(DateTimeOffset.UtcNow.AddSeconds(-5)), 0, IkiIsci.SaldiranKoy, IkiIsci.SavunanKoy, "birlik-a", 50));
        var olay = await ortam.Skaler<long>(
            """
            INSERT INTO olay (an, tur, govde, kural_surumu, neden_sira_no, bolum)
            VALUES (now() - interval '5 seconds', @Tur, @Govde::jsonb, 'k', 0, 10) RETURNING sira_no
            """,
            new { Tur = tur, Govde = govde });

        await Ortam.BekleAsync(
            async () => await ortam.Skaler<bool>("SELECT islendi_ani IS NOT NULL FROM olay WHERE sira_no = @S", new { S = olay }),
            TimeSpan.FromSeconds(30), "girdinin işlenmiş (zehirli) sayılması");

        Assert.NotNull(await ortam.Skaler<string>("SELECT hata FROM olay WHERE sira_no = @S", new { S = olay }));
        Assert.Equal(0L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = IkiIsci.SavunanKoy }));
        Assert.Equal(0L, await ortam.Skaler<long>("SELECT count(*) FROM rapor WHERE saldiran_koy = @K", new { K = IkiIsci.SaldiranKoy }));
    }
}

/// <summary>Inceleme 2: bir girdide kalıcı yazma hatası işçiyi (ve bölümlerini) durdurmaz; girdi zehirli olur, sıradaki işlenir.</summary>
[Trait("Tur", "Entegrasyon")]
public class KaliciYazmaHatasiTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task Kalici_yazma_hatasi_veren_girdi_zehirli_olur_sonraki_girdi_islenir()
    {
        await IkiIsci.KoylariKurAsync(ortam, savunanBirlik: 0);
        // Rapor yazımı kalıcı olarak hata veren bir veritabanı: yalnız rapor yazan girdi düşer.
        await ortam.Calistir("CREATE FUNCTION test_rapor_hatasi() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test: kalici yazma hatasi'; END $$");
        await ortam.Calistir("CREATE TRIGGER test_rapor_hatasi BEFORE INSERT ON rapor FOR EACH ROW EXECUTE FUNCTION test_rapor_hatasi()");
        await using var tek = IkiIsci.Isci(ortam);

        var (tur, govde) = GirdiKodu.OlayiYaz(new OrduVardi(An.Kimden(DateTimeOffset.UtcNow.AddSeconds(-5)), 0, IkiIsci.SaldiranKoy, IkiIsci.SavunanKoy, "birlik-a", 50));
        var olay = await ortam.Skaler<long>(
            """
            INSERT INTO olay (an, tur, govde, kural_surumu, neden_sira_no, bolum)
            VALUES (now() - interval '5 seconds', @Tur, @Govde::jsonb, 'k', 0, 200) RETURNING sira_no
            """,
            new { Tur = tur, Govde = govde });

        var istek = Guid.NewGuid();
        var komut = await ortam.Skaler<long>(
            """
            INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, tur, govde, govde_ozeti)
            VALUES (@Oyuncu, @Istek, 'yapi-ekle', @Govde::jsonb, '\x00') RETURNING sira_no
            """,
            new { Oyuncu = Kimlikler.Oyuncu(1), Istek = istek, Govde = JsonSerializer.Serialize(new { koy = Kimlikler.Koy(1), yapi = "yapi-a" }) });

        await Ortam.BekleAsync(
            async () => await ortam.Skaler<bool>("SELECT islendi_ani IS NOT NULL FROM olay WHERE sira_no = @S", new { S = olay }),
            TimeSpan.FromSeconds(40), "kalıcı hatalı girdinin zehirli sayılması");
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<bool>("SELECT islendi_ani IS NOT NULL FROM gelen_kutusu WHERE sira_no = @S", new { S = komut }),
            TimeSpan.FromSeconds(20), "sıradaki komutun işlenmesi");

        Assert.NotNull(await ortam.Skaler<string>("SELECT hata FROM olay WHERE sira_no = @S", new { S = olay }));
        Assert.Null(await ortam.Skaler<string?>("SELECT hata FROM gelen_kutusu WHERE sira_no = @S", new { S = komut }));
        Assert.Equal(0L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = IkiIsci.SavunanKoy }));
    }
}

/// <summary>K6: iki işçide giden kutusu tek kez ve sırayla yayımlanır.</summary>
[Trait("Tur", "Entegrasyon")]
public class AktariciTekKopyaTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task K6_iki_iscide_giden_kutusu_tek_kez_ve_sirayla_yayimlanir()
    {
        await using var a = IkiIsci.Isci(ortam);
        await using var b = IkiIsci.Isci(ortam);

        var rabbit = a.Services.GetRequiredService<RabbitBaglantisi>();
        var baglanti = await rabbit.BaglantiAsync(CancellationToken.None);
        await using var kanal = await baglanti.CreateChannelAsync();
        await rabbit.DegisimTanimlaAsync(kanal, CancellationToken.None);
        var kuyruk = await kanal.QueueDeclareAsync(queue: "", durable: false, exclusive: true, autoDelete: true);
        await kanal.QueueBindAsync(kuyruk.QueueName, rabbit.Degisim, "olay.#");
        var gorulen = new ConcurrentQueue<long>();
        var tuketici = new AsyncEventingBasicConsumer(kanal);
        tuketici.ReceivedAsync += (_, e) =>
        {
            gorulen.Enqueue(long.Parse(e.BasicProperties.MessageId!));
            return Task.CompletedTask;
        };
        await kanal.BasicConsumeAsync(kuyruk.QueueName, autoAck: true, consumer: tuketici);

        const int Adet = 300;
        await ortam.Calistir("INSERT INTO giden_kutusu (tur, govde) SELECT 'yapi-bitti', '{}'::jsonb FROM generate_series(1, @N)", new { N = Adet });
        await Ortam.BekleAsync(
            async () => await ortam.Skaler<long>("SELECT count(*) FROM giden_kutusu WHERE gonderildi_ani IS NULL") == 0,
            TimeSpan.FromSeconds(40), "giden kutusunun boşalması");
        await Task.Delay(1500);   // geç gelen kopya olursa yakalansın

        var liste = gorulen.ToArray();
        Assert.Equal(Adet, liste.Length);
        Assert.Equal(liste.OrderBy(x => x), liste);
        Assert.Equal(Adet, liste.Distinct().Count());
    }
}

/// <summary>K7: komutun bölümü köyden gelir, kök sıra no kendi sıra numarasıdır; başkasının köyüne komut reddedilir.</summary>
[Trait("Tur", "Entegrasyon")]
public class KomutBolumuTestleri(Ortam ortam) : IClassFixture<Ortam>
{
    [Fact]
    public async Task K7_komut_bolumu_koyden_kok_sira_no_kendi_sirasi_baskasinin_koyune_komut_reddedilir()
    {
        await using var sunucu = ortam.Sunucu("hepsi");
        using var istemci = Ortam.Istemci(sunucu, 1);

        var kendi = Guid.NewGuid();
        var yanit = await Ortam.KomutGonder(istemci, kendi, "yapi-ekle", new { koy = Kimlikler.Koy(1), yapi = "yapi-a" });
        Assert.Equal(HttpStatusCode.OK, yanit.StatusCode);
        Assert.True((await yanit.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("kabul").GetBoolean());
        await using var vt = await ortam.Kaynak.OpenConnectionAsync();
        var satir = await vt.QuerySingleAsync<(long Sira, long Kok, short Bolum)>(
            "SELECT sira_no, kok_sira_no, bolum FROM gelen_kutusu WHERE istek_kimligi = @I", new { I = kendi });
        Assert.Equal(satir.Sira, satir.Kok);
        Assert.Equal(await ortam.Skaler<short>("SELECT bolum FROM koy WHERE id = @K", new { K = Kimlikler.Koy(1) }), satir.Bolum);

        // Oyuncu 1, oyuncu 2'nin köyüne komut verir: bugünkü gibi yetki-yok reddi; satır yine oyuncunun kendi bölümündedir.
        var yabanci = Guid.NewGuid();
        var ret = await Ortam.KomutGonder(istemci, yabanci, "yapi-ekle", new { koy = Kimlikler.Koy(2), yapi = "yapi-a" });
        var govde = await ret.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(govde.GetProperty("kabul").GetBoolean());
        Assert.Equal("yetki-yok", govde.GetProperty("gerekce").GetString());
        Assert.Equal(
            (short)Bolumler.Hesapla(Kimlikler.Oyuncu(1)),
            await ortam.Skaler<short>("SELECT bolum FROM gelen_kutusu WHERE istek_kimligi = @I", new { I = yabanci }));
        Assert.Equal(0L, await ortam.Skaler<long>("SELECT surum FROM koy WHERE id = @K", new { K = Kimlikler.Koy(2) }));
    }
}
