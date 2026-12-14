# Prototip kuralları: emek zincirinin kodlama eki

- Sunucu tek doğrudur: istek ya bütünüyle uygulanır ya da bir ret koduyla döner ve hiçbir şeyi değiştirmez.
- Sabah hesabı tek işlevdir; "Günü çevir" ve "Yarını gör" aynı işlevi kullanır.
- Emek zincirinin iki yedi günlük örneği ve girilmeyen gün örneği bu okumalarla **tutuyor**; tutmayan hücre yok.

Direktif: KAON-0018. Kural ve sayılar [emek-zinciri.md](emek-zinciri.md) belgesindedir; burada yalnızca orada yazmayan ya da iki türlü okunan noktalar var. **Dayanak** sütununda "karar N", Patron'un beş kararından biridir. "Prototip kabulü" Patron'un kararı değildir; kodlama ilerlesin diye seçilen en basit okumadır. Depo hep odun-demir-deri-yiyecek, raf kılıç-zırh-ayakkabı sırasıyla yazılır.

## 1. Plan kaydı ve sofra

| Nokta | Kural | Dayanak |
| --- | --- | --- |
| İstek | İstemci gün numarasını, altı işin kişi sayısını (yapı, demirhane, saraçhane, orman, ocak, ağıl) ve üç listenin tamamını sırasıyla gönderir; gelen plan eskisinin yerine geçer. Tarlayı göndermez, sunucu hesaplar: **tarla = çalışan - altı işin toplamı**. | prototip kabulü |
| Sofra | **4 x tarla >= çalışan + asker** değilse ret. Malzemesi yetmeyen usta ve yapıcı tarlaya eklenmez. | karar 2 |
| Sofra, öteki boşta kalanlar | Listesi boş usta, fazla yapıcı ve listesi boş yapıcı da eklenmez; kişi hangi işe yazıldıysa orada sayılır, denetim listelere ve depoya hiç bakmaz. | prototip kabulü |
| Sofra ne zaman? | Plan kaydında yeni planla, birlik kurarken üç kişi düşülmüş kayıtlı planla bakılır. Dağıtırken bakılmaz: tarla 3 artar, nüfus değişmez. Gün dönümünde de bakılmaz. | prototip kabulü |
| Yalnızca uyarı | Plan yine kaydedilir: listesi boş iş, yetmeyen malzeme, fazla yapıcı, kişisi olmayan liste, depoya sığmayacak ürün. | prototip kabulü |

Ret kodları; denetim bu sırayla yapılır, ilk tutan döner (TEZGAH_YOK karar 4, SOFRA karar 2, ötekiler prototip kabulü):

| Kod | Ne zaman? |
| --- | --- |
| ESKI_GUN | İsteğin gün numarası köyün gününden farklı. Her istekte bakılır: plan, yarını gör, birlik kurma ve dağıtma, günü çevir |
| GECERSIZ | Negatif ya da kesirli sayı, bilinmeyen iş ya da yapı, yanlış tezgâha yazılmış parça |
| IS_SINIRI | Yapı işi 4'ten, demirhane ya da saraçhane 3'ten çok |
| KISI_FAZLA | Altı işin toplamı çalışandan çok |
| LISTE_SINIRI | Yapı listesi 3'ten, tezgâh listesi 6'dan uzun |
| TEZGAH_YOK | Bitmemiş tezgâha usta ya da parça yazılmış |
| YAPI_TEKRAR | Demirhane ya da Saraçhane zaten yapılmış ya da listede iki kez. Ev yinelenebilir |
| BASLAMIS_YAPI | Başlamış yapı gelen listenin ilk sırasında değil (silinmiş ya da kaydırılmış) |
| BIRLIK_EKSIK | Kurarken 3 kılıç, 3 zırh, 3 çift ayakkabı ya da 9 yiyecek yok |
| SECIM_HATALI | Seçilenler üç kişi etmiyor ya da bir işten, orada yazılı olandan çok seçilmiş |
| BIRLIK_YOK | Dağıtılacak birlik yok |
| SOFRA | Yukarıdaki formül tutmuyor; plan kaydında ve birlik kurarken en son bakılır |

## 2. Yapı, tezgâh, birlik

