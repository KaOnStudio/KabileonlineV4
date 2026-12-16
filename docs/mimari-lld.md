# Alt seviye tasarım (LLD): iskeletteki gerçek koddan

Direktif: KAON-0031, kalem 4. Durum: **anlatım**; yeni karar yok. Kaynak `server/src/` (Kabile.Kural, Kabile.Sunucu, Kabile.Yuk); yalnızca sınıf imzaları ve döngü gövdeleri okundu. **Testleri çalıştırmadım, kod yalnız okundu.** Üst düzey görünüm: [mimari-hld.md](mimari-hld.md). Tarif: [iskelet-tarifi.md](iskelet-tarifi.md). Karar özeti: [mimari-kararlar.md](mimari-kararlar.md). Tablo şeması: [mimari-er.md](mimari-er.md). işletme ekibi'ya devir: [mimari-işletme ekibi.md](mimari-işletme ekibi.md).

## Özet

- Tek .NET 10 çözümü, tek ikili, dört rol (`api`, `isci`, `gecit`, `hepsi`); rol `Ayarlar.Rol` ile seçilir ve hangi `BackgroundService`'lerin açılacağını belirler (`Program.cs:22-83`).
- Oyun kuralı `Kabile.Kural` içinde saf statik sınıflardır; durum yazan her şey `Kabile.Sunucu/Isci` altındadır. **Dünyayı `ZamanliOlayDongusu` yazar**; kilidi PostgreSQL danışma kilidiyle alır. Tek istisna `tohum` komutudur: kilitsiz `koy`'a INSERT eder, `ON CONFLICT DO NOTHING` ile zararsızdır (`Veri/Tohum.cs:24-54`; [kod denetimi](inceleme-KAON-0031-kod.md) F4).
- Kodda **hiç `interface` yok** (Grep: 0). Bağımlılıklar somut sınıf; dış soyutlama yalnız `TimeProvider` ve `NpgsqlDataSource`. Bu bir bulgudur, karar değil: testler gerçek PostgreSQL ve RabbitMQ'ya dayanır (tarif §7).
- Hata modeli: **sabit bekleme + sınırsız yeniden deneme**, artan bekleme ve devre kesici yok. Bildirim kaybolabilir sayılır; durum ve komut kaybolmaz.
- Bu belge **7 kalemi "tarifte/ADR'de var, kodda yok"**, **7 çelişkiyi** ve **8 açık soruyu** listeler (son bölüm).

## 1. Çözüm yapısı ve katmanlar

| Proje | Katman | İçerik (dosya) | Bağımlılık |
| --- | --- | --- | --- |
| `Kabile.Kural` | Kural çekirdeği (saf) | `Kural`, `AkanUretim`, `Yapim`, `Sefer`, `Savas`, `ZamanCizgisi`, `Gorunum`, `Icerik`, `Girdi` kayıtları, `Dunya`, `KoyDurumu` | Yok |
| `Kabile.Sunucu/Api` | Giriş | `KomutUclari`, `OkumaUclari`, `IstekTekilligi`, `SonucBekleyici` | Kural, Npgsql, Dapper |
| `Kabile.Sunucu/Isci` | Yazıcı ve aktarma | `ZamanliOlayDongusu`, `YaziciKilidi`/`KilitTutucu`, `Uyandirici`, `GirdiDeposu`, `KoyDeposu`, `SonucDeposu`, `Aktarici` | Kural, Npgsql, Rabbit |
| `Kabile.Sunucu/Gecit` | Bildirim | `GecitTuketici`, `BildirimGecidi`, `BildirimIletisi`, `SonKimlikler`, `GecitUclari` | RabbitMQ.Client |
| `Kabile.Sunucu/Rabbit`, `Veri` | Altyapı | `RabbitBaglantisi`; `GirdiKodu`/`KoyKodu`, `Tasiyici`, `Tohum`, `Komutlar` | Npgsql, RabbitMQ.Client |
| `Kabile.Yuk` | Yük aracı | Konsol; yalnız HTTP ve WebSocket konuşur | Yok |

