# Yağma ve önceden emir

Direktif: KAON-0027, P2 ve P3. Durum: **taslak**, Patron'un onayını bekliyor. Bütün sayılar varsayımdır.

## Özet

- Yağma (Patron): gündüz olur, gece olmaz; köyün savunması vardır; gündüz yağması kadimleri etkilemez; ekipman pahalıdır; ölenin eşyası karşı tarafa geçer; yağmacının morali düşer, deneyimi ve onuru azalır.
- Öneri: Her köyün ölmeyen bir bekçisi ve ilk düzey suru vardır. Çukur malın bir kısmını saklar. Aynı köye art arda yapılan yağma daha az verir.
- Örnek: 30 okçu, 10 okçulu ve surlu bir köye yağmaya gidiyor. Mal alıyor ama kaybı kazancından büyük (yaklaşık −610 mal). Askersiz köyde kâr ediyor (+255), ama morali ve onuru düşüyor.
- Önceden emir (Patron): 3-5 hamle sonrası planlanır, tasarımın merkezindedir. Öneri: en çok 5 adımlı **plan**. Her adımda tetik, koşul ve "değilse" vardır.
- Örnek: üretimden savaşa, ganimetten pazara uzanan beş adımlı plan iki girişle kurulur; düz kuyrukta aynı iş beş ayrı ve saati belli girişi gerektirirdi.
- Sunucu her adımı zamanlı bir olay olarak sırayla çözer. Koşullar ya zamana çevrilir ya da başka bir olayın anında denetlenir; sürekli yoklama yoktur.
- Sorular S1, S4: [oynanis-taslagi.md](oynanis-taslagi.md#patrona-sorular).

## Yağma (P2)

### Patron'un kararı

"Gündüz evet, gece hayır. Köyün savunması olmalı. Gündüz yapılan yağma kadimleri etkilemez. Yağma kolay olmamalı: savaşçı eşyaları pahalı. Yağmada ölen askerin eşyaları karşı tarafa ganimet kalır. Yağma onursuz hamledir: saldıranın ordusunun morali düşer; askerler deneyim ve onur kaybeder."

### Kurallar

Oyuncunun kararı: Kime, kaç askerle, hangi ekipmanla, ne zaman yağmaya gideceğim; ya da hiç gitmeyecek miyim?

| Konu | Kural | Dayanak |
| --- | --- | --- |
| Saat | Yağma yalnızca gündüz varır. Varışı geceye düşen yağma emri gün doğumuna kadar bekler, ordu konaklar. Gece-kuralındaki bedelli gece saldırısı yağmaya açık değildir | Karar; "bekler" okuması öneri (S1) |
| Kadimler | Gündüz yağması kadim defterine yazılmaz, kadimlerin baskısını da değiştirmez | Karar |
| Köyün savunması | Her köyün ölmeyen, ganimet bırakmayan bir **bekçisi** vardır: her atışa 20 puan ekler ve surda sayılır. Surun ilk düzeyi bedavadır ve yıkılmaz | Karar; biçimi öneri |
| Çukur | Malın bir kısmı gizli ambardadır, yağmalanmaz. Örnek: depo 1500, çukur 600 | Öneri |
| Taşıma | Ayakta kalan her asker 20 mal taşır | Öneri |
| Depoya girmek | Atışlar bitince saldıranın sayısı savunanın en az iki katıysa depoya girer; değilse eli boş döner | Öneri |
| Art arda | 24 saat içinde aynı köye ikinci yağma yarısını, üçüncüsü dörtte birini alır | Öneri ([gece kuralı](gece-kurali.md#gündüz-işte-olanın-şehri)) |
| Ganimet | Ölen askerin yayı ve zırhı karşı tarafa geçer, iki yönde de. Yarısı kırıktır ([yay](bilim-ve-ekipman.md#yayın-kendisi-neden-değerli)) | Karar; "yarısı kırık" öneri |
| Kalıcı emirler | Savunan önceden "malı sakla", "beklenenden güçlüyse çek, değilse diren" der ([gece kuralı](gece-kurali.md#gündüz-işte-olanın-şehri)). Çekilen asker savaşmaz, ölmez, ganimet bırakmaz | Önceki öneri |

**Onursuzluğun bedeli.** Yağmaya katılan her bölük, kazansa da kaybetse de bu bedeli öder (öneri):

| Değer | Yağmada | Neyi değiştirir? | Nasıl geri gelir? |
| --- | --- | --- | --- |
| Moral (0-100) | −20 | 60-79 arası atış puanı −1, 50-59 arası −2. 50'nin altındaki bölük yağmaya çıkmaz: "Biz eşkıya mıyız?" | Evde günde +5 |
| Deneyim | −10 | Her 30 puan bir kademedir ve atışa +1 ekler (en çok +2) | Savunma ve meydan savaşı +10 |
| Onur (0-100, başlangıç 50) | −10 | Onuru 30'un altındaki bölük, kaybı %25'e varınca dağılır; onurlu bölük %50'ye kadar dayanır | Savunma zaferi, müttefik savunmak, ören ve dünya olayı: +5 |

Moral 100 olan bir bölük üç yağmadan sonra 40'a düşer (100 → 80 → 60 → 40) ve iki gün dinlenmeden yeniden çıkamaz. Yağmayı alışkanlık olmaktan çıkaran budur. Onur, ordunun yağmadan sonra da kalan izidir: gerçek bir savaşta onursuz bölük erken dağılır.

### Örnek: savunmalı köye yağma

Atış modeli: [bilim-ve-ekipman.md](bilim-ve-ekipman.md#okçu-atış-modeli).

- **Saldıran (S):** 30 okçu, yay 3, ok başı 3, moral 100, onur 50, deneyim 20. Surun ardındaki hedefin zırhı 1 + 2 = 3, bu yüzden delmesi 0. Atış puanı 3, kısa menzil.
- **Savunan (V):** 10 okçu surda, yay 3, ok başı 3. Atış puanı 3 + delme 2 + yükselti 2 = 7, uzun menzil sayılır. Bekçi +20. Depo 1500, çukur 600.

| Atış | V atar | S atar | V kalan | S kalan |
| --- | --- | --- | --- | --- |
| Uzak | 10 × 7 + 20 = 90 → 4 | — | 10 | 26 |
| 1 | 90 → 4 | 26 × 3 = 78 → 3 | 7 | 22 |
| 2 | 7 × 7 + 20 = 69 → 3 | 22 × 3 = 66 → 3 | 4 | 19 |

S'de 19 asker kaldı, bu V'nin 2 katından fazla; S depoya girer.

| | Saldıran | Savunan |
| --- | --- | --- |
| Düşen | 11 (4 ölü, 7 yaralı) | 6 (2 ölü, 4 yaralı) |
| Mal | +380 (19 × 20; açıkta 900 vardı) | −380 |
| Ganimet | V'nin 2 ölüsünden 2 yay (1 sağlam, 1 kırık) | S'nin 4 ölüsünden 4 yay, 4 zırh (yarısı kırık) |
| Ordu | Moral 80, onur 40, deneyim 10 | Savunma zaferi sayılmaz, depo düştü |
| Kadim | Etki yok | Etki yok |

**Hesap** (bir okçunun bedeli ≈ 285 mal, [bilim-ve-ekipman](bilim-ve-ekipman.md#yayın-kendisi-neden-değerli)): S'nin kazancı 380 mal ve yaklaşık 150 mallık yay, toplam 530. Kaybı 4 ölü × 285 = 1140. Net yaklaşık −610; yedi yaralısı da günlerce iş göremez. V 380 mal ve 2 asker yitirir, ama 4 yay ve 4 zırh kazanır.

### Örnek: askersiz köye yağma

Aynı S, yalnızca bekçisi olan köye gidiyor. Bekçi surda uzun menzil sayılır ve her atışta 20 puan atar: uzak atış ve iki atışta 1'er asker. S 3 asker yitirir (1 ölü), 27 askeri 540 mal taşır. Net yaklaşık +255, ama moral 80'e, onur 40'a düşer. İkinci gidişte aynı köy 270 verir. Yağma, savunmasız köyde bile küçük bir kazançtır; asıl bedel ordunun niteliğidir.

**Ayakta kalan stratejiler:** Yağmacı hızlı mal toplar ama ordusu erir ve onursuzlaşır. Kurucu mal üretir ve ticaret yapar, ünü onundur ([ün](un-ve-cag.md#ün-nereden-gelir)). Savunmacı ganimetle yay toplar. Üçü de büyüyebilir.

### Kötüye kullanım ve önlem

| Yol | Önlem |
| --- | --- |
| Zayıf komşuyu her gün soymak (çiftlik) | Art arda azalma, moral eşiği, çukur, bekçi; yağma güç puanı ve ün getirmez ([çağ](un-ve-cag.md#çağlar-ve-ölçütleri)) |
| İkinci hesabı yağmalayarak mal aktarmak | Taşıma ve azalma sınırı; her yağma moral ve onur yakar. Pazardan pahalıdır |
| Şafakta vurmak (yazın 05.15) | Gündüz sayılır; kalıcı emirler ve çukur korur. Ek tampon S1'e bağlı |
| Yağmayı "sefer" diye adlandırıp onur bedelinden kaçmak | Bedel emrin adına değil, sonucuna bağlıdır: depodan mal alan her saldırı yağmadır |

## Önceden emir (P3)

### Patron'un kararı

"Evet. Amaç strateji kurdurmak. Düz kuyruklu, sürekli emir verdiren monotonluktan kaçınılır; oyun 3-5 hamle sonrasının planlanmasını destekler. Prototipten sonraya bırakılmaz, tasarımın merkezindedir."

### Plan nasıl kurulur?

Oyuncunun kararı: Önümüzdeki günlerde ne olursa ne yapacağım?

Bir **plan** en çok 5 adımdır. Her köyde aynı anda en çok 3 plan yürür (öneri). Her adımın dört parçası vardır:

| Parça | Seçenekler |
| --- | --- |
| Tetik (ne zaman bakılır?) | Saat X; gün doğunca; önceki adım bitince; bir olay olunca: üretim bitti, ordu vardı, ordu döndü, kervan vardı, saldırı geldi, müttefik buluşmaya geldi |
| Koşul (bakınca ne aranır?) | Depo N'yi geçti mi; bugün hava yağmur mu; hedefte görülen güç beklenenden az mı; bölüğün morali 50'den yüksek mi; müttefik geldi mi |
| Eylem | Üret, kur, sök, dağıt, eğit, gönder (sefer, yağma, takviye, kervan), sat, al, bekle, dön |
| Değilse | Atla; en çok N kez bekle ve yeniden bak; k. adıma git; planı bitir. Her bekleyişin süresi sınırlıdır |

**Görünür bilgi:** Koşul yalnızca oyuncunun o anda görebileceğine bakar. "Beklenenden güçlüyse dön" sayı söylemez ([gece kuralı](gece-kurali.md#varış-kuralı)).

**Kabile planı:** Bir adım "buluşma" olabilir: iki oyuncunun planı aynı yeri ve en geç saati gösterir. İkisi de gelince ikisi de sonraki adıma geçer; biri gelmezse süre dolunca öteki "değilse" yoluna döner.

### Örnek: beş adımlı plan

Aralık; gün 08.20'de doğar, 16.40'ta batar. Oyuncu pazartesi 20.30'da 6 dakikada şu planı kurar. Hedefi bir kadim örenidir ([ün](un-ve-cag.md#köy-dışına-çeken-hedefler)), 6 saat uzakta.

1. **Yaycı 10 gövde 4'ü bitirince,** onları ip 4 ile kur.
2. **Kurulunca,** yeni 10 yayı uzak bölüğe ver; bölüğün eski yay 2'lerini köy bekçilerine dağıt.
3. **Gün doğunca, hava yağmur değilse,** uzak bölük örene yürüsün. Yağmursa bir gün bekle (en çok 2 kez); sonra planı bitir.
4. **Örene varınca,** bekçilerin görülen gücü 150'den azsa saldır. Değilse konakla ve kabileden bir müttefikin bölüğünü bekle, en çok 6 saat. Gelirse birlikte saldır, gelmezse dön.
5. **Eve dönünce,** ganimet yaylarından sağlamları en az 120 maldan pazara koy; kırıkları onarıma sıraya al.

Sunucuda olanlar:

| Zaman | Olay | Koşul | Sonuç |
| --- | --- | --- | --- |
| Salı 03.10 | Gövdeler bitti | — | 10 yay kuruldu (gece üretim akar) |
| Salı 03.25 | Kurma bitti | — | Dağıtım yapıldı |
| Salı 08.20 | Gün doğdu | Yağmur | 1. bekleyiş |
| Çarşamba 08.20 | Gün doğdu | Kuru | Bölük yola çıktı, varış 14.20 |
| Çarşamba 14.20 | Vardı | Görülen 180 > 150 | Konakladı, buluşma beklendi |
| Çarşamba 16.05 | Müttefikin bölüğü geldi | Geldi | Saldırı, ören düştü, ganimet alındı |
| Çarşamba 16.05 | Dönüş | Varış 22.05 geceye düşüyor | Ordu konaklar ([gece kuralı](gece-kurali.md#varış-kuralı)), perşembe 08.20'de yürür, 12.25'te varır |
| Perşembe 12.25 | Eve döndü | — | 3 sağlam yay pazarda, 2 kırık onarımda |

Oyuncu salı sabahı ve akşamı ile çarşamba sabahı girdi; yalnızca özeti okudu. Çarşamba akşamı ganimet yolda, perşembe akşamı pazarda.

### Düz kuyruktan farkı

| | Düz kuyruk (her girişte tek emir) | Plan |
| --- | --- | --- |
| Oyuncunun düşündüğü | "Şimdi ne yapayım?" | "Yağarsa ne yaparım, müttefik gelmezse ne yaparım?" |
| Gereken giriş | 5; üçünün saati olay belirler (03.25, 08.20, 14.20) | 1 kurulum; sonrası yalnızca okumak |
| İki girişlik oyuncu | Her adım bir sonraki girişe kayar: yaklaşık 2,5 gün gecikme | Gecikme yok |
| Strateji | Tepki | Öngörü: hava, müttefik, gece, ganimet bir arada düşünülür |

Düz kuyruk yine vardır: tezgâhın sırası ([oyun anlayışı](oyun-anlayisi.md#22-üretim-sırası)). Plan onun üstünde, sistemler arasında köprü kurar.

### Sunucu planı nasıl çözer?

Bu bir kural tanımıdır, teknik mimari kararı değildir; mimara girdidir.

- Her adımın tetiği bir **zamanlı olay** olur: (zaman, köy, plan, adım). Olaylar zaman sırasıyla işlenir. Aynı anda düşenlerde sıra: önce savaş ve varış, sonra üretim, en son plan adımları; aynı türde olanlar kuruluş sırasına göre işlenir.
- Koşul, olay anındaki duruma bakar. "Depo N'yi geçti mi" gibi koşullar akan üretimden zamana çevrilir (o an hesaplanır, üretim hızı değişince yeniden hesaplanır). Ötekiler, kendi olayının anında denetlenir. Sürekli yoklama gerekmez.
- Bir adım işlenince yalnızca sonraki adımın olayı kurulur. Planı değiştirmek bekleyen olayı siler ve yenisini kurar; işlemekte olan adım değiştirilemez.
- Ölçek: anlık 500 oyuncuda (P11) kayıtlı yaklaşık 5000 köy × 3 plan × 5 adım = en çok 75 000 bekleyen olay. Günde birkaç yüz bin olay, saniyede birkaç olay demektir; orta halli bir sunucu için yüktür ama ağır değildir (tahmin, mimar doğrular).

### Kötüye kullanım ve önlem

| Yol | Önlem |
| --- | --- |
| Planı bot gibi döndürmek: yağma, dön, yine yağma | Planda "tekrarla" en çok 3'tür; bir planda en çok bir yağma adımı vardır; moral eşiği de durdurur |
| Koşulla bedava casusluk | Koşul sayı getirmez; "dön" kararı yalnızca sonucu yazar |
| Gece kuralından kaçmak | Plan gece varacak bir saldırı ya da yağma kuramaz; ordu konaklar |
| Sürekli giren, planı canlı düzeltir | Bunu yapabilir; kazancı küçüktür, çünkü koşullar onun bakacağı şeye bakar. Payı %85 sınamasında: [oynanis-taslagi.md](oynanis-taslagi.md#üç-açık-soru) |
| Üçüncü parti zamanlayıcı | Gerek kalmaz; plan herkese bedavadır ve oyunun içindedir |
| Bekleyişte sonsuz kilit | Her bekleyişin süresi ve "değilse" yolu vardır; süre dolunca ordu eve döner |

## Sınama özeti

Tam tablo: [oynanis-taslagi.md](oynanis-taslagi.md#sınama).

- **Yağma:** 1, 3-8 ve 9'dan geçti. **En zayıf ilke 2:** Gündüz uyuyan vardiyalı çalışanın uykusuna yağma gelebilir; kalıcı emir ve çukur kaybını sınırlar, ama koruma yolu Patron'un sorusuna bağlıdır (47). Bilgi yetmiyor.
- **Plan:** 2, 3, 7, 8 ve 11'den geçti. **En zayıf ilke 1:** Kurması zor bir plan ekranı tebessüm yerine iş çıkarır. Ekranın kendisi `game-design-player-experience` uzmanınındır; kural "her adım tek cümle" ile sınırlandı.
