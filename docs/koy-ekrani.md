# Köy ekranı ve halk seçimi: metinle taslak

Direktif: KAON-0022. Durum: **öneri, Patron onaylamadı.** Kural [akan-zaman.md](akan-zaman.md) belgesindedir (halklar 5., hedefler 7. bölüm). Akan zaman prototipinde [koy-akisi.md](koy-akisi.md) belgesindeki Köy taslağının yerini bu belge alır. Sözler yer tutucudur, nihai metin `game-design-narrative` uzmanınındır. Görünüşü `game-development-visual` çizer.

## Özet

- İki ekran var: **Halk seçimi** (bir kez açılır) ve **Köy**. Köyde bina paneli açılır. Plan ayrı bir ekranda yazılmaz; her iş, kendi binasının panelinden verilir.
- Köy üç kattan oluşur: üstte kaynak şeridi, onun altında sonraki hedef, ortada SVG sahne. Panel, dar ekranda alttan açılır, geniş ekranda sağda durur.
- `Akis.tsx` içindeki "Yapılar" ve "İşler" bölümleri panele taşınır. Yalnızca iki an duyurulur: depo doldu ve yapım bitti; saniyede değişen sayılar duyurulmaz.

## 1. Akış: ilk on dakika (tahmin, ölçülmedi)

**Hedef:** Halkını seçmek, köyün akışını görmek, beş hedefi yürümek. **Tetikleyen an:** Köyü olmayan oyuncu prototipi açar.

| # | Ekran | Gördüğü | Yaptığı | Süre |
| --- | --- | --- | --- | --- |
| 1 | Halk seçimi | İki kart, farkları | Okur, seçer, onaylar | 1 dk |
| 2 | Köy | Akan sayılar, "Sonraki hedef 1/5: Demirhane'yi kur" | Hedefteki [Göster] ile panele gider, kurar, yapıcı verir | 2 dk |
| 3 | Köy | Kalan süre binanın üstünde, sonra "yapım bitti" | Saraçhane ve Depo 2 hedeflerini aynı yoldan yapar | 3 dk |
| 4 | Köy | Tezgâh panelinde parça listesi | Kılıç, zırh ve ayakkabı yazar, birliği kurar | 2 dk |
| 5 | Köy | Ev bitti, nüfus 12/15, ilk yeni kişi geliyor | Bekler, ya da hızı artırır | 1-2 dk |

