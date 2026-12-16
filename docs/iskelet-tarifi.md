# Yürüyen iskelet tarifi (KAON-0024, Aşama 2)

Mimarın tarifi. Dil kararı onaylıdır ([ADR-0001](adr/ADR-0001-sunucu-dili.md)); .NET'e özgü seçimler öneridir ([ADR-0011](adr/ADR-0011-veri-erisimi.md)). Paket ve imaj sürümleri web'e bakılmadan yazıldı: **kurulumda doğrulanacak**. Restore daha yeni bir yama sürümü isterse uzman onu yazar ve teslimde söyler; büyük sürüm değişmez.

## Özet

- **Kapsam:** bir köyün akan üretimi, bir yapım kuyruğu, bir saldırı. Akış (P10): API → PostgreSQL gelen kutusu → işçi → PostgreSQL (durum + giden kutusu) → RabbitMQ → geçit → WebSocket. **Dışında:** gerçek oturum (iskelet `X-Oyuncu` başlığı ve `?oyuncu=` sorgusu kullanır; üretimde oturum çerezi, 6.1), gün batımı, iptal, bilim, ticaret, ittifak, sıralama, izleyen YZ, Redis, OpenTelemetry, istemci ekranı.
- **.NET 10 (LTS)**, tek çözüm `server/Kabile.slnx`, beş proje. Kural çekirdeği `Kabile.Kural` hiçbir pakete ve projeye bağlı değildir.
- **Veri erişimi Npgsql + Dapper**, EF Core yok. Taşıma elle yazılmış, geri alınabilir SQL dosyalarıdır.
- **Oyuna özgü üç kalıp üç yerde okunur:** `ZamanliOlayDongusu` (zamanlı olay döngüsü, tek yazıcı), `Kural.Uygula` (olayın kendi anıyla hesap), `ZamanCizgisi` (sıra ve etki anı).
- **Sayılar** `server/icerik/iskelet-yer-tutucu.json` dosyasından gelir: yer tutucudur, kural değildir.
- **Yük denemesi** çözüm içindeki `Kabile.Yuk` konsoluyla: 500 bağlantı, saniyede 50 komut (tepe 100), aynı saniyeye 500 varış.
- Kod `server/` altındadır, `game/` prototipine dokunulmaz. Bütün komutlar şirket klasöründen çalışır (bölüm 9).

## 1. Çözüm ve proje yapısı

```
server/
  Kabile.slnx, Directory.Build.props, Dockerfile, docker-compose.yml, .dockerignore
  icerik/iskelet-yer-tutucu.json
  src/Kabile.Kural/            saf çekirdek: PackageReference yok, ProjectReference yok
  src/Kabile.Sunucu/           ASP.NET Core; roller api|isci|gecit|hepsi; komutlar tasi|geri-al|tohum
  src/Kabile.Yuk/              yük denemesi konsolu; paket yok
  tests/Directory.Build.props  iki test projesinin ortak test paketleri
  tests/Kabile.Kural.Testler/  birim
  tests/Kabile.Sunucu.Testler/ Birim/ ve Entegrasyon/ klasörü; [Trait("Tur","Birim"|"Entegrasyon")]
```

- **Bağımlılık:** Sunucu → Kural. Testler → sınadıkları proje. Yuk → hiçbiri (yalnızca HTTP ve WebSocket konuşur).
- **`server/Directory.Build.props`:** `Nullable=enable`, `ImplicitUsings=enable`, `TreatWarningsAsErrors=true`, `Deterministic=true`, `InvariantGlobalization=true`. Sonuncusu Türkçe kültürün `"I".ToLower()` tuzağını kapatır; dize karşılaştırması her yerde `StringComparison.Ordinal`. `server/tests/Directory.Build.props` önce üsttekini içe alır (`GetPathOfFileAbove`), sonra bölüm 2'deki üç test paketini sabit sürümle ekler.
- **Çekirdeğin saflığını test korur** (`KuralSafligiTesti`): `Kabile.Kural` derlemesi yalnızca `System.*` ve `netstandard` derlemelerine başvurur. Kaynakta şunlar geçmez: `DateTime.Now`, `UtcNow`, `TimeProvider`, `Random`, `Guid.NewGuid`, `Stopwatch`, `Environment.TickCount`, `Task`, `File.`, `Dictionary<` (sırası belirsiz; yerine `ImmutableSortedDictionary`).

