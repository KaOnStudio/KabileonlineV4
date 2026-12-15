# Oyun anlayışı: on dinamik

Direktif: KAON-0023; KAON-0027 ile Patron'un kararlarına göre düzeltildi. Durum: **öneri**; Patron'un 10 yanıtı işlendi, belgenin tamamı henüz onaylanmadı (P10). Bütün sayılar varsayımdır. Ana belge: [oyun-anlayisi.md](oyun-anlayisi.md). Yolculuk: [oyun-anlayisi-yolculuk.md](oyun-anlayisi-yolculuk.md).

## Özet

- Oyundaki her iş bir **süreçtir**: başladığı an, bittiği an ve hızı bellidir; oyuncu çevrimdışıyken de sürer.
- KAON-0027 ile değişenler: üretim sırası düz kuyruk olmaz, oyuncu 3-5 hamle sonrasını planlar (P3, 2.2). Bilimde alt kalemler ayrı bulunur ve üretilir; ekipmanın seviyesi ve dağıtımı sonucu değiştirir (P6, 2.4). Ün ticaretten ve dünya olaylarından gelir (P7, 2.5, 2.7). Yağmanın kuralları değişti (P2, 2.3, 2.6). Taht yavaş gelir, her çağın en iyileri sıralanır (P8, 2.9). Kadimler ilk sürümde kural tabanlıdır (P5, 2.10).
- Ayrıntılı kurallar ve sayılı örnekler şu belgelerdedir: [oynanis-taslagi.md](oynanis-taslagi.md), [yagma-ve-onceden-emir.md](yagma-ve-onceden-emir.md), [bilim-ve-ekipman.md](bilim-ve-ekipman.md), [un-ve-cag.md](un-ve-cag.md). Bu belgede içerikleri yazılmaz.

## 2. Dinamikler

Kısaltma: **Tf1-Tf6** Patron'un ilk tarifinin altı maddesidir: tarayıcıda çok oyunculu dünya (Tf1; tarif 1000 aktif oyuncu diyordu, Patron KAON-0027'de eşzamanlı hedefi anlık 500 aktif oyuncu olarak koydu, P11); zaman sürekli akar, üretim işçi sayısına göre her an sürer (Tf2); aynı anda üretim, saldırı, bilim ve kültür sıraları (Tf3); savaş, ticaret, ittifak (Tf4); kral sıralaması (Tf5); sistemi izleyen bir yapay zekâ (Tf6). **P1-P11** KAON-0027 kararlarıdır.

Paragraflardaki "kimlik" cümlesi, kabile kimliğimizin (değerli insan, emek, 3+2 kurgu, gece) o dinamikte nereye oturduğunu gösterir; tarifin yerine geçmez.

### 2.1 Akan üretim

Her köylü bir işte durur ve o işin saatlik hızıyla üretir. Depodaki miktar, son bakılan miktara "hız × geçen süre" eklenerek her an bilinir; gün sonu beklenmez. Oyun günü 24 saattir ve gece de üretim akar (P1). **Örnek:** 8 oduncu × saatte 12 odun = saatte 96 odun. Oyuncu 22.00'de çıkar, 08.00'de döner: 10 saatte 960 odun birikmiştir. İlk depo 1200 odun alır (varsayım), yani gece boyunca dolmaz; depo, oyuncunun bir gece ile bir iş gününü çıkarmasına göre büyütülür. Herkes saatte 1 yiyecek yer (varsayım); 12 kişilik köyde 3 çiftçi × saatte 5 = 15 yiyecek, sofrayı 3 artıyla kapatır. **Besler:** bütün sıraları; her yapı, teçhizat, bilim ve kültür işi buradan malzeme alır. **Sınırlanır:** nüfusla (ev), depoyla, sofrayla ve gece hırsızlığıyla. **Kimlik:** üreten makine değil insandır; askere, yapıya ya da sefere giden her köylü o saatten sonra üretmez. Emek zincirinin özü (toplanan malzeme yapıya, yapı tezgâha, tezgâh teçhizata) aynen kalır, yalnızca birimi gün yerine saattir.

### 2.2 Üretim sırası

