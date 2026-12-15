# Akan zaman: sürekli üretim, hız, depo ve iki halk

## Özet

- **Patron'un kararı (KAON-0022):** Üretim sürekli akar; günlük toplu hesap ana model değildir. Bu belge emek zincirinin 06.00 hesabının yerine geçer. [prototip-kurallari.md](prototip-kurallari.md) içinde geçerli kalanlar şunlardır: 1. bölüm (ESKI_GUN hariç), 2. bölümün birlik satırları ve 6. bölümün sınır 1, 2 ve 8 örnekleri. Geri kalanının yerini bu belge alır.
- Kural, **1 oyun saniyesi** süren adımlarla işler. Bir oyun günü 60 adımdır. 1x hızda bir gün, bir gerçek dakika sürer (deneme).
- Stok tam sayı **pay** olarak tutulur: 1 kaynak = 60 pay. Hiç yuvarlama yoktur, ekranda tam kısım görünür.
- Bir kişi bir günde eski günlük sayıyı aynen üretir. Eskisinden farkı şudur: toplanan malzeme beklemeden işlenir.
- Depo dolunca o kaynak üretilmez; kişi işinde bekler. Depo ve Ambar yapı listesinden, emekle büyütülür.
- Düğümlüler'in deposu büyüktür, Yamalılar'ın tarlası bol verir (deneme).
- Çelişen eski kararlar ve Patron'a üç yeni soru 10. ve 11. bölümdedir.

Direktif: KAON-0022. **Bu belgedeki bütün yeni sayılar denemedir; Patron onaylamadı.** Eski sayılar [emek-zinciri.md](emek-zinciri.md) ve `game/server/kural/sayilar.ts` ile aynıdır.

## 1. Ölçüler

| Ad | Değer | Anlamı |
| --- | --- | --- |
| Adım | 1 oyun saniyesi | Kural yalnızca tam adımda çalışır |
| G | 60 (deneme) | Bir oyun günündeki adım sayısı |
| Pay | 1/G kaynak | Stok, emek ve ilerleme tam sayı pay olarak tutulur |
| Gün numarası | adım ÷ G (aşağı yuvarlanır) + 1 | Yalnızca gösterim ve hedef içindir; hiçbir kural güne bağlı değildir |

**Formül:** Bir işin bir adımdaki ürünü, pay cinsinden **kişi sayısı × eski günlük sayı** kadardır; çünkü günlük sayı / G kaynak, günlük sayı kadar paya eşittir. Olay olmayan bir aralıkta: stok(t) = stok(0) + t × (kişi × günlük sayı − tüketim), birimi pay, t adım; tüketim yalnızca yiyecekte vardır ve nüfusa eşittir. Ekranda stok ÷ G'nin tam kısmı görünür. Bedel denetimi pay ile yapılır: stok ≥ bedel × G. Bu yüzden ekranda 16 odun görünüyorsa 16 odunluk iş başlayabilir.

## 2. Akan üretim

| İş | Kişi başına günde | Oyun saniyesinde | Adımda pay |
| --- | --- | --- | --- |
| Tarla | 4 yiyecek (Yamalı 5) | 0,067 (0,083) | 4 (5) |
| Orman | 3 odun | 0,050 | 3 |
| Ocak | 2 demir | 0,033 | 2 |
| Ağıl | 2 deri | 0,033 | 2 |
| Yapı işi | 1 emek | 0,017 emek | 1 emek payı |
| Demirhane, Saraçhane ustası | 1 parça | 0,017 parça | 1 emek payı |
| Sofra (tüketim) | Çalışan ve asker başına 1 yiyecek | 0,017 | 1 |
| Gelen kişi | Boş yer varken günde 1 kişi | 0,017 kişi | Sayaç +1 |

**Uzun vadede eski günlük toplamla aynı mı?** Kişi başına evet, tam olarak: G adımda günlük sayı × G pay, yani günlük sayı kadar kaynak getirir; kesir yitmez. Yedi günlük örnekler ise aynı çıkmaz. Dört fark var:

1. Bekleme kalktı: eskiden bugün toplanan yarın işlenirdi, şimdi hemen işlenir. Zincir eskisinden hızlı akar.
2. Depo sınırı her adımda uygulanır. Eskiden gün içinde 30'u aşan yiyecek sofrayla inerdi, artık 30'u hiç aşamaz.
3. Yapı ve parça günün ortasında biter, sıradaki hemen başlar. "Günde tek yapı" kalktı; aynı anda tek yapı kuralı sürer.
4. Tezgâh aynı anda tek parça işler, ustaları o parçada birlikte çalışır. Eskiden her usta ayrı parça yapardı. Günlük verim aynıdır: üç usta bir parçayı 20 saniyede bitirir. Usta sayısı değişince yarım parça bölüşülmez.

**Tüketim de süreklidir.** Sofra her adımda nüfus kadar pay düşer. Sofra kuralı (ürün × tarla ≥ nüfus) plan kaydında ve birlik kurulurken aynen denetlenir. Bu yüzden yiyecek hiçbir adımda azalmaz. Gelen kişi tarlaya gider (+4 −1), bekleyen usta da tarlaya gider. Köyde açlık yoktur.

### Bir adım, sırayla

`T` o adımda tarlada çalışan sayısıdır.

1. T = çalışan − altı işin toplamı.
2. **Yapı:** İlk yapı başlamamışsa, en az bir yapıcı varsa ve odun ≥ bedel × G ise odun düşer ve yapı başlar. Liste boşsa ya da yapı başlayamıyorsa bütün yapıcılar T'ye eklenir. Başlamışsa e = en küçük(yapıcı, kalan emek payı) eklenir, yapıcı − e kişi T'ye geçer. Emek tamamlanınca yapı listeden çıkar ve etkisi o adımda başlar: Ev yer +3, tezgâh hazır, Depo ya da Ambar seviye +1. Sıradaki yapı en erken bir sonraki adımda başlar.
3. **Demirhane:** Kural yapıdakiyle aynıdır. Parça yoksa ve listedeki ilk parçanın malzemesi depodaysa malzeme düşer, parça başlar. Ustalar e kadar emek ekler, artan usta T'ye geçer. Biten parça rafa girer, listeden çıkar. Liste boşsa ya da malzeme yetmiyorsa ustalar T'ye geçer; liste atlanmaz. Başlamış parça, başlamış yapı gibi listenin ilk sırasında kalır; gelen liste onu silerse ya da kaydırırsa BASLAMIS_YAPI döner.
4. **Saraçhane:** Kalan malzemeyle aynısı.
5. **Toplama ve sofra:** Her kaynak için yeni = stok + ürün − tüketim (tüketim yalnızca yiyecekte), sonra kapasiteye indirilir. Stok kapasiteye eşitse kaynak **dolu**dur. O adımda kapasiteye indirilen bir miktar varsa, o kaynağı üreten işin yanında **duruyor** yazar.
6. **Nüfus:** Çalışan + asker < yer ise sayaç 1 artar. Sayaç G'ye varınca çalışan +1 olur, sayaç 0'a döner. Yer doluyken sayaç bekler.

**Plan değişince** yeni plan bir sonraki adımdan geçerlidir. Başlamış yapının ve parçanın ilerlemesi ile düşmüş malzemesi korunur; kişisi 0 ise bekler. Birlik kurmak ve dağıtmak iki adım arasında hemen uygulanır, kuralları aynıdır. **Bir gün sonra:** Eski "yarını gör" yerinde kalır, ama artık aynı adım işlevini köyün kopyasında G adım çalıştırır ve hiçbir şey kaydetmez.

## 3. Hız çarpanı (yalnızca prototip)

Hız h, şu değerlerden biridir: 0 (duraklat), 1, 2, 3, 5. Geçen oyun süresi = h × geçen gerçek süre. Her tam oyun saniyesi bir adım çalıştırır. Artan kesir saatte bekler, hız değişince silinmez. 1x'te 10 dakika 10 oyun günüdür: emek zincirinde "önce ev" köyü 10 günde 12 kişiden 18'e varır. Kural hızı hiç bilmez. Aynı adım sayısı her hızda aynı köyü verir. Çok oyunculu dünyada saat ortaktır, hız düğmesi olmaz; bu düğme prototipin deneme ayarıdır.

**Örnek:** Ormanda 2 kişi var. 1x'te 90 saniye, sonra 3x'te 10 saniye geçiyor: 90 + 30 = 120 adım. Odun 2 × 3 × 120 = 720 pay, yani 12 odun. 1x'te 120 saniyede de sonuç aynıdır.