Başlangıçta `Komutlar.CalistirAsync` (`tasi`, `geri-al <n>`, `tohum <n>`, `saglik <url>`) ilk çalışır; komut değilse sunucu açılır (`Program.cs:10-12`). `SemaDenetimi` her rolde şemanın beklenen sürümde olduğunu denetler, değilse süreç açılmaz (`Program.cs:91-103`). Ayarlar ortam değişkeniyle gelir: `ConnectionStrings__Vt`, `Rabbit__Uri`, `Rol` (`Ayarlar.cs:22-38`). PostgreSQL bağlantı havuzu tavanı rol başınadır: api 30, isci 15, gecit 5 (`Ayarlar.cs:41-47`).

## 2. Ana sınıflar ve ilişkileri

```mermaid
classDiagram
  class Program
  class Ayarlar
  class SemaDenetimi
  class Tasiyici
  class ZamanliOlayDongusu {
    <<BackgroundService>>
    ExecuteAsync()
    DonAsync()
    BirAdimAsync()
  }
  class YaziciKilidi
  class KilitTutucu
  class Uyandirici {
    BaslatAsync()
    BekleAsync()
  }
  class GirdiDeposu {
    SonIslenenAnAsync()
    SiradakiAsync()
    SonrakiOlayAniAsync()
  }
  class KoyDeposu {
    OkuAsync()
  }
  class SonucDeposu {
    YazAsync()
    ZehirliIsaretleAsync()
  }
  class Kural
  class ZamanCizgisi
  class Aktarici {
    <<BackgroundService>>
    BirPartiAsync()
    YayimlaAsync()
    IsaretleAsync()
  }
  class RabbitBaglantisi {
    YayimlaAsync()
    DegisimTanimlaAsync()
  }
  class GecitTuketici {
    <<BackgroundService>>
    ExecuteAsync()
    AlindiAsync()
  }
  class BildirimGecidi {
    BaglantiYonetAsync()
    GonderAsync()
  }
  class SonKimlikler
  class BildirimIletisi
  class KomutUclari
  class SonucBekleyici {
    <<BackgroundService>>
    Kaydol()
    Bildir()
  }
  class IstekTekilligi
  Program --> Ayarlar : okur
  Program --> SemaDenetimi : kaydeder
  SemaDenetimi --> Tasiyici : surum_sorar
  ZamanliOlayDongusu --> YaziciKilidi : kilit_alir
  YaziciKilidi --> KilitTutucu : uretir
  ZamanliOlayDongusu --> Uyandirici : bekler
  ZamanliOlayDongusu --> GirdiDeposu : okur
  ZamanliOlayDongusu --> KoyDeposu : okur
  ZamanliOlayDongusu --> SonucDeposu : yazar
  ZamanliOlayDongusu ..> ZamanCizgisi : komut_etki_ani
  ZamanliOlayDongusu ..> Kural : cagirir
  Aktarici --> RabbitBaglantisi : yayimlar
  Aktarici --> Uyandirici : bekler
  Aktarici --> YaziciKilidi : ayri_anahtar
  GecitTuketici --> RabbitBaglantisi : tuketir
  GecitTuketici --> BildirimGecidi : iletir
  GecitTuketici --> SonKimlikler : tekrar_atar
  GecitTuketici ..> BildirimIletisi : cevirir
  KomutUclari --> SonucBekleyici : bekler
  KomutUclari ..> IstekTekilligi : karar
```

Diyagramda üyesiz görünen `Kural`, `ZamanCizgisi`, `BildirimIletisi`, `KomutUclari`, `IstekTekilligi` statik sınıflardır (`Kural.Uygula`, `ZamanCizgisi.EtkiAni`, `BildirimIletisi.Olustur`, `IstekTekilligi.Karar`). `Kural.Uygula` girdiyi `Yapim.Ekle/Bitir` ve `Sefer.Gonder/Var/Don` dallarına yollar; `Sefer.Var` `Savas.Coz/Ganimet` çağırır (`Kural.cs:10-23`, `Savas.cs:14-20`). `ZamanCizgisi.Karsilastir/Sirala` sunucuda çağrılmaz, yalnız testte; sırayı işçide SQL uygular (`Depolar.cs:49`, `ZamanCizgisi.cs:10-16`).

