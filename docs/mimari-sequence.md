# Mimari sequence diyagramları

Direktif: KAON-0031, kalem 2. Durum: **öneri**; onaylı karar yoktur, yeni karar da yazılmaz. Kaynak [sunucu-mimarisi-akislar.md](sunucu-mimarisi-akislar.md) ve [ADR-0006](adr/ADR-0006-gelen-giden-kutusu-ve-tekillestirme.md). Akış karşılıkları: [mimari-akislar.md](mimari-akislar.md).

## Özet

- Altı sequence: komut gönderme, aynı köye eşzamanlı iki saldırı, çift gelen komut, kapalıyken zamanı gelen olaylar, yeniden bağlanma, saldırının iki bölümlü olay zinciri (ADR-0012).
- Sıra kuralı tek cümledir: **önce an, sonra kök emir sıra no, sonra sıra no.** Komutun anı kabul anıdır, olayın anı kendi satırındadır; sıra bölüm içinde tamdır.
- Yazma yalnız işçide olur ve her işlem tek bölüme yazar (bölüm başına tek yazıcı). API ve geçit yazmaz, yalnız okur ve bildirir.
- Çelişkiler ve açık sorular dosya sonundadır. Kural boşlukları [mimari-akislar.md](mimari-akislar.md#çelişkiler-ve-açık-sorular) içindedir.

## 1. Komut gönderme

```mermaid
sequenceDiagram
  participant T as Tarayıcı
  participant API as Oyun API
  participant PG as PostgreSQL
  participant W as İşçi, bölüm yazıcısı
  participant AK as Aktarıcı
  participant MQ as RabbitMQ
  participant GT as Geçit
  T->>API: POST komut, istek kimliği, tür, gövde
  API->>PG: gelen kutusuna yaz, kabul anı PostgreSQL saatidir
  API-->>W: NOTIFY
  W->>PG: sıradaki girdiyi seç, en küçük an ve sıra no
  W->>W: kural çekirdeği, durum, girdi, kural sürümü, an
  W->>PG: tek işlem: durum, yeni olaylar, girdi işlendi, giden kutusu
  alt sonuç kısa sürede hazır
    API-->>T: kabul ya da gerekçeli ret
  else süre aşıldı
    API-->>T: işleniyor
  end
  AK->>PG: giden kutusunu sırayla oku
  AK->>MQ: yayımla, ileti kimliği satır kimliğidir
  MQ-->>AK: yayıncı onayı
  AK->>PG: satır gönderildi
  MQ->>GT: olay
  GT-->>T: ince bildirim, köy sürümü
  T->>API: görünümü yeniden oku
```

İstemci hiçbir sonucu belirlemez; bildirim veri taşımaz. Kaynak: [4.1 Ortak akış](sunucu-mimarisi-akislar.md#41-ortak-akış), [6.1](sunucu-mimarisi-akislar.md#61-bildirim-ekrana-nasıl-gider).

## 2. Aynı köye aynı anda varan iki saldırı

```mermaid
sequenceDiagram
  participant A1 as Saldıran 1
  participant A2 as Saldıran 2
  participant API as Oyun API
  participant PG as PostgreSQL
  participant W as İşçi, bölüm yazıcısı
  A1->>API: ordu gönder
  API->>PG: gelen kutusu
  W->>PG: tek işlem: vardı olayı, an 14.20, sıra no 41
  A2->>API: ordu gönder
  API->>PG: gelen kutusu
  W->>PG: tek işlem: vardı olayı, an 14.20, sıra no 42
  Note over W,PG: Sıra kuralı: önce varış anı, eşitse kök emir sıra no, yani emrin veriliş sırası. İki varış aynı bölümde ise bu sıra tamdır
  W->>PG: an 14.20 sıra no 41 seç
  W->>PG: hedefi o ana getir, savaş 1 çöz, tek işlem: durum, rapor, giden kutusu
  W->>PG: an 14.20 sıra no 42 seç
  W->>PG: birincinin bıraktığı köyle savaş 2, tek işlem: durum, rapor, giden kutusu
  Note over W,PG: Ordular toplanmaz. Köy kilidi gerekmez. Eşitliğin oyun anlamı K9, kural yok
```

Savunanın varıştan önceki komutu kabul anı küçükse önce işlenir. Kaynak: [5.1](sunucu-mimarisi-akislar.md#51-tek-zaman-çizgisi), [5.2](sunucu-mimarisi-akislar.md#52-aynı-köye-aynı-anda-varan-saldırılar).

## 3. İki kez gelen komut

```mermaid
sequenceDiagram
  participant T as Tarayıcı
  participant API as Oyun API
  participant PG as PostgreSQL
  participant W as İşçi, bölüm yazıcısı
  T->>API: komut, istek kimliği K1
  API->>PG: INSERT, oyuncu ve K1 tekil
  W->>PG: işle, tek işlem, girdi işlendi ve sonucu
  T->>API: aynı komut, aynı K1, çift tıklama ya da yeniden deneme
  API->>PG: INSERT ON CONFLICT DO NOTHING, satırı oku
  alt satır işlendi
    API-->>T: saklı ilk sonuç, ikinci etki yok
  else satır işlenmedi
    API-->>T: işleniyor
  else aynı kimlik, farklı gövde özeti
    API-->>T: reddedildi, istemci hatası
  end
  Note over W,PG: İşçi işlemin ortasında düşerse işlem geri alınır, girdi yeniden işlenir, etki bir kez kalır
```

Aynı ilke RabbitMQ yolunda geçittedir: olay kimliğiyle tekilleştirir, ikinci teslimi yok sayar. Kaynak: [5.3](sunucu-mimarisi-akislar.md) (bölüm 5.3), [5.4](sunucu-mimarisi-akislar.md#54-rabbitmq-en-az-bir-kez-ve-çift-işlem).

## 4. Sunucu kapalıyken zamanı gelen olaylar

```mermaid
sequenceDiagram
  participant T as Tarayıcı
  participant API as Oyun API
  participant PG as PostgreSQL
  participant W as İşçi, bölüm yazıcısı
  participant GT as Geçit
  Note over W: İşçi kapalı, olay tablosu PostgreSQL içinde durur
  T->>API: komut
  alt PostgreSQL kapalı
    API-->>T: 503, istemci aynı istek kimliğiyle yeniden dener
  else PostgreSQL açık
    API->>PG: gelen kutusu, kabul anı yazılır
    API-->>T: işleniyor, emek yitmez
  end
  Note over T,API: AÇIK SORU Q3: işleniyor sonrası ret oyuncuya nasıl ulaşır
  Note over W: İşçi açılır
  W->>PG: kota kadar bölümün kilidini al
  W->>PG: vakti geçmiş olayları ve bekleyen komutları an ve sıra no ile oku
  loop her girdi için, kendi anıyla
    W->>W: etki anı, en çok kabul anı ve son işlenen an, olay yaratıldığı kural sürümüyle
    W->>PG: tek işlem: durum, yeni olaylar, giden kutusu
  end
  Note over W,T: AÇIK SORU Q4: kesintide varan saldırı oyuncu komut veremeden çözülür
  W->>GT: bildirimler, geç işaretiyle, aktarıcı ve RabbitMQ üzerinden
  GT-->>T: tek bildirim
  T->>API: bir kez yeniden oku
```

Kesinti üç saat sürdüyse üç saat olduğu gibi oynanır; sonuç kesintisiz çalışmış gibidir. Kaynak: [5.5](sunucu-mimarisi-akislar.md#55-sunucu-kapalıyken-zamanı-gelen-olaylar), [ADR-0006 Karar](adr/ADR-0006-gelen-giden-kutusu-ve-tekillestirme.md#karar).

## 5. İstemcinin yeniden bağlanması

```mermaid
sequenceDiagram
  participant T as Tarayıcı
  participant GT as Geçit
  participant API as Oyun API
  participant PG as PostgreSQL
  Note over T,GT: Bağlantı koptu, geçit kaçırılanı yeniden oynatmaz
  loop üstel bekleyişle
    T->>GT: bağlan, oturum çerezi
  end
  GT->>API: oyuncunun köyleri ve ittifakı, abonelik listesi
  GT-->>T: bağlandı
  T->>API: görünümü ve okunmamış bildirim listesini oku
  API->>PG: salt okuma, şimdi saf çekirdekle hesaplanır
  API-->>T: miktar, oran, tavan, geçerlilik sonu, sunucu saati, köy sürümü
  T->>T: saat farkını tahmin et, sayıları akıt
  GT-->>T: sonraki bildirim, sürüm bilinenden eskiyse yok sayılır
```

Kalıcı kayıt (rapor, bildirim listesi) PostgreSQL'dedir; geçit durumsuzdur. Kaynak: [6.1](sunucu-mimarisi-akislar.md#61-bildirim-ekrana-nasıl-gider), [6.3](sunucu-mimarisi-akislar.md#63-sunucuyla-eşitleme).

## 6. Saldırı: iki bölümlü olay zinciri

Saldıran ve savunan farklı bölümlerde olsun. Üç adım, üç ayrı işlem, her biri tek bölüme yazar. Saga, telafi ve kilit sırası gerekmez, çünkü hiçbir adım geri alınmaz (ADR-0012, öneri).

```mermaid
sequenceDiagram
  participant T as Saldıranın tarayıcısı
  participant API as Oyun API
  participant PG as PostgreSQL
  participant WS as İşçi, saldıranın bölümü
  participant WD as İşçi, savunanın bölümü
  participant AK as Aktarıcı ve geçit
  T->>API: ordu gönder, istek kimliği K
  API->>PG: gelen kutusu, bolum saldıranın bölümü, kök sıra no komutun sıra no'su
  API-->>WS: NOTIFY
  Note over WS,PG: 1. adım, gönder, saldıranın bölümü
  WS->>PG: tek işlem: birlikler köyden düşer, saldıranın savaş değerleri olay gövdesine anlık görüntü, OrduVardi olayı hedefin bölümüne yazılır, giden kutusu
  AK-->>T: ordu yola çıktı
  Note over WD,PG: Varış anı gelene dek olay hedefin bölümünde bekler, hiçbir kilit tutulmaz
  Note over WD,PG: 2. adım, varış, savunanın bölümü
  WD->>PG: bölümün sıradaki girdisi, sıra an, kök sıra no, sıra no
  WD->>WD: kural çekirdeği, savunan köyü o ana getirir, savaşı çözer, saldıranın değerleri anlık görüntüden gelir
  WD->>PG: tek işlem: yalnız savunan köy, savaş raporu, OrduDondu olayı saldıranın bölümüne yazılır, kalan birlik ve ganimet gövdede, giden kutusu
  AK-->>T: savaş raporu
  Note over WS,PG: Dönüş anı gelene dek olay saldıranın bölümünde bekler
  Note over WS,PG: 3. adım, dönüş, saldıranın bölümü
  WS->>PG: tek işlem: kalan birlik ve ganimet köye eklenir, giden kutusu
  AK-->>T: ordu döndü
  Note over WS,WD: İki bölüm aynı işçide de olabilir, zincir yine bölüm bölüm işler. Yazan işlemin kendi bölümünün dışında bir köy değiştirmesi zehirli girdi sayılır
```

- **Tekillik:** Yeni olay, nedeni olan girdiyle aynı işlemde yazılır. İşlem ya tam yazılır ya hiç; aynı girdi yeniden işlenirse etki bir kez kalır ([sequence 3](#3-iki-kez-gelen-komut)).
- **Sıra:** İki olay aynı bölümde ve aynı anda ise kök emir sıra no'su belirler (sequence 2).
- **Geç olay:** Yaratan bölüm seyahat süresinden fazla geride kalırsa hedefteki olay geç görünür ve ADR-0006'nın geç olay kuralıyla kendi anıyla işlenir. Sayaçla izlenir. Seyahat dakikalar sürdüğü için beklenmez ([ADR-0012, Bölümleme](adr/ADR-0012-olceklenen-olay-isleme.md#bölümleme-ve-sıra-garantisi)).
- **Test:** [tarif T5, T6, T9](olcekli-isleme-tarifi.md).

## Çelişkiler ve açık sorular

| # | Konu | Sahip |
| --- | --- | --- |
| K9 | Eşit anda sıra: mimari `(an, kök sıra no, sıra no)` der (ADR-0012), yağma belgesi önce türe göre sıralar. Diyagram 2 mimarinin kuralını çizer. Aynı türde eşitlik kuralı vardır (kuruluş sırası); sıralama anahtarı seçenekleri [mimari-akislar.md K9](mimari-akislar.md#çelişkiler-ve-açık-sorular) içindedir | game-design-systems ve mimar |
| Q1 | Sayılar "doğrulanacak": geç işareti eşiği (ör. 60 sn), kalp atışı (~30 sn), gelen kutusu saklama süresi (ör. 7 gün), API'nin sonuç bekleme süresi | mimar, ölçümle |
| Q2 | Yeniden bağlanmada bekleyişin üst sınırı ve oturum süresi dolduysa akış belgede yok | mimar ve game-design-player-experience |
| Q3 | **Engel (oyuncu denetimi, bulgu 1):** komut "işleniyor" dedikten sonra ret çıkarsa oyuncuya ulaşan adım çizili değil. Seçenekler: (a) ret de bildirim ve liste satırı olur; (b) istemci bekleyen komutu istek kimliğiyle sorgular; (c) ikisi. Bedel: (a) bildirim yükü, (b) sorgu uç noktası. Karar Patron'un | mimar ve game-design-player-experience |
| Q4 | **Engel (oyuncu denetimi, bulgu 2):** kesintide varan saldırı oyuncu komut veremeden çözülür. Seçenekler: (a) olduğu gibi oyna, raporda kesinti notu; (b) kesinti süresince gelen varışları kesinti sonuna ertele; (c) kesintiyi oyun saatinden düş. (b) ve (c) kural kararıdır, "olduğu gibi oynanır" ilkesini değiştirir. Karar Patron'un | game-design-systems ve mimar |

Denetim bulguları (düzelt): [oyuncu denetimi](inceleme-KAON-0031-oyuncu.md#bulgular), bulgu 3-7, 9-11; bu belgede işlenmedi, ilgili uzman cevabıyla kapanır.
