# Köyün akışı: ilk prototipin ekranları

Direktif: KAON-0014. Durum: öneri. Dayandığı [emek zinciri](emek-zinciri.md) kuralının beş maddesini Patron KAON-0017'de onayladı (2026-12-15); 8. bölümdeki ilk iki boşluk böylece kapandı.

## Özet

- Oyuncu günde bir kez girer, köyüne bakar, planını yazar, yarın sabah ne olacağını görür ve çıkar.
- Bunun için iki ekran yeter: **Köy** ve **Plan**. Birlik kurmak için de küçük bir onay paneli var.
- Günlük giriş yaklaşık 18-20 dakika sürer. Çoğu düşünmektir; planın kendisi 12-17 dokunuştur.
- Ekran, planın sonucunu kaydetmeden önce gösterir: "Yarın sabah depoda şu kadar olacak."
- Bir gün girmeyen, dönünce ne geldiğini ve sırada ne olduğunu okur. Ekran sitem etmez, geri çağırmaz.
- Bir şey olmuyorsa ekran nedenini ve çıkışını söyler: eksik malzeme, kurulamayan sofra, dolu depo, boş liste.
- İlk gün sabahı bekleyen oyuncu "bugünlük işin tamam" yazısını ve yarın göreceklerini okur.
- En zayıf yan: plan bitince o gün ekranda başka bir şey değişmez. Kuralda beş boşluk da bulduk (8. bölüm).

## 1. Ekran listesi

İki ekran ve bir panel. Girişten sonra hep Köy açılır.