## 3. Tek yazıcı döngüsü (`ZamanliOlayDongusu`)

> **Not (KAON-0034):** Bu bölüm ve bölüm 4, KAON-0031 iskeletinin **tek yazıcılı** halini anlatır (bu kalemde kod yeniden okunmadı; uygulama sürüyor). [ADR-0012](adr/ADR-0012-olceklenen-olay-isleme.md) (öneri) onaylanıp [tarif](olcekli-isleme-tarifi.md) uygulanınca değişenler: adım 2 `YaziciKilidi` yerine `BolumSahipligi` olur (bölüm başına danışma kilidi, işçi kotası, K4); döngü sahip olunan bölüm kümesiyle çalışır ve `sonAn` bölüm başına tutulur (K5); aktarıcı kilidi (`Aktarici`) tek etkin kopya olarak kalır (K6). Kapanışta işçi bölümlerini bırakır. Kod değiştikçe bu bölüm koddan yeniden yazılır (sahibi game-development-engine).

Dış döngü `ExecuteAsync` (`ZamanliOlayDongusu.cs:23-51`), iç döngü `DonAsync` (`:53-72`):

1. `Uyandirici.BaslatAsync` arka planda `LISTEN girdi` açar (`:25`, `Uyandirici.cs:14,22-35`).
2. `YaziciKilidi.AlAsync`: ayrı bağlantıda `pg_try_advisory_lock(7002001)` 200 ms aralıkla yoklanır; ikinci işçi burada bekler (`YaziciKilidi.cs:18-24`, `Ayarlar.cs:53`).
3. `GirdiDeposu.SonIslenenAnAsync` bir kez okunur: işlenmiş komutların `etki_ani` ve hatasız olayların `an` değerinin en büyüğü (`Depolar.cs:25-37`).
4. İç döngü `BirAdimAsync` çağırır; girdi bulunduysa hemen yenisine geçer. Bulunmadıysa `min(sonraki olay anı - şimdi, 1 sn)` kadar, alt sınır 5 ms, `Uyandirici.BekleAsync` ile bekler (`:66-70`). Bildirim yoksa en çok 1 sn sonra yoklar.
5. Kapanışta `await using` kilidi `pg_advisory_unlock` ile bırakır; bağlantı koptuysa kilit sunucuda zaten düşmüştür (`YaziciKilidi.cs:42-56`).

**Çit:** işlem, kilidi tutan bağlantıda açılır (`:80-81`). Kilit sessizce düşerse bağlantı da düşer ve eski işçi yazamaz. Havuzdan ayrı bağlantı kullanılsaydı bu garanti olmazdı.

## 4. Zamanlı olay işleyicisi (`BirAdimAsync`, `:75-118`)

Bir adım bir veritabanı işlemidir; toplu işlem yok (işletme 8.2, adım 2 henüz uygulanmadı).

> **Not (KAON-0034):** ADR-0012 ile "Seçim" satırı bölümle süzülür ve sıra `(an, kök sıra no, sıra no)` olur; olay anı dizini kullanacak biçimde doğrudan karşılaştırılır (tarif K2). `OrduVardi` yalnız savunanı yazar, dönüş `OrduDondu` ile saldıranın bölümüne gider (K3). Akış: [mimari-sequence.md](mimari-sequence.md) bölüm 6.

