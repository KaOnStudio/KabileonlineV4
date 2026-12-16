# Kalıcı oyun sunucusu mimarisi (bölüm 1-3)

Direktif: KAON-0024. **Durum: öneri.** Patron onaylayana kadar bağlayıcı değildir. Sayılar tahmindir, ölçülmedi; "doğrulanacak" diye işaretli ayrıntılar web'e bakılmadan yazıldı. Sunucu dili için [teknoloji-karari.md](teknoloji-karari.md) önerisinin yerine geçer. İstemci (TypeScript, React), "üç ayrı sürüm" ve "üç adımlı taşıma" kuralları oradan aynen gelir. Kararların kayıtları [adr/](adr/) klasöründedir.

## Özet

- **Dil: .NET (C#), Patron onayıyla (2026-12-16, [ADR-0001](adr/ADR-0001-sunucu-dili.md)).** Mimar Go'yu önermişti; .NET yakın ikinciydi ve Patron'un günlük C# yazması kararı değiştirdi. Mimari değişmedi. Uygulama: [iskelet-tarifi.md](iskelet-tarifi.md).
- **PostgreSQL gerçeğin tek kaynağıdır:** durum, komut gelen kutusu, zamanlı olay tablosu (zamanlayıcının kuyruğu budur) ve giden kutusu (outbox).
- **RabbitMQ dar bir rolle öneriliyor:** yalnızca işlenmiş olayları yan tüketicilere (bildirim geçidi, izleyen YZ) dağıtır. Oyunun kritik yolunda değildir; çökerse oyun sürer. Gerekçesi yük değil, yalıtımdır.
- **Redis ilk sürümde önerilmiyor.** Bugün PostgreSQL'in, RabbitMQ'nun ya da süreç belleğinin yapmadığı bir işi yok. Ne zaman gireceği ADR-0004'te yazılı.
- **Düzen:** tek .NET uygulaması, üç rol (api, işçi, geçit). Dünyanın durumunu tek yazıcı değiştirir.
- **işletme ekibi ile:** yük ve Redis konusunda katılıyorum. RabbitMQ'da ayrılıyorum; gerekçem yük değil, yalıtım.
- **Gerilim:** Patron'un "her ayrıntısına erişilen yapı" isteği servis sayısıyla değil, net sınırlarla ve her değişikliğin kayıtlı nedeniyle karşılanır.

## 0. Kuraldan çıkan gereksinim

Mimariye kural yön verir, mimari kuralı kısmaz. [oyun-yonu.md](oyun-yonu.md) ve [oyun-anlayisi-teknik.md](oyun-anlayisi-teknik.md) şunları gerektirir:

- **Sonsuz dünya, sezon yok:** veri yıllarca yaşar. Şema taşıması ve kural sürümü ilk günden gelir.
- **Akan üretim ve zamanlı olay:** üretim "son hesap anı + oran" ile hesaplanır. Yapı, birlik, bilim, kültür, kervan ve ordu zamanlı birer olaydır. Gün batımı ve gün doğumu oran sınırıdır.
- **Adil zaman:** olay, kendi anının sırasıyla çözülür. Çevrimdışı oyuncu ya da kapalı sunucu sonucu değiştirmez.
- **Aynı köye aynı anda varan saldırılar** toplanmaz, sırayla çözülür. Aynı komut iki kez gelirse ikinci etki doğmaz.
- **İzleyen YZ** oyuncu gibi davranır: okur, komutla yazar.
- **Yük (varsayım):** 1000 günlük aktif, akşam 300 eşzamanlı oyuncu. Tepede saniyede ~30 komut ve ~20 olay. işletme ekibi'nın deneme hedefi: 1000 bağlantı, saniyede 100 komut, aynı ana düşen 500 olay. "1000 aktif" günlük mü eşzamanlı mı sorusu hâlâ açık.

## 1. Dil seçimi

Üç dil aynı ölçütlerle karşılaştırıldı. Mimari üçünde de aynıdır: tek yazıcı, saf kural çekirdeği, PostgreSQL. Seçilen, tek kişinin yıllarca bakacağı dildir.

| Ölçüt | Go | Rust | .NET (C#) |
| --- | --- | --- | --- |
| Eşzamanlılık modeli | Goroutine ve kanal; dilin içinde. Binlerce WebSocket bağlantısı ve tek yazıcı döngüsü doğal yazılır. Yarış dedektörü (`-race`) hazır | tokio ile async. Güçlü ve güvenli; ama `Send`, `Pin` ve ömür kuralları async kodu belirgin biçimde zorlaştırır | async/await, `Channel<T>`, `BackgroundService`. Olgun ve okunaklı |
| Olay işleme (çok türlü olay, saf kural) | Toplam tip (sum type) yok; olay türleri arayüz ve tür anahtarıyla (type switch) yazılır, eksik dal derleyicide yakalanmaz (linter ile, doğrulanacak) | En güçlü: `enum` ve `match` eksik dalı derlemede yakalar | Güçlü: `record` ve desen eşleme. Toplam tip dilde henüz yok (doğrulanacak) |
| PostgreSQL kütüphanesi | `pgx`: olgun, yaygın, COPY, LISTEN/NOTIFY destekli | `sqlx`, `tokio-postgres`: olgun | `Npgsql`: en olgunlarından, LISTEN/NOTIFY destekli |
| RabbitMQ kütüphanesi | `amqp091-go`: RabbitMQ ekibinin bakımında | `lapin`: topluluk kütüphanesi, bakımcı sayısı az (doğrulanacak) | `RabbitMQ.Client`: resmî, yeni sürümü async (doğrulanacak) |
| Redis kütüphanesi | `go-redis`: Redis'in resmî istemcisi | `redis-rs`: olgun | `StackExchange.Redis`: olgun |
| Tek kişinin uzun yıllar bakımı | En hafif. Go 1 uyumluluk sözü: eski kod yeni derleyicide derlenir. Az bağımlılık, tek statik ikili | En ağır. Öğrenme eğrisi dik, derleme yavaş, async ekosistemi hâlâ değişiyor | İyi, ama iki yılda bir LTS ve üç yıllık destek, düzenli büyük sürüm yükseltmesi ister. Bazı yaygın paketler 2025'te ücretli lisansa geçti (MassTransit, MediatR; doğrulanacak) |
| Test | `go test`, tablo testleri, `testcontainers-go` | `cargo test`, özellik tabanlı test kütüphaneleri | xUnit, Testcontainers; en zengin araç takımı |
| Gözlemlenebilirlik | `log/slog` standart kütüphanede, `pprof` hazır; OpenTelemetry iz ve metrik kararlı (doğrulanacak) | `tracing` çok iyi; OpenTelemetry bağlantısı daha az olgun (doğrulanacak) | En hazırı: ILogger, yerleşik metrik ve OpenTelemetry entegrasyonu |
| VPS'teki ayak izi | Süreç başına onlarca MB | En küçük | Süreç başına yüz MB mertebesi |
| İstemciyle kural paylaşımı | WASM çıktısı büyük; paylaşılmaz | WASM'a en iyi derlenen | WASM çıktısı büyük; paylaşılmaz |

**Mimarın önerisi: Go** (Patron .NET'i seçti, ADR-0001; aşağıdaki gerekçe kayıt için kalır). Gerekçeler, önem sırasıyla:

1. **Bakım:** Uyumluluk sözü, küçük bağımlılık ağacı ve tek ikili; on yıl yaşayacak bir hobi sunucusunda en az yorgunluk demektir. .NET'in LTS takvimi zorunlu bir yükseltme döngüsü getirir.
2. **Üç kütüphane de birinci elden:** RabbitMQ ve Redis istemcileri kendi ekiplerinin bakımında, `pgx` alanın standardı.
3. **Eşzamanlılık bu iş için biçilmiş:** tek yazıcı döngüsü, giden kutusu aktarıcısı ve çok bağlantılı geçit aynı dille, ek çatı olmadan yazılır.
4. **Ayak izi:** üç rol, PostgreSQL ve RabbitMQ'nun yanında orta bir VPS'e rahat sığar.

**Go'nun zayıf yanı ve önlemi.** Kural çekirdeği çok türlü olay taşır ve Go burada en zayıfıdır. Önlem: her olay türü tek bir kayıt listesinde tanımlanır; eksik dal linter ile yakalanır (`exhaustive`, doğrulanacak); her tür için test zorunludur. Ayrıca Go'da harita (map) gezme sırası rastgeledir. Kural çekirdeğinde sonucu etkileyen her gezinti sıralı anahtarla yapılır. Bu kural üç dil için de geçerlidir; Go onu erken gösterir.

**Neden .NET değil?** Teknik olarak eşit güçtedir; test ve gözlemlenebilirlikte önde, bakım takviminde ve ayak izinde geridedir. Fark küçüktür. **Kararı değiştirecek tek şey:** Patron günlük işinde C# yazıyorsa ustalığı, Go'nun kazancından değerlidir ve .NET seçilir.

**Neden Rust değil?** Kural çekirdeği için en iyi dil odur. Ama tek kişinin yıllarca, akşam yorgunken hata ayıkladığı bir sunucuda async karmaşıklığı ve RabbitMQ kütüphanesinin bakım riski bu kazancı aşar.

**İstemciye etkisi.** Önceki öneri ([akan-zaman-mimari.md](akan-zaman-mimari.md), 2.4) istemcinin sunucudaki `ilerlet` fonksiyonunun aynısını çağırmasını istiyordu. Go ile bu mümkün değildir. Gösterim için gereken parça küçüktür (`min(tavan, miktar + oran × süre)` ve kuyruk bitiş anları). Öneri: bu parça TypeScript'te ayrıca yazılır. Sunucu testleri ortak bir test vektörü dosyası (JSON) üretir; iki taraf da aynı dosyayla sınanır. Sonucu yine yalnızca sunucu belirler.

## 2. Bileşen rolleri

### 2.0 işletme ekibi'nın analizine göre

| işletme ekibi'nın görüşü | Benim görüşüm | Gerekçe |
| --- | --- | --- |
| Tek yazıcı modeli | Katılıyorum (ADR-0005) | Sıra, tekrar oynatma ve aynı ana düşen saldırılar kilit yarışına değil, tek sıraya bağlanır |
| Zamanlı olaylar için `due_at` tablosu | Katılıyorum | Olay tablosu zamanlayıcının kuyruğunun kendisidir; RabbitMQ'ya taşınmaz (2.2) |
| Komut HTTP, bildirim WebSocket | Katılıyorum; WebSocket mi SSE mi, bölüm 6'da | Patron'un Aşama 2 akışı da WebSocket diyor |
| Redis 1000 oyuncu için gereksiz | Katılıyorum (ADR-0004) | Yerinde bir işi yok; girme koşulları yazıldı |
| İleti kuyruğu 1000 oyuncu için gereksiz | **Yükte katılıyorum, sonuçta ayrılıyorum** (ADR-0003) | Gerekçe yük değil: yavaş ve hata yapabilen yan tüketicileri (bildirim, izleyen YZ, ileride e-posta) yazıcıdan yalıtmak ve kendi küçük kuyruğumuzu yazmamak |
| Dil TypeScript | Ayrılıyorum | Patron P2'de Node'u dışarıda bıraktı |
| İzleyen YZ olay günlüğünü yalnızca okur | Kısmen; ayrıntı bölüm 7'de | Okur, ama oyuncu komutuyla yazabilmesi kuralda var |

### 2.1 PostgreSQL: gerçeğin kaynağı

- **Taşıdığı:** hesap ve oturum, köy durumu (kaynak başına miktar, oran, tavan, son hesap anı), zamanlı olay tablosu `(an, sıra no, tür, hedef, yük, kural sürümü)`, komut gelen kutusu (istek kimliği tekil), giden kutusu, savaş ve olay raporları, sıralama anlık görüntüleri, şema ve içerik sürümleri.
- **Gerçeğin kaynağı mı?** Evet, tek kaynaktır. Her durum değişikliğinin nedeni (bir komut ya da bir olay) aynı veritabanında bir satırdır. Bu, "her ayrıntıya erişim" isteğinin asıl karşılığıdır: herhangi bir anın durumu sorgulanabilir ve kayıtlı girdilerden yeniden hesaplanabilir.
- **Çökerse:** API yazamaz ve okuyamaz, oyun durur. İşlenmiş hiçbir şey kaybolmaz (WAL). Yeniden açılınca işçi vakti geçmiş olayları kendi anlarıyla sırayla işler; adalet bozulmaz, yalnızca ekran gecikir.
- **Verisini kaybederse:** işletme ekibi'nın aldığı temel yedek ve WAL arşivinden belirli bir ana dönülür. İstek: en çok 5 dakika kayıp (önceki istek aynen). O dakikaların emeği yiter; oyunculara duyurulur.
- **Olmasaydı:** oyun olmazdı. Kalıcılık, tekillik, sıralı olay kuyruğu ve geçmiş için başka bir yer yok.
- **Kuralı tetikleyiciye gömmeyiz:** kural Go'daki saf çekirdektedir. Veritabanında yalnızca bütünlük kısıtları (tekil istek kimliği, yabancı anahtar) durur.

### 2.2 RabbitMQ: işlenmiş olayların dağıtımı

- **Taşıdığı:** yazıcının işleyip kaydettiği olayların bildirimi ("köy 42'ye saldırı yola çıktı", "kervan vardı", "bina bitti"). Yazıcı bu olayları durumla aynı veritabanı işleminde giden kutusuna yazar; aktarıcı kutudan okuyup yayıncı onayıyla (publisher confirm) RabbitMQ'ya verir. Tüketiciler: bildirim geçidi; ileride izleyen YZ, e-posta ya da web push.
- **Taşımadığı:** zamanlı olaylar (ileri tarihli ileti için güvenilir bir zamanlayıcı değildir, köy başına zaman sırası gerekir), oyuncu komutları (tekillik ve olaylarla tek sıra PostgreSQL'de sağlanır, ADR-0005) ve durum.
- **Gerçeğin kaynağı mı?** Hayır, kopyadır. İçeriği giden kutusundan türer.
- **Çökerse:** oyun sürer. Komutlar kabul edilir, olaylar işlenir. Giden kutusu birikir, açık sekmeler anlık bildirim alamaz; istemci sekme görünür olunca ve dakikada bir zaten yeniden okur. Açılınca aktarıcı birikmiş satırları sırayla gönderir.
- **Verisini kaybederse:** onaylanmış ama tüketilmemiş iletiler gider. Giden kutusu satırları birkaç gün saklandığı için aktarıcı belirli bir kimlikten yeniden yayımlar. Tüketiciler olay kimliğiyle tekilleştirdiği için ikinci gönderim zarar vermez (bölüm 5).
- **Olmasaydı:** oyunun kuralı kırılmazdı. Kırılan şu olurdu: her yan tüketici için PostgreSQL'de imleç tablosu, yoklama, yeniden deneme ve ölü ileti mantığını biz yazardık; yavaş bir tüketici (özellikle dil modeli çağıran izleyen YZ) yazıcının veritabanıyla yarışırdı.
- **Bedeli:** bir kalıcı servis daha (bellekte birkaç yüz MB, doğrulanacak), Erlang ve RabbitMQ sürüm yükseltmesi, öğrenilecek kavramlar (exchange, kuyruk, onay). Giden kutusu RabbitMQ olmasa da gerekir; ek bedel yalnızca aktarıcı ve servisin kendisidir.
- **Patron "hayır" derse:** geçit PostgreSQL `LISTEN/NOTIFY` ile uyandırılır ve giden kutusunu imleçle okur. Mimari değişmez, çünkü RabbitMQ kritik yolda değildir. Bu, bilerek kurulmuş bir geri dönüş kapısıdır.

### 2.3 Redis: ilk sürümde önerilmiyor

Redis'e akla gelen her rol tek tek sınandı:

| Aday rol | Bugün kim yapıyor | Neden Redis değil |
| --- | --- | --- |
| Köy durumu önbelleği | PostgreSQL | Durum küçük (~50 MB), okuma ucuz. Önbellek, tek yazıcının kazandırdığı tutarlılığa ikinci bir gerçek ekler |
| Geçitler arası yayın (pub/sub) | RabbitMQ | Aynı işi ikinci kez yapar |
| Oturum | PostgreSQL ve imzalı çerez | Tek düğümde ayrı depo gereksiz |
| Hız sınırı | API süreç belleği | Tek API kopyasında paylaşılacak bir şey yok |
| Kral sıralaması (sıralı küme) | Saatlik anlık görüntü, PostgreSQL | Sıralama saatte bir hesaplanır; dizinli bir tablo yeter |
| Tek yazıcı kilidi | PostgreSQL danışma kilidi | Ek servis gerektirmez |

- **Gerçeğin kaynağı mı?** Girerse yalnızca kopya ya da geçici veri olur; hiçbir oyun durumu Redis'te doğmaz.
- **Olmasaydı:** bugün hiçbir şey kırılmaz. Bu yüzden kabul 2 gereği önerilmez.
- **Girme koşulları (biri ölçümle doğrulanırsa):** API birden çok kopyaya çıkar ve hız sınırı paylaşılmalıdır; sıralama ya da harita okumaları ölçümde PostgreSQL'i zorlar; geçitler arası çevrimiçi bilgisi gerekir. Bunlar 10000 oyuncu yolunda beklenir (bölüm 8).
- **Çelişki:** Patron'un Aşama 2 akışında "PostgreSQL → Redis → WebSocket" adımı var. Kabul kriterini ben değiştirmiyorum; açık soru olarak aşağıda.

### 2.4 Gerilim: yapısal mimari ile hobi VPS'i

Patron sağlam ve her ayrıntısına erişilen bir yapı istiyor (P1, P3). Ayrıca proje orta halli bir VPS'te yaşayan bir hobi işi. Bu öneri ikisini şöyle dengeler:

- **Yapı sınırlardan gelir, servis sayısından değil:** saf kural paketi (veritabanı, saat ve ağ içe aktaramaz; linter ile denetlenir), tek yazıcı, giden kutusu, rolleri ayrı süreçler. Bunlar 10000 oyuncuda da aynı kalır.
- **Erişim kayıttan gelir:** her değişikliğin nedeni PostgreSQL'de bir satırdır; iz, metrik ve log bölüm 9'dadır; RabbitMQ'nun yönetim ekranı kuyrukları gösterir.
- **Kalıcı servis sayısı ikidir** (PostgreSQL, RabbitMQ). Üçüncüsü (Redis) iş çıkınca girer.
- **Kaba bellek bütçesi (4 çekirdek, 8 GB):** PostgreSQL 2-3 GB, RabbitMQ ~0,5 GB, üç Go süreci toplam ~0,3 GB, işletim ve izleme ajanları ~1 GB. Pay kalır. Tahmindir, yük denemesiyle kesinleşir.

## 3. C4 diyagramları

### 3.1 Bağlam

```mermaid
flowchart LR
  oyuncu["Oyuncu<br/>tarayıcıda oynar"]
  yonetici["Yönetici (KAON)<br/>içerik ve kural sürümü yayımlar"]
  sistem["Kabile Online<br/>oyun sunucusu ve istemci"]
  işletme ekibi["işletme ekibi işletimi<br/>VPS, yedek, izleme"]
  dm["Dil modeli hizmeti<br/>isteğe bağlı, Patron kararı"]
  oyuncu -- "komut: HTTPS / bildirim: WebSocket" --> sistem
  yonetici -- "içerik sürümü, yönetim komutu" --> sistem
  işletme ekibi -- "yedek alır, log ve metrik toplar" --> sistem
  sistem -. "yalnızca metin ister" .-> dm
```

### 3.2 Kapsayıcı

```mermaid
flowchart TB
  tarayici["Tarayıcı istemcisi<br/>TypeScript, React"]
  subgraph vps["Tek VPS, docker compose"]
    api["API · Go, rol: api<br/>komut kabul eder, durum okur"]
    isci["Oyun işçisi · Go, rol: isci<br/>tek yazıcı, zamanlayıcı, aktarıcı"]
    gecit["Bildirim geçidi · Go, rol: gecit<br/>açık bağlantılar"]
    gozcu["İzleyen YZ · Go, rol: gozcu<br/>ilk sürümde yok"]
    pg[("PostgreSQL<br/>gerçeğin kaynağı")]
    mq[["RabbitMQ<br/>işlenmiş olayların dağıtımı"]]
  end
  tarayici -- "HTTPS JSON" --> api
  tarayici -- "WebSocket" --> gecit
  api -- "komutu gelen kutusuna yazar, durumu okur" --> pg
  isci -- "komut ve vakti gelen olayı okur; durum, olay, giden kutusu yazar" --> pg
  isci -- "giden kutusunu yayımlar" --> mq
  mq --> gecit
  mq -.-> gozcu
  gozcu -. "oyuncu komutuyla yazar" .-> api
```

Üç Go rolü aynı ikilidir, aynı imajdan ayrı kapsayıcı olarak çalışır; geliştirmede tek süreçte birlikte de çalışabilir. Redis bu diyagramda yoktur (ADR-0004).

### 3.3 Bileşen: oyun işçisi

```mermaid
flowchart LR
  subgraph isci["Oyun işçisi (tek yazıcı)"]
    kilit["Yazıcı kilidi<br/>danışma kilidi; ikinci kopya bekler"]
    saat["Saat<br/>zamanı dışarıdan verir"]
    sira["Sıralayıcı<br/>komutları ve vakti gelen olayları tek sırada birleştirir"]
    kural["Kural çekirdeği (saf)<br/>durum + girdi + kural sürümü + an"]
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

Öteki kapsayıcıların bileşenleri:

| Kapsayıcı | Bileşen | Görevi |
| --- | --- | --- |
| API | HTTP işleyici, kimlik ve oturum | İsteği doğrular, oyuncuyu tanır |
| API | Komut kabulü | Komutu istek kimliğiyle gelen kutusuna yazar; aynı kimlik ikinci kez gelirse ilk sonucu döner |
| API | Görünüm okuyucu | Durumu okur, "şimdi"yi aynı saf çekirdekle hesaplar; hiçbir şey yazmaz |
| Geçit | Bağlantı yöneticisi | Oyuncu başına açık bağlantıları tutar |
| Geçit | Olay tüketicisi ve süzgeç | RabbitMQ'dan okur, olay kimliğiyle tekilleştirir, yalnızca ilgili oyuncuya iletir |

## Açık sorular

1. **Patron:** Günlük işinde C# mı yazıyorsun? Evetse dil .NET olur, gerisi aynı kalır.
2. **Patron:** RabbitMQ'yu bu dar rolle (işlenmiş olayların dağıtımı, kritik yolun dışında) kabul ediyor musun? Hayır dersen yerine `LISTEN/NOTIFY` ve imleç gelir (2.2).
3. **Patron ve CEO:** Redis önerilmiyor. Aşama 2 akışındaki "PostgreSQL → Redis → WebSocket" adımı Patron'un onayıyla çıkarılsın mı? Kabul kriterini ben değiştirmiyorum.
4. **Patron:** "1000 aktif oyuncu" günlük mü, eşzamanlı mı? (KAON-0023'ten açık.)
5. **Patron ve CEO:** Aşama 2 akışı "API → kuyruk → işçi → PostgreSQL → Redis → WebSocket" diyor; öneride komut RabbitMQ'dan değil PostgreSQL gelen kutusundan geçer ve Redis yoktur. Önerilen Aşama 2 akışı: **API → PostgreSQL gelen kutusu → işçi (tek yazıcı) → PostgreSQL (durum + giden kutusu) → RabbitMQ → geçit → WebSocket ile ekran.** Kabul kriterini ben değiştirmiyorum.

## Bölüm 4-9

- [sunucu-mimarisi-akislar.md](sunucu-mimarisi-akislar.md): 4. olay akışı, 5. tutarlılık modeli, 6. gerçek zaman, 7. izleyen YZ (ADR-0006, 0007, 0008).
- [sunucu-mimarisi-isletme.md](sunucu-mimarisi-isletme.md): 8. büyüme yolu, 9. işletme ve yayın, işletme ekibi'ya istek listesi (ADR-0009, 0010).