| Nokta | Kural | Dayanak |
| --- | --- | --- |
| Yapının başlaması | En az bir yapıcı varsa ve odunun tamamı depodaysa gün dönümünde başlar, odun o anda düşer; yapıcı yoksa başlamaz ve odun düşmez. | prototip kabulü |
| Günde tek yapı | İlk yapının odunu yetmezse sonraki denenmez; ilk yapı biterse artan yapıcı ikinciye geçmez, tarlaya gider. | prototip kabulü |
| Biten yapı | O sabah listeden çıkar, sıradaki en erken ertesi gün dönümünde başlar. Yapıcı sayısı planda kalır; liste boşsa yapıcılar gerçekte tarladadır ama sofrada sayılmaz. | prototip kabulü |
| Kısmen yeten malzeme | Ustalar listeyi baştan birer birer yapar; biten parça rafa girer ve o sabah listeden çıkar. Malzemesi yetmeyen ilk parçada tezgâh durur: o parça ve sonrası sırasıyla kalır, kalan ustalar tarlaya gider. | prototip kabulü |
| Ortak malzeme | Sıra yapı, demirhane, saraçhanedir. Bekleyen parça malzeme ayırmaz: zırh demir beklerken ayakkabı deriyi kullanır. | prototip kabulü |
| Depo sınırı | Yalnızca gün dönümünde, sofradan sonra bir kez uygulanır; raf sınırsızdır. | prototip kabulü |
| Üç kişinin seçimi | İstek, tarla dahil iş başına sayı verir (örnek: saraçhane 3); kişilerin adı yoktur. Sayılar kayıtlı plandan düşer, tarla yeniden hesaplanır. | prototip kabulü |
| Birden çok birlik | Her istek bir birlik kurar, hepsi yeniden denetlenir, günlük sınır yoktur. Birlikler aynıdır; yalnızca sayıları tutulur, asker = 3 x birlik. | prototip kabulü |
| Dağıtılan kişiler | Çalışana eklenir, plandaki sayılar değişmez; yani eski işlerine değil tarlaya geçerler. Aynı gün kurup dağıtmak serbesttir; bedeli karar 3'teki gibi yalnızca yiyecektir. | prototip kabulü |

## 3. Yarını gör, günü çevir, dönüş özeti

| Nokta | Kural | Dayanak |
| --- | --- | --- |
| Yarını gör | Kaydedilmemiş planı plan kaydıyla aynı istek olarak alır, aynı denetimden geçirir, köyün kopyasında gün dönümünü bir kez çalıştırır; hiçbir şey kaydetmez. Sofrayı geçmeyen planda yarın sabah sayısı göstermez: SOFRA kodunu, kaç kişinin yediğini ve tarlanın kaç yiyecek verdiğini döner. | prototip kabulü |
| Günü çevir | Prototip saati okumaz (direktifin S3 sınırı: gerçek zamanlayıcı yok); gün yalnızca bu düğmeyle döner. Düğme "06.00 oldu" demektir: kayıtlı planla bir gün dönümü çalışır, gün 1 artar. Oyunda karar 1 geçerlidir. | prototip kabulü |
| 06.00'a yakın kuruluş | Saat okunmadığı için 1. gün düğmeye basılana dek sürer; beş dakikalık ilk gün oluşmaz. | prototip kabulü |
| Plansız 1. gün, baştan kurma | Kurulan köyün günü 1, planı boştur: altı iş 0, listeler boş. Herkes tarladadır; 2. sabah 20-4-4-30, 12/12. "Köyü baştan kur" bütün veriyi ve geçmiş hesapları silip bu hâle döner. | prototip kabulü |
| Uzun ara | Özel kural yok: düğmeye N kez basmak N sabah girmemektir, her sabah aynı kayıtlı planla sırayla hesaplanır. | prototip kabulü |
| Dönüş özeti | Son işlemin günü S, bugün B ise özet S'den B-1'e kadar biten günlerin sabah hesaplarını toplar; iki ya da daha çok sabah varsa "girmedi" demektir. S = B ise yalnızca son sabahı gösterir; 1. günde özet yoktur. | prototip kabulü |
| İşlem nedir? | Kabul edilen plan kaydı, birlik kurma ve dağıtma; kuruluş da 1. günün işlemi sayılır. Bakmak, yarını görmek, günü çevirmek ve ret alan istek işlem değildir. | prototip kabulü |

## 4. Gün dönümü, adım adım

Günde bir hesap karar 1'dir; adımlar prototip kabulüdür. `T`, o sabah gerçekten tarlada çalışan kişi sayısıdır.

1. Depoyu "önce" diye sakla. T = çalışan - altı işin toplamı.
2. Yapı listesi boşsa, yapıcı 0 ise ya da başlamamış ilk yapının odunu yetmiyorsa yapıcıları T'ye ekle, 5. adıma geç.
3. İlk yapı başlamamışsa odununu düş ve başlat. Yapıcı ile kalan emeğin küçüğü kadar emek ekle, artan yapıcıyı T'ye ekle.
4. Emek tamamsa yapıyı listeden çıkar: Ev ise yer +3, tezgâh ise hazır. (Ustası yazılamadığı için bu sabah çalışmaz.)
5. Demirhane: usta sayısı kadar yinele. İlk parçanın malzemesi yetiyorsa düş, rafa koy, listeden çıkar; liste boşsa ya da yetmiyorsa dur, kalan ustaları T'ye ekle.
6. Saraçhane: kalan malzemeyle aynısı.
7. Toplama: odun +3 x orman, demir +2 x ocak, deri +2 x ağıl, yiyecek +4 x T.
8. Sofra: yiyecek - (çalışan + asker). Sonra dört malzemeyi 30'a indir, inen miktarı "sığmayan" diye yaz.
9. Çalışan + asker yerden azsa çalışan +1; plandaki sayılar değişmez.
10. Hesabı sakla: önce - giden + gelen - sığmayan = sonra; biten işler, gelen kişi. Günü 1 artır; plan ve kalan listeler sürer.

