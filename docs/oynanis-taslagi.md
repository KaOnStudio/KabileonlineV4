# Oynanış taslağı: yağma, önceden emir, bilim ve ekipman, ün, taht

Direktif: KAON-0027. Durum: **taslak**, Patron'un onayını bekliyor. Bütün sayılar varsayımdır.

## Özet

- Patron'un beş kararının (P2, P3, P6, P7, P8) kurallarını, sayılı örneklerini ve birbirini nasıl etkilediğini üç belgede topladık; bu belge onların dizinidir.
- Omurga: Ekipman (P6) savaşı sayıdan kurtarır. Yağma (P2) pahalı ve onursuz olduğu için ordu köyden dışarı, örene ve ortak alana gider (P7). Plan (P3) bunları birbirine bağlar. Ün ve çağ sıralaması (P7, P8) bu emeği ödüllendirir.
- Sınama: Travian oyuncusu tanır; savaşı çıkarınca oyun ayakta kalır, güç çağı ile örenler düşer. İki kısa girişle sürekli girenin %90-96'sına ulaşılır (tahmin, P1'in %85'i).
- En zayıf yerler: Vardiyalı çalışanın gündüz uykusunda gelen yağma (soru 47); 4 ve daha fazla köyün süreye sığdığı gösterilmedi; kadimlerin krala baskısı (soru 25).
- Patron'a 7 soru (S1-S7) sondadır.

## Dizin

| Belge | Ne var? |
| --- | --- |
| [yagma-ve-onceden-emir.md](yagma-ve-onceden-emir.md) | P2 yağma: gündüz kuralı, bekçi, çukur, ganimet, moral, deneyim, onur; iki sayılı örnek. P3 plan: tetik, koşul, değilse; beş adımlı örnek; sunucunun olay sırası |
| [bilim-ve-ekipman.md](bilim-ve-ekipman.md) | P6: bulmak, araştırmak, üretmek; yay zinciri (gövde, ip, ok başı); okçu atış modeli; 40'a 40 iki örnek; yayın değeri |
| [un-ve-cag.md](un-ve-cag.md) | P7: ünün kaynakları, köy dışına çeken dört hedef, yeni köy eşikleri. P8: kabileden krallığa, çağlar ve ölçütleri |

## Ortak dil ve savaşın satırları

