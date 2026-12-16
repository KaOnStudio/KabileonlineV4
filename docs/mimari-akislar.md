# Mimari akış diyagramları

Direktif: KAON-0031, kalem 2. Durum: **öneri**; onaylı karar yoktur, yeni karar da yazılmaz. Diyagramlar [sunucu-mimarisi-akislar.md](sunucu-mimarisi-akislar.md), [akan-zaman.md](akan-zaman.md) ve [yagma-ve-onceden-emir.md](yagma-ve-onceden-emir.md) belgelerinin görüntüsüdür. Metni yinelemez, kaynağa bağlar.

## Özet

- Yedi akış: akan üretim, bina kuyruğu, saldırı (iki diyagram), ticaret, önceden emir, bekleyen komut.
- Hepsi ortak yolu izler: API, gelen kutusu, köyün bölümünün yazıcısı (ADR-0012, öneri), tek veritabanı işlemi, giden kutusu, aktarıcı, RabbitMQ, geçit ([4.1](sunucu-mimarisi-akislar.md#41-ortak-akış)). Her işlem tek bölüme yazar; iki tarafı etkileyen olay zincire bölünür (3a, 3b, 4).
- Sarı kesik çizgili düğüm "kural yok ya da onay bekliyor" demektir. Numarası (K1-K13) dosya sonundaki tabloya gider.
- Sequence karşılıkları: [mimari-sequence.md](mimari-sequence.md).

## 1. Akan üretim

```mermaid
flowchart TD
  U1["Oranı değiştiren girdi: komut ya da vakti gelen zamanlı olay"] --> U2["Bölüm yazıcısı: köyü o ana getirir, miktar tavanı geçmez"]
  U2 --> U3["Kural çekirdeği: yeni oran ve yeni zamanlı olaylar"]
  U3 --> U4{"Oran değişti mi?"}
  U4 -->|"hayır"| U5["Köy satırına yazma yok"]
  U4 -->|"evet"| U6["Tek veritabanı işlemi: miktar, oran, tavan, son hesap anı"]
  U6 --> U7["Zamanlı olay tablosu: en yakın oran sınırı olayı kurulur"]
  U7 -->|"vakti gelince"| U2
  U7 -.-> U8["KURAL YOK K1: tavana varış ve gün batımı oranı"]
  U6 --> U9["Giden kutusu: yalnız eşik olayında"]
  U9 --> U10["Aktarıcı, RabbitMQ, geçit: köy sahibine ince bildirim"]
  U9 -.-> U11["KURAL YOK K2: hangi eşik bildirim"]
  U6 --> U12["API okuması: miktar, oran, tavan, geçerlilik sonu"]
  U12 --> U13["İstemci: saniyede bir miktar artı oran çarpı süre, geçerlilik sonunda yeniden okur"]
  classDef bosluk fill:khaki,stroke:darkgoldenrod,stroke-dasharray:4 3
  class U8,U11 bosluk
```

Üretim akmaz, **hesaplanır**: sunucu yalnızca oran değişince ve oran sınırında yazar. İstemci sayıyı akıtır, hiçbir olayı uygulamaz. Kaynak: [4.2 Akan üretim](sunucu-mimarisi-akislar.md#42-türe-özel-farklar), [6.2](sunucu-mimarisi-akislar.md#62-sayılar-istemcide-nasıl-akar), [akan-zaman 2](akan-zaman.md#2-akan-üretim).

## 2. Bina kuyruğu

```mermaid
flowchart TD
  B1["İstemci: kuyruğa ekle, istek kimliği ile"] --> B2["API: gelen kutusuna yazar, kabul anı PostgreSQL saatidir"]
  B2 --> B3["Bölüm yazıcısı: köyü kabul anına getirir"]
  B3 --> B4{"Kural uygun mu?"}
  B4 -->|"hayır"| B5["Gerekçeli ret gelen kutusunda saklanır"]
  B4 -->|"evet, bedel yetmiyor"| B14["Bekleyen listesine girer, akış 6"]
  B4 -->|"evet, bedel yeter"| B6["Tek veritabanı işlemi: bedel düşer, kuyruk satırı, bitti olayı, giden kutusu"]
  B6 --> B7["Zamanlı olay: bitti, bitiş anında"]
  B7 --> B8["Bölüm yazıcısı: seviye, oran ya da tavan değişir"]
  B8 --> B9["Giden kutusu, aktarıcı, RabbitMQ, geçit: köy sahibine bildirim"]
  B8 -->|"oran değiştiyse"| B13["Akan üretim: yeni oran sınırı olayı, akış 1 U7"]
  B10["İstemci: iptal"] --> B11["Bölüm yazıcısı: bekleyen bitti olayı silinir"]
  B11 -.-> B12["KURAL YOK K3: iptalde geri ödeme"]
  classDef bosluk fill:khaki,stroke:darkgoldenrod,stroke-dasharray:4 3
  class B12 bosluk
```

Bitiş, vakti gelen zamanlı olaydır; çevrimdışı oyuncunun kuyruğu olması gereken anda biter. Aynı anda tek yapı kuralı prototip kuralıdır ([akan-zaman 2](akan-zaman.md#bir-adım-sırayla)). Kaynak: [4.2 Üretim kuyruğu](sunucu-mimarisi-akislar.md#42-türe-özel-farklar).

## 3a. Saldırı: gönderim ve varış

```mermaid
flowchart TD
  S1["İstemci: ordu gönder ya da yağmaya git"] --> S2["API: gelen kutusu, tekil istek kimliği, kabul anı"]
  S2 --> S3["Bölüm yazıcısı: kural çekirdeği"]
  S3 --> S4{"Ordu köyde, hedef geçerli, yağmaysa moral 50 üstünde mi?"}
  S4 -->|"hayır"| S5["Gerekçeli ret"]
  S4 -->|"evet"| S6["Tek işlem, saldıranın bölümü: ordu köyden düşer, vardı olayı hedefin bölümüne yazılır, giden kutusu"]
  S6 -.-> S7["KURAL YOK K4: yol süresi ve varış anı hesabı"]
  S6 --> S8{"Yağma ve varış gece mi?"}
  S8 -->|"evet"| S9["ÖNERİ K5: gün doğumuna kadar bekler, ordu konaklar"]
  S8 -->|"hayır"| S10["Zamanlı olay: vardı, hedef köyün tarafında"]
  S9 --> S10
  S6 --> S11["Aktarıcı, RabbitMQ, geçit: saldırana bildirim"]
  S11 -.-> S12["KURAL YOK K6: savunan saldırıyı ne zaman görür"]
  S13["İstemci: geri çağır"] -.-> S14["KURAL YOK K7: geri çağırma"]
  S10 --> S15["Bölüm yazıcısı: hedef köy o ana getirilir, ganimet o anki stoğa göre"]
  classDef bosluk fill:khaki,stroke:darkgoldenrod,stroke-dasharray:4 3
  class S7,S9,S12,S14 bosluk
```

Varış, gönderimde kurulan zamanlı olaydır; sonraki adım 3b'dir. Aynı köye eşzamanlı varışların sırası: [mimari-sequence.md](mimari-sequence.md#2-aynı-köye-aynı-anda-varan-iki-saldırı). Kaynak: [4.2 Saldırı](sunucu-mimarisi-akislar.md#42-türe-özel-farklar), [yağma Kurallar](yagma-ve-onceden-emir.md#kurallar).

## 3b. Saldırı: çözüm, ganimet, onur ve moral

```mermaid
flowchart TD
  C1["Bölüm yazıcısı: vardı olayı, savaş çözülür, atış modeli kural belgesindedir"] --> C2{"Yağma mı?"}
  C2 -->|"hayır"| C3["KURAL YOK K8: yağma dışı saldırının sonucu"]
  C2 -->|"evet"| C4{"Atışlar sonunda saldıran savunanın en az iki katı mı?"}
  C4 -->|"evet"| C5["Depoya girer: ayakta her asker 20 mal, çukur hariç, art arda azalma"]
  C4 -->|"hayır"| C6["Eli boş döner"]
  C5 --> C7["Ganimet: ölenin yayı ve zırhı karşı tarafa geçer, yarısı kırık"]
  C6 --> C7
  C7 --> C8["Onur ve moral: moral eksi 20, deneyim eksi 10, onur eksi 10, her yağma bölüğüne"]
  C8 --> C9["Kadim: gündüz yağması etki etmez"]
  C9 --> C10["Tek işlem, savunanın bölümü: yalnız savunan köy, savaş raporu satırı, döndü olayı saldıranın bölümüne, giden kutusu"]
  C10 --> C11["Aktarıcı, RabbitMQ, geçit: saldıran, savunan, ittifak"]
  C10 --> C12["Zamanlı olay: döndü, saldıranın bölümünde kaynak köye ordu ve ganimet eklenir"]
  classDef bosluk fill:khaki,stroke:darkgoldenrod,stroke-dasharray:4 3
  class C3 bosluk
```

Hiçbir işlem iki bölüme yazmaz: savunan köy ve rapor tek işlemde, saldıranın payı dönüş olayıyla kendi bölümünde yazılır; zincirin sequence'ı [mimari-sequence.md](mimari-sequence.md#6-saldırı-iki-bölümlü-olay-zinciri). Rapor kalıcıdır. Yağma sayıları [taslak](yagma-ve-onceden-emir.md#kurallar), Patron onaylamadı. Savunma zaferinde onur artışı da aynı tabloda. Kaynak: [4.2 notlar](sunucu-mimarisi-akislar.md#42-türe-özel-farklar).

## 4. Ticaret

```mermaid
flowchart TD
  T1["İstemci: kervan gönder"] --> T2["API, gelen kutusu, bölüm yazıcısı, kural çekirdeği"]
  T2 --> T3["Tek veritabanı işlemi: kaynak köyden düşer, vardı olayı, giden kutusu"]
  T3 --> T4["Zamanlı olay: vardı, hedef köy o ana getirilir"]
  T4 --> T5["Hedefe eklenir, tavanla sınırlı, kervan raporu satırı"]
  T5 --> T6["Zamanlı olay: döndü, kaynak köy"]
  T5 --> T7["Aktarıcı, RabbitMQ, geçit: gönderen ve alana bildirim"]
  T3 -.-> T8["KURAL YOK K10: kapasite, yol süresi, tavan aşan fazla"]
  T9["İstemci: teklif ver ya da teklifi kabul et"] -.-> T10["KURAL YOK K10: pazar var mı, eşleşme"]
  T10 -.-> T11["Teklif kabulü: her taraf kendi bacağını kendi bölümünde işler"]
  classDef bosluk fill:khaki,stroke:darkgoldenrod,stroke-dasharray:4 3
  class T8,T10 bosluk
```

Mimari yalnızca kervan yolunu ve iki oyuncunun bacaklarının ayrı bölümlerde işlenmesini söyler (teklif kabul edilmezse teklif verenin bölümünde süre dolunca iade, ADR-0012); kural girdi belgelerinde yoktur. Kaynak: [4.2 Ticaret](sunucu-mimarisi-akislar.md#42-türe-özel-farklar). `oynanis-taslagi.md` yalnızca pazarda satış örneği verir.

## 5. Önceden emir: 5 adımlı koşullu plan

```mermaid
flowchart TD
  P1["İstemci: plan kurar, en çok 5 adım, köyde en çok 3 plan"] --> P2["API, gelen kutusu, bölüm yazıcısı: plan geçerli mi"]
  P2 -->|"hayır: gece varışı, ikinci yağma, tekrar sınırı"| P3["Gerekçeli ret"]
  P2 -->|"evet"| P4["Tek veritabanı işlemi: plan satırı, 1. adımın zamanlı olayı"]
  P4 --> P5["Zamanlı olay: plan adımı, aynı anda en son işlenir"]
  P5 --> P6["Bölüm yazıcısı: koşul, olay anındaki duruma ve görünür bilgiye bakar"]
  P6 --> P7{"Koşul doğru mu?"}
  P7 -->|"evet"| P8["Eylem çekirdekten geçer: üret, kur, gönder, sat"]
  P8 -.-> P13["KURAL YOK K11: eylem reddedilirse"]
  P8 --> P9{"Son adım mı?"}
  P9 -->|"hayır"| P10["Sonraki adımın zamanlı olayı kurulur"]
  P10 --> P5
  P9 -->|"evet"| P11["Plan biter"]
  P7 -->|"hayır"| P12{"Değilse yolu hangisi?"}
  P12 -->|"atla"| P10
  P12 -->|"bekle, en çok N kez"| P15["Aynı adıma yeniden bakma olayı kurulur"]
  P15 --> P5
  P12 -->|"k. adıma git"| P16["k. adımın zamanlı olayı kurulur"]
  P16 --> P5
  P12 -->|"bitir ya da bekleyiş süresi doldu"| P17["Ordu varsa eve döner"]
  P17 --> P11
  P6 -.-> P14["Buluşma adımı: iki planın ortak kaydı, K12"]
  classDef bosluk fill:khaki,stroke:darkgoldenrod,stroke-dasharray:4 3
  class P13,P14 bosluk
```

Yoklama yoktur: depo gibi koşullar akan üretimden zamana çevrilir. Plan değişince bekleyen olay silinir, yenisi kurulur. Plan taslaktır, zamanlama çelişkisi K13. Kaynak: [Sunucu planı nasıl çözer](yagma-ve-onceden-emir.md#sunucu-planı-nasıl-çözer), [Plan nasıl kurulur](yagma-ve-onceden-emir.md#plan-nasıl-kurulur).

## 6. Bekleyen komut: kabul, başlama, iptal, bildirim

```mermaid
flowchart TD
  W1["İstemci: komut, istek kimliği ile"] --> W2["API: gelen kutusu, köyün bölümüyle"]
  W2 --> W3["Bölüm yazıcısı: köyü o ana getirir"]
  W3 --> W4{"Kural dışı mı?"}
  W4 -->|"evet"| W5["Gerekçeli ret"]
  W4 -.-> W16["KURAL YOK S4: kural dışı komut ret mi kalır"]
  W4 -->|"hayır"| W6{"Hat boş ve hak sırasına göre kaynak yetiyor mu?"}
  W6 -->|"evet"| W7["Tek işlem: kaynak düşer, iş başlar, bitti olayı kurulur"]
  W6 -->|"hayır"| W8["Köyün bekleyen listesine girer, yanıt: bekliyor ve varsa tahmini başlama"]
  W8 --> W9["Son adım: yeterlilik anı saf çekirdekle hesaplanır, o ana plan numaralı BekleyenKontrol olayı kurulur"]
  W10["Köye dokunan her girdi: kervan varışı, yağma, yapı bitişi, iptal, BekleyenKontrol"] --> W11["Aynı işlemde son adım: bekleyenler hak sırasıyla yeniden değerlendirilir"]
  W11 -->|"biri başlayabilir"| W7
  W11 -->|"tahmini başlama değişti ya da yok oldu"| W12["Giden kutusu: bekleyen.etkilendi"]
  W7 --> W13["Giden kutusu: bekleyen.basladi, oyuncunun giriş özetinde"]
  W14["İstemci: BekleyeniIptal, hedef istek kimliği"] --> W15["Bölüm yazıcısı, aynı sırada: bekliyorsa listeden çıkar, başlamışsa iade politikası, ikinci iptal yok sonucu"]
  W15 --> W17["Giden kutusu: bekleyen.iptal; arkadaki bekleyenler yeniden değerlendirilir"]
  W17 --> W11
  W12 --> W18["Aktarıcı, RabbitMQ, geçit: köy sahibine bildirim, çevrimdışıysa bir sonraki okumada durum görünür"]
  classDef bosluk fill:khaki,stroke:darkgoldenrod,stroke-dasharray:4 3
  class W16 bosluk
```

Başlama ile iptal aynı bölümde sıralandığı için yarış yoktur: önce gelen geçerlidir. Yoklama yoktur; plan değişince eski `BekleyenKontrol` etkisiz kalır. Sıra politikası, iade oranı ve bildirimin hangi anda verileceği [bekleyen-komut.md](bekleyen-komut.md) belgesindedir (öneri; sayılar deneme). Mekanizma: [ADR-0012, Bekleyen komut](adr/ADR-0012-olceklenen-olay-isleme.md#bekleyen-komut). Test: [tarif T1-T4](olcekli-isleme-tarifi.md).

## Çelişkiler ve açık sorular

Karar yoktur; hepsi Patron ya da ilgili uzman cevabını bekler. "Sahip" cevabı verecek uzmandır.

| # | Boşluk ya da çelişki | Sahip |
| --- | --- | --- |
| K1 | Mimari oran sınırı olarak gün batımı, gün doğumu ve stok sıfırını sayar. Akan-zaman belgesi tavana varışı (depo dolu, üretim durur) her adımda uygular, gün batımının üretime etkisini yazmaz. Tavana varış da bir oran sınırı olayı mı? | game-design-systems |
| K2 | Hangi eşik olayının köy sahibine bildirim olduğu | game-design-player-experience |
| K3 | Kuyruk iptalinde geri ödeme (öneri var: [bekleyen-komut.md](bekleyen-komut.md) §4, Patron onayı BK3'te) | game-design-systems |
| K4 | Yol süresi ve hız: varış anı nasıl hesaplanır (girdi belgelerinde yalnız "6 saat uzakta" örneği var) | game-design-systems |
| K5 | Gece varışlı yağmanın gün doğumuna beklemesi ve dönüşte konaklama: "bekler" okuması öneridir (S1), Patron onayı yok | Patron |
| K6 | Savunanın saldırıyı ne zaman gördüğü | game-design-systems |
| K7 | "Geri çağır" komutunun kuralı (dönüş süresi, ganimet) | game-design-systems |
| K8 | Yağma dışı saldırının (ören, sefer) ganimet, moral ve onur sonucu; yağma belgesi yalnız yağmayı kapsar | game-design-systems |
| K9 | **Çelişki:** mimari eşit anda `(an, kök sıra no, sıra no)` der (ADR-0012; `kök sıra no` zinciri başlatan emrin sırasıdır, aynı anda varan saldırılar emir sırasıyla çözülür). Yağma belgesi türe göre sıralar: önce savaş ve varış, sonra üretim, en son plan adımı, aynı türde kuruluş sırası. Aynı türde eşitlik kuralı vardır (kuruluş sırası, `yagma-ve-onceden-emir.md:150`); mimarideki `sıra no` zaten kuruluş sırasıdır, eksik olan tür sınıfı basamağıdır. Sıralama anahtarı seçenekleri: (A) `(an, sıra no)`: basit, ama önce kurulmuş plan adımı aynı anda üretimden önce koşula bakar; (B) `(an, tür sınıfı, sıra no)`: yağma belgesiyle uyumlu, sınıf `olay.tur`dan türetilir, ek sütun gerekebilir; (C) eşit anda varan saldırılar tek savaşta çözülür: kuralda yok, yeni karar olur. Açık: bina bitti, gün doğumu ve batımı, kervan vardı, döndü olayları hangi sınıfta, yazılı değil | game-design-systems ve mimar |
| K10 | Ticaret: kervan kapasitesi, hız, tavanı aşan fazlanın kaderi, pazar teklifi ve eşleşme | game-design-systems |
| K11 | Plan adımının eylemi reddedilirse (bedel ya da ordu yok) "değilse" yoluna mı gider, plan mı biter | game-design-systems |
| K12 | Buluşma adımı iki oyuncunun planını nasıl bağlar: kural var, kayıt biçimi mimaride yok | mimar (ER ve LLD kalemleri) |
| K13 | **Çelişki:** akan-zaman AZ3 önceden emri "prototipten sonra" önerir. `oyun-yonu.md:74` Patron kararı: "Prototipten sonraya bırakılmaz, tasarımın merkezindedir"; satır "öncekilerle çelişirse bu bölüm geçerlidir" başlığı altındadır, AZ3 eskidir. Açık: `oyun-yonu.md:63` prototipi savaş kuralı olmadan sade tutar. Okuma (A): plan prototipte çalışır; (B): plan yalnız tasarımdan atılmaz, kodu sonra gelir. CEO sorar | CEO |

Denetim bulguları (düzelt): [kural denetimi](inceleme-KAON-0031-kural.md#bulgu-tablosu), bulgu 2-4, 6-10, 12-13; bu belgede işlenmedi, ilgili uzman cevabıyla kapanır.