## 4. Depo ve Ambar

İki yapı vardır. **Depo**, odun, demir ve derinin her birine ayrı ayrı aynı kapasiteyi verir. **Ambar**, yiyeceğin kapasitesidir. Oyuncunun kararı şudur: odunu Ev'e mi, tezgâha mı, depoya mı harcayacak? Depo büyütmek, biriken malzemenin boşa gitmesini önler ama o sırada ev yapılamaz.

| Seviye | Kapasite | Düğümlü | Bu seviyeye büyütme bedeli | Emek | 4 yapıcıyla |
| --- | --- | --- | --- | --- | --- |
| 1 | 30 | 45 | Başlangıç | - | - |
| 2 | 50 | 75 | 15 odun | 3 | 45 sn |
| 3 | 80 | 120 | 25 odun, 4 demir | 5 | 75 sn |
| 4 | 120 | 180 | 40 odun, 8 demir | 7 | 105 sn |
| 5 | 170 | 255 | 60 odun, 12 demir | 10 | 150 sn |

Depo ve Ambar aynı tabloyu kullanır (deneme). Her bedel bir önceki seviyenin en küçük kapasitesine sığar.

- **Dolunca:** O kaynak üretilmez. Kişi işinde kalır, fazlası hiç üretilmez; yanmaz, birikmez. Ekranda "dolu" yazar, o işin yanında da "duruyor". Kişiyi kendiliğinden tarlaya kaydırmak, oyuncunun planını onun yerine değiştirmek olurdu. Eski kural da aynıdır: "fazlası toplanmamış sayılır". Ambar doluyken yiyecek kapasitede kalır; tüketim sürdükçe tarla yalnızca açığı doldurur.
- **Büyütme:** Yapı listesine "Depo" ya da "Ambar" yazılır ve sıradaki seviye yapılır. Yapı kuralları aynen geçerlidir: odun başlarken düşer, emek yapıcıyla birikir, aynı anda tek yapı kurulur. Her biri listede en çok bir kez durabilir (YAPI_TEKRAR). Seviye 5'teyse yazılamaz; yeni ret kodu **SEVIYE_SON**, YAPI_TEKRAR'dan hemen sonra denetlenir. Yeni kapasite, büyütmenin bittiği adımın toplamasında geçerlidir.

## 5. İki halk (deneme)

Adlar 49. sorudur, açıktır; prototip bu adları kullanır. Dayanak KAON-0006'dır: "Farklı özellikler de kazandırmalıyız ama." Görünüş farkı görsel tasarımın işidir (KAON-0022, 5. kalem).

| | Düğümlüler | Yamalılar |
| --- | --- | --- |
| Kural farkı | Depo ve Ambar kapasitesi 1,5 kat (tablodaki sütun) | Tarla kişi başına günde 5 yiyecek; sofra kuralı 5 × tarla ≥ nüfus |
| Kurgudaki bağı | Sağlama bağlar, elindekini korur | Eldekinden fazlasını çıkarır |
| Kime yarar | Seyrek giren ve stok biriktiren: depo geç dolar | Sık plan kuran: nüfus 15 olunca tarlaya 4 yerine 3 kişi yeter |

Halk yalnızca köy kurulurken seçilir; değiştirmek için köy baştan kurulur. Etkiler çarpan zincirine girmez: biri yalnızca kapasiteyi, öteki yalnızca tarlayı değiştirir.

**Kalan risk:** 12 nüfusta ikisi de tarlaya 3 kişi koyar. Yamalılar'ın kazancı günde 3 yiyecektir, yani üç günde bir birliğin azığı. Düğümlüler'in kazancı ilk depo büyütmesini geciktirmektir. Hangisinin ağır bastığı prototipte ölçülmelidir.

## 6. Yapı ve parça süreleri

Süre (oyun saniyesi) = emek × G ÷ kişi sayısı. Odun bedelleri eskisiyle aynıdır.

| İş | Emek | 1 kişi | En çok kişiyle |
| --- | --- | --- | --- |
| Demirhane | 4 | 240 sn | 4 yapıcı: 60 sn |
| Saraçhane | 2 | 120 sn | 4 yapıcı: 30 sn |
| Ev | 8 | 480 sn | 4 yapıcı: 120 sn |
| Kılıç, zırh, ayakkabı | 1 | 60 sn | 3 usta: 20 sn |

