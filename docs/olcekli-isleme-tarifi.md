# Ölçeklenen işleme: uygulama tarifi (KAON-0034)

Bu belge game-development-engine içindir. Kaynağı [ADR-0012](adr/ADR-0012-olceklenen-olay-isleme.md) ve **öneri** durumundadır. Kalemler sırayla uygulanır ve her biri kendi testiyle kapanır. Sabit bir komut/sn tavanı yazılmaz: rampadaki hızlar ölçüm adımıdır, sınır değildir. Bekleyen komutun politika sayıları `docs/bekleyen-komut.md`'den içerik dosyasına girer; kodda sayı olmaz.

## Korunanlar (dokunma)

- **Saf çekirdek:** `Kabile.Kural` saf çekirdeği, `ZamanCizgisi.EtkiAni`, zehirli girdi akışı.
- **Tek işlem:** Girdi başına tek işlem ve işlemin kilidi tutan bağlantıda açılması (`ZamanliOlayDongusu.cs:80-116`).
- **İstek yolu:** Tekillik (`IstekTekilligi`), `SonucBekleyici` ve `sonuc` kanalı.
- **Yayın yolu:** Giden kutusu, RabbitMQ topolojisi, geçit, taşıyıcı.

## Kalemler

1. **K1, taşıma 0002 ve geri alması (küçük).**
   - Sütunlar: `koy.bolum smallint`. `gelen_kutusu` ve `olay` tablolarına `bolum smallint` ve `kok_sira_no bigint` eklenir.
   - Dizinler: eski `*_islenmemis` dizinleri yerine `(bolum, an|kabul_ani, kok_sira_no, sira_no) WHERE islendi_ani IS NULL` gelir.
   - Bölüm değeri `get_byte(uuid_send(sahip), 15)` ile doldurulur. C# tarafında aynı değer `Guid.ToByteArray()[15]` ile hesaplanır. `GetHashCode` kullanılmaz, süreçten sürece değişir.
   - Olaylarda `kok_sira_no` için `neden_sira_no` zinciri izlenir; köküne ulaşamayan olayda kendi sıra numarası kullanılır.
   - **Kabul:** Taşıma ileri ve geri çalışır; SQL ile C# bölüm değeri 1000 rastgele kimlikte eşittir.
2. **K2, sıradaki girdi sorgusu (küçük).**
   - `Depolar.cs:42-49` yeniden yazılır: `bolum = ANY(@Bolumler)` süzgeci, anın doğrudan `an <= @Simdi` ile karşılaştırılması ve `ORDER BY an, kok_sira_no, sira_no`.
   - `SonIslenenAnAsync` bölüm başına çalışır.
   - **Kabul:** `EXPLAIN` iki dalda da kısmi dizin kullanır; 100 000 işlenmemiş satırda adım süresi birikimle büyümez (testte ölç).
3. **K3, tek bölüme yazma (orta).**
   - `OrduVardi` yalnız savunanı yazar ve kalan birlik ile ganimeti `OrduDondu` olarak saldıranın bölümüne yazar.
   - `OrduGonder`, saldıranın savaş değerlerini olay gövdesine anlık görüntü olarak koyar; hedeften yalnız değişmeyen alanları okur.
   - İşçi, `Sonuc.DegisenKoyler` içinde kendi bölümlerinin dışında bir köy görürse girdiyi zehirli sayar.
   - **Kabul:** T6 ve T9 geçer.
4. **K4, bölüm sahipliği (orta).** `YaziciKilidi` yerine `BolumSahipligi` gelir: kilit bağlantısında bir işçi kilidi tutulur, canlı işçi `pg_locks` ile sayılır, kota `ceil(256/canlı)` olur. Ayarlanabilir aralıkla bakılır: eksik kotada `pg_try_advisory_lock(önek, bölüm)` ile alınır, fazla kotada iki girdi arasında bırakılır. **Kabul:** T7 geçer.
5. **K5, döngü (küçük).** `ZamanliOlayDongusu` sahip olunan bölüm kümesiyle çalışır; `sonAn` bölüm başına tutulur ve bölüm alınınca veritabanından okunur. Uyandırma tek kanalda kalır, gereksiz uyanış zararsızdır. **Kabul:** Mevcut testler değişmeden geçer.
6. **K6, aktarıcı (küçük).** Aktarıcı kendi danışma kilidiyle tek etkin kopya olur. **Kabul:** İki işçide giden kutusu tek kez ve sırayla yayımlanır.
7. **K7, API (küçük).** Komut eklenirken `bolum` köyden okunur (`INSERT ... SELECT bolum FROM koy WHERE id=@koy AND sahip=@oyuncu`); `kok_sira_no` komutun kendi `sira_no` değeridir. **Kabul:** Başkasının köyüne komut bugünkü gibi reddedilir.
8. **K8, bekleyen komut kural seti (büyük).**
   - Köy durumuna bekleyen listesi ve plan numarası eklenir. Bu bir durum şeması sürümüdür; `durum_sema` ve taşıması gerekir.
   - Her işleyiciden sonra ortak `Bekleyen.Degerlendir(köy, an)` adımı çalışır.
   - Yeni komut ve olaylar: `BekleyenKontrol` olayı ile `BekleyeniIptal` komutu.
   - Giden olaylar: `bekleyen.basladi`, `bekleyen.etkilendi`, `bekleyen.iptal`.
   - Yapım, bilim ve kültür için tek "liste ve bitti olayı" kalıbı yazılır.
   - **Kabul:** T1-T5 geçer.