## 5. Örneklerin yeniden hesabı

Bölüm 2 ve 3 (1-7. gün) ile bölüm 5 (girilmeyen 6. gün, dönüşte 7. ve 8. gün) elle yeniden hesaplandı: depo, raf, çalışan, asker, nüfus/yer **tutuyor**. Test için gereken liste içerikleri aşağıda (K kılıç, Z zırh, A ayakkabı; "sürer" başlamış yapıdır); kişi sayıları emek zincirindedir. Yazılmayan liste boştur. Birliğin üç kişisi hep saraçhaneden seçilir ve önceki günün kayıtlı planından düşer; günün planı sonra kaydedilir.

| Örnek | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Önce tezgâh | Demirhane | Saraçhane; 3K | Ev; 3Z; 3A | birlik; Ev sürer | Ev sürer | 3K | 3Z; 3A | birlik: depo 1-0-0-1 |
| Önce ev | Ev | Ev sürer | Demirhane | Saraçhane; 3K | 3Z; 3A | birlik; Ev; 3K; 1A | Ev sürer; 3Z; 1A | birlik: BIRLIK_EKSIK, 1 çift ayakkabı eksik |
| 6. gün girmeyen | önce tezgâhla aynı | aynı | aynı | aynı | aynı | istek yok, gün çevrilir | 3K | 3Z; 3A. 9. gün birlik: depo 10-4-6-2 |

## 6. Sınır örnekleri

Yazılmadıysa: 12 çalışan, 0 asker, yer 12, raf ve listeler boş; adı geçen tezgâh hazırdır, yazılmayan işte 0 kişi vardır. Durumlar test için kurulmuştur.

| # | Girdi | Beklenen |
| --- | --- | --- |
| 1 | **Sofradan dönen plan.** 1. gün, 20-4-4-10. Yapı 4, orman 3, ocak 2, ağıl 1; liste Demirhane | Tarla 2, 8 < 12: SOFRA. Kayıtlı plan boş kalır |
| 2 | **Listesi boş usta.** 17-6-6-10. Yapı 4, demirhane 3, saraçhane 3; üç liste boş | Tarla 2: SOFRA (gerçekte 12 kişi tarlaya gidecek olsa da) |
| 3 | **Kısmen yeten üç usta.** 5-4-2-10. Demirhane 3, ocak 2, ağıl 3; liste K, K, Z | 2 kılıç; üçüncü usta tarlada (5 kişi). Sabah 3-4-8-18, raf 2-0-0, liste Z |
| 4 | **Ortak deri.** 0-6-3-10. Demirhane 3 (3Z), saraçhane 3 (3A) | Raf 0-3-0, 3A listede bekler, tarlada 9. Sabah 0-0-0-30, 4 yiyecek sığmaz |
| 5 | **Odunu yetmeyen yapı.** 10-4-4-10. Yapı 4, orman 5; tezgâh yok; liste Ev, Demirhane | Hiçbiri başlamaz, liste aynı, tarlada 7. Sabah 25-4-4-26. Gün yine çevrilirse Ev 4/8, 24-4-4-26 |
| 6 | **Fazla yapıcı.** 20-4-4-10. Yapı 4, orman 5; tezgâh yok; liste Saraçhane, Ev | Saraçhane biter, 2 yapıcı tarlada, Ev başlamaz. Sabah 30-4-4-18, 1 odun sığmaz |
| 7 | **30 sınırını aşan depo.** 28-4-4-25. Orman 3, ocak 5 | Odun 37'den 30'a. Yiyecek 25 + 16 - 12 = 29 (önce sofra, sonra sınır). Sabah 30-14-4-29 |
| 8 | **Birlik ve sofra.** 1-0-0-10, raf 3-3-3. Kayıtlı plan: yapı 4, ocak 2, ağıl 3. Seçim tarla 3; sonra seçim ağıl 3; sonra dağıt | Önce SOFRA. Sonra kurulur: 1-0-0-1, plan yapı 4, ocak 2, tarla 3. Dağıtınca raf 3-3-3, yiyecek 1, tarla 6 |
