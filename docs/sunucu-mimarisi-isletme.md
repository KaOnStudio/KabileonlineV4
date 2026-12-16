# Kalıcı oyun sunucusu mimarisi: büyüme, işletme ve yayın (bölüm 8-9)

Direktif: KAON-0024. **Durum: öneri.** Patron onaylayana kadar bağlayıcı değildir. [sunucu-mimarisi.md](sunucu-mimarisi.md) bölüm 1-3 ve [sunucu-mimarisi-akislar.md](sunucu-mimarisi-akislar.md) bölüm 4-7 üzerine kurulur. İşletme (sunucu, yedek, izleme, dağıtım) işletme ekibi'nındır; burada yalnızca tasarım, sınır ve istek listesi var. Sayılar tahmindir, ölçülmedi.

## Özet

- **İlk darboğaz tek yazıcıdır**, PostgreSQL değil. 10000 oyuncuya giderken sıra: ölçmek, girdileri toplu işlemde yazmak, sonra dünyayı bölgelere bölüp bölge başına yazıcı (ADR-0010).
- **Yatay büyüyenler:** API ve geçit (durumsuz). RabbitMQ ve PostgreSQL tek kalır; PostgreSQL'e bir okuma kopyası eklenir.
- **Redis** ancak API birden çok kopyaya çıkınca (paylaşılan hız sınırı) ya da çevrimiçi bilgisi geçitler arasında gerekince girer (ADR-0004'ün koşulları).
- **Gözlemlenebilirlik:** JSON log, Prometheus metrik, OpenTelemetry iz. Oyunun "neden"i log'da değil PostgreSQL'deki girdi satırlarındadır. Ana alarm: vakti geçmiş işlenmemiş girdi (ADR-0009).
- **Yayın:** tek VPS'te docker compose; sonra veritabanı ayrı makineye; en son çok makine. Tek imaj, rol bir argümandır.
- **işletme ekibi'ya istek listesi** 9.4'te, sayılarla.

## 8. Büyüme yolu: 1000'den 10000 oyuncuya

Varsayım: 1000 günlük aktif ve akşam 300 eşzamanlı oyuncu, on katına çıkar (10000 ve 3000). "Aktif"in tanımı Patron'da açık soru (sunucu-mimarisi.md, soru 4).

| Büyüklük | 1000 oyuncu | 10000 oyuncu (×10) |
| --- | --- | --- |
| Tepe komut | ~30/sn | ~300/sn |
| Tepe olay (gün doğumu) | ~20/sn | ~200/sn |
| Açık bağlantı | ~300 | ~3000 |
| Canlı durum | ~50 MB | ~500 MB |
| Olay ve rapor kaydı | ~30 MB/gün | ~300 MB/gün |

### 8.1 Parça parça

| Parça | 1000'de | 10000'de ne değişir | Yatay büyür mü |
| --- | --- | --- | --- |
| **İşçi (tek yazıcı)** | Girdi başı 5-20 ms; tepede bir çekirdeğin bir kısmı | Tepede ~500 girdi/sn bir çekirdeği ve işlem kayıt süresini aşar. **İlk darboğaz.** Önlem sırası aşağıda | Bölge başına yazıcıya bölünerek |
| **API** | Tek kopya | 2-4 kopya, önünde yük dengeleyici. Hız sınırı paylaşılmalı: Redis'in girme koşulu | Evet, durumsuz |
| **Geçit** | Tek kopya | 3000 bağlantı Go'da tek kopyaya sığar (doğrulanacak); yine de iki kopya kesintisiz yayın için. Her kopya RabbitMQ'da kendi kuyruğunu açar | Evet, durumsuz |
| **PostgreSQL** | Tek, aynı VPS'te | Ayrı makine; büyük tablolar (olay, rapor, gelen ve giden kutusu) aylık bölümlenir, 90 günden eskisi arşive (oyun-anlayisi-teknik.md, 1); bağlantı havuzu; sıralama, gözcü ve rapor okumaları için bir okuma kopyası | Hayır (yazma tek); okuma kopyayla |
| **RabbitMQ** | Tek düğüm | ~500 ileti/sn onun için küçük; değişmez | Gerekmez |
| **Sıralama** | Saatlik, saniyeden kısa | Okuma kopyasında hesaplanır | Okuma kopyasıyla |
| **İttifak iletisi** | Ortak yoldan | Hacim büyürse ayrı tablo ve ayrı yol; oyun durumu değildir | Gerekirse |

### 8.2 Yazıcı darboğazı için sıra

1. **Ölç:** girdi başı süre ve bekleyen girdi yaşı (9.1). Yük denemesi önce gelir; tahminle bölme yapılmaz.
2. **Toplu işlem:** işçi sıradaki N girdiyi (ör. 50, doğrulanacak) aynı veritabanı işleminde yazar. Her girdi yine sırayla ve ayrı ayrı çekirdekten geçer; yalnız kayıt birleşir. Kayıt maliyeti girdi başına birkaç kat düşer. Kod değişikliği küçük; tekrar oynatma bozulmaz.
3. **Bölge başına yazıcı (ADR-0010):** dünya haritası bölgelere ayrılır, her köy bir bölgenindir, her bölgenin kendi yazıcı kilidi ve kendi girdi sırası olur. Bölgeler arası saldırı ve kervan: gönderen bölge "vardı" olayını hedef bölgenin olay tablosuna aynı işlemde yazar (aynı PostgreSQL, dağıtık işlem yok); varışı hedefin yazıcısı çözer. Bir köyün sırası yine tek bir yazıcıdadır.
4. **Açık risk:** oyuncu düzeyindeki durum (bilim, kültür, ittifak) köyler farklı bölgelerdeyse hangi yazıcıya ait olur? Önerim: oyuncu ve ittifak düzeyi için ayrı bir "genel" yazıcı. Kesinleşmesi, bu durumun köyde mi oyuncuda mı tutulduğuna bağlı: game-design-systems'a (akislar.md, 4.2).

## 9. İşletme ve yayın

### 9.1 Gözlemlenebilirlik (tasarım)

**Log:** `log/slog` ile JSON, standart çıktıya. Her satırda zaman, rol, seviye ve varsa istek kimliği, oyuncu kimliği (iç sayı), köy, olay kimliği, kural sürümü, iz kimliği. Oturum belirteci, parola, e-posta ve IP log'a yazılmaz. Seviye ortam değişkeniyle değişir.

**Oyunun "neden"i log değildir:** her durum değişikliğinin nedeni PostgreSQL'de bir girdi satırıdır (komut ya da olay, sonucuyla). Log işletme içindir; "bu köy neden böyle?" sorusu veritabanından yanıtlanır.

**Metrik:** her rol `/metrics` ucunda Prometheus biçimi. Oyuna özgü olanlar:

| Metrik | Neden önemli |
| --- | --- |
| Vakti 60 sn'den fazla geçmiş işlenmemiş girdi sayısı ve en eskinin yaşı | Adil zamanın sağlık ölçüsü; ana alarm |
| Girdi işleme süresi (histogram, türe göre) | Yazıcının payı; bölme kararının girdisi |
| Gelen kutusu bekleyen komut, komut kabul ve ret (gerekçeye göre) | Oyuncunun beklemesi |
| Giden kutusu gönderilmemiş satır ve en eskinin yaşı | RabbitMQ ya da aktarıcı sorunu |
| Yazıcı kilidi sahibi (0/1) | İki yazıcı olmadığının, hiç yazıcı olmamasının kanıtı |
| Açık WebSocket bağlantısı, gönderilen bildirim | Geçit sağlığı |
| HTTP istek süresi ve hata oranı (uca göre) | API sağlığı |

PostgreSQL ve RabbitMQ'nun kendi metrikleri hazır dışa aktarıcılarla toplanır (işletme ekibi'nın seçimi).

