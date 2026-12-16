# Üst seviye tasarım (HLD)

Direktif: KAON-0031. **Durum: onaylı mimarinin belgeye dökümü; yeni karar yok.** Sayılar tahmindir. KAON-0034'te ölçekleme bölümleri ADR-0012'ye (öneri, S1 Patron'da) göre işlendi; onaylanmazsa geri alınır. Giriş kapısı: [mimari.md](mimari.md).

## Özet

- Sistem: tarayıcı istemcisi, tek .NET ikilisinin üç rolü (api, isci, gecit), PostgreSQL ve RabbitMQ. Tek VPS'te docker compose ile çalışır.
- PostgreSQL gerçeğin tek kaynağıdır. Dünyanın durumunu işçiler (isci) değiştirir: dünya 256 bölüme ayrılır, her bölümün her an tek yazıcısı vardır, işçiler bölümleri paylaşır ([ADR-0012](adr/ADR-0012-olceklenen-olay-isleme.md), öneri; S1 Patron'da).
- RabbitMQ kritik yolda değildir; yalnız işlenmiş olayları yan tüketicilere dağıtır. Redis ilk sürümde yok.
- Bu belge C4 diyagramlarının **kanonik güncel hâlidir** (dil .NET, ADR-0005'in bağlantı değişikliği işlenmiş). [sunucu-mimarisi.md](sunucu-mimarisi.md) bölüm 3'teki eski diyagramlar yinelenmedi; orada bayat ifadeler var (Çelişkiler).
- Kararların gerekçesi [mimari-kararlar.md](mimari-kararlar.md), içeriden bakış [mimari-lld.md](mimari-lld.md) dosyasındadır.

## 1. Sistem bağlamı

```mermaid
flowchart LR
  oyuncu["Oyuncu<br/>tarayıcıda oynar"]
  yonetici["Yönetici KAON<br/>içerik ve kural sürümü yayımlar"]
  sistem["Kabile Online<br/>oyun sunucusu ve istemci"]
  işletme ekibi["işletme ekibi işletimi<br/>VPS, TLS, yedek, izleme"]
  dm["Dil modeli hizmeti<br/>isteğe bağlı, Patron kararı"]
  oyuncu -- "komut: HTTPS, bildirim: WebSocket" --> sistem
  yonetici -- "içerik sürümü, yönetim komutu" --> sistem
  işletme ekibi -- "yedek alır, log ve metrik toplar" --> sistem
  sistem -. "yalnızca metin ister" .-> dm
```

## 2. Kapsayıcılar

```mermaid
flowchart TB
  tarayici["Tarayıcı istemcisi<br/>TypeScript, React"]
  vekil["Ters vekil<br/>TLS, WebSocket yükseltmesi, işletme ekibi"]
  subgraph vps["Tek VPS, docker compose"]
    api["API, rol: api<br/>komut kabul eder, durum okur"]
    isci["Oyun işçisi, rol: isci, N kopya<br/>bölüm başına tek yazıcı, zamanlayıcı, aktarıcı"]
    gecit["Bildirim geçidi, rol: gecit<br/>açık WebSocket bağlantıları"]
    gozcu["İzleyen YZ, rol: gozcu<br/>ilk sürümde yok"]
    pg[("PostgreSQL<br/>gerçeğin kaynağı")]
    mq[["RabbitMQ<br/>işlenmiş olayların dağıtımı"]]
  end
  tarayici -- "HTTPS ve WebSocket" --> vekil
  vekil -- "HTTP JSON" --> api
  vekil -- "WebSocket" --> gecit
  api -- "komutu gelen kutusuna yazar, durumu okur" --> pg
  api -. "NOTIFY girdi" .-> isci
  isci -. "NOTIFY sonuc" .-> api
  isci -- "girdiyi işler: durum, olay, giden kutusu" --> pg
  isci -- "giden kutusunu yayımlar" --> mq
  mq --> gecit
  mq -.-> gozcu
  gozcu -. "oyuncu komutuyla yazar" .-> api
```

- api, isci, gecit, gozcu **tek .NET ikilisinin rolleridir**; aynı imajdan, rol argümanıyla başlar. Geliştirmede tek süreçte birlikte çalışabilir (ADR-0005, ADR-0009).
- `NOTIFY` oturumu PostgreSQL üzerinden gider; ayrı bir kanal servisi değildir. Bildirim kaybolursa yalnız en çok 2 sn gecikme olur, sonuç yanlış olmaz.
- Veri erişimi Npgsql + Dapper'dır (ADR-0011).

## 3. Bileşenler

### 3.1 Oyun işçisi

```mermaid
flowchart LR
  subgraph isci["Oyun işçisi: sahip olduğu bölümlerin yazıcısı"]
    kilit["Bölüm sahipliği<br/>bölüm başına danışma kilidi, işçi kotası"]
    saat["Saat<br/>zamanı dışarıdan verir"]
    sira["Sıralayıcı<br/>komut ve vakti gelen olayı tek sırada birleştirir"]
    kural["Kural çekirdeği, saf<br/>durum, girdi, kural sürümü, an"]
    icerik["İçerik yükleyici<br/>sürümlü kural sayıları"]
    depo["Durum deposu<br/>her girdi tek veritabanı işlemi"]
    aktar["Giden kutusu aktarıcısı<br/>yayıncı onayıyla"]
  end
  pg[("PostgreSQL")]
  mq[["RabbitMQ"]]
  kilit --> pg
  saat --> sira
  sira -- "gelen kutusu, olay tablosu" --> pg
  sira --> kural
  icerik --> kural
  sira -- "yeni durum, yeni olaylar, giden olaylar" --> depo
  depo --> pg
  aktar -- "gönderilmemiş satırlar" --> pg
  aktar --> mq
```

### 3.2 API: komut kabulü ve sonuç bekleme (ADR-0005 değişikliği)

```mermaid
flowchart LR
  subgraph api["API"]
    isle["HTTP işleyici<br/>kimlik, oturum, doğrulama"]
    kabul["Komut kabulü<br/>istek kimliği tekil"]
    bekle["Sonuç bekleyici<br/>süreç başına tek LISTEN sonuc bağlantısı"]
    okuyucu["Görünüm okuyucu<br/>şimdiyi saf çekirdekle hesaplar, yazmaz"]
  end
  pg[("PostgreSQL")]
  isle --> kabul
  kabul -- "gelen kutusuna yaz, NOTIFY girdi, bağlantıyı bırak" --> pg
  pg -- "NOTIFY sonuc" --> bekle
  bekle -- "uyanınca satırı bir kez oku" --> pg
  isle --> okuyucu
  okuyucu -- "salt okuma" --> pg
```

Bekleme en çok 2 sn sürer, sonra 202 "işleniyor" döner. API'nin bağlantı ihtiyacı işçinin hızına değil, gelen istek sayısına bağlıdır.

| Kapsayıcı | Öteki bileşenler | Görevi |
| --- | --- | --- |
| Geçit | Bağlantı yöneticisi | Oyuncu başına açık bağlantıları tutar |
| Geçit | Olay tüketicisi ve süzgeç | RabbitMQ'dan okur, olay kimliğiyle tekilleştirir, yalnız ilgili oyuncuya ince bildirim iletir (ADR-0007) |

Geçit durumsuzdur; kaçırılanı yeniden oynatmaz, istemci API'den okur.

## 4. Sorumluluk sınırları

| Parça | Yapar | Yapmaz |
| --- | --- | --- |
| İstemci | Planı gönderir, sunucunun verdiği sonucu ve akan sayıyı gösterir | Hiçbir sonucu belirlemez; kuralın ikinci kopyası olmaz |
| api | Komutu kabul eder, tekilleştirir, durumu okur | Dünya durumunu yazmaz |
| isci | Sahip olduğu bölümlerin tek yazıcısı; komut ve olayı bölüm içinde `(an, kök sıra no, sıra no)` sırasıyla işler; yalnız kendi bölümüne yazar; giden kutusunu yayımlar (aktarıcı tek etkin kopya) | Ağ bağlantısı tutmaz, dış hizmet çağırmaz |
| gecit | Açık bağlantılara bildirim iletir | Durum tutmaz, komut işlemez |
| gozcu | RabbitMQ'dan okur, API'den oyuncu komutuyla yazar | Veritabanına yazmaz, işçinin içinde çalışmaz |
| Kural çekirdeği | Saf fonksiyon: aynı durum ve girdi, aynı sonuç | Veritabanı, saat ve ağ içe aktaramaz (linter ile denetlenir) |
| PostgreSQL | Durum, gelen/giden kutusu, olay tablosu, raporlar, sürümler | Kural içermez; yalnız bütünlük kısıtları |
| RabbitMQ | İşlenmiş olayların dağıtımı | Zamanlı olay, komut, durum taşımaz; gerçek değildir |
| işletme ekibi | Makine, TLS, yedek, toplama, alarm, dağıtım | Oyun kuralı |
| KAON | İmaj, compose, taşıma komutu, sağlık uçları, metrik listesi | Sunucu işletimi |

## 5. Dış bağımlılıklar

| Bağımlılık | Rolü | Çökerse |
| --- | --- | --- |
| PostgreSQL 16+ (doğrulanacak) | Gerçeğin kaynağı | Oyun durur; işlenmiş veri kaybolmaz, açılınca vakti geçen olaylar sırayla işlenir |
| RabbitMQ (tek düğüm) | Bildirim ve yan tüketici dağıtımı | Oyun sürer; giden kutusu birikir, açılınca gider |
| Ters vekil ve TLS (işletme ekibi) | Dış kapı | Oyuncu erişemez; oyun içeride sürer |
| Dil modeli hizmeti | İzleyen YZ metni; isteğe bağlı | Oyun etkilenmez; hesap verisi dışarı gitmez |
| NuGet paketleri | Npgsql, Dapper, RabbitMQ istemcisi; her paket [iskelet-tarifi.md](iskelet-tarifi.md)'nde gerekçeli | Sürüm ve lisans izlenir (ADR-0001) |

Bağlantı bütçesi: havuz tavanları api 30, gecit 5; işçi başına havuz 5 (tarif K9); PostgreSQL `max_connections = 100`. İşçi sayısı değişince bütçe yeniden hesaplanır ([ADR-0012](adr/ADR-0012-olceklenen-olay-isleme.md), [tarif K9](olcekli-isleme-tarifi.md); eski tavan: ADR-0005). Çoklu işçi ve k8s işletme notları: [mimari-işletme ekibi.md](mimari-işletme ekibi.md) bölüm 6.

## 6. Yayın topolojisi

Ayrıntı: [sunucu-mimarisi-isletme.md](sunucu-mimarisi-isletme.md), 9.2. Evreler arası geçiş kodu değiştirmez, yalnız yerleşim değişir (ADR-0009).

| Evre | Ne zaman | Yerleşim |
| --- | --- | --- |
| A. Tek VPS | İlk sürüm | docker compose: vekil, api, isci, gecit, postgres, rabbitmq; ileride gozcu. Kalıcı birimler: PostgreSQL ve RabbitMQ verisi |
| B. İki makine | PostgreSQL belleği ya da diski uygulamayla yarışınca | Biri yalnız PostgreSQL, öbürü kalan her şey |
| C. Çok makine | İşçi sayısı tek makineye sığmayınca ya da k8s'e geçişte (ADR-0012; ADR-0010'un yerini aldı) | N uygulama makinesi ya da bir Deployment (durumsuz işçi), PostgreSQL birincil ve okuma kopyası. Ölçümde darboğaz işçi değil PostgreSQL yazma yolu çıktı ([sonuç](../server/yuk-sonuclari/2026-12-16-olcekli.md)); makine eklemeden önce o bakılır |

- **Yayın sırası:** şema taşıması (üç adımlı), isci (eski işçi bölümlerini bırakır, kalanlar ya da yenisi alır; kapanış payı 45 sn), sonra api ve gecit. Kural ve içerik sürümü kod yayınından ayrıdır; duyurulmuş anda başlar. Akşam tepesinde yayın yapılmaz.
- **Kaba bellek bütçesi (4 çekirdek, 8 GB):** PostgreSQL 2-3 GB, RabbitMQ ~0,5 GB, .NET süreçleri yüz MB mertebesinde her biri, işletim ve ajanlar ~1 GB. Tahmin; yük denemesiyle kesinleşir.

## Çelişkiler ve açık sorular

1. **Bayat Go ifadeleri.** Dil .NET (ADR-0001) olduğu hâlde: [sunucu-mimarisi.md](sunucu-mimarisi.md):79 ("Go'daki saf çekirdek"), :117 ("üç Go süreci"), :141-143 ve :159 (kapsayıcı diyagramı "Go"); [sunucu-mimarisi-isletme.md](sunucu-mimarisi-isletme.md):79 ("aynı Go ikilisi"); [ADR-0009](adr/ADR-0009-gozlemlenebilirlik-ve-yayin-topolojisi.md):12 (`slog`; .NET karşılığı ILogger). Bu belgedeki diyagramlar .NET'e göredir. Düzeltme bu kalemin dışında; sahibi belgeyi yazan uzman.
2. **Bağlantı beklemesi eski belgede yok.** sunucu-mimarisi.md bölüm 3.3 bileşen tablosu API'nin sonuç beklemesini göstermez; ADR-0005 değişikliği (`LISTEN sonuc`) yalnız burada (3.2) çizildi.
3. **Yük tanımı.** sunucu-mimarisi.md:24 ve açık soru 4 "1000 aktif günlük mü eşzamanlı mı" diye soruyor; KAON-0024 P11 (anlık 500 eşzamanlı) bunu yanıtladı. Belge güncellenmedi. Bellek ve bağlantı bütçesi 300 akşam eşzamanlısı varsayımıyla; 500 için yük denemesi sonucu bekleniyor.
4. **Eski açık sorular yanıtlı.** sunucu-mimarisi.md açık soru 1, 2, 3, 5 KAON-0024 P7 ve P10 ile yanıtlandı; belge hâlâ "açık" diyor.
5. **Yedek kapsamı.** Yedekten dönüş şimdilik kapsam dışı (KAON-0024 P12), oysa isletme.md 9.4 madde 2-3 ve ADR-0002 "en çok 5 dk kayıp" istiyor. İstek listesi geçerli mi, ertelenmiş mi Patron'dan netleşmeli.
6. Diğer çelişkiler: [mimari-kararlar.md](mimari-kararlar.md#çelişkiler-ve-açık-sorular).