Depo ve Ambar süreleri 4. bölümdeki tablodadır. Günlük olan başka süre yoktu. Hepsi emekle ölçülür; bir şeyin süresini kısaltmanın yolu, ona daha çok kişi vermektir.

## 7. On dakikanın sonraki hedefleri

Ekranda yalnızca sıradaki tamamlanmamış hedef görünür. Sıra dışında yapılan hedef de tamamlanmış sayılır. Hedefin ödülü yoktur, yalnızca yön gösterir. Gösterimi akış uzmanının işidir. **Tahmin (ölçülmedi):** Beş hedef 1x'te 7-8 dakika, 2x'te 4 dakika kadar sürer.

1. Demirhane'yi kur. 2. Saraçhane'yi kur. 3. Depo'yu 2. seviyeye çıkar. 4. İlk birliği kur. 5. Ev kur, köye ilk yeni kişi gelsin.

## 8. Test örnekleri

Yazılmadıysa başlangıç şudur: 12 çalışan, 0 asker, yer 12, depo 20-4-4-10 (pay olarak 1200-240-240-600), raf ve listeler boş, Depo ve Ambar seviye 1.

**Örnek A: 1x'te 60 saniye, sonra 5x'te 60 saniye.** Plan: tarla 3, orman 2, ocak 4, ağıl 3. Toplam 360 adımdır, 1x'te 360 saniyeyle aynı sonucu verir. Araya duraklatma girerse sonuç değişmez. Adımda: odun +6, demir +8, deri +6; yiyecek Düğümlü'de 12 − 12 = 0, Yamalı'da 15 − 12 = +3.

| An | Odun | Demir | Deri | Yiyecek | Ekranda (Yamalı / Düğümlü) |
| --- | --- | --- | --- | --- | --- |
| 1x, 25. sn (25 adım) | 1350 | 440 | 390 | Y 675, D 600 | 22-7-6-11 / 22-7-6-10 |
| 1x, 60. sn (60 adım) | 1560 | 720 | 600 | Y 780, D 600 | 26-12-10-13 / 26-12-10-10 |
| 5x, 60. sn, Yamalı (360 adım) | 1800, 100. adımda doldu | 1800, 195. adımda | 1800, 260. adımda | 1680 | 30-30-30-28; üçü dolu |
| 5x, 60. sn, Düğümlü (360 adım) | 2700, 250. adımda doldu | 2700, 308. adımda | 2400 | 600 | 45-45-40-10; odun ve demir dolu |

**Örnek B: Depo büyütme (Yamalı).** Plan: yapı 4 (Depo), tarla 3, orman 2, ocak 2, ağıl 1. 1. adımda 900 pay odun düşer. 44. adımda emek 176/180'dir, seviye hâlâ 1. **45. adımda seviye 2 olur, kapasite 50.** O anda depo: odun 1200 − 900 + 45 × 6 = 570 (ekranda 9), demir 420 (7), deri 330 (5), yiyecek 735 (12).

**Örnek C: Malzeme bekleyen tezgâh (Düğümlü).** Demirhane hazır. Demir 1 (60 pay). Plan: demirhane 3, ocak 1, tarla 8. Liste: K. Malzeme toplamadan önce denetlendiği için kılıç **31. adımda** başlar (toplamadan sonra denetlenseydi 30. adımda başlardı). İlk 30 adımda üç usta tarladadır. **50. adımda** kılıç rafa girer. O anda odun 1140 (19), demir 40 (0), yiyecek 600 + 30 × 32 + 20 × 20 = 1960 (32).

**Örnek D: Ev ve gelen kişi.** Plan: yapı 4 (Ev), tarla 3, orman 5. Ev 120. adımda biter, yer 15 olur. Sayaç aynı adımda 1'e çıkar, **179. adımda** çalışan 13 olur; 178. adımda hâlâ 12'dir. Yeni kişi 180. adımdan başlayarak tarladadır.

## 9. Kötüye kullanım ve en az giren oyuncu