**İz:** OpenTelemetry, OTLP ile. Bir komutun izi API'de başlar; iz bağlamı gelen kutusu ve giden kutusu satırında taşınır, böylece işçi ve geçit aynı izi sürdürür. Örnekleme oranı düşük (ör. %10), hatalar tam (doğrulanacak). İz isteğe bağlıdır; alıcı yoksa kapalı çalışır.

**Sağlık uçları:** her rolde "canlı" (süreç çalışıyor) ve "hazır" (veritabanına bağlı; işçide ayrıca kilit sahibi ya da bekleyen).

### 9.2 Yayın topolojisi

| Evre | Ne zaman | Yerleşim |
| --- | --- | --- |
| **A. Tek VPS** | İlk sürüm, 1000 oyuncu | Docker compose: ters vekil (TLS), api, isci, gecit, postgres, rabbitmq; ileride gozcu. Kalıcı birimler: PostgreSQL verisi, RabbitMQ verisi |
| **B. İki makine** | PostgreSQL belleği ya da diski uygulamayla yarışınca | Veritabanı makinesi: PostgreSQL. Uygulama makinesi: kalan her şey |
| **C. Çok makine** | 10000 yolunda, ölçüm gösterince | N uygulama makinesi (api ve gecit kopyaları, bölge yazıcıları), PostgreSQL birincil ve okuma kopyası, tek RabbitMQ. Orkestratör seçimi işletme ekibi'nın |