Yapı, teçhizat ve birlik eğitimi birer süreçtir; her yapının ve tezgâhın kendi sırası vardır. **Düz kuyruk değil (P3):** Patron sürekli emir verdiren monotonluktan kaçınılmasını ve oyunun 3-5 hamle sonrasının planlanmasını desteklemesini istedi; önceden emir tasarımın merkezindedir. Bu belgenin ilk sürümündeki "biri çalışırken en çok iki iş bekler" varsayımı bu yüzden düştü; sıranın biçimi [oynanis-taslagi.md](oynanis-taslagi.md) ve [yagma-ve-onceden-emir.md](yagma-ve-onceden-emir.md)'dedir. **Örnek (süre ve işçi, sıra biçiminden bağımsız):** Demirhanenin 2. düzeyi 400 odun ister. 4 yapıcıyla 6 saatte biter, 2 yapıcıyla 12 saatte. Demirhanede 1 usta saatte 1 kılıç yapar; bir birlik (3 kişi, 3 takım teçhizat, 9 yiyecek) 2 saatte eğitilir. **Besler:** savaşı (birlik), bilimi (yeni yapı yeni araştırma açar), kültürü (meydan, çeşme). **Sınırlar:** akan üretimi; sıradaki iş işçiyi tarladan çeker. **Kimlik:** sıra bedava değildir, her satırın arkasında bir köylünün saatleri vardır. 3+2 kurgusunda tezgâha kimi kimin yanına oturttuğun, sıradan çıkan eşyanın tuhaf yanını belirler.

### 2.3 Saldırı sırası (yoldaki ordular)

Gönderilen ordu, kervan ya da keşif yoldadır; varış anı uzaklığa ve en yavaş birliğin hızına göre baştan bellidir. Aynı anda birden çok ordu yolda olabilir; ilk köyde 2 sefer yeri vardır, yapıyla artar (varsayım). **Örnek:** 12 kare uzaktaki köye, saatte 4 kare yürüyen yaya: 3 saat gidiş, 3 saat dönüş. Varış Türkiye gecesine düşerse Patron'un gece kuralı işler ([gece kuralı](gece-kurali.md)). **Yağma gece yapılamaz (P2: "Gündüz evet, gece hayır").** Gece kuralının yağma dışındaki saldırı için bedeli (yolda kayıp, kadim cezası) bu kararla nasıl birleşir, açık sorudur (S-C). Yoldaki asker yiyeceğini yanında taşır; azık biterse ordu yorgun varır (lojistik). **Besler:** savaşı, ticareti (kervan aynı yoldan gider), ittifakı (takviye). **Sınırlar:** üretimi; yoldaki asker çalışmaz. **Kimlik:** uzun sefer, köyün en değerli insanlarını günlerce sofradan ve işten uzak tutar; bu yüzden saldırı bir karar olur, alışkanlık olmaz.

### 2.4 Bilim sırası

