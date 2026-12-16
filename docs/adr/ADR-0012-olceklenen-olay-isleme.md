# ADR-0012: Ölçeklenen olay işleme (bölüm başına tek yazıcı, N işçi)

- Durum: **öneri** (KAON-0034). Patron onaylayana kadar bağlayıcı değildir.
- Uygulama tarifi: [olcekli-isleme-tarifi.md](../olcekli-isleme-tarifi.md). Bekleyen komutun kural ayrıntısı: [bekleyen-komut.md](../bekleyen-komut.md) (game-design-systems).

**Özet:** Dünya, oyuncu kimliğinden türetilen 256 bölüme ayrılır. Her bölümün her an tek yazıcısı vardır; işçiler bölümleri aralarında paylaşır, işçi eklendikçe kapasite artar. Saldırı ve ticaret gibi iki tarafı etkileyen olaylar, her adımı tek bölüme yazan olay zincirine bölünür; dağıtık işlem, saga ya da kilit sırası gerekmez. Sıra anahtarı `(an, kök emir sıra no, sıra no)` olur. Kaynak yetmeyen komut reddedilmez, köyün bekleyen listesine girer. Tavsiye edilen seçenekte komutlar PostgreSQL gelen kutusundan okunur. RabbitMQ yayın rolünde kalır, Redis girmez. Patron'un RabbitMQ yönüyle bu fark açık soru S1'dir.

## Bağlam

- Patron'un kararı: komut işleme sayıyla sınırlanmaz. İşçi sayısı arttıkça kapasite artmalı, kural setleri olay tiplerine bağlanmalı. Kaynak yetmeyen komut bekler.
- Ölçüm (tek yazıcılı koşu, [server/yuk-sonuclari/2026-12-16.md](../../server/yuk-sonuclari/2026-12-16.md); sayılar orada): tepe yükte işçi doydu, komutların çoğu 2 sn içinde uygulanmadı ve 202 döndü, uygulanma süresi dakikalara çıktı. Tek yazıcı tek çekirdeğe bağlı.
- Koddan çıkan ikinci şüphe: sıradaki girdiyi seçen sorgu (`server/src/Kabile.Sunucu/Isci/Depolar.cs:42-49`) her adımda işlenmemiş bütün komut ve olayları birleştirip sıralıyor. Olay anını `floor(extract(epoch ...))` ile süzdüğü için dizini de kullanamıyor. Bu yüzden birikim büyüdükçe her adım pahalanıyor. Bu payı ayrıca ölçülmedi. Her seçenekte düzeltilir (tarif K2).
- Korunacaklar: saf ve tekrar oynatılabilir kural (zaman dışarıdan), tekillik, tek işlemde etki, giden kutusu, işletme ekibi'nın işletme notları (45 sn kapanış, WebSocket keep-alive 30 sn).

## Seçenekler

| | A: RabbitMQ bölümlü komut kuyruğu | A+R: A ile Redis sıcak durum ve köy kilidi | B: PostgreSQL bölümlü gelen kutusu (tavsiye) |
| --- | --- | --- | --- |
| Komut yolu | API gelen kutusuna yazar (tekillik), sonra `komut.<bölüm>` kuyruğuna yayımlar. İşçi kuyruktan alır, PG işleminden sonra onaylar. | A ile aynı | API gelen kutusuna `bolum` ile yazar ve `NOTIFY` gönderir. İşçi kendi bölümlerini okur. |
| Zamanlı olay | PG'de; işçi iki kaynağı zamana göre birleştirir | A ile aynı | PG'de; işçi tek kaynaktan okur |
| Bölüm sahipliği | Ayrıca gerekir. Tek etkin tüketici kuyrukları işçilere dengeli dağıtmaz. | Redis kilidi; çit (fencing) zayıf | PG danışma kilidi. İşlem kilidi tutan bağlantıda açılır, bugünkü çit aynen kalır. |
| Ek parça | Yayımlanmamış komutu süpüren iş, onay sonrası çift teslim kontrolü, 256 kalıcı kuyruk | A'ya ek olarak Redis servisi, geri yazma, ikinci gerçek | Yok. Bugünkü sorgu, kilit ve döngü genelleşir. |
| Öğrenme, işletim, bakım | Orta. Kuyruk derinliği arayüzde görünür. | Yüksek | Düşük. Kuyruk derinliği tek SQL ile ya da metrikle görünür. |
| Kapasite | B ile aynı: tekillik yazımı ve "işlendi" işareti yine PG'de, aracı kuyruk bir aktarma adımı ekler | Okuma azalır; yazma aynı | Bölüm başına bir çekirdek; işçi ekledikçe artar. Bir sonraki darboğaz PG. |
| Tek kişilik ekip | Uygun ama iki kaynak birleşir | Uygun değil | En uygun |