| Ekran | Cevapladığı soru | Gösterdiği (öncelik sırasıyla) | Eylemler |
| --- | --- | --- | --- |
| **Köy** | Ne oldu, sırada ne var? | Son sabahın hesabı; sıradaki iş; depo, raf, nüfus; birliğin eksikleri; kayıtlı planın yarın sabahki sonucu | Hesabın tamamını aç, planı aç, birlik kur, birlik dağıt |
| **Plan** | Bugün kim ne yapsın, sonucu ne olur? | İşler ve kişi sayıları; sofra durumu; yapı, Demirhane ve Saraçhane listeleri; yarın sabah | Kişi artır, azalt; listeye ekle, sil; kaydet |
| **Birlik paneli** (Köy'ün üstünde açılır) | Bu birliği kurarsam ne verir, ne alırım? | Şimdi ve kurunca; kimin asker olacağı | Üç kişi seç, kur, vazgeç. Dağıtmada: dağıt, vazgeç |

Ayrı ekran açmadıklarımız: sabah hesabı Köy'ün en üstündedir, yarını gör Plan'ın parçasıdır, bedeller listeye ekleme düğmesinin üstünde yazar.

| Konu | İlk sürüm | Sonra |
| --- | --- | --- |
| Köy | Yukarıdakiler, metin ve tablo olarak | Köyün resmi; geçmiş sabahların defteri |
| Plan | Tek sayfa, tek kaydet düğmesi | Hazır plan önerileri, iki planı yan yana koymak |
| Birlik | Kurma ve dağıtma | Birlik listesi, duruş; savaş kuralı gelince |
| Deneme aracı | "Günü çevir" ve "Köyü baştan kur"; yalnızca prototipte | Kalkar |
| Giriş, hesap, bildirim, ayarlar | Yok | Gerektiğinde ayrıca tasarlanır |

## 2. Ortak parçalar

Bir kez burada anlatılır; ekranlar bunları kullanır.

**Şimdi ve Yarın sabah.** İki sözcük karışmaz. "Şimdi" bu sabahki depodur ve gün boyu değişmez; yalnızca birlik kurmak ya da dağıtmak onu hemen değiştirir. "Yarın sabah", gün dönümünden sonraki depodur. Listeye yazınca "Şimdi" azalmaz, çünkü malzeme iş başlarken düşer; azalma "Yarın sabah" sütununda görünür.

**Yarını gör.** Plan değiştikçe, kaydetmeden önce yenilenir. Şunları verir:

1. Dört malzeme, üç teçhizat ve nüfus/yer: şimdi ve yarın.
2. Biten ya da süren yapı ve gelecek kişi.
3. Birlik yarın sabah kurulabilir mi, değilse ne eksik.
4. Beklemediğin şeyler: işi olmayan kişi, başlayamayan iş, depoya sığmayan malzeme.

Kuralda şans olmadığı için bu bir tahmin değildir; plan değişmezse aynen çıkar. Yalnızca bir sabah ilerisini gösterir.

**Tarla satırı.** Kural, iş verilmeyeni tarlada sayar. Bu yüzden Tarla'nın artı ve eksi düğmesi yoktur: başka iş vermediğin herkes oradadır. Oyuncu boşta kişi aramaz, daha az dokunur.

**Gün dönümü saati.** "Sabah 06.00" diye yazılır. Geri sayım yoktur; acele ettirecek bir şey de yoktur.

## 3. Ana ekranların taslağı

**Varsayım (14. soru, yanıt bekliyor):** oyun telefonun tarayıcısında da tam oynanır. Taslaklar 40 karakterdir. Geniş ekranda Köy iki sütuna çıkar; Plan'da işler ve listeler solda, "Yarın sabah" sağda durur. Bilgi ve sıra değişmez.

Köşeli ayraç düğmedir. Buradaki sözler yer tutucudur; nihai metin `game-design-narrative` uzmanınındır.

### Köy, 3. günün sabahı

```text
Köy                               3. gün
----------------------------------------
BU SABAH
Saraçhane bitti.
Demirhane 3 kılıç yaptı.
12 yiyecek toplandı, 12 yenildi.
[Hesabın tamamı]
----------------------------------------
SIRADAKİ
Üç listen de boş.
[Planı aç]
----------------------------------------
DEPO (her biri en çok 30)
Odun 17   Demir 6   Deri 6   Yiyecek 10
RAF
Kılıç 3   Zırh 0   Ayakkabı 0
NÜFUS
12 çalışan, 0 asker. Yer 12/12, dolu.
----------------------------------------
BİRLİK                       henüz eksik
Kılıç      3/3   tamam
Zırh       0/3   3 eksik
Ayakkabı   0/3   3 eksik
Yiyecek   10/9   tamam
----------------------------------------
KAYITLI PLANLA YARIN SABAH (06.00)
Odun 23  Demir 10  Deri 6  Yiyecek 30
5 kişinin işi yok, tarlada çalışır.
```

"Hesabın tamamı" aynı yerde açılır: her malzeme için önce, giden, gelen, şimdi. Biçimi 5. bölümdedir. Birlik hazır olunca kart "hazır" der ve [Birlik kur] düğmesi çıkar.

### Plan, 3. gün, kaydetmeden önce

```text
Plan                  3. gün, 12 çalışan
----------------------------------------
İŞLER
Tarla        3     kalan herkes
Yapı işi     3/4   [-] [+]
Demirhane    3/3   [-] [+]
Saraçhane    3/3   [-] [+]
Orman        0     [-] [+]
Ocak         0     [-] [+]
Ağıl         0     [-] [+]
Sofra tamam: 12 kişi, 12 yiyecek.
----------------------------------------
YAPI LİSTESİ                         1/3
1. Ev, bugün başlar              [Sil]
[+ Ev: 16 odun, 8 emek]
----------------------------------------
DEMİRHANE LİSTESİ                    3/6
1. Zırh, bugün biter             [Sil]
2. Zırh, bugün biter             [Sil]
3. Zırh, bugün biter             [Sil]
[+ Kılıç: 2 demir, 1 odun]
[+ Zırh: 2 demir, 1 deri]
----------------------------------------
SARAÇHANE LİSTESİ                    3/6
1. Ayakkabı, bugün biter         [Sil]
2. Ayakkabı, bugün biter         [Sil]
3. Ayakkabı, bugün biter         [Sil]
[+ Ayakkabı: 1 deri]
----------------------------------------
YARIN SABAH                 kaydedilmedi
              Şimdi     Yarın
Odun            17         1
Demir            6         0
Deri             6         0
Yiyecek         10        10
Kılıç            3         3
Zırh             0         3
Ayakkabı         0         3
Nüfus/yer    12/12     12/12
Ev: 3/8 emek.
Birliği yarın sabah kurabilirsin.
[Kaydet]
```

- Dar ekranda alta tek satırlık bir şerit yapışır: "Yarın: O 1, De 0, Dr 0, Y 10" ve [Kaydet]. Dokununca tablo açılır. Şerit, üzerinde çalışılan satırı örtmez.
- Yapılmamış tezgâhın satırı ve listesi görünmez. 1. günde Plan bu yüzden kısadır.
- Birden çok yapılabilen tek yapı Ev'dir; Demirhane ve Saraçhane bir kez eklenince düğmesi kalkar.
- Başlamış yapının yanında [Sil] yerine "başladı, bitene kadar ilk sırada" yazar.

### Birlik paneli, 4. günün sabahı

```text
Birlik kur                        4. gün
----------------------------------------
              Şimdi   Kurunca
Yiyecek         10         1
Kılıç            3         0
Zırh             3         0
Ayakkabı         3         0
Çalışan         12         9
Asker            0         3
Nüfus/yer    12/12     12/12
----------------------------------------
KİM ASKER OLSUN?             seçilen 3/3
Tarla        3 kişi         0  [-] [+]
Yapı işi     3 kişi         0  [-] [+]
Demirhane    3 kişi, işsiz  0  [-] [+]
Saraçhane    3 kişi, işsiz  3  [-] [+]
Sofra tamam.
----------------------------------------
Asker köyde çalışmaz; yemek yer ve yer
tutar. Dağıtırsan 9 yiyecek dönmez.
[Birliği kur]  [Vazgeç]
```

Dağıtırken aynı panel tersini gösterir: üç kişi çalışan olur, 3 kılıç, 3 zırh ve 3 çift ayakkabı rafa döner, 9 yiyecek dönmez.

## 4. Üç gün, ekran ekran

Sayılar emek zincirinin "önce tezgâh" sırasındandır. Süreler tahmindir ve oradaki [süre tablosuyla](emek-zinciri.md#6-günde-kaç-dakika) aynıdır; prototipte ölçülür. Malzeme hep **odun-demir-deri-yiyecek**, teçhizat **kılıç-zırh-ayakkabı** sırasıyla yazılır. Dokunuş sayısı, [Planı aç] ve [Kaydet] dahil, planı denemeden doğrudan yazan içindir.

### 1. gün: ilk oturum

- **Hedef:** köyü tanımak ve ilk planı bırakmak.
- **Tetikleyen an:** köyün kurulması.

| # | Ekran | Gördüğü | Yaptığı | Süre |
| --- | --- | --- | --- | --- |
| 1 | Köy | "Köyün kuruldu." 12 çalışan, 12/12 yer, depo 20-4-4-10, raf boş. Birlik kartında eksikler | Okur, planı açar | 2 dk |
| 2 | Plan | Herkes tarlada. Yarın sabah 20-4-4-30; 16 yiyecek sığmıyor. Üç yapı ve bedelleri | Önce tezgâh mı, önce ev mi, düşünür. İkisini de deneyip yarını karşılaştırabilir | 8 dk |
| 3 | Plan | Her dokunuşta tarla azalır, yarın değişir. "Sofra tamam: 12 kişi, 12 yiyecek" | Yapı işi 4, orman 2, ocak 2, ağıl 1. Tarlada 3 kişi kalır | 5 dk |
| 4 | Plan | "Demirhane, bugün biter" | Yapı listesine Demirhane ekler | 1 dk |
| 5 | Plan, sonra Köy | Yarın sabah 18-8-6-10, Demirhane hazır, 12/12 | Gözden geçirir, kaydeder | 2 dk |

- **Süre:** 18 dk, 12 dokunuş. Kuralı öğrenmek 10-20 dk daha alabilir: 28-38 dk. Bu sabah hesap olmadığı için ilk 2 dakika köyü tanımaya gider.
- **Bittiği nokta:** Köy ekranında "Planın kayıtlı, bugünlük işin tamam" (7. bölüm).
- **Ters giden:** oyuncu hiç plan kaydetmeden çıkarsa herkes tarlada çalışır; ertesi sabah depo 20-4-4-30 olur, köy bir şey yitirmez. Tarlada 2 kişi bırakırsa sofra uyarısını görür (6. bölüm).

Zorunlu eğitim yoktur. Oyuncu her sayının yanında tek cümlelik açıklamayı isterse açar.

### 3. gün: birliğin son parçaları

- **Hedef:** yarın birlik kurabilmek, bu arada eve başlamak.
- **Tetikleyen an:** günün kendi seçtiği saatindeki giriş.

| # | Ekran | Gördüğü | Yaptığı | Süre |
| --- | --- | --- | --- | --- |
| 1 | Köy | Saraçhane bitti, 3 kılıç yapıldı. Depo 17-6-6-10, raf 3-0-0 | Hesabı okur | 2 dk |
| 2 | Köy | Birlik: 3 zırh ve 3 çift ayakkabı eksik; kılıç ve yiyecek tamam | Eksiğe bakar, planı açar | 1 dk |
| 3 | Plan | Dünkü plan duruyor, üç liste boş. Dokunmazsa yarın 23-10-6-30 | Hesaplar: zırh 6 demir ve 3 deri, ayakkabı 3 deri, ev 16 odun. Hepsi yetiyor | 8 dk |
| 4 | Plan | Orman ve ocak boşaldıkça kişiler tarlaya geçer, oradan yeni işe gider | Yapı işi 3, Demirhane 3, Saraçhane 3. Tarlada 3 kalır | 4 dk |
| 5 | Plan | Üç zırh ve üç ayakkabı "bugün biter", ev "bugün başlar" | Üç listeyi yazar | 3 dk |
| 6 | Plan, sonra Köy | Yarın sabah 1-0-0-10, raf 3-3-3, Ev 3/8 emek, 12/12. "Birliği yarın sabah kurabilirsin" | Kaydeder | 2 dk |

- **Süre:** 20 dk, 17 dokunuş.
- **Bittiği nokta:** yarının sonucu bellidir; gün içinde dönmesi gerekmez.
- **Ters giden:** listeleri yazmayı unutursa Plan kaydetmeden önce söyler: "Demirhane listesi boş, 3 kişi tarlada çalışır." Yine de kaydedebilir.

### 7. gün: ikinci birliğin eşiği

- **Hedef:** ikinci birliği yarına hazırlamak.
- **Tetikleyen an:** günün kendi seçtiği saatindeki giriş.

| # | Ekran | Gördüğü | Yaptığı | Süre |
| --- | --- | --- | --- | --- |
| 1 | Köy | 3 kılıç yapıldı, 1 kişi geldi. Depo 1-6-6-4, raf 3-0-0, 11 çalışan, 3 asker, 14/15 | Hesabı okur | 2 dk |
| 2 | Köy | Birlik: 3 zırh, 3 çift ayakkabı ve 5 yiyecek eksik | Yiyeceğin de yetmediğini fark eder, planı açar | 1 dk |
| 3 | Plan | Ocakta 1 kişi bırakırsa yarın 1-2-0-6 ve "Birlik için 3 yiyecek eksik". Onu da çekince 1-0-0-10 | Demir mi, yarınki birlik mi? Birliği seçer | 8 dk |
| 4 | Plan | Yeni gelen zaten tarlada. Tarla 5, "Sofra tamam: 14 kişi, 20 yiyecek" | Ocağı boşaltır, Saraçhane 3. Demirhane 3 olarak duruyor | 3 dk |
| 5 | Plan | Altı parça da "bugün biter" | Demirhane'ye 3 zırh, Saraçhane'ye 3 ayakkabı yazar | 2 dk |
| 6 | Plan, sonra Köy | Yarın sabah 1-0-0-10, raf 3-3-3, 1 kişi gelecek, 15/15. "Birliği yarın sabah kurabilirsin" | Kaydeder | 2 dk |

- **Süre:** 18 dk, 14 dokunuş.
- **Bittiği nokta:** birliğin yarın hazır olacağını bilerek çıkar.
- **Ters giden:** listeye Ev de eklerse "15 odun eksik" yazısını görür (6. bölüm).

Alışmış oyuncu için üç gün de yarım saatin altındadır. Kalan süreyi yapay işle doldurmadık.

## 5. Bir gün girmeyenin dönüşü

Örnek emek zincirinin [5. bölümüdür](emek-zinciri.md#5-bir-gün-girmezsen): oyuncu 5. gün girdi, 6. gün girmedi, 7. gün döndü. Arada iki sabah geçti, çünkü 5. günün hesabını da görmemişti.

- **Hedef:** ne olduğunu bir bakışta anlayıp kaldığı yerden sürdürmek.
- **Tetikleyen an:** oyuncunun kendi isteğiyle girmesi. Oyun ona haber göndermez.

```text
Köy                               7. gün
----------------------------------------
SON İKİ SABAH
Köyün, bıraktığın planla çalıştı.
Ev bitti. 2 kişi geldi.
            Önce  Giden  Gelen  Şimdi
Odun           1      0      6      7
Demir          4      0      4      8
Deri           0      0     12     12
Yiyecek        1     25     32      8
Tezgâhlarda usta yoktu, iş yapılmadı.
[Gün gün göster]
----------------------------------------
SIRADAKİ
2 yeni kişi ve işi biten yapıcı tarlada.
Kılıç için malzemen var.
[Planı aç]
----------------------------------------
NÜFUS
11 çalışan, 3 asker. Yer 14/15.
BİRLİK                 1 kurulu [Dağıt]
Yenisi için 3 kılıç, 3 zırh, 3 çift
ayakkabı ve 1 yiyecek eksik.
```

Depo ve raf, 3. bölümdeki Köy taslağındaki yerinde durur; burada kısalttık.

| # | Ekran | Gördüğü | Yaptığı | Süre |
| --- | --- | --- | --- | --- |
| 1 | Köy | Yukarıdaki özet. İsterse iki sabahı ayrı ayrı açar: 6. günün sabahı 4-6-6-1, bugün 7-8-12-8 | Okur | 3 dk |
| 2 | Köy | Birliğin eksikleri | Planı açar | 1 dk |
| 3 | Plan | Son planı duruyor: yapı işi 1, orman 1, ocak 1, ağıl 3; listeler boş | Önce kılıç yapmaya karar verir | 8 dk |
| 4 | Plan | "Sofra tamam: 14 kişi, 16 yiyecek" | Demirhane 3, ocak 4; tarlada 4 kalır | 3 dk |
| 5 | Plan | Üç kılıç "bugün biter" | Demirhane listesini yazar | 1 dk |
| 6 | Plan, sonra Köy | Yarın sabah 4-10-12-10, raf 3-0-0, 15/15 | Kaydeder | 2 dk |

- **Süre:** 18 dk. Emek zincirinde dönüş için toplam yok; 7. günden farkı, bir dakika fazla okuma ve bir liste eksik yazmadır.
- **Bittiği nokta:** köy yeni planla çalışmaya hazırdır. Ekran gecikmeyi yorumlamaz; isteyen, yarın sabah sütunundan hesaplar.
- **Ters giden:** ara uzunsa aynı tablo bütün sabahların toplamını gösterir, "gün gün" kapalı durur. Dolu depo yalnızca bilgi olarak yazılır: "Deri 30/30, dolu." Uzun aranın kuralı yoktur (26. soru).

**Ekranın söylemedikleri:** "kaçırdın", "geri kaldın", "köyün seni bekliyor", giriş sayısı, üst üste giriş günü, "girseydin şu olurdu". İlk sürümde bildirim de yoktur: gün dönümü her gün olur ve bekletmekle bir şey eksilmez; haber vermek dürtmek olurdu.

## 6. İşler yürümediğinde

Her uyarı üç şeyi sırayla söyler: ne oldu, neden, ne yapabilirsin. İlgili satırın altında yazıyla durur; yalnızca renkle ya da simgeyle anlatılmaz. Sofra dışında hiçbiri kaydetmeyi engellemez.

| Durum | Örnek | Ekranın dediği |
| --- | --- | --- |
| **Eksik malzeme, yapı** | 7. gün, depo 1-6-6-4, listeye Ev yazıldı | "Ev başlayamıyor: 16 odun ister, 1 var, 15 eksik. Listede bekler. Yapı işine verdiğin kişi o gün tarlada çalışır." |
| **Eksik malzeme, tezgâh** | 5. gün, depo 1-4-0-1. Demirhane 3, ağıl 3, tarla 3; listede 3 zırh | "Zırh başlayamıyor: deri 0. Ağılın bugün toplayacağı 6 deri yarın kullanılır. 3 usta bugün tarlada." Yarın sabah 1-4-6-13, raf 0-0-0 |
| **Sofra planı reddediyor** | 1. gün: yapı işi 4, orman 3, ocak 2, ağıl 1; tarlada 2 | "Plan kaydedilmedi: 12 kişi yemek yer, tarla 8 yiyecek verir. Başka bir işten 1 kişi çek, kendiliğinden tarlaya geçer. Depodaki 10 yiyecek bu hesaba girmez." |
| **Sofra birliği reddediyor** | 4. gün, birlikten önce şu plan kaydedildi: tarla 3, yapı işi 4, ocak 2, ağıl 3. Üç asker tarladan seçildi | "Birlik kurulmadı: 12 kişi yemek yer, tarlada kimse kalmıyor. Askerleri başka işten seç." |
| **Birlik eksik** | 7. gün, depo 1-6-6-4, raf 3-0-0 | Köy'de [Birlik kur] yerine: "3 zırh, 3 çift ayakkabı, 5 yiyecek eksik." |
| **Dolu depo** | 1. gün, herkes tarlada | "Yiyecek yarın 30/30 dolacak; 16 yiyecek sığmaz. Birkaç kişiye başka iş verebilirsin." |
| **Boş liste** | 3. gün, plana dokunulmadı | "Demirhane listesi boş: 3 kişi tarlada çalışır." Yapı listesi için aynısı, 2 kişiyle. Yarın sabah 23-10-6-30 |
| **Liste dolu, sınır dolu** | 6 parça; 3 usta | Düğme durur, "Liste dolu: 6/6" ya da "En çok 3 kişi" yazar |

Ekranın kendi durumları:

| Durum | Köy | Plan |
| --- | --- | --- |
| Yükleniyor | Başlıklar durur, sayı yerine "yükleniyor". Eski sayı yeni gibi gösterilmez | Aynısı; düğmeler sayı gelince açılır |
| Gün dönümü hesaplanıyor | "Sabah hesabı yapılıyor, birazdan burada." | Kaydet bekler |
| Bağlantı yok | "Köyüne ulaşılamadı. Köy kayıtlı planınla çalışmayı sürdürüyor. [Yeniden dene]" | "Kaydedilemedi. Son kayıtlı planın duruyor, yazdıkların da bu sayfada. [Yeniden dene]" |
| Plan açıkken 06.00 geçti | - | "Yeni gün başladı. Köy kayıtlı planınla çalıştı. Yazdıkların duruyor; yeni depoya göre bir daha bak." |
| Kaydetmeden çıkış | - | "Değişiklikler kaydedilmedi. [Kaydet] [Bırak]" |

## 7. İlk gün: sabahı beklerken

İlk günün planı bitince gerçekten yapacak iş yoktur. Ekran bunu saklamaz, oyalamaz; merak edilecek bir yarın gösterir.

```text
Köy                               1. gün
----------------------------------------
PLANIN KAYITLI
Bugünlük işin tamam. Köy işini sabah
06.00'da hesaba geçirir. O saatte burada
olman gerekmez; ne zaman girersen gir,
hesabı burada okursun.
----------------------------------------
YARIN SABAH GÖRECEKLERİN
Demirhane bitmiş olacak.
Odun 18  Demir 8  Deri 6  Yiyecek 10
İlk kararın: kılıç mı, zırh mı?
----------------------------------------
MERAK EDERSEN
[Başka bir plan dene]
Kaydetmedikçe hiçbir şey değişmez.
```

- **Başka bir plan dene**, Plan ekranını açar; yeni ekran değildir. Örneğin önce ev: yapı işi 4 (Ev), orman 3, ocak 2, tarlada 3. Yarın sabah 13-8-4-10 ve Ev 4/8 emek. Beğenirse kaydeder; yalnızca son hâl sayılır.
- Depo, raf ve birlik kartı bu bölümün altında yine durur.
- Köyün o günkü hâlini anlatan bir iki cümlelik yer ayırdık ("duvar örülüyor" gibi). Üretim sürüyormuş gibi akan sayı ya da çubuk koymayız; hesap yalnızca sabah yapılır.
- Sonraki günlerde plan kaydedilince aynı bölüm, o günün sayılarıyla çıkar.
- Prototipi deneyen, "Günü çevir" ile beklemeden 2. güne geçer. Bu düğme ayrı bir "Deneme" başlığı altındadır, oyunun parçası sanılmaz.

**Prototipte sorulacak:** İlk gün çıkarken oyuncu "yarın bakarım" mı diyor, "bu kadar mı?" mı? İkincisi çoksa sorun ekranda değil, ilk günün kuralındadır.

## 8. Kuralda bulduğumuz boşluklar

Burada çözmedik; `game-design-systems` uzmanına sorudur. Ekranın geçici davranışı 9. bölümdedir.

1. **Sofra kuralı hangi güne bakar?** Kural "iş verilmemiş kişi tarlada sayılır" diyor; iki okuması var. Örnek: 5. gün, depo 1-4-0-1; tarla 2, ocak 1, ağıl 3, Demirhane 3, listede 3 zırh. *Geniş okuma:* malzemesi olmayan usta da sayılır. Tarlada 5 kişi görünür, plan geçer; sabah depo 1-6-6-9 olur. Oyuncu girmezse ustalar zırha döner, tarla 8 verir, 12 kişi yer: yiyecek 9'dan 5'e iner. Bu, "stok yemekle azalmaz" sözünü bozar. Odun bekleyen yapıcıda da aynısı olur. *Dar okuma:* yalnızca iş verilmemiş kişi sayılır; aynı plan kayıtta reddedilir (tarla 2 kişi, 8 yiyecek; 12 kişi yer), delik oluşmaz. Sözcüklere en yakın okuma dardır, biz onu öneriyoruz.
2. **Yapımı süren tezgâha önceden usta ve parça yazılabilir mi?** Kural yalnızca "biten tezgâhta o sabahtan sonra çalışılır" diyor. Yazılabilirse 1. günden sonra bir gün girmeyen oyuncu daha az gecikir.
3. **Dağıtılan birliğin üç kişisi hangi işe döner?** Kural "çalışan olur" diyor, işini söylemiyor.
4. **1. günün en kısa süresi var mı?** Köyü 05.55'te kuran oyuncunun ilk günü beş dakikadır. Plan yetişmezse herkes tarlada çalışır ve o gün yapı başlamaz.
5. **Uzun ara.** 26. soru yanıtlanmadan dönüş ekranının uzun ara hâli yalnızca toplamı gösterebilir.

## 9. Varsayımlar

Patron'un kararı değildir; taslak ilerlesin diye seçildi.

| Varsayım | Neden |
| --- | --- |
| Telefonda tarayıcıdan tam oynanır (14. soru) | Dar ekranda okunan taslak geniş ekrana kolay taşınır |
| Tarla satırı kendiliğinden dolar | Kuraldaki sonucun aynısı, daha az dokunuş |
| İşler ve listeler tek düğmeyle, birlikte kaydedilir | Yarım kalmış plan köyü çalıştırmaz |
| Sofra denetiminde yalnızca iş verilmemiş kişi tarlada sayılır (1. boşluk) | Kural metnine en yakın okuma, stok yemekle azalmaz |
| Yapılmamış tezgâh Plan'da görünmez (2. boşluk) | Emek zinciri örnekleri de bitmeden iş yazmıyor |
| Dağıtılan üç kişi tarlaya geçer (3. boşluk) | İş verilmeyen kişi tarlada sayılıyor |
| Son girişten beri geçen bütün sabahlar özetlenir | Dönen oyuncu arada ne olduğunu kaçırmaz |
| Hesap açma ve giriş bu belgede yok | Prototip köyü doğrudan açar |

## 10. Herkes için okunur

Ölçüt WCAG 2.2 AA'dır. İlk sürümün parçasıdır, sonraya bırakılmaz.

- **Klavye:** her düğmeye sırayla ulaşılır, odak görünür; alt şerit ya da panel odağı örtmez. Panel kapanınca odak, açan düğmeye döner.
- **Dokunma:** düğmeler en az 44 x 44 piksel hedeflenir (ölçütün alt sınırı 24). Sürükleme ve basılı tutma yoktur.
- **Ekran okuyucu:** düğme adını tam söyler: "Ocak, 2 kişi, bir azalt". Depo ve yarın sabah gerçek tablodur, satır ve sütun başlığı vardır. Değişen yarın ve uyarı, sözü kesmeden duyurulur. Alt şeritteki kısaltmalar açık adıyla okunur.
- **Görme:** metin karşıtlığı en az 4,5:1. "Eksik", "tamam", "dolu" hep yazıdır. 320 piksel genişlikte yana kaydırma gerekmez; yazı iki katına büyütülünce bilgi kaybolmaz.
- **Yavaş bağlantı:** önce metin ve sayılar gelir. Resim ilk sürümde yoktur, sonra da bekletmez.
