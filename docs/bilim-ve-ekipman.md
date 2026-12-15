# Bilim ve ekipman

Direktif: KAON-0027, P6. Durum: **taslak**, Patron'un onayını bekliyor. Bütün sayılar varsayımdır.

## Özet

- Patron'un kararı: ana dal ve köye özgü kıvılcımlar kalır. Ayrıca yay ipi, yay gövdesi ve ok başı ayrı ayrı bulunur, araştırılır ve üretilir. Aynı sayıdaki orduda ekipmanın seviyesi ve dağıtımı sonucu değiştirir.
- Öneri: her parçanın **türü** (bulunur) tavanı, **seviyesi** (araştırılır) gücü belirler. Yay, gövde ile ipten zayıf olanı kadar iyidir; ok başı zırhı deler.
- Her parça tek bir satırı etkiler: gövde menzili, ip yağmurdaki dayanımı, ok başı delmeyi. Etkiler toplanır, çarpılmaz.
- 40'a 40 okçu, aynı emek: menzile yatıran kuru havada kazanır (22'ye 16 kayıp), delmeye yatıran yağmurda kazanır (18'e 10).
- Aynı parçalar, iki dağıtım: yanlış eşlenen yaylarla 21'e 13 yenilen ordu, doğru eşleyip iyi yayları arkaya koyunca 15'e 27 kazanır.
- Yay sermayedir, ok sarftır. Ölen askerin yayı karşı tarafa geçer, yarısı kırıktır; onarılır, sökülüp yeniden eşlenir, satılır.
- Sorular: parça derinliği bütün silahlara mı (S3), ganimet her savaşta mı (S2): [oynanis-taslagi.md](oynanis-taslagi.md#patrona-sorular).

## Patron'un kararı

"Ana dal + köye özgü kıvılcımlar onaylı, ama detaylı. Alt kalemler de bilimle bulunur ve üretilir: yay ipi, ok başı, yay gövdesi ayrı ayrı bulunur, araştırılır, üretilir. Yayın kendisi de değerlidir. Aynı sayıdaki orduda strateji fark yaratır: ekipmanın üretim seviyesi ve orduya dağıtımı sonucu değiştirir."

Aşağıdaki her kural bu kararın ayrıntısıdır ve öneridir.

## Bul, araştır, üret

Her parçanın üç adımı vardır. Oyuncunun kararı her adımda başkadır.

| Adım | Ne olur | Nereden gelir | Oyuncunun kararı |
| --- | --- | --- | --- |
| Bulmak | Yeni bir **tür** öğrenilir (keten ip, sinir kiriş). Tür, seviyenin tavanını koyar | Ana dal (herkese açık), kıvılcım (köyün başına gelen), ganimet ya da ticaretle eline geçen yabancı parça | Hangi derdin peşine düşeceğim? |
| Araştırmak | Türün içinde **seviye** 1'den tavana çıkar | Usta ve zaman | Hangi parçaya yatıracağım? |
| Üretmek | Tezgâhta parça yapılır; bilinen en yüksek seviyede ya da daha aşağıda, daha ucuza | Usta, malzeme, zaman | Kaç tane, hangi seviyede? |

**Araştırma bedeli** (Varsayım): 1. seviye ana daldan gelir. Sonraki her seviye bir öncekinden 10 usta-saat fazla ister: 2. seviye 10, 3. seviye 20, 4. seviye 30, 5. seviye 40. Toplamı: 3. seviyeye 30, 4. seviyeye 60, 5. seviyeye 100 usta-saat.

**Yetişme:** Bir seviyeyi dünyada bilen köy arttıkça onu araştırmak kısalır, en çok yarıya iner (öneri). Geç katılan aynı yolu daha kısa yürür.

**Tavan:** Seviye 5'te durur. Bilim sonsuz dünyada türle büyür: yeni tür yeni bir özellik getirir (yağmura dayanan kiriş), daha büyük bir çarpan getirmez. Çeşit birikir, etki sınırlı kalır.

**Kıvılcım örneği:** Köyün okçuları yağmurda iki kez yenilirse bilim listesinde "Mumlu kiriş" belirir. Bu ip yağmurda gevşemez. Bir köyün yenilgisi o köye özgü bir bilgi doğurur; köyde görülen şey de değişir: yaycının önünde mum kazanı kaynar (ilke 12).

## Yay zinciri

| Parça | Tür örnekleri (tavan) | Üretim (Varsayım) | Hangi satırı etkiler? |
| --- | --- | --- | --- |
| Gövde | Ağaç gövde (3), katmanlı gövde (5) | Seviye başına 1 usta-saat; odun, boynuz, tutkal | **Menzil:** yay seviyesi 4 ve üstüyse uzun menzil |
| İp (kiriş) | Keten (3), sinir kiriş (5), mumlu kiriş (5, yağmurda düşmez) | Seviye başına 15 dakika; keten ya da sinir | **Dayanım:** yağmurda ip bir seviye düşer |
| Ok başı | Demir (3), delici uç (5) | Bir torba (bir savaşlık ok) seviye başına 30 dakika; demir | **Delme:** ok başı seviyesi eksi hedefin zırhı |

**Yay seviyesi = gövde ile ipten küçük olanı.** 5. seviye gövde 2. seviye iple 2. seviye yaydır. En zayıf halka kuralı, ip ile gövdeye dengeli yatırmayı ödüllendirir ve eşlemeyi bir karar yapar.

**Kurmak ve sökmek:** Yay, tezgâhta gövde ile ip birleşince doğan bir eşyadır; kurmak da sökmek de 15 dakika sürer. Sökülen ip kopmaz, yeniden kullanılır.

**Yay sermaye, ok sarftır:** Okçu her savaşa bir torba ok başıyla girer ve torba savaşta biter. Torbasız okçu atamaz. Yay savaştan sonra da durur.

## Okçu atış modeli

Bu model genel savaş kuralının yerine geçmez; açık alanda okçuya karşı okçu için elle hesaplanabilen bir örnektir (öneri). Her etki ayrı bir satırdır ve satırlar toplanır.

**Bir okçunun atış puanı = yay seviyesi + delme + öteki satırlar.**

| Satır | Kural |
| --- | --- |
| Yay | Gövde ile ipten küçük olanı (1-5) |
| Delme | Ok başı seviyesi eksi hedefin zırhı; eksiye düşmez. Okçunun zırhı 1'dir |
| Menzil | Yay seviyesi 4 ve üstüyse uzun menzildir. Karşı tarafta uzun yay yoksa uzun yaylar bir **uzak atış** yapar, karşılık gelmez |
| Hava | Yağmurda ip bir seviye düşer (mumlu kiriş hariç); bu yüzden yay da düşebilir |
| Yükselti | Surdaki okçuya +2 ve uzun menzil sayılır. Surun arkasındakinin zırhı +2 |
| Moral, deneyim, onur | [Yağma](yagma-ve-onceden-emir.md#kurallar) belgesinde |

**Savaşın akışı:**

1. Uzak atış: yalnızca uzun yaylar atar.
2. İki karşılıklı atış: iki taraf aynı anda atar, düşenler sonraki atışta atamaz.
3. Bir atışta düşen asker = o tarafın toplam atış puanı ÷ 20, aşağı yuvarlanır.
4. Önce ön bölük düşer; ön bölük bitince arka bölük. Arka bölükte yalnızca uzun yay atabilir.
5. Ayakta kalanların oranı yüksek olan alanı tutar.
6. Düşenlerin çoğu yaralıdır. Ölü sayısı açıkta düşenin üçte biri, evini savunanın dörtte biridir; ikisi de yukarı yuvarlanır.

Oyuncu sefer göndermeden önce kendi satırlarını, gördüğü kadarıyla karşı tarafın satırlarını ve yarının hava tahminini görür. Rapor aynı satırları sırayla yazar.

## Örnek 1: aynı emek, iki seviye seçimi

İki oyuncu yay bilimine aynı emeği verdi: 120 usta-saat.

- **A, delmeye yatırdı:** gövde 3, ip 3, ok başı 4. Bedel 30 + 30 + 60 = 120. Yay seviyesi 3 (kısa menzil), delme 4 − 1 = 3. Atış puanı 6.
- **B, menzile yatırdı:** gövde 4, ip 4, ok başı 1. Bedel 60 + 60 + 0 = 120. Yay seviyesi 4 (uzun menzil), delme 0. Atış puanı 4.

Her biri 40 okçuyla açık alanda karşılaşıyor.

**Kuru hava:**

| Atış | A atar | B atar | A kalan | B kalan |
| --- | --- | --- | --- | --- |
| Uzak | — | 40 × 4 = 160 → 8 | 32 | 40 |
| 1 | 32 × 6 = 192 → 9 | 40 × 4 = 160 → 8 | 24 | 31 |
| 2 | 24 × 6 = 144 → 7 | 31 × 4 = 124 → 6 | 18 | 24 |

B alanı tutar: A 22 asker, B 16 asker yitirir. Menzil, karşılıksız ilk atışla kazandırdı.

**Yağmur:** İp bir seviye düşer. A'nın yayı 2'ye iner, puanı 2 + 3 = 5 olur. B'nin yayı 3'e iner: uzun menzil gider, puanı 3 olur.

| Atış | A atar | B atar | A kalan | B kalan |
| --- | --- | --- | --- | --- |
| 1 | 40 × 5 = 200 → 10 | 40 × 3 = 120 → 6 | 34 | 30 |
| 2 | 34 × 5 = 170 → 8 | 30 × 3 = 90 → 4 | 30 | 22 |

A alanı tutar: A 10, B 18 asker yitirir. Zırhlı hedefe (zırh 3) karşı da A'nın delmesi 1 kalır, B'ninki 0 olur.

**Ayakta kalan iki strateji:** Menzil kuru havada açık alanda kazanır; delme yağmurda ve zırhlıya karşı kazanır. Yağmurda iki kez yenilen B'ye "Mumlu kiriş" kıvılcımı açılır; o da B'nin yağmurdaki açığını kapatır. A bu kez ok başını 5'e çıkarabilir ya da gövdesine yatırabilir. Tek bir en iyi seçim yoktur; hava tahminine bakıp seferi ertelemek de bir hamledir ([önceden emir](yagma-ve-onceden-emir.md#örnek-beş-adımlı-plan)).

## Örnek 2: aynı parçalar, iki dağıtım

C'nin elinde şunlar var: 20 gövde seviye 5, 20 gövde seviye 2, 20 ip seviye 5, 20 ip seviye 2, 40 torba seviye 3 ok başı. Bu parçalar tezgâhtan geldiği sırayla kuruldu. İlk gövde 5'ler, ip 5 araştırılmadan önce bitti ve eski iplerle kuruldu.

- **C1, geldiği gibi:** Her gövde 5 bir ip 2 ile, her gövde 2 bir ip 5 ile kurulu. 40 yayın hepsi seviye 2; puan 2 + 2 = 4.
- **C2, söküp eşleyerek:** 40 yay 10 usta-saatte sökülüp yeniden kurulur. 20 yay seviye 5 (uzun, puan 5 + 2 = 7) arka bölüğe, 20 yay seviye 2 (puan 4) ön bölüğe gider.

Karşıda Örnek 1'deki A var: 40 okçu, puan 6, kısa menzil.

**C1, A'ya karşı:**

| Atış | C1 atar | A atar | C1 kalan | A kalan |
| --- | --- | --- | --- | --- |
| 1 | 40 × 4 = 160 → 8 | 40 × 6 = 240 → 12 | 28 | 32 |
| 2 | 28 × 4 = 112 → 5 | 32 × 6 = 192 → 9 | 19 | 27 |

C1 yenilir: 21 kayba karşılık A 13 asker yitirir.

**C2, A'ya karşı:**

| Atış | C2 atar (arka + ön) | A atar | C2 kalan (arka / ön) | A kalan |
| --- | --- | --- | --- | --- |
| Uzak | 20 × 7 = 140 → 7 | — | 20 / 20 | 33 |
| 1 | 140 + 20 × 4 = 220 → 11 | 33 × 6 = 198 → 9 | 20 / 11 | 22 |
| 2 | 140 + 11 × 4 = 184 → 9 | 22 × 6 = 132 → 6 | 20 / 5 | 13 |

C2 kazanır: 15 kayba (hepsi önde) karşılık A 27 asker yitirir. Parçalar aynı, asker sayısı aynı; değişen yalnızca eşleme ve yerleşimdir.

**Yerleşimin ikinci bedeli:** İyi yaylar önde dursaydı sonuç yine C2'nin lehine olurdu (A 25 kayıp), ama düşen 15 asker seviye 5 yaylılar olurdu. Ölen 5 askerin seviye 5 yayı A'ya geçerdi. Yerleşim, savaşın sonucunu da hangi yayın kaybedilme tehlikesine girdiğini de belirler.

## Yayın kendisi neden değerli?

| Değer | Kural (öneri) |
| --- | --- |
| Ganimet | Ölen askerin yayı ve zırhı karşı tarafa geçer (yağmada Patron'un kararı; her savaşa genişletmek S2). Yarısı sağlamdır, yarısı kırıktır |
| Onarım | Kırık yayın gövdesi çatlamıştır. Onarmak, o seviyede gövde üretmenin yarısı kadar sürer ve o seviyeyi bilmeyi gerektirmez |
| Bilmeden kullanmak | Ele geçen seviye 4 yay, sahibine seviye 4 yay verir; üretmek için yine araştırmak gerekir. Yabancı türse "bulunur" adımını tamamlar |
| Yeniden dağıtım | Sökülür, ipi ve gövdesi başka yaylara takılır (Örnek 2) |
| Ticaret | Yay, parça ve torba pazarda satılır. Bir köy kiriş, öteki gövde ustası olabilir. Ekipman ticareti en çok ün getiren ticarettir ([ün](un-ve-cag.md#ün-nereden-gelir)) |
| Köyün izi | Her yay, yapıldığı köyün işaretini taşır. Raporda "Dere Boyu yayı" diye geçer; tebessüm burada saklıdır |

**Bedeller** (Varsayım, 1 usta-saat ≈ 15 mal): Seviye 3 yay 4 usta-saat ve 40 mal malzeme ister, yani yaklaşık 100 mal. Bir okçunun yitirilmesi yay, zırh, eğitim, yiyecek ve kaybedilen köylüyle birlikte yaklaşık 285 mal tutar. Bu sayı [yağma](yagma-ve-onceden-emir.md#örnek-savunmalı-köye-yağma) hesabında kullanılır.

## Kötüye kullanım ve önlem

| Yol | Önlem |
| --- | --- |
| Kartopu: iyi ekipman kazanır, ganimetle daha da güçlenir | Ganimet yalnızca ölüden gelir, ölü az, yarısı kırıktır; seviye 5'te tavan; yetişme kuralı; kadimlerin baskısı güçlüyedir |
| İkinci hesaptan yay aktarmak (bilerek askerini öldürtmek) | Yarısı kırık gelir, ölen asker nüfustur; pazardan almaktan pahalıdır |
| Tek bir en iyi seviye seti | Örnek 1: hava ve zırh sonucu çevirir; kıvılcım açığı kapatır, yeni açık doğar |
| Bot ya da sürekli giren, parça eşlemesini daha iyi yapar | Eşleme oyuncunun önceden kurduğu bir plan adımıdır ("biten gövdeyi en iyi iple kur"); ekran israfı gösterir: "Gövde 5, ip 2: yay 2" |

## Sınama özeti

Tam tablo: [oynanis-taslagi.md](oynanis-taslagi.md#sınama). Geçti: 1, 3, 6-8, 12. **En zayıf ilke 2'dir (süre):** Üç parça, üç adım ve eşleme, akşam girişine iş ekler. Bunu varsayılan eşleme ve plan adımı taşır (tahmin: günde 2-5 dakika), ama prototipte ölçülmedi. Savaşı çıkarınca ekipmanın değeri yarıya iner; ticaret, örenler ve bilim çağı ayakta kalır.