9. **K9, kapanış ve bağlantı bütçesi (küçük).**
   - Sonlandırma sinyalinde işçi yeni girdi almaz, açık işlemi bitirir ve kilit bağlantısını kapatır. Compose'da `stop_grace_period: 45s` olur; geçitte keep-alive 30 sn değişmez.
   - İşçi havuzu süreç başına 5 bağlantıdır; 4 işçide api 30, gecit 5 ile toplam 55 eder (`max_connections` 100).
   - **Kabul:** Yük altında bir işçi durdurulunca kayıp ya da çift etki olmaz.
10. **K10, yük aracı (orta).** `Kabile.Yuk` aracına rampa profili, `--isci N` etiketi ve aynı köye yığın senaryosu eklenir. Kabulden uygulamaya süre koşudan sonra PG'den okunur (`gelen_kutusu.islendi_ani - kabul_ani`); tek saat kullanıldığı için saat farkı sorunu olmaz. **Kabul:** Bir deneme koşusunun sonucu dosyaya yazılır.

**Seçenek A seçilirse (S1, ek kalem, orta):** API gelen kutusuna yazdıktan sonra `komut.<bölüm>` kuyruğuna yayımlar, yayımlanmamış satırları bir süpürücü yeniden gönderir. İşçi yalnız kendi bölümlerinin kuyruklarını tüketir, PG işleminden sonra onay verir, `islendi_ani` doluysa iletiyi atlar; sıra yine `(an, kok_sira_no, sira_no)` ile belirlenir.

## Testler

- **T1:** Kaynak yetmeyen komut "bekliyor" döner, akan üretimle yeterlilik anında başlar. Zaman dışarıdan verilir.
- **T2:** Kervan varışı, bekleyen komutu erken başlatır.
- **T3:** İptal üç durumda sınanır ([bekleyen-komut.md](bekleyen-komut.md) §4, öneri). (a) Bekleyen komut listeden çıkar; kayıp yoktur, çünkü hiçbir şey düşülmemiştir; arkadaki bekleyenler hemen yeniden değerlendirilir. (b) Başlamış iş iptal edilebilir: harcanan malın %50'si, kullanılmamış teçhizat parçası ve nüfus tam depoya döner, sığmayan kısım kaybolur; iade yağmaya açıktır. İade oranı içerik verisidir, kodda sayı olmaz. (c) İkinci iptal ya da bitmiş işin iptali etkisizdir ve "yok" döner. Yola çıkmış saldırının iptali geri çağırmadır; sefer kuralına aittir (BK3) ve bu testin dışındadır.
- **T4:** Yağma bekleyenin tahmini anını değiştirirse giden kutusunda `bekleyen.etkilendi` olur. Komut başlayınca `bekleyen.basladi` olur.
- **T5:** Aynı milisaniyede aynı köye varan iki saldırıda küçük `kok_sira_no` önce çözülür. Tekrar oynatma aynı durumu verir.
- **T6:** Saldıran ve savunan farklı bölümde, işçi sayısı 2. Varış yalnız savunanı, dönüş yalnız saldıranı yazar. Birlik korunur: giden = dönen + kayıp. Aynı ileti iki kez gelirse tek etki olur.
- **T7:** İki işçi aynı bölümü tutamaz. Düşen işçinin bölümleri en çok iki dengeleme turunda alınır; yarıda kalan işlem yazılmaz.
- **T8:** SQL ile C# bölüm değeri eşittir (K1).
- **T9:** Başka bölüme yazmaya çalışan sonuç zehirli sayılır.

## Yük ölçüm planı

- **Koşular:**
  - İşçi sayısı 1, 2 ve 4 için birer rampa koşusu yapılır.
  - Ek olarak 4 işçiyle eski tepe profili koşulur (200/sn, 60 sn) ve 4 işçiyle aynı köye 500 komutluk yığın gönderilir.
  - Her koşu en çok 3 dk sürer. Oyuncu sayısı 1000'dir, böylece bölümlere yayılır.
- **Rampa:** 30 sn'lik adımlarla 100, 200, 400, 800, 1600 ve 3200 girdi/sn. Birikim üç adım üst üste büyürse koşu erken biter.
- **Ölçülecekler (adım başına):**
  - **Kapasite:** Birikimin büyümediği ve p95 < 2 sn olan en yüksek adımda işlenen girdi/sn. Oranlar K(2)/K(1) ve K(4)/K(1) olarak raporlanır.
  - **Kabulden uygulamaya süre:** p50, p95 ve p99.
  - **Darboğaz kanıtı:** Servis başına CPU (`docker stats`), işçi başına işlenen/sn ve boşta oranı, PostgreSQL bekleme olayları (`pg_stat_activity.wait_event`, ör. WAL yazımı ya da kilit), bölüm başına birikimin dağılımı.
- **Darboğaz adı:** İşçi CPU'su %100'e yakın ve PG boşsa darboğaz **işçi**dir. İşçi bekliyor, PG CPU'su ya da bekleme olayı yüksekse **PostgreSQL** (bekleme olayının adıyla) yazılır. Tek bölümde birikim varsa **sıcak bölüm** yazılır.
- **Sonuç:** Her koşudan hemen sonra `server/yuk-sonuclari/<tarih>-olcekli.md` dosyasına tablo olarak eklenir. Makine bilgisi de yazılır: geliştirme makinesi ölçeğin biçimini gösterir, VPS kapasitesini göstermez.