| Yol | Sonuç |
| --- | --- |
| Depoyu listeye yazıp silerek odun saklamak | Kazanç yok: odun yapı başlayınca düşer, başlamamış yapı bedelsiz silinir |
| Parçayı yarıda bırakıp ustayı başka işe almak | Kazanç yok: ilerleme ve düşen malzeme bekler, kimse iki işte sayılmaz |
| Olay anında çevrimiçi olmak (depo doldu, liste bitti) | **Açık.** Çevrimiçi olan kişiyi hemen yeni işe yazar, girmeyenin kişisi bekler. Kazancı liste uzunluğuyla sınırlıdır. Kapatma yolu 11. bölümde, AZ3 |

**En az giren oyuncunun haftası.** Canlı oyunda bir oyun gününün 24 saat sürdüğü varsayıldı (AZ1). Bu prototipte savunma, ticaret ve sefer yoktur (karar 5); yalnızca üretim yürütüldü.
- **Gece girmeyen çalışan:** Güvence tutuyor. 6 parçalık liste üç ustaya 2 gün yeter, depo 2 ormanla 5 günde dolar; günde bir giriş yetişir.
- **Vardiyalı:** Günlük girişte aynı sonuç. Uyuduğu saatte biten liste, ancak uyanınca yenilenir (AZ3).
- **Yalnızca hafta sonu giren:** **Güvence tutmuyor**, eskisiyle aynı ölçüde: liste biter, depo dolar. Düğümlüler'in büyük deposu bunu biraz geciktirir. Bu, oyuncuyu bir halka itmemelidir; prototipte izlenecek.

## 10. Çelişen eski kararlar

| # | Eski karar ya da kural | Kaynak | Neden çelişiyor | Seçenekler |
| --- | --- | --- | --- | --- |
| Ç1 | Günde bir hesap, 06.00'da (karar 1) | [emek-zinciri.md](emek-zinciri.md) (özet, karar 1, "Gün dönümü"); [patrona-sorular.md](patrona-sorular.md) yanıtlananlar, KAON-0017, madde 1 | Patron'un yeni kararı yerine geçer ([oyun-yonu.md](oyun-yonu.md): sonraki karar geçerlidir). Patron'a yeni soru yok | A) Belgeler bu belgeye bağlanır, 06.00 kalkar. B) Hesap kalkar, 06.00 sabah özetinin saati olarak kalır. Bu bir akış kararıdır, akış uzmanına gider |
| Ç2 | "Yüz kez giren bir kez girenden fazlasını alamaz; girişin saati önemsiz" | emek-zinciri.md özet ve 6. bölüm, "Sık giren neden öne geçmez?"; [tasarim-ilkeleri.md](tasarim-ilkeleri.md), 2. ve 3. ilke | Olaylar gün ortasında olur; çevrimiçi olan hemen karşılık verir (9. bölüm) | A) Açık kabul edilir, kazanç liste uzunluğuyla sınırlıdır. B) Önceden emir verilir (AZ3). C) Listeler uzatılır. Önerimiz: prototipte A ile ölçmek, sonra B |
| Ç3 | Gece köy de akar; "gece aileye kalır" | tasarim-ilkeleri.md, 2. ilke; emek-zinciri.md 6. bölüm ("gün dönümünde uyanık olması gerekmez"). [gece-korumasi.md](gece-korumasi.md) 4. maddeyle uyumlu: kapı kapalıyken üretim sürer | Gece dolan depoyu ya da biten listeyi yalnızca gece giren yeniler | AZ2'ye bakın |
| Ç4 | Yapımı süren tezgâha önceden usta yazılamaz (karar 4) | emek-zinciri.md karar 4 ve 5. bölümün son paragrafı; prototip-kurallari.md, TEZGAH_YOK | Eskiden bedeli en çok bir gündü. Şimdi tezgâh, oyuncunun bir sonraki girişine dek boş durur | AZ3'e bakın |
| Ç5 | Canlı oyunda günün uzunluğu | emek-zinciri.md 6. bölüm (günlük oturum tablosu); 2. ilke | Prototipte gün 1 dakikadır. Canlı oyunda gün 24 saatten kısa olursa günde bir giriş yetmez | AZ1'e bakın |
| Ç6 | Halk farkı güç vermez, görünüşte ve sözde kalır | [kurgu.md](kurgu.md) "Farkı tutan kural (öneri)" ve "Prototipten sonra" tablosu, 4. satır | KAON-0022'nin kabulü kurala dokunan fark ister; dayanak KAON-0006 | Patron'a soru yok: kurgu önerisi onaylanmamıştı, güncellenir. Adlar 49. soruda açık |

