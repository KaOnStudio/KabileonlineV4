# Teknoloji kararı

Direktif: KAON-0016. **Durum: öneri.** Patron onaylamadan bağlayıcı değildir.

## Onaylı karar: sunucu dili (KAON-0024, Patron, 2026-12-16)

- **Sunucu .NET (C#)**, LTS sürümü üzerinde: [ADR-0001](adr/ADR-0001-sunucu-dili.md). Veri erişimi önerisi: [ADR-0011](adr/ADR-0011-veri-erisimi.md) (Npgsql + Dapper; aşağıdaki tablodaki "EF Core" satırının yerine geçer).
- **İstemci TypeScript ve React**, değişmedi.
- Sunucunun yapısı (tek yazıcı, PostgreSQL, RabbitMQ'nun dar rolü, Redis'in ilk sürümde olmaması, WebSocket bildirimi) [sunucu-mimarisi.md](sunucu-mimarisi.md) ve ADR'lerdedir; bu belgedeki "Tavsiye", "Seçenekler" ve "Bilerek eklemediklerimiz" kısımları tarihçe olarak kalır. "Canlı oyunu değiştirmek" bölümü aynen geçerlidir.
- Uygulama tarifi: [iskelet-tarifi.md](iskelet-tarifi.md).

## Özet

- **Tavsiye:** uçtan uca TypeScript. Tek sunucu uygulaması (Node.js, Fastify), tek PostgreSQL, React istemci.
- Üç seçenekte de mimari aynıdır: tek uygulama, tek veritabanı, saf kural çekirdeği. Seçtiğin, yıllarca bakacağın dildir.
- En zayıf yanı: npm paketleri çabuk eskir. Önlemimiz az paket.
- Tek açık soru: hangi dilde rahat bakım yaparsın? Yanıt C# ya da PHP ise tavsiye değişir.
- Gün dönümü yarıda kesilse de sunucu 06.00'da kapalı olsa da hiçbir köy gün yitirmez, günü iki kez yaşamaz.
- Güncelleme kesintisiz değildir: bir dakikadan kısa yeniden başlatma bekliyoruz.
- Hatalı sürümde kod geri döner, oyuncunun verisi geri dönmez.

## Değişmeyen mimari

- **Sonucu sunucu belirler.** Tarayıcı planı gönderir, sonucu gösterir. "Yarını gör" de sunucudan gelir; kural iki yerde yazılmaz.
- **Kural saf bir fonksiyondur:** köy, plan, kural sürümü ve gün girer; yeni köy ve sabah hesabı çıkar. Saate ve veritabanına bakmaz.
- **Gün dönümü veridir.** Her köyün gün numarası ve sıradaki dönüm anı kayıtlıdır. Zamanlayıcı her dakika "vakti gelen köy var mı?" diye sorar.
- **Yük küçüktür.** Köy başına 10 ms varsaysak 1000 köyün sabahı 10 saniyedir. Köy başına günde 1-2 KB kayıt, yılda en çok 0,7 GB eder. Bunlar tahmindir, ölçülmedi.

## Seçenekler

| | 1. TypeScript (tavsiye) | 2. C# | 3. PHP |
| --- | --- | --- | --- |
| Sunucu | Node.js, Fastify | ASP.NET Core | Laravel |
| Veritabanı | PostgreSQL, düz SQL taşıma | PostgreSQL, EF Core | PostgreSQL, Eloquent |
| İstemci | React, Vite | React, Vite (TypeScript) | Livewire, sunucuda üretilen sayfa |
| Gün dönümünü çalıştıran | Uygulamadaki zamanlayıcı | Uygulamadaki BackgroundService | Sistem cron'u ve Laravel zamanlayıcısı |
| Güçlü yanı | Tek dil; sunucu ile ekran aynı veri tiplerini paylaşır | En derli toplu çatı, az dış paket, sağlam tip denetimi, düzenli yükseltme yolu | Hesap, taşıma ve zamanlayıcı hazır gelir; en az kod; eski oyunun dili |
| Öğrenme bedeli | Bir dil, iki çatı | İki dil, iki çatı | Bir dil; Livewire'ın kendi düzeni |
| İşletim bedeli | Bir süreç | Bir süreç | Web sunucusu, PHP süreçleri, cron |
| Bakım bedeli | Paketler çabuk eskir | İki dilin araçları ayrı ayrı güncellenir | Çatının büyük sürümlerine bağımlılık |
| Bize uymayan yanı | Çatı az şey verir, düzeni biz kurarız | Veri tipleri iki dil arasında üretilerek taşınır | Bağlantı kopunca sayfadaki planı korumak ek iş ister |

**Neden 1?** Ekranımız anlık önizleme yapar ve bağlantı kopunca yazılanı korur; bu bir tarayıcı uygulaması ister. O zaman TypeScript zaten gerekir, sunucuyu da aynı dilde yazmak tek kişinin yükünü azaltır. Fark büyük değil: yalnızca uzun ömre baksaydık 2. seçenek öne geçerdi.

**En zayıf yanı.** Yıllar içinde paket güncelleme yorgunluğu. Önlem: sunucuda yalnızca çatı, veritabanı sürücüsü ve doğrulama paketi; kural çekirdeğinde sıfır paket. Çekirdek böylece çatıdan uzun yaşar.

### Tek açık soru: akşam yorgunken hangi dilde hata ayıklarsın?

| Yanıtın | Tavsiye |
| --- | --- |
| TypeScript, ya da "fark etmez" | 1 kalır |
| C# | 2 olur. Senin ustalığın, tek dilin kazancından değerlidir |
| PHP | 3 olur; kopan bağlantı için küçük bir tarayıcı kodu ekleriz |
| Başka bir dil | Mimari durur, sunucu satırını o dile göre yeniden yazarız |

Kararı değiştirecek başka şey: oyun saniyelik gerçek zamana dönerse yeniden bakarız. Bugünkü kuralda böyle bir şey yok.

**Bilerek eklemediklerimiz:** mikroservis, ayrı kuyruk, önbellek sunucusu, Kubernetes, oyun motoru, sürekli açık bağlantı (köy günde bir kez değişiyor). Gerektiğini ölçüm gösterirse eklenir.

## Canlı oyunu değiştirmek

**Üç ayrı sürüm.** Kod, veritabanı şeması ve içerik ayrı numara taşır. Kural sayıları ile hikâye bölümleri koddan ayrı, sürümlü dosyalardır; yayımlanmış sürüm değiştirilmez, yenisi çıkar. Her köy gününde hangi kural sürümüyle hesaplandığı yazar. Yeni özellik kapalı gelir, içerik ayarıyla açılır. Hikâye bölümünün kimliği kalıcıdır; oyuncunun ilerlemesi ona bağlanır. Yeni bölüm eklemek kod istemez, yeni türde bir olay ister.

**Kural değişince.** Yeni kural gün ortasında değil, duyurulmuş bir gün dönümünde başlar.

- *Süren plan* silinmez. Yayından önce bütün köylerde deneme hesabı yapılır; kaç planın bozulacağı görülür. Yeni kurala uymayan iş satırı o gün boşta sayılır, kişi tarlaya gider, sabah hesabı bunu söyler. Sofra yine kurulamıyorsa yayın durur; çözümü kural tasarımı yazar.
- *Yarım yapı* başladığı bedel ve emekle biter. Bu iki sayı yapıyla birlikte saklanır.

**Gün dönümü aksarsa.** Her köy kendi veritabanı işleminde döner: ya bütünüyle ya hiç. Yarıda kesilirse dönenler kalır, kalanlar sürer; "köy ve gün" çifti bir kez yazılabildiği için ikinci hesap olmaz. Sunucu 06.00'da kapalıysa açılınca eksik sabahlar sırayla, her biri o gün geçerli kuralla işlenir. Vakti geçmiş köy, önce hesabı yapılmadan yeni plan kabul etmez. Kapalıyken plan yazamayan oyuncunun son planı işler; bunu telafi edemeyiz.

**Veri taşıma üç adımdır:** yeni alanı ekle, veriyi kopyala, en az 14 gün sonra eskisini sil. İlk iki adımda eski kod da çalışır. **Gerçekte geri alınamayan yerler:**

- eski alanın silinmesi ve iki alanın birleştirilmesi,
- yeni sürümde doğan ve eskisinde yeri olmayan veri (ör. yeni bir malzeme),
- oyuncunun görüp üstüne karar verdiği sonuç.

Silmeden önce yedek alınır; sonrası yalnızca ileri düzeltmedir.

**Hatalı sürümden dönüş.** Önceki koda dönülür, veritabanı olduğu yerde kalır. Arada kazanılan emek durur. Eski kodun tanımadığı veri gizlenir ama silinmez; düzeltilmiş sürümde geri gelir. Kural hatasında kayıtlı hareketlerden doğru sonuç yeniden hesaplanır; eksik eklenir, fazlası geri alınmaz. Yeni kural işledikten sonra daha eski koda dönülürse o kuralı ve yeni türde olayı bilmez; bu yüzden kuralı bilen kod, kural açılmadan en az bir sürüm önce kapalı yayındadır ve dönüş o koda yapılır. Yedekten dönmek son çaredir: veritabanı bozulunca yapılır, sonraki dakikalar yiter.

**Kesinti sıfır değildir.** Olağan güncelleme bir dakikadan kısa sürer; ekran yazılanı korur, "yeniden dene" der. Büyük taşıma duyurulmuş bakım ister. 05.45-06.15 arasında yayın yapılmaz.

## Senden beklenen kararlar

1. Uçtan uca TypeScript, PostgreSQL ve tek uygulama ile başlayalım mı?
2. Güncellemede bir dakikaya kadar kesintiyi kabul ediyor musun?
3. "Sürüm değişikliği oyuncunun elindekini azaltmaz" ilke olsun mu? Bedeli: hatayla fazla dağıtılan da oyuncuda kalır.