- **Toplam:** 1x'te 9-10 dk, 2x'te 5-6 dk (kural belgesindeki 7-8 dk'ya seçim ve okuma eklendi). **Bittiği nokta:** Hedef kutusunda "Beş hedef tamam. Köy senin, dilediğin gibi sür." **Ters giden:** Depo dolar, iş durur (4. bölüm). Odun yetmez, yapı listede bekler. Yapıcı 0'dır, yapı ilerlemez. Bağlantı kopar.

## 2. Halk seçimi

**Cevapladığı soru:** Hangi halkla başlayayım, neyi değiştirir? Geniş ekranda iki kart yan yana, dar ekranda alt alta durur. Kartların sırası ve büyüklüğü aynıdır; hiçbiri önerilmiş gibi gösterilmez.

```text
Halkını seç
[ Düğümlüler önizlemesi (SVG) ]
Sağlama bağlar, elindekini korur.
Depo ve Ambar 1,5 kat: başta 45 (30 yerine).
Seyrek girip stok biriktirene uygun.
[Düğümlülerle başla]
[ Yamalılar önizlemesi (SVG) ]
Eldekinden fazlasını çıkarır.
Tarla kişi başına günde 5 yiyecek (4 yerine).
Sık plan kurana uygun.
[Yamalılarla başla]
```

- **Önizleme:** Köyün küçük bir köşesi, bir ev ve iki kişi. Fark biçimde, desende ve çatıda görünür, yalnızca renkte değil. Resmin metin karşılığı bir cümledir: "Düğümlü evleri: düğümlü ip çatılar".
- **Onay:** Seçince kart yerinde onaya döner: "Halk sonradan değişmez. Değiştirmek için köy baştan kurulur. [Başla] [Geri]". Sitem ya da korkutma yoktur. Odak [Başla] düğmesine geçer. **Durumlar:** Yükleniyor sırasında kartlar durur, düğmeler kapalıdır. Hata olursa var olan hata kutusu ve [Yeniden dene] çıkar, seçim kaybolmaz.

## 3. Köy

**Cevapladığı soru:** Köyüm şimdi ne yapıyor, sırada ne var? Öncelik sırası şöyledir: kaynaklar, sonraki hedef, sahne, panel.

**Kaynak şeridi** üste yapışır. Her kaynak "Odun 26/30" biçimindedir, altında "günde +18" yazar. Yiyeceğin satırı üretimden sofrayı düşer. Sayı saniyede bir akar, ama ekran okuyucuya duyurulmaz. Dolu olunca sayının yanında simge ve "dolu" yazısı birlikte çıkar, hız satırının yerine "duruyor" yazar. Dar ekranda (320 piksel) şerit 2x2 dizilir. Hız denetimi (Duraklat, 1x, 2x, 3x, 5x) şeridin altındaki "Deneme" etiketli satırdadır. Seçili hız `aria-pressed` ile ve düğmenin yazısıyla belli olur. Duraklatınca şeritte "Duraklatıldı" yazar.

**Sonraki hedef** kutusu tek satırdır: "Sonraki hedef 2/5: Saraçhane'yi kur. [Göster]". [Göster] ilgili binanın panelini açar. Hedef sıra dışında yapılmışsa atlanır. Ödül, geri sayım ya da aciliyet yoktur. Tamamlanınca kutu kısa bir süre "tamam" işaretini gösterir, sonra sıradaki hedefe geçer.

**Sahne (SVG).** Yuvalar sabittir; dar ekranda sahne aynı düzeni küçülterek gösterir.

- **İş yerleri ve binalar:** Tarla, Orman, Ocak ve Ağıl başından beri vardır. Depo ve Ambar seviye 1'de başlar. Demirhane ve Saraçhane yuvası, kurulana dek kesik çizgili ve "kurulabilir" yazılıdır. Evler sıra sıra dizilir; en sonda bir boş Ev yuvası durur.
- **İşçiler:** Kişiler işlerinin yanında durur. Beşten çoğuysa beş figür ve "×7" yazısı görünür. Kendiliğinden tarlaya geçen yapıcı ve usta tarlada görünür. **Yapım sürerken:** Binanın üstünde yazıyla kalan süre ("45 sn") ve bir çubuk durur. Süre gerçek saniyedir: oyun saniyesi hıza bölünür. Varsayım: oyuncu gerçek saniyeyi bekler. Yapıcı yoksa "yapıcı yok, bekliyor", odun yoksa "odun bekliyor" yazar.
- **Her yuvanın adı:** "Depo, seviye 1, büyütülüyor, 45 saniye kaldı" ya da "Orman, 2 kişi, duruyor: odun deposu dolu". Bu ad duyurulmaz; odaklanınca okunur.

**Durumlar.** Yükleniyorken yuvaların çizgileri görünür, sayı yerine "yükleniyor" yazar; eski sayı yeniymiş gibi gösterilmez. Bağlantı koparsa sahne son bilinen hâlde donar ve şeritte "Bağlantı yok, sayılar duruyor. [Yeniden dene]" yazar. Hamle bekliyorsa, var olan yeniden deneme yolu kullanılır.

## 4. Bina paneli

**Cevapladığı soru:** Bu bina ne yapıyor, ne yapabilirim? Başlıkta ad ve seviye yazar. Altında ne ürettiği, şimdiki durumu ve asıl eylem gelir. Dar ekranda panel alttan açılır ve en çok ekranın yüzde 60'ını kaplar. Seçili bina görünür kalır. Esc ya da [Kapat] paneli kapatır, odak açan binaya döner.

| Yuva | İçerik | Eylem |
| --- | --- | --- |
| Orman, Ocak, Ağıl | "Kişi başına günde 3 odun. 2 kişi: günde +6." | Kişi [−] [+]. Bu, eski geçici satırın yeridir |
| Tarla | "Kalan herkes burada: 5 kişi, günde +20, sofra −12." | Düğme yok, kalan herkes tarladadır |
| Depo, Ambar | Kapasite şimdi ve sonraki seviyede (Düğümlü sütunu ayrı) | [2. seviyeye büyüt]: 15 odun, 3 emek, 4 yapıcıyla 45 sn |
| Demirhane, Saraçhane | Kurulmadıysa bedel ve süre. Kurulduysa ustalar ve parça listesi | [Kur] ya da usta [−] [+], [+ Kılıç] gibi |
| Ev | Nüfus ve yer, gelen kişinin sayacı ("1 kişi geliyor") | [Yeni ev kur]: 16 odun, 8 emek |

- **Yapı sırası:** Her bina panelinin altında aynı parça durur: "Yapıcı 4 [−] [+]. Sıra: 1. Depo 2, 45 sn kaldı. 2. Ev, bekliyor." Aynı anda tek yapı kurulur; [Kur] düğmesi binayı sıraya ekler.
- **Ret nedeni:** Düğmenin altında yazıyla durur ve ne yapılabileceğini söyler: "Zaten sırada." (YAPI_TEKRAR), "En üst seviye." (SEVIYE_SON), "15 odun ister, 9 var. Sıraya girer, odun yetince başlar.", "Yapıcı yok: [+] ile kişi ver." Odun eksikken düğme kapanmaz, çünkü kurala göre yapı listede bekler.
- **Varsayım:** Tezgâh ustaları, parça listesi ve birlik kurma akış sunucusunda vardır; `Akis.tsx` bugün yalnızca dört işi gösteriyor. Bu uçlar yoksa 4. hedef bu ekrandan yapılamaz. Birlik, koy-akisi.md'deki birlik panelinde kurulur; o panel sahnedeki meydandan açılır.

## 5. Bildirim anları

Bildirimler yalnızca sayfa içindedir; push ya da e-posta gönderilmez. `aria-live="polite"` alanı yalnızca şu iki anı okur:

- **Depo doldu:** "Odun deposu doldu, Orman duruyor. Depoyu büyütebilir ya da kişileri başka işe verebilirsin." Kaynak bir kez dolunca bir kez duyurulur. Görünen sayı kapasitenin altına inmeden yeniden duyurulmaz. **Yapım bitti:** "Depo 2. seviye oldu, kapasite 50." ya da "Ev bitti, yer 15."

Aynı yazı şeridin altında 6 saniye görünür, sonra ilgili binanın adında kalır. Hedef geçişi duyurulmaz, yalnızca görünür. Oyuncunun kendi hamlesine dönen hata, var olan `role="alert"` kutusunda kalır.

## 6. Herkes için okunur (WCAG 2.2 AA)

- **Klavye:** Sahne tek Tab durağıdır. Yön tuşları yuvalar arasında okuma sırasıyla gezer (roving tabindex). Enter ya da boşluk paneli açar. Odak, en az 3:1 karşıtlıkta çerçeveyle görünür, panel odağı örtmez.
- **Renk:** "dolu", "duruyor", "kurulabilir" ve kalan süre hep yazıdır. Halk farkı biçimle de görünür. Metin karşıtlığı en az 4,5:1, simge ve çizgilerinki en az 3:1'dir.
- **Dokunma:** Yuvalar ve [−] [+] düğmeleri 320 piksel genişlikte de en az 44x44 piksel olur. Sürükleme ve basılı tutma yoktur. **Ekran okuyucu:** Kaynak şeridi, satır başlıklı gerçek bir tablo olarak okunur. SVG sahnede her yuva bir düğmedir ve adı yukarıdaki gibi tamdır. Süs çizimleri `aria-hidden` olur. **Yavaş bağlantı:** SVG sayfanın içindedir, ayrı resim indirilmez. Sayılar sahneden önce gelir. `prefers-reduced-motion` açıksa figürler kımıldamaz, sayılar yine akar.