- **Tek imaj:** aynı Go ikilisi, rol bir argümandır. Yapılandırma ortam değişkeniyle, gizli bilgi dosya ya da ortam değişkeniyle gelir; imajda ve depoda yoktur.
- **Yayın sırası:** (1) şema taşıması, geriye uyumlu üç adımlı kurala göre (teknoloji-karari.md); (2) işçi: eskisi kilidi bırakır, yenisi alır, birkaç saniyelik ara olaylarda kayıp yaratmaz (akislar.md, 5.5); (3) api ve gecit sırayla yeniden başlatılır, istemciler yeniden bağlanıp okur.
- **Kural ve içerik sürümü kod yayınından ayrıdır:** duyurulmuş bir anda başlar, kod yayını gerektirmez.
- **Akşam tepesinde yayın yapılmaz.** Pencerenin saati işletme ekibi ile birlikte belirlenir.

### 9.3 Sınır: KAON ne verir, işletme ekibi ne yapar

| KAON verir | işletme ekibi yapar |
| --- | --- |
| İmaj, compose dosyası, taşıma komutu, sağlık uçları | Makine, ağ, TLS, ters vekil, dağıtım |
| Metrik listesi ve her alarmın anlamı, ilk müdahale notu | Toplama, saklama, alarm yönlendirme |
| Yedekten dönüş sonrası doğrulama adımı (işçi geçmişi işler, sayımlar tutar) | Yedek alma, saklama, geri yükleme denemesi |
| Yük denemesi için tohum verisi ve komut karışımı | Yük denemesinin ortamı ve koşturulması |

### 9.4 işletme ekibi'ya istek listesi

| # | İstek | Sayı (1000 oyuncu) | Not |
| --- | --- | --- | --- |
| 1 | VPS | 4 çekirdek, 8 GB bellek, 80 GB SSD | 10000 yolunda evre B ve C (9.2) |
| 2 | PostgreSQL yedeği | Sürekli WAL arşivi, en çok 5 dk veri kaybı; günlük temel yedek; 30 gün saklama (doğrulanacak) | Önceki istek aynen |
| 3 | Geri yükleme | Ayda bir deneme; hedef dönüş süresi 1 saat (Patron sorusu, aşağıda) | |
| 4 | PostgreSQL | Sürüm 16 ya da üstü (doğrulanacak); canlı veri 5 GB altı, yılda ~10 GB ham kayıt (arşivle) | Kural tetikleyicide değil; yalnızca kısıtlar |
| 5 | RabbitMQ | Tek düğüm, kalıcı kuyruklar, yönetim ekranı, ~0,5 GB bellek | Veri yedeği gerekmez (kopya veri); yalnızca tanım dışa aktarımı |
| 6 | Log | JSON standart çıktı; tahminen günde ~0,5 GB (doğrulanacak); 14 gün saklama | Kişisel veri yazılmaz (9.1) |
| 7 | Metrik | 15 sn kazıma, 30 gün saklama | Alarm: vakti geçmiş girdi > 60 sn (acil); giden kutusu en eski > 5 dk; yazıcı yok > 1 dk; disk > %80; yedek başarısız |
| 8 | İz | OTLP alıcısı, 7 gün saklama | İsteğe bağlı; ilk sürümde ertelenebilir |
| 9 | Ağ | Alan adı, TLS; ters vekil WebSocket yükseltmesini geçirir, boşta zaman aşımı ≥ 60 sn | Kalp atışı ~30 sn |
| 10 | Yük denemesi | işletme ekibi'nın hedefi: 1000 bağlantı, saniyede 100 komut, aynı ana düşen 500 olay | Aşama 2'de; sonuç sayılarla |

## Açık sorular

1. **Patron:** Kabul edilebilir kesinti süresi (geri yüklemede dönüş süresi) ne? Öneri: 1 saat. Veri kaybı sınırı (5 dk) zaten istenmiş.
2. **Patron ve CEO:** Log ve metrikte oyuncu kimliği tutuluyor; saklama süresi ve kişisel veri metni sahipsiz (oyun-anlayisi-teknik.md, 3, "hukuk ve gizlilik").