Oyuncu bir bilgiyi araştırmaya alır; bir usta, malzeme ve zaman ister. İki kaynak (Patron P6'da onayladı): yapı ve birlik açan, herkese açık **küçük bir ana dal**; bir de köyde doğan **kıvılcımlar**: aynı dert yinelenince (dere iki kez taşarsa) köye özgü bir araştırma belirir ([gelişen kabile](yasayan-anadolu-gelisen-kabile.md#nasıl-işler)). **P6 ile eklenen:** Patron bunu "detaylı" istedi. Alt kalemler de bilimle bulunur ve üretilir: yay ipi, ok başı ve yay gövdesi ayrı ayrı bulunur, araştırılır, üretilir. Yayın kendisi de değerlidir. Aynı sayıdaki orduda strateji fark yaratır: ekipmanın üretim seviyesi ve orduya dağıtımı sonucu değiştirir. Zincir, seviye ve dağıtım kuralları [bilim-ve-ekipman.md](bilim-ve-ekipman.md)'dedir. **Örnek (kıvılcım):** "Set" kıvılcımı: 1 usta, 10 saat, 60 taş. Bitince taşkın tarla kaybettirmez. **Gözden geçirilecek varsayımlar:** "aynı anda bir araştırma sürer, biri bekler" sayısı alt kalemlerin çokluğuna ve P3'e göre yeniden bakılacak. "Etki küçük tutulur, sınırsız çarpan yok" cümlesi P6'nın "seviye sonucu değiştirir" sözüyle gerilimlidir; sınırı `bilim-ve-ekipman.md` koyar. **Besler:** üretimi (yeni iş, yeni yapı), savaşı (yeni teçhizat, seviye), kültürü. **Sınırlanır:** usta o sürede tezgâhta çalışmaz. **Kimlik:** bilim bir sayıdan değil, köyün başına gelenden doğar; köyde gözle görülen bir şey değiştirir (ilke 12).

### 2.5 Kültür sırası

Şenlik, türkü, gelenek ve köyde kalan eser birer süreçtir. **Ün (P7):** Patron ünün daha çok ticaretten ve küresel olaylardan kazanıldığını söyledi. Kültür işi küçük bir pay getirir (okumamız: "daha çok" sözü öteki kaynakları kapatmıyor; paylar [un-ve-cag.md](un-ve-cag.md)'de). Ün iki şeye yarar (öneri; Patron çok köyü onayladı, P7): yeni köy kurma hakkı ve taht yoluna girmenin eşiği. Savaş gücü vermez. **Örnek:** Şenlik 4 kişiyle 6 saat sürer, 120 yiyecek ister ve 8 ün getirir (varsayım); ünün asıl yükü kervanlardadır, 300 ün ikinci köyün hakkını açar (varsayım). Şenlik süresince moral yükselir, o köyden geçen söz büyür. **Besler:** genişlemeyi, ticareti (ünlü köyün malı aranır), tahtı. **Sınırlanır:** üretim ve sofra; kültürü büyüten köy daha az asker kurar. **Kimlik:** 3+2 kurgusunun "söz"ü burada yaşar; tezgâhtan çıkan tuhaf şey yola çıkar, ün olarak geri döner ([döngü](kurgu.md#döngü-tezgâhtan-söze-sözden-tezgâha)).

### 2.6 Savaş

Savaş, ordu vardığı anda çözülür. Sonucu sayı tek başına belirlemez: yükselti, hava, konum, teçhizat ve duruş (saldırı, savunma) **ayrı satırlar** olarak görünür ve toplanır, tek çarpan zincirine yığılmaz. Teçhizatın üretim seviyesi ve ordunun neyle donatıldığı satırlardan biridir (P6). Oyuncu göndermeden önce kabaca sonucu görür, raporda nedenini okur. **Örnek:** Saldıran 4 birlik, gücü 120. Savunan 3 birlik 90, tepe +15, sur +20 = 125. Saldıran çekilir; ölü azdır, askerlerin beşte biri yaralı döner ve günlerce iyileşir. Şehir almak tek baskınla olmaz, kuşatma ister ve çok zordur (Patron'un kararı). **Yağma (P2):** gündüz evet, gece hayır; köyün savunması olmalı; yağma kolay olmamalı (savaşçı eşyaları pahalı); yağmada ölen askerin eşyaları karşı tarafa ganimet kalır; yağma onursuz hamledir: saldıranın ordusunun morali düşer, askerler deneyim ve onur kaybeder; gündüz yapılan yağma kadimleri etkilemez. Yağmanın "yalnızca depo fazlasından alması" ve ölümün az olması önerimiz olarak kalır (Patron söylemedi). Kurallar ve sayılı örnek: [yagma-ve-onceden-emir.md](yagma-ve-onceden-emir.md). **Besler:** ittifakı (ortak savunma ihtiyacı), ticareti (kuşatılan şehir pazara muhtaç). **Sınırlanır:** asker bedeli, gece kuralı, ordunun morali ve onuru. **Kimlik:** "biz zaten kabileyiz": insan değerli olduğu için kayıp çoğunlukla yaralıdır; savaş seyrek ama ağırdır.

### 2.7 Ticaret

Pazara teklif konur; kabul edilince mal kervanla gider, kervan yolda bir süreçtir. **Örnek:** 300 odun karşılığı 100 demir; alıcı 8 kare uzakta, kervan saatte 4 kare yürür: mal 2 saatte varır. Gece tüccarlar şehre sığınır, kadimlerin ve öteki ırkın malı yalnızca gece pazarında alınır (Patron'un kararı). İkinci hesapla mal aktarmayı, oranı görünür sınırlar içinde tutan kural kapatır ([T12](fark-analizi.md#t12-çoklu-hesap-ve-ticaret), soru 27). **Besler:** her şeyi; eksik malzemeyi tamamlar, tüccarlığı savaşsız bir strateji yapar; ünün asıl kaynağıdır (P7). Patron oyuncuların köy dışına çıkmasını ve oyunun onları köy dışına çeken hedefler sunmasını istedi; kervan yolu bunların ilkidir. **Sınırlanır:** yol süresiyle, kuşatmayla ve gece kuralıyla. **Kimlik:** iki halk farklı şeylerde iyidir, birbirine muhtaçtır. Söz de ticaretle dolaşır: kervanın uğradığı köy sözü büyütür.

### 2.8 İttifak

Oyuncular ittifak kurar (varsayım: en çok 30 üye). İttifakın üç işi vardır: takviye (asker sahibinin kalır, bakımını o öder), ortak yapı ve kral adayını desteklemek. **Örnek:** 20 üye günde 200'er taş verir, ortak gözcü kulesi 3 günde biter ve bütün üyelere yaklaşan orduyu gösterir. Gece ve uyku saatinde nöbeti ittifak tutar; vardiyalı üyenin köyüne takviye gönderilir ([gece koruması](gece-korumasi.md)). **Besler:** tahtı (Patron: kralın güçlü bir ittifaka ihtiyacı vardır), savaşı. **Sınırlanır:** üye sayısıyla; takviye kendi köyünü boş bırakır. Irklar arası ittifak açık sorudur (soru 22). **Kimlik:** tek oyuncu güç değildir (ilke 11); güç, başkalarının isteyerek verdiğinden gelir.

### 2.9 Taht ve çağ sıralaması

Patron'un kararı (P8): **taht yavaş yavaş gelir.** Oyun büyüdükçe kabileler büyür, krallıklar doğar. Her çağın en iyileri sıralanır; ölçüt çağa göre değişir: önce güç, sonra bilim, kültür vb. KAON-0006 kararı da geçerlidir: kralı şimdilik halkın desteği belirler ("bunu değiştirebiliriz"); güçlü bir ittifaka da ihtiyacı vardır; süre sınırı yoktur. **Açık kalan (Patron'a):** çağ sıralamasının birincisi kral mı olur, yoksa kralı destek mi belirler (S-A); çağ ne zaman başlar ve biter, sıralamada oyuncu mu kabile mi yer alır (S-B). Bu iki soru yanıtlanana dek önceki önerimiz (destek sıralaması) yalnızca öneridir, karar sayılmaz. **Öneri (destek mekaniği, Patron'un P8'i ile ilişkisi S-A'ya bağlı):** ırktaki her oyuncu desteğini bir adaya verir, istediği an geri alır; ikinci hesapla destek toplamayı, desteği ancak ünü 50'yi geçmiş, 7 gündür oynayan verebilir kuralı kapatır (varsayım). Taht söz ve saygınlık verir, savaş ya da üretim üstünlüğü vermez (soru 30, önerimiz). **Besler:** ittifakı, kadimlerle ilişkiyi. **Sınırlanır:** desteğin kendisiyle. **Kimlik:** en güçlü değil, en çok güvenilen kral olur. Çağ ölçütleri, sıralama ve kabileden krallığa geçiş: [un-ve-cag.md](un-ve-cag.md).

### 2.10 İzleyen yapay zekâ

Tarif "sistemi izleyen bir yapay zekâ" diyor; üç okuma vardı:

| Yorum | Ne yapar | Artısı | Eksisi |
| --- | --- | --- | --- |
| A. Anlatıcı | Dünyayı ve köy defterini izler, oyuncunun geçmişinden söz ve olay kurar | Tebessüm ilkesine en yakın | Çalışırken metin üreten yapay zekâ önermiyorduk ([kurgu](kurgu.md#yüzüncü-gün)) |
| B. Denge ve hile gözcüsü | Bot, ikinci hesap ve gece ihlalini arar, sayıları izler | Adilliği korur | Oyunun içinde değil; oyuncu onu görmez |
| C. Dünyada yaşayan güç | Kadimler: kendi ülkesi, gece kuralı, güçlüye baskı, bazen ödül | Patron'un kararlarıyla zaten tanımlı | En ağır tasarım işi |

**Patron'un kararı (P5):** Kadimler. İlk sürüm kural tabanlıdır; oyun oturduktan sonra yerel dil modeline evrilecek ve mimari buna kapı bırakacak. **Öneri olarak kalan:** sesi anlatıcı olsun; hile gözcüsü oyunda karakter değil, yönetim aracı olsun (Patron söylemedi). Kadimler yalnızca herkesin görebildiğini görür: harita, sıralama, varan ordular, gece kuralının ihlali. Oyuncunun sırasına ve deposuna bakmaz. Gücü, en iyi oyuncunun ulaşılmış en yüksek gücüne göre hızlanır ([gerilimler](gerilimler-sonuc.md)); baskısı güçlüye ağırdır, geridekini cezalandırmaz. Gündüz yapılan yağma kadimleri etkilemez (P2); sık yağmalayanın kadimlerin gözüne girmesi önerisi bu yüzden düştü. **Örnek:** En güçlü köyün ordusu 1000, kadimlerin bu haftaki gücü 900. Ona en çok 900'lük iş ya da baskı yöneltir; 50 gücündeki yeni oyuncuya yalnızca küçük bir sınav gönderir. **Besler:** gece kuralını, tahtla ilişkiyi, sürprizleri. **Sınırlar:** kartopunu; öne geçenin hızını keser. **Kimlik:** kadimler şaşırmak ister ([kurgu](kurgu.md#kadimler-ne-ister)); tuhaf bir iş getiren köyü ödüllendirir.

### Dinamiklerin birbirini etkilemesi

| Dinamik | Besler | Sınırlanır |
| --- | --- | --- |
| Akan üretim | Bütün sıralar, ticaret | Nüfus, depo, sofra, gece hırsızlığı |
| Üretim sırası | Savaş, bilim, kültür | Akan üretim (işçi çeker) |
| Saldırı sırası | Savaş, ticaret, takviye | Gece kuralı, azık; yoldaki asker üretmez |
| Bilim ve ekipman | Üretim, savaş (seviye ve dağıtım), kültür | Usta zamanı |
| Kültür | Küçük ün, yeni köy, ticaret | Üretim ve asker payı |
| Savaş ve yağma | İttifak, ticaret | Asker bedeli, gece, moral ve onur kaybı |
| Ticaret | Her şey, ün | Yol süresi, kuşatma, oran sınırı |
| İttifak | Taht, savunma | Üye sayısı |
| Taht ve çağ sıralaması | İttifak, kadim ilişkisi | Halkın desteği (S-A'ya bağlı) |
| Kadimler | Gece kuralı, sürpriz | Herkesin görebildiği bilgi |

Kısaca: **köylü → üretim → sıralar → asker, bilgi, ün → savaş, ticaret, ittifak → sıralama, taht**; kadimler bu zincirin en uzayan ucunu kısar. Zincirin KAON-0027 ile eklenen halkaları (ekipman seviyesi, ün kaynağı, çağ) ayrı belgelerdedir.

### En az giren oyuncunun haftası (ön denetim)

| Oyuncu | Savunma | Üretim | Ticaret | Sefer |
| --- | --- | --- | --- | --- |
| Gece girmeyen çalışan (sabah, akşam) | Gece kuralı korur; yağma gece hiç yapılamaz (P2) | Depo geceyi taşır | Teklif kervanla akar | Akşam gönderir, sabah sonucu okur |
| Vardiyalı, gündüz uyuyan | Uyku saati önerisine bağlı (soru 47); P2 köyün savunması olmasını ister | Depo taşır | Taşır | Taşır |
| Yalnızca hafta sonu giren | Gündüz yağmaya açık; köyün savunması girmeden de çalışmalı (P2); ittifak takviyesi gerekir | **Güvence tutmuyor:** depo ve sıra bir günü taşır, beş günü taşımaz; önceden emir (P3) bunu uzatır, kuralı [yagma-ve-onceden-emir.md](yagma-ve-onceden-emir.md)'de | Beklemede kalır | Yok |

Hafta sonu oyuncusu geri kalır, yitirmez. P1'in %85 sözü yalnızca iki kısa giriş yapana verilmiştir; hafta sonu oyuncusu bunun dışındadır ve bu belge bunu kapatmaz (26. soru).