**Redis neden önerilmiyor:** Kilit rolüne gerek yok, çünkü bölüm sahipliği aynı köye iki yazıcıyı zaten engelliyor. Redis kilidi PG işlemiyle birlikte düşmez, yani çit zayıflar. Sıcak durum rolü ikinci bir gerçek doğurur; geri yazma, çökmede oyuncunun emeğini kaybettirebilir. Köy satırını birincil anahtarla okumak ölçümde darboğaz değildi. Okuma gerçekten pahalı çıkarsa önce bölüm sahibinin kendi süreç belleği denenir: tek sahip olduğu için geçersiz kılma sorunu yoktur. ADR-0004'teki giriş koşulları geçerliliğini korur.

**Tavsiye: B.** A ile aynı ölçeği sağlar, bugünkü kodun en az değişen hâlidir ve tek kaynaktan sıra verir. A'nın tek artısı yönetim arayüzünde kuyruk görünürlüğüdür. Bunu bölüm başına bekleyen girdi metriği de verir. Patron A'yı seçerse, tarifte ortak kalemlerden (K1-K9) sonra tek ek kalem gelir (tarif "Seçenek A seçilirse").

## Bölümleme ve sıra garantisi

- **Anahtar oyuncudur:** `bolum = oyuncu uuid'sinin son baytı` (0-255). Bir oyuncunun bütün köyleri ve oyuncu düzeyi durumu (ör. bilim, ileride) aynı bölümdedir. Kendi köyleri arasındaki işler bölüm aşmaz. Köyün bölümü `koy.bolum` sütununda saklanır. Sahipsiz ya da sistem köyleri kendi kimliğiyle bölümlenir; böylece tek bir bölümde toplanmazlar.
- **256, komut tavanı değildir.** Aynı anda çalışabilecek yazıcı sayısının üst ucudur ve tek VPS ile küçük bir k8s için fazlasıyla yeter. Değiştirmek bir taşıma adımı ister (tarif K1).
- **Her girdi tek bölüme yazar.** Girdi komut ya da olay olabilir. İşçi, sonucun değiştirdiği köylerin kendi bölümünde olduğunu doğrular, değilse girdiyi zehirli sayar. Başka bölümden yalnızca değişmeyen alanlar okunabilir (konum, varlık).
- **Sıra anahtarı:** `(an, kok_sira_no, sira_no)`. `an`, olayın gerçekleşme anıdır; komutta kabul anıdır, geç görünen komutta etki anı uygulanır (ADR-0006). `kok_sira_no`, zinciri başlatan oyuncu emrinin sıra numarasıdır; API kabul ederken ortak diziden alır. Aynı milisaniyede aynı köye varan iki saldırıdan emri önce verilen önce çözülür. `sira_no` son eşitlik bozucudur.
- **Garanti:** Bir bölümün girdileri bu anahtara göre tam sıralıdır, yani her köyün ve her oyuncunun girdileri de sıralıdır. Bölümler arasında sıra gerekmez, çünkü ortak durum yoktur.
- **Sınır:** Bölümler arası olay, hedef bölüm o ana gelmeden yazılırsa yerinde sıralanır. Yaratan bölüm seyahat süresinden daha fazla geride kalmışsa olay geç görünür ve ADR-0006'nın geç olay kuralıyla, kendi anıyla işlenir. Bu durum sayaçla izlenir. Seyahat dakikalar sürdüğü ve hedef p95 2 sn olduğu için beklenmez.

## İki tarafı etkileyen olaylar

**Yol: varış olayı hedefin bölümüne yazılır, her adım tek bölümde işlenir.** Saga ve telafi gerekmez, çünkü hiçbir adım geri alınmaz; her adım bir gerçektir. Kilit sırası gerekmez, çünkü hiçbir işlem iki bölümü yazmaz. Bütün bölümler aynı PostgreSQL'de olduğu için yeni olay, nedeni olan girdiyle aynı işlemde hedef bölüme yazılır (ADR-0010'daki yöntem).

- **Saldırı:** `OrduGonder` (saldıranın bölümü) birlikleri düşer. Saldıranın savaşta gereken değerleri olay gövdesine anlık görüntü olarak konur. Sonra hedefin bölümüne `OrduVardi` yazılır. `OrduVardi` yalnız savunanı yazar ve raporla birlikte saldıranın bölümüne `OrduDondu` (kalan birlik, ganimet) yazar. Bugünkü kod `OrduVardi` için iki köyü ilgili sayıyor (`server/src/Kabile.Kural/Girdi.cs:35`); bu değişir (tarif K3).
- **Ticaret ve kervan:** Gönderenin bölümü kaynağı düşer ve alıcının bölümüne varış olayı yazar. Karşılıklı takasta her taraf kendi bacağını kendi bölümünde ayırır. Teklif ve kabul ayrı girdilerdir. Kabul edilmeyen teklif, teklif verenin bölümünde süresi dolunca iade olayıyla kapanır.
- **Köy el değiştirirse (fetih, kural varsa):** Devir girdisi eski sahibin bölümünde işlenir. Aynı işlem köyün `bolum` değerini ve o köye yönelmiş işlenmemiş olayları yeni bölüme taşır. Fetih olup olmadığı açık sorudur (S2).