**Çelişmeyen:** Uzun ara (26. soru) açık kalır, yeniden sorulmaz. Girmeyen yine bir şey yitirmez: stok azalmaz, köyde açlık yoktur, depo dolunca fazlası birikmez.

**Patron'a gitmeyen, sahibine giden güncellemeler:** [prototip-kurallari.md](prototip-kurallari.md) 3. ve 4. bölüm, ESKI_GUN ve sınır örnekleri 3-7 (kodcu, bu belgeye göre). [teknoloji-karari.md](teknoloji-karari.md) satır 11, 18-19, 57-62: gün dönümü verisi, kesinti, kural değişimi (mimar). [koy-akisi.md](koy-akisi.md) satır 40, 53, 89, 309, 321, 339: "Şimdi" gün boyu değişmez, 06.00 metinleri, "Günü çevir", dönüş özeti (akış). [gelistirme-plani.md](gelistirme-plani.md) satır 83, 91, 122. kurgu.md satır 177 ("Değişmeyen: Günde bir hesap"). [kurgu-yonleri.md](kurgu-yonleri.md) satır 72.

**Kodcu için: ret kodları ve eski testler.** ESKI_GUN kalkar, SEVIYE_SON gelir; kodlar yine on iki tanedir. Gün dönümüne bakmayan testler aynen geçer: plan ve birlik ret kodları, sınır 1, 2 ve 8, girdi değişmezliği. Şu testler 06.00 kararına bağlıdır, Patron'un yeni kararıyla geçersiz kalır: üç yedi günlük örnek, sabah denkliği, sınır 3-7, yarını gör, ESKI_GUN, sunucu testleri 1-5. Bunlar 8. bölümdeki A-D örnekleriyle değiştirilmelidir. Denklik testi korunabilir: önce − harcanan + üretilen − tüketilen − sığmayan = sonra. Bu, KAON-0022'nin 7. kabul maddesini ("mevcut testler korunuyor") harfiyen karşılamaz; CEO'nun kararıdır.

## 11. Patron'a yeni sorular

| # | Soru | Önerimiz |
| --- | --- | --- |
| AZ1 | Canlı oyunda bir oyun günü 24 saat mi sürsün? (Ç5) | Evet. Sayılar aynı kalır, günde bir giriş yeter. Daha kısa gün daha canlıdır ama gün içinde birden çok giriş ister |
| AZ2 | Türkiye'nin gecesinde de üretim aksın mı? (Ç3) | Evet, aynen aksın; listeler geceyi taşısın. Gece durması herkes için eşit olur, ama gündüzü Türkiye'nin gecesine düşen yurt dışındaki oyuncunun köyü o saatlerde durur. Bu, KAON-0017'deki koruma kararına ters düşer |
| AZ3 | Oyuncu önceden "şu olunca şuna geç" diye emir verebilsin mi: depo dolunca kişiler başka işe geçsin, tezgâh bitince ustaları yazılsın? (Ç2, Ç4) | Evet, ama prototipten sonra. Bu, karar 4'ü gevşetir; o yüzden senin kararındır |

## 12. İlkelerle sınama

| İlke | Sonuç | Neden |
| --- | --- | --- |
| 2. Günde yarım saat yeter, gece aileye kalır | Bilgi yetmiyor | AZ1 ve AZ2'ye bağlı. Gün 24 saat sürer ve gece de akarsa gece girmeyen üretimden geri kalmaz; gece giren yalnızca olaylara erken karşılık verir (3. ilke) |
| 3. Öne emek geçirir | **Kaldı (kısmen); en zayıf ilke** | Sürekli akış, sık girene küçük bir üstünlük verir: olay anında çevrimiçi olmak. Geçmesi için AZ3'teki önceden emir gerekir |
| 6. Asker değerlidir | Geçti | Birliğin bedeli değişmedi |
| 8. Birden çok strateji geçerlidir | Geçti, deneme sayısıyla | İki halk farklı ritme yarar; odun Ev'e, tezgâha ya da depoya gider |