| Adım | Ne olur | Kod |
| --- | --- | --- |
| "Şimdi" | `TimeProvider` saati; `sonAn`dan geriye gitmez | `:77-78` |
| Seçim | `GirdiDeposu.SiradakiAsync`: gelen kutusunda işlenmemiş **bütün** komutlar ile `an <= şimdi` olan işlenmemiş olaylar, `ORDER BY an, sira_no LIMIT 1`; komutun anı `kabul_ani` | `Depolar.cs:39-53` |
| Etki anı | **Yalnız komut** için `ZamanCizgisi.EtkiAni(kendiAni, sonAn)`; olay her zaman kendi anıyla çözülür. Olay `sonAn`dan eski görünürse Warning düşer | `:89-97` |
| Çözme | `SiradakiGirdi.Coz(an)` JSON'dan `Girdi` kaydı üretir; `KoyDeposu.OkuAsync` ilgili köyleri okur (bellek önbelleği yok) | `:103-104`, `Depolar.cs:15-17,70-84` |
| Kural | `Kural.Uygula(dunya, girdi, icerik)`: saf; ret `KomutSonucu` ile döner, durum değişmez | `:105` |
| Yazma | `SonucDeposu.YazAsync`: köy `UPDATE ... WHERE surum = @Eski` (sürüm+1); yeni olaylar `olay`a; raporlar `rapor`a; giden olaylar `giden_kutusu`'na ve `NOTIFY giden`; girdi "işlendi"; komutsa `NOTIFY sonuc` | `Depolar.cs:95-202` |
| Kesinleşme | `CommitAsync`; dönen `an` ile `sonAn` yalnız ileri gider | `:116-117` |

Zamanlı olay şöyle doğar: kural `YeniOlaylar` döner (ör. `YapiBitti`, `OrduVardi`); `YazAsync` bunları `olay` satırı yapar; vakti (`an <= şimdi`) gelince aynı döngü, komutlarla tek sırada çözer. Sunucu kapalıyken geçen olaylar açılışta `(an, sira_no)` sırasıyla ve her biri kendi anıyla işlenir.

## 5. Outbox aktarıcısı (`Aktarici`)

- `ExecuteAsync` (`Aktarici.cs:64-96`): `YaziciKilidi(vt, 7002002)` ile ayrı kilit; kilidi alınca `BirPartiAsync` döner; parti boşsa `Uyandirici` (`LISTEN giden`) ile en çok 1 sn bekler (`:73-77`).
- `BirPartiAsync` (`:44-62`): `giden_kutusu`'ndan `id` sırasıyla 100 satır okur (bağlantıyı kapatır), her satır için **sırayla** `YayimlaAsync` sonra `IsaretleAsync`.
- `YayimlaAsync`: yönlendirme anahtarı `olay.<tur>`, `MessageId = satır id`, kalıcı ileti, yayıncı onayı `BasicPublishAsync` içinde beklenir; `mandatory: false` (`RabbitBaglantisi.cs:30-61`, `Aktarici.cs:27-32`).
- Garanti: **en az bir kez**. Yayımlandı ama işaretlenemediyse satır yeniden gider; tüketici `MessageId` ile tekrarı atar. Sıra tek aktarıcı ve `id` sırasıyla korunur.

## 6. WebSocket geçidi

- `GecitTuketici` (`:24-66`): `kabile.olaylar` topic değişimini tanımlar, sunucunun adlandırdığı **özel, kendiliğinden silinen** kuyruğu `olay.#` ile bağlar, ön getirme 100, elle onay. `kanal.IsOpen` her saniye yoklanır; kapanırsa baştan bağlanır.
- `AlindiAsync` (`:68-87`): `SonKimlikler` (son 5000 kimlik, bellekte, `BildirimGecidi.cs:10-25`) tekrarı atar; `BildirimIletisi.Olustur` ileti gövdesinden istemci JSON'unu kurar: `olayKimligi, tur, koyId, koySurumu, olayAni, metinAnahtari, gec`. `gec = islendiAni - olayAni > 60 sn` (varsayılan, `Ayarlar.cs:36`). Bildirim sayı taşımaz (`BildirimGecidi.cs:27`).
- `BildirimGecidi`: oyuncu başına bağlantı sözlüğü; her bağlantıda tek yazıcı semaforu; istemciden gelen hiçbir şey işlenmez, okuma yalnız kopmayı fark etmek içindir (`:69-92`). `/ws?oyuncu=` ile açılır (`:123-141`).
- Geçit durum yazmaz; açılışta yalnız `SemaDenetimi` veritabanına bakar, sonra RabbitMQ'yu dinler.

## 7. Hata ve yeniden deneme tablosu