## Kural setlerinin olaylara bağlanması

- `Kural.Uygula`'daki tür eşlemesi (`switch`) bağlama noktasıdır. Her kural seti kendi dosyasındadır: Üretim (akan üretim, olay değil, zamanın işlevi), Yapım, Sefer, Bilim, Kültür, Bekleyen. Derleyici eksik türü yakalar. Ayrı bir kayıt ya da eklenti katmanı eklenmez (YAGNI).
- Yapım, bilim ve kültür kuyrukları aynı kalıbı paylaşır: köy durumunda bir liste ve sıradaki için bir "bitti" olayı. Kalıp bir kez yazılır, türe özgü etki içerikten gelir (DRY). Sayılar içerik verisindedir, kodda değil.
- Her işleyiciden sonra aynı işlemde ortak bir son adım çalışır: değişen köylerin bekleyen komutları yeniden değerlendirilir.
- Kural veritabanı tetikleyicisine girmez; her olay satırı kendi `kural_surumu` değerini taşır.

## Bekleyen komut

- **Kabul:** Kaynak yetmeyen komut köy durumundaki bekleyen listesine girer. Yanıt "bekliyor" ve hesaplanabiliyorsa tahmini başlama anıdır. Kural dışı komut (ör. olmayan yapı) reddedilmeye devam eder (varsayım, S4).
- **Yeniden değerlendirme:** Köye dokunan her girdiden sonra son adım çalışır: kervan varışı, yağma, yapı bitişi, iptal. Sıra politikası (katı sıra mı atlamalı mı, kaynak ayrılır mı) `bekleyen-komut.md`'den gelen içerik parametresidir; mekanizma ikisini de taşır.
- **Zamanla yeterlilik:** Akan üretimle kaynak zamanla artar. Son adım, sıradaki bekleyenin ne zaman yeteceğini saf çekirdekle hesaplar ve o ana bir `BekleyenKontrol` olayı kurar. Olay köy durumundaki plan numarasını taşır; plan değiştiyse etkisizdir. Yoklama yapılmaz, tekrar oynatma bozulmaz.
- **İptal:** Oyuncu yeni bir komutla (`BekleyeniIptal`, hedef istek kimliği) iptal eder. Komut aynı bölümde sıralandığı için başlama ile iptal arasında yarış olmaz: hangisi önce gelirse o geçerli olur. Bekleyen komutun iptalinde kayıp yoktur (hiçbir şey düşülmemiştir). Başlamış işin iptali de geçerlidir ve iadesi kural belgesindeki politikaya göredir (öneri: harcananın %50'si, [bekleyen-komut.md](../bekleyen-komut.md) §4). İkinci iptal "yok" sonucunu döner.
- **Bildirim:** `bekleyen.basladi`, `bekleyen.etkilendi` (yağma ya da başka bir olay tahmini başlama anını değiştirdi) ve `bekleyen.iptal` olayları giden kutusundan geçide gider. Çevrimdışı oyuncu durumu bir sonraki okumada köy durumundan görür. Bildirimin hangi anda verileceği kural belgesindedir.

## İşçi ekleme, çıkarma ve yeniden bölümleme

- Her işçi, kilit bağlantısında bir "işçi" danışma kilidi tutar. Canlı işçi sayısı `pg_locks` üzerinden sayılır; ayrı bir yapılandırma ya da sıra numarası gerekmez. Kota `ceil(256 / canlı işçi)` olur.
- İşçi ayarlanabilir bir aralıkla kotasına bakar. Eksikse boş bölümleri `pg_try_advisory_lock` ile alır, fazlaysa iki girdi arasında fazlasını bırakır. Düşen işçinin oturumu kapanınca kilitleri de düşer; kalanlar en geç bir tur sonra bölümleri alır.
- Sahibi değişen bölümde işleme en çok birkaç saniye durur. Komutlar gelen kutusunda bekler, kaybolmaz. Hangi işçinin hangi bölümü aldığı sonucu etkilemez, çünkü sıra bölümün içindedir.

## İdempotens ve giden kutusu

- Değişmeyenler (ADR-0006): `(oyuncu, istek kimliği)` tekilliği, her girdinin durumu, "işlendi" işaretini, yeni olaylarını ve giden olaylarını tek işlemde yazması, işlemin kilidi tutan bağlantıda açılması.
- Aktarıcı tek etkin kopyadır: kendi danışma kilidini tutar, diğer işçilerde bekler. Tüketiciler olay kimliğiyle tekilleştirir. `sonuc` bildirim kanalı ve API'nin en çok 2 sn bekleme davranışı (ADR-0005 değişikliği) aynen kalır.

## Dağıtım ve işletme (k8s'e engel olmama)

- İşçiler durumsuzdur; bütün durum PG'dedir. Bir Deployment ya da `docker compose --scale isci=N` yeter; StatefulSet gerekmez.
- **45 sn kapanış:** Sonlandırma sinyali gelince işçi yeni girdi almaz, açık işlemi bitirir, kilit bağlantısını kapatır. Bölümleri kalanlar alır. `terminationGracePeriodSeconds` ve `stop_grace_period` 45 sn olur.
- **WebSocket keep-alive 30 sn:** Geçit değişmez.
- PG bağlantı bütçesi işçi sayısıyla birlikte yeniden yapılır (tarif K9).

## Seçenek C neden bırakıldı

Seçenek C (KAON-0024) dünyayı tek yazıcıya bağlıyordu. Kapasite tek çekirdekti ve büyüme yolu (ADR-0010) ölçüme ve harita kuralına ertelenmişti. Tepe yükte işçi doydu ve uygulanma süresi dakikalara çıktı (yukarıdaki ölçüm). Patron'un "sayıyla sınır yok" kararı, kapasitenin işçi eklenerek artmasını istiyor. C'den bırakılan yalnız **tek yazıcı** fikridir. PG gelen kutusu, tekillik, tek işlemde etki ve giden kutusu doğru çalıştı ve korunur.

## Ölçüm sonucu (kapasite ve darboğaz)

Sayılar burada yinelenmez: [server/yuk-sonuclari/2026-12-16-olcekli.md](../../server/yuk-sonuclari/2026-12-16-olcekli.md). Sabit bir komut/sn tavanı yazılmaz; kapasite, birikimin büyümediği ve kabulden uygulamaya p95'in 2 sn altında kaldığı en yüksek yük adımıdır.

- İşçi 1, 2 ve 4 iken kapasite adımı işçi sayısıyla orantılı arttı; kapasite adımında kabulden uygulamaya p95 2 sn altında kaldı. Çekinceler: yük adımları seyrek (gerçek eşik iki adım arasında), her işçi sayısı için tek koşu, koşular arası değişkenlik ölçülmedi, tek makinede koşuldu. Doygunlukta artış 4 işçide orantıdan geride kaldı.
- **Darboğaz PostgreSQL'dir**, bekleme olayının adıyla: WAL yazımı (`LWLock:WALWrite`, `IO:WalSync`); 4 işçide ek olarak `Lock:object`. İşçi CPU'su doymadı, birikim tek bölümde toplanmadı (sıcak bölüm yok). Olayların nedeni ayrıca ölçülmedi.
- Sonuç: bir sonraki iş dilimi (varsa) işçi eklemek değil, PostgreSQL yazma yolunu incelemektir.

## Etkilenen ADR'ler (KAON-0034'te işlendi; her eski ADR başlığında durum ve not vardır)

| ADR | Durum | Ne değişir |
| --- | --- | --- |
| 0005 | yerine geçildi | Tek yazıcı yerine bölüm başına tek yazıcı. Rol ayrımı, API bekleme yolu ve bağlantı bütçesi kuralı kalır. |
| 0010 | yerine geçildi | Bölge yerine oyuncu bazlı bölüm, ölçüm beklemeden. Aynı-PG olay yazımı kalır. |
| 0006 | değişti | Sıra anahtarına `kok_sira_no` eklenir; satırlar `bolum` taşır. |
| 0003 | değişti | Aktarıcı tek etkin kopya olur. Komut taşıma yalnız S1'de A seçilirse. |
| 0004 | değişti | Redis yine yok. Kilit ve sıcak durum gerekçesi bu ADR'deki gibi güncellenir. |

## Açık sorular

- **S1 (Patron):** Patron RabbitMQ'yu komut omurgası olarak daha yönetilebilir buluyor. Bu ADR, aynı ölçeği daha az parçayla verdiği için B'yi tavsiye ediyor. A mı, B mi? Ölçüm planı istenirse iki yolu karşılaştırır.
- **S2 (game-design-systems):** Bilim ve kültür oyuncu düzeyinde mi, köy düzeyinde mi? Fetih var mı?
- **S3 (game-design-systems):** Savaşta saldıranın değerleri çıkış anındaki anlık görüntüden mi alınır? Öneri: evet.
- **S4 (game-design-systems):** Kural dışı komut ret olarak kalır mı? Bekleyen liste uzunluğunun kuralı ne?
- **S5:** İttifak düzeyi durum hangi bölümde tutulur? İttifak kuralı gelince bakılır.