- Sistemlerin dili [oyun anlayışındaki](oyun-anlayisi.md#2-dinamikler) gibidir: Her iş bir süreçtir, oyuncu yokken de sürer.
- Gece Patron'un kuralıdır ([gece kuralı](gece-kurali.md)): üretim akar, saldırı ve yağma olmaz, ordu konaklar.
- Savaş ayrı satırların toplamıdır: yay, delme, menzil, hava, yükselti, moral, deneyim, onur ve sayı. Satırlar tek bir çarpan zincirine yığılmaz. Elle hesaplanabilen örnek model: [okçu atış modeli](bilim-ve-ekipman.md#okçu-atış-modeli). Genel savaş kural belgesi henüz yoktur.

## Beş sistem birbirini nasıl etkiler?

Satır etkiler, sütun etkilenir.

| ↓ etkiler / etkilenir → | Yağma (P2) | Plan (P3) | Ekipman (P6) | Ün, köy (P7) | Taht, çağ (P8) |
| --- | --- | --- | --- | --- | --- |
| **Yağma** | — | Planda en çok bir yağma adımı | Ölenin yayı karşı tarafa geçer: savunan yay toplar | Ün getirmez; onur düşer, ören ve olay onuru geri getirir | Güç çağında sayılmaz |
| **Plan** | Koşullu yağma; savunanın kalıcı emirleri | — | Bitince kur, eşle, dağıt, onar | Kervan zinciri, örene sefer, kabile buluşması | Kabile planı birliği sıklaştırır |
| **Ekipman** | Pahalı ekipman yağmayı pahalı kılar; sur ve delme savunanı korur | "Hava yağmur değilse" gibi koşullar anlam kazanır | — | Ekipman ticareti en çok ünü getirir; ören doğru ekipman ister | Bilim çağının ölçütü |
| **Ün, köy** | Köye saldırmak zor, dışarıda hedef var: yağma azalır | Çok köy plan ister | Ören yeni tür buldurur (bulmak adımı) | — | Destek vermek için ün eşiği; kültür çağının ölçütü |
| **Taht, çağ** | Yağma sıralamada sıfır | — | Bilim çağı ekipman yarışını öne çıkarır | Kral, dünya olayında halkın hedefini seçer | — |

**Döngü:** köylü → parça → yay → plan → ören ve ortak alan → ganimet, yeni tür, ün → yeni köy, destek → taht. Yağma bu döngüye kısa bir yol gibi görünür, ama moral, onur ve kaybedilen yaylarla döngünün dışına düşer.

## Bir hafta, beş sistem

1. **Pazartesi akşamı:** Oyuncu delme yerine gövde ile ipe yatırmaya karar verir (P6), yaycıya 10 gövde 4 koyar ve beş adımlı planı kurar (P3).
2. **Salı:** Gece yaylar kurulur. Sabah yağmur yağar, plan bekler; oyuncu yalnızca özeti okur.
3. **Çarşamba:** Bölük örene yürür, kabileden müttefikle buluşup bekçileri düşürür. Ganimet, katmanlı gövde türünü bulduğu için "bulmak" adımı tamamlanır. Onur +5, güç çağı puanı 20 (P7, P8).
4. **Perşembe:** Sağlam yaylar pazarda satılır; 16 kare ötedeki alıcı 12 ün getirir (P7).
5. **Cuma:** Komşu yağmaya gelir. Surdaki okçular ve bekçi püskürtür; saldıranın 3 ölüsünün yayı köyde kalır (P2). Savunma 5 ün getirir.

## Sınama

### İlke ilke

[Tasarım ilkeleri](tasarim-ilkeleri.md). G: geçti, B: bilgi yetmiyor, —: konuya değmiyor. Kalan (K) yok.

| İlke | Yağma | Plan | Ekipman | Ün, köy | Taht, çağ |
| --- | --- | --- | --- | --- | --- |
| 1 Gülümsetmek | G: köyün izini taşıyan yay, kayıpla şaka yok | B: ekran zorsa iş olur (akış uzmanı) | G | G | G: anıt köyde görünür |
| 2 Yarım saat, gece aileye | B: vardiyalının gündüz uykusu (47) | G: amacı budur | B: eşleme süresi ölçülmedi | B: 4+ köy ölçülmedi | G: pencere 14 gün ve 72 saat |
| 3 Emek öne geçirir | G | G: zamanlayıcıyı gereksiz kılar | G | G: ikinci hesap sınırı | G |
| 4 Oyun bitmez | G: yağma köy düşürmez | — | — | G | G: taht kaybı oyunu bitirmez |
| 5 Şehir zor düşer | G | — | — | — | — |
| 6 Asker değerli | G: ölü nüfustur, eşyası gider | — | G: yay sermayedir | — | — |
| 7 Sayı tek başına kazandırmaz | G: sur ve bekçi | G: hava ve buluşma koşulu | G: 40'a 40 sonucu çevrildi | — | — |
| 8 Birden çok strateji | G: yağmacı, kurucu, savunmacı | G | G: menzil ve delme | G: tüccar, olaycı, şenlikçi | G: ölçüt çağa göre değişir |
| 9 Kadimler mantıklı, kural herkese aynı | G: gündüz yağması etkilemez | — | — | G: ören kuralı herkese aynı | B: krala baskı ile ödül (25) |
| 10 Irk ilişkisi herkesi etkiler | — | — | — | G: dünya olayı | G: kralın sözü |
| 11 Tek oyuncu güç değildir | — | G: buluşma | — | G: olay katkısı | G: taht birlik ister |
| 12 Kabile yaşar | — | — | G: kıvılcım, mum kazanı | G | G |

Hiçbir mekaniği geçirmek için ilke değiştirilmedi.

### Üç açık soru

**Travian oyuncusu bunu strateji oyunu olarak tanır mı? Evet.** Köy, akan kaynak, yapı sırası, teçhizatla asker, yağma, çok köy (Travian'da kültür puanıyla açılan köyün karşılığı ün), ittifak, sıralama ve dünyada yaşayan bir yapay zekâ halkı türün iskeletidir. Yeni olanlar bu iskeletin üstüne oturur: parçalı ekipman, koşullu plan ve gece. Plan, türdeki yapı sırası ve yağma listesinin genişlemiş hâli gibi tanınır.

**Savaşı çıkarsak ayakta kalıyor mu? Evet, ama eksik.** Kalan: üretim, plan, ticaret, ün, dünya olayı, harabe, yeni köy, bilim ve kültür çağları, halkın desteğiyle gelen taht. Düşen: yağma, ören, ortak alan çekişmesi, güç çağı ve ekipmanın savaştaki değeri (ticaret değeri kalır). Güç çağının yerine başka bir ilk çağ gerekirdi.

**İki kısa giriş yapan sürekli girenin %85'ine ulaşıyor mu (P1)? Tahminle evet: %90-96.** Ölçülmedi; prototipte ölçülmeli. Varsayım: girişler 07.40 ve 20.30'da.

| Sürekli girenin üstünlüğü | Ne kapatır? | İki girişte kayıp (tahmin) |
| --- | --- | --- |
| Biten işin yerine hemen yenisini koymak | 1 + 2 sıra, 12 saati taşıyan depo, plan | %0-3 |
| Planı canlı düzeltmek | Koşul ve "değilse" yolu | %2-4 |
| Pazardaki iyi teklifi önce kapmak | Ün yol süresinden gelir, hızdan gelmez | %2-3 |
| Olayda ilk gelmek | Pay katkıya göredir, pencere 72 saattir | ~%0 |
| Savaşı canlı yönetmek | Savaş varışta kendiliğinden çözülür | %0 |
| **Toplam** | | **%4-10** |

### En az giren oyuncunun haftası

Ön denetimdir; akış sınaması `game-design-player-experience` uzmanınındır.

| Oyuncu | Savunma (yağma) | Üretim | Ticaret ve ün | Sefer ve olay |
| --- | --- | --- | --- | --- |
| Gece girmeyen çalışan | Gündüz işteyken kalıcı emir, bekçi, çukur; kayıp sınırlı | Plan ve depo geceyi taşır | Kervan akar | Plan gün doğunca yürütür, 72 saatlik pencere |
| Yalnızca hafta sonu | Hafta içi yağmaya açık; çukur ve azalma kaybı sınırlar. **Ordusunu kalıcı emir korur, malın açıktaki kısmını korumaz** | **Güvence tutmuyor:** sıra ve plan beş günü taşımaz (eski açık) | Haftalık ün sınırı ortak sayısıyla gelir; hafta sonu yeter | Olay hafta sonunu kapsar |
| Vardiyalı, gündüz uyuyan | **Güvence tutmuyor:** yağma uykusuna gelir; koruma yolu soru 47'ye bağlı | Taşır | Taşır | Plan taşır |

### Ölçek: anlık 500 oyuncu

Anlık 500 oyuncu, kayıtlı yaklaşık 2500-5000 aktif oyuncu demektir (tahmin). Bekleyen plan olayı en çok 75 000'dir ([hesap](yagma-ve-onceden-emir.md#sunucu-planı-nasıl-çözer)). Ünün haftalık sınırı ve çağ puanı olay anında güncellenir, sıralama saatte bir hesaplanabilir. Taht eşiği (halkta 200 aktif) bu ölçekte 6-8 haftada aşılır; dünya küçük açılırsa taht daha geç gelir. Bu sayılar `game-development-architect` uzmanına girdidir, teknik karar değildir.

## Önceki önerilerden değişenler

Belgeleri güncellemek başka bir iş kalemidir; burada yalnızca listeliyoruz.

| Eski öneri | Yeni taslak | Neden |
| --- | --- | --- |
| Ünü kültür üretir, şenlik 30 ün ([2.5](oyun-anlayisi.md#25-kültür-sırası)) | Ün çoğunlukla ticaret ve olaylardan; şenlik 10 | P7 |
| Yağma yalnızca depo fazlasından (8. soru) | Çukur ve taşıma sınırı | P2: köyün savunması |
| Bedelli gece saldırısı ([gece kuralı](gece-kurali.md)) | Yağma için kapalı (S1) | P2: "gece hayır" |
| Kral sıralaması baştan var ([2.9](oyun-anlayisi.md#29-kral-sıralaması)) | Taht krallıkla doğar | P8 |
| İttifak en çok 30 üye ([2.8](oyun-anlayisi.md#28-ittifak)) | Kabile 15, 30, 45 | P8: kabileler büyür |
| Sefer koşulu yalnızca seferde | Plan, her emre koşul bağlar | P3 |

## Patron'a sorular

| # | Soru | Önerimiz |
| --- | --- | --- |
| S1 | "Gece hayır": Varışı geceye düşen yağma emri gün doğumuna kadar bekleyip sonra mı işlesin, yoksa hiç verilemesin mi? Yazın şafak 05.15'tir; gün doğumundan sonraki ilk saate yağma varmasın mı? | Beklesin; şafak tamponunu Patron seçsin |
| S2 | Ölen askerin eşyasının karşı tarafa geçmesi yalnızca yağmada mı, her savaşta mı? | Her savaşta, yarısı kırık |
| S3 | Parçalı ekipman yalnızca yayda mı, bütün silahlarda mı? | Her silah 2-3 parçalı, her parça tek bir satırı etkilesin; prototipte yalnızca yay |
| S4 | Askerin onur kaybı neyi değiştirsin? | Onuru düşük bölük savaşta erken dağılsın; ün ve taht desteğine dokunmasın |
| S5 | "Krallıklar doğar": Her halka bir taht mı, dünya büyüdükçe bölge başına yeni krallık mı? "Taht yavaş gelir" dünyanın başında taht olmaması mı, kralın yetkisinin zamanla açılması mı? | Her halka bir taht; başta taht yok |
| S6 | Çağ neyle biter, kültürden sonra hangi çağ gelir? | En az 8 hafta ve dünyanın toplu eşiği, 14 gün önceden duyuru; sonraki çağı Patron seçsin |
| S7 | Şenliğin ünü 30'dan 10'a iniyor; ikinci köy yaklaşık 18. günden 2-3. haftaya kayıyor. Uygun mu? | Evet |