Bütün bekleme süreleri sabittir; deneme sayısı sınırı yoktur.

| # | Bileşen | Hata | Davranış | Kod yeri |
| --- | --- | --- | --- | --- |
| 1 | `ZamanliOlayDongusu` | `Coz`, `OkuAsync` veya `Kural.Uygula` istisnası (iptal ve `NpgsqlException` hariç) | İşlem geri; girdi `hata` metniyle (500 karakter) "işlendi" sayılır; `LogError`; `sonAn` değişmez; döngü sürer. Komutsa `NOTIFY sonuc` | `ZamanliOlayDongusu.cs:101-113`, `Depolar.cs:205-218` |
| 2 | `ZamanliOlayDongusu` | `NpgsqlException`; `YazAsync` hatası (köy sürüm çakışması dahil); `ZehirliIsaretleAsync` hatası | `DonAsync` düşer, kilit bırakılır, `LogError`, **1 sn bekle**, kilidi yeniden alıp devam. Zehirli UPDATE düşerse aynı girdi yeniden seçilir; sayı sınırı yok, zehirli sayılmaz. UPDATE kalıcı olup yalnız `pg_notify` düşerse girdi seçilmez: istek 2 sn sonra 202, `GET`'te 500 "hata" alır (F8) | `:37-49`, `Depolar.cs:108,208-217` |
| 3 | `ZamanliOlayDongusu` | Durdurma (iptal) | Açık işlem geri alınır, kilit bırakılır, döngü sessizce biter | `:33-36`, `YaziciKilidi.cs:42-56` |
| 4 | `YaziciKilidi` | Kilit başka işçide | 200 ms aralıkla yoklar; kilit bağlantıya bağlı, süreç ölürse kendiliğinden düşer | `YaziciKilidi.cs:11,18-24` |
| 5 | `Uyandirici` | `LISTEN` bağlantısı koptu | `LogWarning`, 1 sn sonra yeniden bağlanır. Bildirim kaybolabilir sayılır: bekleme üst süreyle biter (işçi 1 sn, aktarıcı 1 sn) | `Uyandirici.cs:41-52` |
| 6 | `Aktarici` | RabbitMQ veya veritabanı hatası | `LogWarning`, kilidi bırakır, **2 sn bekle**, kilidi alıp aynı partiyi baştan okur; oyun sürer, satırlar kutuda birikir | `Aktarici.cs:83-94` |
| 7 | `Aktarici` | Yayımlandı, `IsaretleAsync` düştü | Satır yeniden yayımlanır (aynı `MessageId`); tüketici tekrarı atar | `:55-59` |
| 8 | `RabbitBaglantisi` | Bağlantı kurulamadı (5 sn zaman aşımı) veya yayın hatası | Yalnız `BasicPublishAsync` hatasında bağlantı ve kanal sıfırlanır, istisna çağırana gider; sonraki çağrıda sıfırdan kurulur. Kurulum hatasında sıfırlama yok: `_yayinKanali` declare'den önce atanır, declare düşerse yarım kanal kalır (F1; açık iş, aşağıda) | `RabbitBaglantisi.cs:36-45,63-68,82,88-104` |
| 9 | `GecitTuketici` | RabbitMQ yok veya kanal kapandı | Kanal kapanırsa `LogWarning` ve hemen yeniden bağlanma; bağlantı hatasında **2 sn bekle**. Kuyruk özel olduğu için kopukken yayımlanan bildirimler bu geçide **ulaşmaz**. `hepsi` rolünde tek `RabbitBaglantisi` paylaşılır: aktarıcının yayın hatası bağlantıyı yok eder, geçidin kanalı da düşer, ≤1 sn sonra yeniden bağlanır; ayrı rollerde etkisiz (F2) | `GecitTuketici.cs:30,46-47,53-63`, `Program.cs:31`, `RabbitBaglantisi.cs:93-99` |
| 10 | `GecitTuketici` | İleti bozuk veya iletilemedi | `LogWarning`, atlanır, yine de onaylanır; yeniden teslim yok | `:80-86` |
| 11 | `BildirimGecidi` | Gönderim hatası; oyuncu bağlı değil | Yalnız `WebSocketException` ve `ObjectDisposedException`: bağlantı listeden düşer, yeniden denenmez. Başka istisna aynı iletideki sonraki oyuncuları keser (ileti yine onaylanır). `SendAsync`'te zaman aşımı yok: tıkanan istemci tüketiciyi bekletir (F3). Bağlı değil: bildirim sessizce atılır, saklanmaz | `BildirimGecidi.cs:96,106-112`, `GecitTuketici.cs:80-86` |
| 12 | `KomutUclari` | Aynı istek kimliği, aynı gövde | İşlendiyse ilk sonuç; işleniyorsa beklenir. Farklı gövde 409 | `KomutUclari.cs:55,71-78` |
| 13 | `KomutUclari` | Sonuç 2 sn'de gelmedi | 202 "isleniyor"; istemci `GET /komut/{id}` ile sorar. Zehirli komut 500 "hata" | `:88-91,119-120` |
| 14 | `SonucBekleyici` | `LISTEN sonuc` koptu | `LogWarning`, 1 sn sonra bağlanır; bağlanınca bütün bekleyenleri uyandırır, onlar satırı okur | `SonucBekleyici.cs:80,87-97` |
| 15 | `SemaDenetimi` | Şema beklenenden eski | `LogCritical`, süreç açılmaz | `Program.cs:93-99` |