## 2. Kütüphaneler (sabit sürüm, kurulumda doğrulanacak)

| Proje | Paket | Sürüm | Neden |
| --- | --- | --- | --- |
| Kabile.Sunucu | Npgsql | 10.0.0 | PostgreSQL sürücüsü; `LISTEN/NOTIFY`, danışma kilidi |
| Kabile.Sunucu | Dapper | 2.1.66 | SQL sonucunu kayda eşler; başka bir şey yapmaz |
| Kabile.Sunucu | RabbitMQ.Client | 7.1.2 | Resmî istemci; 7.x'te yayıncı onayı `BasicPublishAsync` içinde beklenir |
| testler (ortak props) | Microsoft.NET.Test.Sdk / xunit / xunit.runner.visualstudio | 17.14.1 / 2.9.3 / 3.1.4 | Test çalıştırıcı |
| Kabile.Sunucu.Testler | Microsoft.AspNetCore.Mvc.Testing | 10.0.0 | API, işçi ve geçidi test içinde tek süreçte kurar |

**Kullanılmayanlar:** Orleans, Akka.NET, MassTransit, MediatR (P9); EF Core (ADR-0011); SignalR (ince bildirime ham WebSocket yeter, ek istemci kütüphanesi istemez); FluentAssertions (8. sürümde lisansı değişti, `Assert` yeter); Testcontainers (testler compose'daki servisleri kullanır). JSON için `System.Text.Json`, saat için `TimeProvider`, sıralı koleksiyon için `System.Collections.Immutable`; üçü de yerleşiktir.

## 3. Kural çekirdeği ve üç kalıp

**Tipler (`Kabile.Kural`):** `An` (Unix milisaniyesi, `long`). `KoyDurumu` (kimlik, sahip, sürüm, `ImmutableSortedDictionary<string, AkanKaynak>`, yapı seviyeleri, yapım kuyruğu, evdeki birlik). `AkanKaynak(long Miktar, long OranSaatte, long Tavan, An SonHesap)`, miktar binde bir birimde tam sayı (6.2). `Icerik` (sunucu JSON'dan yükler, çekirdeğe nesne verir). Soyut `Girdi` kaydı (`An`, `SiraNo`, `IlgiliKoyler`) ve mühürlü alt kayıtları: komut `YapiEkle`, `OrduGonder`; olay `YapiBitti`, `OrduVardi`, `OrduDondu`. `Sonuc(DegisenKoyler, YeniOlaylar, GidenOlaylar, YeniRaporlar, KomutSonucu)`. `Gorunum.Olustur(koy, an, icerik)` API okuması için o anki sayıları, kuyruk bitişlerini ve geçerlilik sonunu döner, hiçbir şey yazmaz.

**Kalıp 1, olayın kendi anıyla hesap (`Kural.Uygula(dunya, girdi, icerik)`):** ilk satır `var oAnki = dunya.Ilerlet(girdi.An);`, ardından tek bir `switch` ifadesi her girdi türünü kendi sınıfına yollar (`Yapim.Ekle/Bitir`, `Sefer.Gonder/Var/Don`); bilinmeyen tür istisna atar ve `TumGirdiTurleriTesti` her alt türün bir dalı olduğunu yansımayla sınar. Çekirdekte zamanın tek kaynağı `girdi.An`dır.
- **Akan üretim (`AkanUretim.cs`):** `miktar(an) = min(tavan, miktar + oran × (an − sonHesap) / 3 600 000)`, tam sayı, aşağı yuvarlama. Köy yalnızca oranı ya da miktarı değişince yeniden çapalanır (4.2); okuma çapayı değiştirmez. Varışta hedef köy önce o ana getirilir, savaş ve ganimet o anki stoğa göredir.
- **Ret kuralda:** yetki (köy sahibi komutun oyuncusu mu), yetersiz kaynak, dolu kuyruk, yetersiz birlik. Ret gerekçeli `KomutSonucu` döner, durum değişmez.

**Kalıp 2, sıra ve etki anı (`ZamanCizgisi.cs`, saf):** `Karsilastir` önce `An`, sonra `SiraNo`. `EtkiAni(kabulAni, sonIslenenAn) = max(...)`: zaman geriye akmaz (5.1). İşçinin SQL'i aynı sırayı uygular; entegrasyon testi eşliği sınar.

**Kalıp 3, zamanlı olay döngüsü ve tek yazıcı (`Sunucu/Isci/ZamanliOlayDongusu.cs`, `BackgroundService`):**

```csharp
await using var kilit = await _yaziciKilidi.AlAsync(dur);      // pg_advisory_lock: dünyada tek yazıcı
var sonAn = await _girdiler.SonIslenenAnAsync(dur);
while (!dur.IsCancellationRequested)
{
    var simdi = An.Kimden(_saat.GetUtcNow());                  // saat dışarıdan: TimeProvider
    await using var tx = await _vt.BeginTransactionAsync(dur);
    var girdi = await _girdiler.SiradakiAsync(tx, simdi, dur); // komut ya da vakti gelen olay; (an, sira_no) en küçüğü
    if (girdi is null) { await tx.RollbackAsync(dur); await _uyandirici.BekleAsync(dur); continue; }
    var an = ZamanCizgisi.EtkiAni(girdi.An, sonAn);
    var dunya = await _koyler.OkuAsync(tx, girdi.IlgiliKoyler, dur);
    var sonuc = Kural.Uygula(dunya, girdi with { An = an }, _icerik);
    await _depo.YazAsync(tx, girdi, an, sonuc, dur);           // köyler (surum+1), olaylar, raporlar, "işlendi", giden kutusu
    await tx.CommitAsync(dur);                                 // hepsi ya da hiçbiri
    sonAn = an;
}
```

- `_uyandirici.BekleAsync`: `LISTEN girdi` bağlantısında `WaitAsync`, en çok `min(1 sn, sonraki olay anı − şimdi)`.
- **Zehirli girdi:** çekirdek istisna atarsa işlem geri alınır, girdi ayrı işlemde `hata` metniyle işaretlenip atlanır, `Error` log düşülür; dünya donmaz. Yeniden işleme iskeletin dışındadır. Bellek önbelleği yok; köyler her girdide okunur.

## 4. Tablo şeması ve taşıma

Taşımalar `Kabile.Sunucu/Veri/Tasimalar/` altında gömülü kaynaktır: `0001_baslangic.sql` ve `0001_baslangic.geri.sql`. `Tasiyici` (~80 satır, paket yok) `sema_surumu(surum int PK, ad text, uygulandi timestamptz)` tablosuna bakar, eksikleri sırayla, her birini kendi işleminde ve danışma kilidi altında uygular; `geri-al <hedef>` geri dosyalarını tersten çalıştırır. Roller açılışta `max(surum) >= beklenen` denetler, değilse çıkar. Üç adımlı taşıma kuralı (teknoloji-karari.md) aynen geçerlidir.

```sql
CREATE SEQUENCE girdi_sira;                                   -- komut ve olay için ortak sıra no
CREATE TABLE koy (id uuid PRIMARY KEY, sahip uuid NOT NULL, surum bigint NOT NULL,
  durum jsonb NOT NULL, durum_sema smallint NOT NULL, kural_surumu text NOT NULL);
CREATE TABLE gelen_kutusu (oyuncu uuid, istek_kimligi uuid, PRIMARY KEY (oyuncu, istek_kimligi),
  sira_no bigint NOT NULL UNIQUE DEFAULT nextval('girdi_sira'), tur text NOT NULL, govde jsonb NOT NULL,
  govde_ozeti bytea NOT NULL, kabul_ani timestamptz NOT NULL DEFAULT now(), etki_ani timestamptz,
  islendi_ani timestamptz, sonuc jsonb, hata text);
CREATE TABLE olay (sira_no bigint PRIMARY KEY DEFAULT nextval('girdi_sira'), an timestamptz NOT NULL,
  tur text NOT NULL, govde jsonb NOT NULL, kural_surumu text NOT NULL, neden_sira_no bigint NOT NULL,
  islendi_ani timestamptz, hata text);
CREATE TABLE rapor (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, an timestamptz NOT NULL,
  saldiran_koy uuid NOT NULL, savunan_koy uuid NOT NULL, govde jsonb NOT NULL);
CREATE TABLE giden_kutusu (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, tur text NOT NULL,
  govde jsonb NOT NULL, yaratildi timestamptz NOT NULL DEFAULT now(), gonderildi_ani timestamptz);
CREATE INDEX ON gelen_kutusu (kabul_ani, sira_no) WHERE islendi_ani IS NULL;
CREATE INDEX ON olay (an, sira_no) WHERE islendi_ani IS NULL;
CREATE INDEX ON giden_kutusu (id) WHERE gonderildi_ani IS NULL;
```

Köy durumu `durum_sema` ile sürümlü tek JSONB satırıdır: iskelette şema değişikliğini azaltır, `psql` ile okunur; ayrık tablolara bölmek ileride bir taşımadır (ADR-0011). `islendi_ani` işçide `clock_timestamp()` ile yazılır. Oyuncu tablosu yok; köyün `sahip` alanı yeter.

## 5. Roller

- **API (`Api/KomutUclari.cs`, `Api/OkumaUclari.cs`):** `POST /komut` gövdesi `{istekKimligi, tur, govde}`. Biçim denetimi, `INSERT ... ON CONFLICT DO NOTHING`, satırı oku, `NOTIFY girdi`. Karar saf `IstekTekilligi.Karar(satir, gelenOzet)` ile: yeni, ilk sonucu dön, işleniyor, farklı gövde (409). Sonucu 50 ms aralıkla en çok 2 sn bekler, aşılırsa 202 "işleniyor". Ayrıca `GET /komut/{istekKimligi}`, `GET /koy/{id}` (`Gorunum.Olustur`, `an` = PostgreSQL `now()`), `GET /koy/{id}/raporlar`.
- **Aktarıcı (`Isci/Aktarici.cs`, işçi sürecinde ayrı `BackgroundService` ve ayrı danışma kilidi):** gönderilmemiş satırları `id` sırasıyla 100'lük partilerle okur; her birini `kabile.olaylar` (topic, kalıcı) değişimine `olay.<tur>` anahtarı, kalıcı ileti ve `MessageId = id` ile yayımlar, onayı bekler, sonra işaretler. `NOTIFY giden` ya da 1 sn yoklamayla uyanır. `YayimlaAsync(satir)` ile `IsaretleAsync(id)` ayrı yöntemdir (çift teslim testi için).
- **Geçit (`Gecit/BildirimGecidi.cs`):** `/ws?oyuncu=` ile ham WebSocket (`app.UseWebSockets()`), oyuncu başına bağlantı listesi. RabbitMQ'da sunucu adlı, özel, kendiliğinden silinen kuyruk (`olay.#`), ön getirme 100, elle onay. Son 5000 ileti kimliğini bellekte tutar, tekrarı atar. İstemciye `{olayKimligi, tur, koyId, koySurumu, olayAni, metinAnahtari, gec}` gider; `gec`, işleme ile olay anı farkı 60 sn'yi aşınca doğrudur. `ilgiliOyuncular` yalnızca yönlendirmede kullanılır.
- **Komutlar:** `tasi`, `geri-al <surum>`, `tohum <n>`. Tohum belirlenimli kimlik üretir: oyuncu i `00000000-0000-0000-0000-{i:X12}`, köyü `00000000-0000-0000-0001-{i:X12}` (on altılık: bölüm baytı i % 256, oyuncular 256 bölüme yayılır; KAON-0034 K10 ölçümünde onluk biçimin yalnız 100 bölüm verdiği görüldü); `Kabile.Yuk` aynı formülü kullanır.
- **Compose (`server/docker-compose.yml`):** `postgres` (`postgres:17-alpine`, `127.0.0.1:5432`, `pgveri` birimi, `pg_isready`), `rabbitmq` (`rabbitmq:4.1-management-alpine`, `127.0.0.1:5672` ve `15672`, `rabbitmq-diagnostics -q ping`), `tasima` (komut `tasi`, bir kez çalışır), `api` (`127.0.0.1:8080`), `isci`, `gecit` (`127.0.0.1:8081`). Son dördü aynı yerel imajdır; roller `tasima` için `service_completed_successfully` bekler. `Dockerfile` iki aşamalı: `mcr.microsoft.com/dotnet/sdk:10.0` ile `publish`, `mcr.microsoft.com/dotnet/aspnet:10.0` ile çalışma, içerik dosyası kopyalanır. Ayarlar ortam değişkeniyle: `ConnectionStrings__Vt`, `Rabbit__Uri`, `Icerik__Dosya`. Yerel bağlantı bilgisi tek sabittir: yalnızca 127.0.0.1'e bağlı geliştirme kapsayıcıları için `kabile` kullanıcısı ve yerel parola (değeri depoda yazılmaz, `.env.example` içindeki boş parola satırından doldurulur); gerçek bir sır değildir, üretim parolası işletme ekibi'nın ortam değişkenidir.

## 6. İçerik dosyası

`server/icerik/iskelet-yer-tutucu.json`. İlk alan `"_not": "ISKELET ICIN YER TUTUCU ICERIK VERISI, KURAL DEGIL. Gercek degerler game-design-systems'tan gelir."`; `icerikSurumu: "iskelet-0"` köyün `kural_surumu` alanına yazılır. Adlar bilerek anlamsızdır. Sayılar yalnızca testi hızlı ve elle hesaplanır kılar: `kaynak-a` başlangıç 1000, saatte 3600 (saniyede 1), tavan 10000; `yapi-a` süre 5 sn, bedel 100 `kaynak-a`, her seviye `kaynak-a` oranına +3600; `yapimKuyruguKapasitesi` 1; `birlik-a` köy başına 100, taşıma 10; `yuruyusSuresi` 3 sn sabit (mesafe yok).

**Savaş (en basit belirlenimli biçim):** saldıran sayısı savunandan büyükse savunan sıfırlanır, saldıran savunan sayısı kadar kaybeder, ganimet `min(stok, kalan × taşıma)`. Değilse (eşitlik dahil) saldıranın hepsi düşer, savunan saldıran sayısı kadar kaybeder. Gerçek savaş kuralı game-design-systems'ındır.

## 7. Testler

**Birim** (`Kabile.Kural.Testler` ve `Kabile.Sunucu.Testler --filter Tur=Birim`; veritabanı ve saat yok, an parametredir):
- Akan üretim: verilen anda beklenen miktar, tavanda durma, yapı bitince oran artışı, okumanın çapayı değiştirmemesi.
- Aynı köye aynı anda iki saldırı: eşit `An`, farklı `SiraNo`; ikinci savaş birincinin bıraktığı köye karşı çözülür, ordular toplanmaz, iki rapor çıkar; girdiler ters verilse de `ZamanCizgisi` sırası aynı sonucu verir.
- Çift istek kimliği: `IstekTekilligi.Karar`ın dört durumu; kuralda ikinci savunma (kuyruk doluyken ikinci "yapı ekle" gerekçeli ret).
- Sunucu kapalıyken geçen zaman: üç olay ve araya düşen bir komut, "şimdi" son olaydan çok sonrayken toplu işlenir; sonuç her girdinin kendi anında işlendiği koşuyla bayt bayt aynıdır. `EtkiAni` geriye akmaz.
- `TumGirdiTurleriTesti`, `KuralSafligiTesti`; içerik dosyası yüklenir ve `_not` alanı vardır.

**Entegrasyon** (`--filter Tur=Entegrasyon`; compose'daki gerçek PostgreSQL ve RabbitMQ). Fikstür her sınıf için `kabile_test_<guid>` veritabanı açar, taşır, sonda siler; değişim adı `kabile.olaylar.test.<guid>`. `WebApplicationFactory<Program>` rolü `hepsi` ile kurar (`public partial class Program`; test projesinin Sdk'sı `Microsoft.NET.Sdk.Web`).
- Uçtan uca: tohum 2; "yapı ekle" 200 ve kabul; ~5 sn içinde WebSocket'e `yapi-bitti`; okumada seviye 1, yeni oran, iki okuma arasında `oran × süre` artış. "Ordu gönder" sonrası iki oyuncuya savaş bildirimi, rapor satırı, dönüşte birlik ve ganimet.
- Çift istek: aynı kimlikle iki eşzamanlı POST tek satır ve tek etki; farklı gövde 409.
- Outbox çift teslim: satır `YayimlaAsync` ile iki kez yayımlanır (işaretlemeden düşme benzetimi); test tüketicisi aynı `MessageId`li iki teslim görür, WebSocket istemcisi tek bildirim alır.
- Kapalı işçi: işçi durur, komut yazılır ve olay vakti geçer, işçi açılır; işleme sırası `(an, sira_no)` ve `etki_ani` beklendiği gibidir.

## 8. Yük denemesi (P11: anlık 500 eşzamanlı)

`Kabile.Yuk` paket istemeyen bir .NET konsoludur (`HttpClient`, `ClientWebSocket`). Compose ayakta ve `tohum` çalışmış olmalı.

| Ölçü | işletme ekibi (1000) | Bizim senaryo | Gerekçe |
| --- | --- | --- | --- |
| Bağlantı | 1000 | 500 ana koşu; 1000 pay koşusu | P11 birebir; 1000 koşusu iki kat payı ve işletme ekibi'yla karşılaştırmayı verir |
| Saniyede komut | 100 | 50 sürekli (10 dk), 100 tepe (1 dk) | işletme ekibi'nın oranı oyuncu başına saniyede 0,1 (on saniyede bir komut); 500'e uygulandı, tepe iki kat |
| Aynı ana düşen olay | 500 | 500 varış aynı saniyede, 50 hedef köye | Azaltılmadı: yığılma oyuncu sayısıyla değil, koordineli saldırıyla büyür |
| Yakalama | yok | işçi 5 dk kapalıyken komut sürer | 5.5'in ölçütü: birikimin erime süresi |

Karışım: komutların %70'i "yapı ekle", %30'u "ordu gönder"; her istemci bildirim alınca köyünü okur. Ana koşu sonunda 500 "ordu gönder" bir saniye içinde yollanır; gerçekleşen yayılma rapora yazılır.

**Raporlanacak sayılar** (`server/yuk-sonuclari/<tarih>.md`): komut gecikmesi p50/p95/p99 ve 202 oranı; okuma gecikmesi p50/p95/p99; olay gecikmesi p50/p95/p99 iki biçimde: uçtan uca (olay anı → WebSocket varışı) ve işçi payı (`islendi_ani − an`, bölüm 9'daki SQL); hata oranı (5xx, 10 sn zaman aşımı, beklenmedik WebSocket kopması / toplam); aynı-an yığınının ve yakalamanın erime süresi; bellek ve CPU (Yuk 15 sn'de bir `docker stats --no-stream` çalıştırır; servis başına en yüksek ve ortalama); makinenin çekirdek ve bellek bilgisi. Yuk sunucuyla aynı makinede koştuğu için sonuç kötümserdir; VPS'te yineleme işletme ekibi'nındır. **Öneri eşikler (Patron onayı yok):** komut p95 < 500 ms, uçtan uca olay p95 < 2 sn, hata < %0,1, 500'lük yığın 10 sn içinde erir.

## 9. Uzmanın çalıştıracağı komutlar

Hepsi şirket klasöründen, birebir. Şablon dosyalarını (`Class1.cs`) uzman siler ya da içeriğini değiştirir. Yakalama ölçümünde `stop isci` Yuk koşarken ikinci kabukta verilir, 5 dk sonra `start isci`. `geri-al 0` yalnızca geri dönüşü sınar, ardından `tasi` yeniden çalışır.

```
dotnet new sln -n Kabile -o server --format slnx
dotnet new classlib -n Kabile.Kural -o server/src/Kabile.Kural -f net10.0
dotnet new web -n Kabile.Sunucu -o server/src/Kabile.Sunucu -f net10.0
dotnet new console -n Kabile.Yuk -o server/src/Kabile.Yuk -f net10.0
dotnet new classlib -n Kabile.Kural.Testler -o server/tests/Kabile.Kural.Testler -f net10.0
dotnet new classlib -n Kabile.Sunucu.Testler -o server/tests/Kabile.Sunucu.Testler -f net10.0
dotnet sln server/Kabile.slnx add server/src/Kabile.Kural server/src/Kabile.Sunucu server/src/Kabile.Yuk server/tests/Kabile.Kural.Testler server/tests/Kabile.Sunucu.Testler
dotnet add server/src/Kabile.Sunucu reference server/src/Kabile.Kural
dotnet add server/tests/Kabile.Kural.Testler reference server/src/Kabile.Kural
dotnet add server/tests/Kabile.Sunucu.Testler reference server/src/Kabile.Sunucu server/src/Kabile.Kural
dotnet add server/src/Kabile.Sunucu package Npgsql --version 10.0.0
dotnet add server/src/Kabile.Sunucu package Dapper --version 2.1.66
dotnet add server/src/Kabile.Sunucu package RabbitMQ.Client --version 7.1.2
dotnet add server/tests/Kabile.Sunucu.Testler package Microsoft.AspNetCore.Mvc.Testing --version 10.0.0
dotnet restore server/Kabile.slnx
dotnet build server/Kabile.slnx -c Release --no-restore
dotnet test server/tests/Kabile.Kural.Testler
dotnet test server/tests/Kabile.Sunucu.Testler --filter Tur=Birim
docker compose -f server/docker-compose.yml up -d postgres rabbitmq
dotnet test server/tests/Kabile.Sunucu.Testler --filter Tur=Entegrasyon
docker compose -f server/docker-compose.yml up -d --build
docker compose -f server/docker-compose.yml ps
docker compose -f server/docker-compose.yml logs --tail 200 api isci gecit
dotnet run --project server/src/Kabile.Sunucu -- tasi
dotnet run --project server/src/Kabile.Sunucu -- geri-al 0
dotnet run --project server/src/Kabile.Sunucu -- tohum 1000
dotnet run --project server/src/Kabile.Yuk -c Release -- --oyuncu 500 --komut-hizi 50 --tepe-hizi 100 --sure 600 --ayni-an 500
dotnet run --project server/src/Kabile.Yuk -c Release -- --oyuncu 1000 --komut-hizi 100 --tepe-hizi 200 --sure 300 --ayni-an 500
docker compose -f server/docker-compose.yml stop isci
docker compose -f server/docker-compose.yml start isci
docker compose -f server/docker-compose.yml exec postgres psql -U kabile -d kabile -c "SELECT percentile_cont(ARRAY[0.5,0.95,0.99]) WITHIN GROUP (ORDER BY extract(epoch FROM islendi_ani - an)) FROM olay WHERE islendi_ani IS NOT NULL"
docker stats --no-stream
docker compose -f server/docker-compose.yml down
```

## 10. Sıralı uygulama kalemleri

| # | Kalem | Kabul ölçütü | Maliyet | Uzman |
| --- | --- | --- | --- | --- |
| 1 | Çözüm iskeleti: bölüm 9'un ilk on dört komutu, iki `Directory.Build.props`, içerik dosyası | `dotnet build` uyarısız; `Kabile.Kural` csproj'unda paket ve proje başvurusu yok | küçük | game-development-engine (kapsam genişletmesi sonrası) |
| 2 | Kural çekirdeği: tipler, `Kural.Uygula`, `AkanUretim`, `Yapim`, `Sefer`, `Savas`, `ZamanCizgisi`, `Gorunum` ve birim testleri | Bölüm 7'nin birim maddeleri yeşil; çekirdekte saat, rastgelelik, G/Ç yok | orta | aynı |
| 3 | Şema ve taşıyıcı: iki SQL dosyası, `Tasiyici`, `tasi`, `geri-al`, `tohum` | Boş veritabanında `tasi`, `geri-al 0`, `tasi` hatasız; `tohum 1000` 1000 köy yazar | küçük | aynı |
| 4 | API ve gelen kutusu: `IstekTekilligi`, uçlar, sonuç bekleme | Çift istek ve farklı gövde testleri yeşil; okuma hiçbir şey yazmaz | orta | aynı |
| 5 | İşçi: `YaziciKilidi`, `ZamanliOlayDongusu`, depo, zehirli girdi | İkinci işçi kilidi alamaz, bekler; kapalı işçi testi yeşil | orta | aynı |
| 6 | Aktarıcı ve geçit | Outbox çift teslim testi yeşil; RabbitMQ dururken oyun sürer, açılınca birikim gider | orta | aynı |
| 7 | Compose, Dockerfile, uçtan uca entegrasyon testi | `docker compose up -d --build` tek komutla ayağa kalkar; uçtan uca test yeşil | orta | aynı |
| 8 | `Kabile.Yuk` ve iki koşu | Bölüm 8'in bütün sayıları raporda; koşulamayan ölçü "ölçülmedi" diye yazılır | orta | ledger kalem 5'in sahibi (HR kararı) |
| 9 | İskelet incelemesi | Bulgular `dosya:satır` ile, engelleyici ve öneri ayrı | küçük | game-development-architect |

**Açık sorular (Patron):** öneri eşikler (bölüm 8) kabul ölçütü olsun mu? Yük denemesi geliştirme makinesinde mi, işletme ekibi'nın VPS'inde mi koşsun?