## 8. Tarifte/ADR'de var, kodda yok

| # | Kaynak | Beklenen | Kodda |
| --- | --- | --- | --- |
| Y1 | Tarif §5 | API sonucu 50 ms aralıkla yoklayarak bekler | Yok; `SonucBekleyici` (LISTEN) var; tarif eski (ADR-0005 değişikliği) |
| Y2 | Tarif §3 | Her girdiye `EtkiAni` uygulanır | Yalnız komuta (`ZamanliOlayDongusu.cs:97`) |
| Y3 | ADR-0009, işletme 9.1 | JSON log, istek/oyuncu/olay alanlarıyla | Varsayılan konsol günlüğü (`appsettings.json:2-4`); JSON biçimlendirici yok |
| Y4 | ADR-0009, işletme 9.1 | Her rolde `/metrics` | Yok |
| Y5 | ADR-0009, işletme 9.1 | "Canlı" ve "hazır" uçları | Tek `/saglik`, veritabanına bakmaz (`Program.cs:72`) |
| Y6 | ADR-0009 | İz bağlamı gelen/giden kutusu satırlarında | Şemada alan yok (tarif OpenTelemetry'yi kapsam dışı sayar) |
| Y7 | İşletme 9.4 (#9) | WebSocket kalp atışı ~30 sn | Sunucu ping göndermez; `UseWebSockets()` seçeneksiz (`Program.cs:81`) |

Kodda var, tarifte yok: `saglik` alt komutu, `SonucBekleyici`, `RabbitBaglantisi`, `SemaDenetimi` ayrıntısı, `Anahtarlar` (kilit ve kanal adları, `Ayarlar.cs:51-58`).

## Çelişkiler ve açık sorular

**Çelişkiler** (kod ↔ ADR ↔ tarif). Düzeltmek belge sahibinin işidir; burada yalnız bildirilir.

| # | Çelişki | Kaynaklar |
| --- | --- | --- |
| Ç1 | ADR-0009 ve işletme 8.1, 9.1, 9.2 Go'dan söz eder (`slog`, "aynı Go ikilisi", "Go'da"); dil .NET'tir | ADR-0001 ve kod ↔ ADR-0009, `sunucu-mimarisi-isletme.md` |
| Ç2 | Tarif §5 "50 ms aralıkla" bekler; ADR-0005 değişikliği ve kod `LISTEN sonuc` | Tarif ↔ ADR-0005, `SonucBekleyici.cs:5-8` |
| Ç3 | Tarif §3: her girdi `EtkiAni`ye girer ve çözümde `girdi with { An = an }` kullanılır; kod yalnız komuta uygular, olay kendi anıyla çözülür, çözme `Coz(an)` ile | Tarif ↔ `ZamanliOlayDongusu.cs:89-103` ("mimari 5.1" atfı; 5.1 bu işte okunmadı) |
| Ç4 | Tarif §3: işlem `_vt` üzerinden açılır; kod kilit bağlantısında açar (çit); ADR-0005 çiti anmaz | Tarif, ADR-0005 ↔ `:80-81` |
| Ç5 | Tarif §3: zehirli girdi "ayrı işlemde" işaretlenir; kodda açık işlem yok, tek ifade kilit bağlantısında çalışır. `NpgsqlException` zehirli sayılmaz | Tarif ↔ `Depolar.cs:205-211`, `ZamanliOlayDongusu.cs:107` |
| Ç6 | Tarif §5 compose kapıları `127.0.0.1:5432/5672/8080/8081`; compose varsayılanı 15432, 25672, 18080, 18081 | Tarif ↔ `docker-compose.yml:48,65,88,104` |
| Ç7 | İşletme 9.4 #5 "kalıcı kuyruklar"; kodda değişim ve ileti kalıcı, geçidin kuyruğu özel ve geçici | `sunucu-mimarisi-isletme.md` ↔ `GecitTuketici.cs:35-36` |

**Açık sorular** (karar vermiyorum; sahibi belirtildi)

- **A1** (mimar ve engine): Bölüm 7, satır 2'deki hatalar (ör. kalıcı SQL hatası) aynı girdide sonsuz 1 sn döngüsü yapar ve dünya durur; zehirli işaretlenmez. Sınırlı deneme sonrası zehirli saymak bir öneri olabilir; kuralı sahibi belirler.
- **A2** (engine): `Aktarici` zehirli satır tanımaz; kalıcı hata veren tek satır, `id` sırasıyla arkasındaki bütün bildirimleri tıkar.
- **A3** (mimar): Olay `sonAn`dan eski görünürse kendi anıyla çözülür (`:91-95`). `AkanUretim.MiktarAnda` geri anda miktarı korur (`AkanUretim.cs:19`), ama `Capala` çapayı geri alabilir (`:29`). Bu yola ulaşılabildiği ya da testlendiği doğrulanmadı.
- **A4** (Patron, kimlik): İskelet kimliği `X-Oyuncu` başlığı ve `?oyuncu=` sorgusudur (`KomutUclari.cs:18-22`, `BildirimGecidi.cs:133`); üretimde oturum çerezi (tarif 6.1) henüz yok ve yeni karar gerektirir.
- **A5** (engine ve işletme ekibi): Sunucuda hız sınırı ve WebSocket kalp atışı yok (Y7); ters vekilin zaman aşımı ve hız sınırı sorusu [mimari-işletme ekibi.md](mimari-işletme ekibi.md) D4 ve D7'dedir.
- **A6** (kural sahibi ve mimar): Test düzeneği `EtkiAni`'yi olaya da uygular, sunucu uygulamaz (`TestKit.cs:31-34,53-54` ↔ `ZamanliOlayDongusu.cs:97`); hangisinin doğru olduğu açık, kural testleri üretimin olay yolunu kanıtlamıyor. Bkz. [kod denetimi F5](inceleme-KAON-0031-kod.md).
- **A7** (engine, açık iş; öneri değil): `RabbitBaglantisi.cs:39-42` `_yayinKanali`'nı declare'den önce atar; declare düşerse yarım kanal açık kalır ve sonraki çağrı declare'i atlar. Bkz. [kod denetimi F1](inceleme-KAON-0031-kod.md).
- **A8** (infografik): `mimari-infografik.svg:59` "Zamanlı olaylar" → "Tek yazıcı" okunu düz (eşzamanlı) çizer; LLD'de olay satırı `olay` tablosunda bekler, yazıcı döngüsü vakti gelince kendisi seçer (§3-4, bildirim yoksa 1 sn yoklama), yani eşzamansızdır; çizim dili kesikli oku eşzamansız sayar (`:58`). Ok yanlış; SVG'ye dokunulmadı, sahibi düzeltir. (KAON-0031'de SVG düzeltildi)
