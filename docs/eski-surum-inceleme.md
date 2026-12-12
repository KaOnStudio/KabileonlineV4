# Eski sürüm inceleme raporu

Direktif: KAON-0001. Kaynak: `kabileonline-v2` (yalnızca okundu).

## Özet

- Depoda **iki sürüm** var. `version_1.0/` sayfaları tam olan eski sürüm. Kök dizin, arayüzü yenilenmiş v2.0; ama buradaki kopyası eksik: pazar işlemleri, mesaj, rapor ve giriş sayfaları yok. v3 yalnızca bir tanıtım sayfası.
- Oyun Travian ailesinden: tarla yükselt, bina kur, silah üret, silahla asker eğit, komşuya saldır, göçmenle şehir al.
- **En özgün fikir teçhizat zinciri:** asker doğrudan parayla değil, önceden üretilmiş silah, zırh ve atla eğitiliyor.
- **Savaş bugünkü hedefin tersi:** ordunun toplam canı ile toplam saldırısı çarpılıp karşılaştırılıyor. Birlikler arasında üstünlük ilişkisi yok. Yükselti, hava ve konum yok.
- **Surlar ters çalışıyor:** kazananı belirleyen adımda zırh, sahibinin aleyhine sayılıyor. Sur dikmek savunanın kaybetmesini kolaylaştırabiliyor.
- **Saldıranın savaş düzeni hiçbir şeyi değiştirmiyor**, ama ekranda seçenek olarak duruyor.
- Gece koruması, sezon, yapay zekâ rakibi ve satın alma kodu bulunamadı.
- Birim, bina ve silah sayıları veritabanındaydı; depoda yok. Bu rapordaki savaş örneğinin sayıları uydurmadır ve öyle işaretlidir.

## Nasıl okunur

| Gösterim | Anlamı |
| --- | --- |
| `v1/...` | `version_1.0/` klasörü |
| `v2/...` | Deponun kök dizini |
| **Var** | Sunucu kodu uyguluyor |
| **Yarım** | Bir parçası var, bütünü çalışmıyor ya da ekrandan ulaşılamıyor |
| **Adı var** | Yalnızca metin ya da görsel |
| "Tahmin:" | Koddan doğrudan görülmeyen yorum |

Ekran ile sunucu çelişirse sunucunun uyguladığı kural esas alındı.

---

## 1. Hangisi hangi sürüm

| Tespit | Kaynak |
| --- | --- |
| Kök dizin kendini 2.0 olarak tanıtıyor, `devana` adlı bir çalışmaya dayandığını söylüyor | `v2/README.md:4`, `v2/README.md:11` |
| v3 için yalnızca bir tanıtım sayfası var. Dağılan üç krallık, beklenmedik karanlık bir güç ve geri alınacak bir kale anlatılıyor; kural yok | `v2/index.html:13-19` |
| Savaş hesabı iki sürümde aynı | `v1/func.php:2041-2327`, `v2/include/ronarazoro.php:2789-3075` |
| v2 pazarı şu sayfaları çağırıyor, ama bunlar kökte yok: `trade.php`, `npc_trade.php`, `offers.php` | `v2/include/popup/marketplace.php:45`, `:76`, `:154`; kök dizin listesi |
| v2 profil sayfası, yalnızca v1'de bulunan iki dosyaya bağlı. Bu kopya hâliyle çalışmaz | `v2/profile_view.php:1` |
| Kökte `index.php`, mesaj, rapor, istatistik, general ve davet kabul sayfası bulunamadı | Kök dizin listesi |

Tahmin: v2.0'ın tamamı bu depoda değil. Patron v2.0'ın tamamlandığını söylüyor; buradaki kopya o hâli göstermiyor.

### İki sürüm arasındaki kural farkları

| Konu | v1 | v2 |
| --- | --- | --- |
| İnşaat kuyruğu | Aynı bina iki kez sıraya giremez, toplam sınır yok (`v1/build.php:28-41`) | Ek olarak en fazla 3 iş (`v2/build.php:43-46`) |
| Vergi geliri | Vergi oranı kadar altın (`v1/taxes.php:14`) | Oranın 2,453 katı altın (`v2/taxes.php:21-22`) |
| Vergi seçimi | 0-210, elle yazılır (`v1/taxes.php:11`, `v1/hall.php:63`) | Ekranda 0-100 (`v2/set_tax.php:24-26`), sunucu hâlâ 210'a izin veriyor (`v2/taxes.php:16`) |
| Yeni şehir için göçmen eşiği | 10 (`v1/create_.php:12`) | 50 (`v2/create_.php:13`) |
| Yeni şehrin yeri | Oyuncu yazar (`v1/create.php:54-56`) | Rastgele, oyuncu görmez (`v2/towns.php:13-14`, `:70-71`) |
| General | Orduyla gönderilebilir (`v1/dispatch.php:56`) | Seçenek ekrandan kaldırılmış, sunucu da generali göndermiyor (`v2/include/popup/dispatch.php:56-61`, `v2/sendt.php:50`) |
| Deniz | Liman ve gemiler var (`v1/port.php:82`) | Liman inşa listesinden çıkarılmış, gemiler ekrandan gizlenmiş (`v2/include/popup/hall.php:26`, `v2/include/popup/dispatch.php:32`); hesabı duruyor |
| Aynı adresten ikinci hesap | Ayara bağlı engel (`v1/register_.php:7-10`, `v1/func.php:120-129`) | Yalnızca ad ve e-posta denetimi (`v2/register.php:15-20`) |
| Günlük hediye | Yok | **Adı var**: düğme ve ipucu metni duruyor, işlevi yok (`v2/town.php:157`, `v2/include/tooltip/speechdata.php:132-134`) |

Tahmin: v2 oyunu sadeleştirmek istemiş. Deniz ve general silinmemiş, gizlenmiş.

---

## 2. Oyun döngüsü

1. Kaynak tarlalarını yükselt.
2. Depo, ev ve ana binayla tavanları kaldır.
3. Silah, zırh ve at üret.
4. Birliği üç dalda (can, saldırı, zırh) en az 1. seviyeye getir.
5. Teçhizatı harcayarak asker eğit.
6. Yağmala, takviye gönder ya da göçmenle yeni şehir kur veya al.

| Tespit | Kaynak |
| --- | --- |
| Eğitim için üç dalda da en az 1. seviye şart | `v1/train.php:17` |
| Eğitim her askerin teçhizatını depodan düşüyor | `v1/train.php:15`, `v2/train.php:19` |
| Kazanma koşulu ya da dünya sonu bulunamadı. Yarış, istatistik sıralamasından ibaret | Arandı: "sezon", "season" (tüm PHP, JS, HTML). Sıralama: `v1/func.php:84-118`, `v1/user_stats.php:11` |
| Elle verilen "puan" yalnızca profilde görünüyor, oyun gücüne etkisi bulunamadı | `v1/func.php:229-239`, `v1/profile_view.php:81-82` |

### Zaman nasıl işliyor

Sunucuda sürekli çalışan bir saat bulunamadı. Biten işler, ilgili şehrin sayfası açılınca hesaplanıyor (`v1/town.php:7-13`, `v2/town.php:8-14`). Oyuna üç etkisi var:

| Etki | Kaynak |
| --- | --- |
| Savaş, saldıran ya da savunan sayfa açana kadar çözülmüyor. Hesaba, varış anındaki değil açılış anındaki ordu giriyor | `v1/func.php:1235-1252` |
| Savaş, savunanın biriken kaynağı ve biten askerleri eklenmeden önce hesaplanıyor. Şehrin son güncellenmesinden beri üretilen kaynak yağmalanmıyor, o arada biten asker savunmaya katılmıyor | `v1/town.php:7-13`, `v1/func.php:1247` |
| Üretim çevrimdışıyken de birikiyor, ama depo tavanında duruyor | `v1/func.php:954-958` |

---

## 3. Kaynaklar ve ekonomi

Beş kaynak var: tahıl, odun, taş, demir, altın (`v1/language/tr.php:435-439`).

| Kural | Durum | Kaynak |
| --- | --- | --- |
| Başlangıç: 500 tahıl, 300'er odun, taş ve demir, 150 altın. Saatlik üretim 15-6-6-6, altın 0. Ev kapasitesi 20 | Var | `v1/func.php:2688`, `v2/include/ronarazoro.php:337` |
| Her kaynağın 4 tarlası var; rastgele birinin 6. Her şehir küçük bir uzmanlıkla doğuyor | Var | `v1/func.php:2672-2679` |
| Üretim, tarlaların seviyelerinden okunan değerlerin toplamı | Var, değerler görülemedi | `v1/func.php:991-994` |
| Moral üretimi yüzde olarak çarpıyor, altını etkilemiyor | Var | `v1/func.php:951-958` |
| Moral = 100 + ibadethane katkısı - vergi. Üst sınır 210 olduğu için moral eksiye düşebilir; o zaman kaynak azalır | Var | `v1/taxes.php:11-14` |
| Altın yalnızca vergiden geliyor ve **nüfusa bağlı değil** | Var | `v1/taxes.php:14`, `v1/func.php:958` |
| Nüfus ve her asker saatte 1 tahıl yiyor | Var | `v1/func.php:953-954` |
| Net tahıl hiçbir zaman saatte +5'in altına inmiyor. Kod notu bunu acemi koruması diye anıyor, ama herkese uygulanıyor. Ordu aç kalmıyor | Var | `v1/func.php:953`, `v2/include/ronarazoro.php:1090` |

**Değerlendirme: vergi dengesi.** Verginin bedeli üretimle orantılı, getirisi sabit. Saatlik toplam üretim 100'ün altındayken v1'de 1 puan vergi, kaybettirdiği kaynaktan fazla altın getiriyor. v2'de bu sınır 2,453 katsayısı yüzünden yaklaşık 245. Yani ikilem, ihtiyaç duyulan başlangıç döneminde fiilen yok.

**Tutarsızlık (v2).** İbadethane yükselince moral, vergi oranından değil 2,453 ile çarpılmış altından hesaplanıyor (`v2/include/ronarazoro.php:1226`). Oyuncu yeni bina diktiği için moral kaybedebilir; vergiyi yeniden kaydedince düzelir.

---

## 4. Binalar

22 bina var, en yüksek seviye 10 (`v1/build.php:29`, `v1/language/tr.php:6-158`). Maliyet her seviyede fraksiyona özgü bir katsayıyla büyüyor (`v1/build.php:14-15`, `:31`). İnşa süresini ana bina kısaltıyor (`v1/build.php:35`).

| Grup | Binalar | Etki | Kaynak |
| --- | --- | --- | --- |
| Üretim | Tahıl, odun, taş, demir binaları | Tarlaları açar; kendileri tek seviye | `v1/func.php:1001-1028` |
| Depo | Ambar, depo, gizli depo | Tavan; gizli depo her kaynaktan belli miktarı yağmadan korur | `v1/func.php:1029-1049`, `:2175` |
| Yönetim | Ana bina, ev, elçilik, pazar, ibadethane | Hız ve hazine (+800 altın tavanı), nüfus tavanı, ittifak, tüccar sayısı, moral | `v1/func.php:1050-1085` |
| Savunma | Sur, kule | Zırh yüzdesi, saldırı yüzdesi | `v1/func.php:1093-1106`, `:2048-2049` |
| Askerî | Baraka, akademi, demirci, teçhizat merkezi, ahır, kuşatma atölyesi, cephanelik, liman | Eğitim, geliştirme, silah ve at üretimi, silah tavanı | `v1/func.php:1107-1155` |

| Adı ile kuralı tutmayanlar | Kaynak |
| --- | --- |
| Kuşatma atölyesinin seviyesi üretimi hızlandırdığını söylüyor. Değer kaydediliyor ama hiçbir yerde okunmuyor; kuşatma silahlarını baraka hızı belirliyor | Metin: `v1/language/tr.php:147`. Kural: `v1/func.php:1144`, `v1/train.php:14` |
| Liman için de aynısı geçerli | `v1/language/tr.php:91`, `v1/func.php:1086-1091`, `v1/train.php:14` |

---

## 5. Birlikler ve teçhizat

13 birlik türü var; üç fraksiyonda adları aynı (`v1/language/tr.php:161-250`).

| Sınıf | Birlikler | Teçhizat |
| --- | --- | --- |
| Yaya | Mızraklı, kılıçlı, kılıç ustası, okçu, arbaletçi | Silah, zırh, bazılarında kalkan |
| Atlı | Şövalye, atlı okçu | Ek olarak at |
| Kuşatma | Koçbaşı, mancınık | Metne göre yok |
| Deniz | Savaş gemisi, nakliye gemisi | Savaş gemisinde top |
| Özel | Göçmen ("Fatih"), gözcü | Göçmende kılıç ve zırh, gözcüde ek olarak at |

| Kural | Kaynak |
| --- | --- |
| 11 teçhizat türü var; at ve top da teçhizat sayılıyor | `v1/language/tr.php:253-328` |
| Her birlik can, saldırı ve zırh dalında 10 seviye gelişiyor; seviye başına düz +1. Maliyet, birlik maliyetinin hedef seviye katı | `v1/u_upgrade.php:13-18`, `v1/blacksmith.php:62-63` |
| Teçhizat yalnızca **eğitim maliyeti**. Savaşta kimin elinde ne olduğu hesaba girmiyor | `v1/train.php:15`; savaş girdileri: `v1/func.php:1247-1248` |
| Ordu tavanı ev kapasitesi; tahıl ikinci bir sınır oluşturmuyor | `v1/train.php:18`, `v1/func.php:953` |
| Ev tavanı aşılabiliyor: yoldaki ordu sayılmıyor, gelen takviyede tavan denetlenmiyor | `v1/func.php:2409`, `:1303-1304` |

**Fraksiyon farkı.** Her fraksiyonun bina, silah ve birlik değerleri ile maliyet katsayısı ayrı tutuluyor (`v1/func.php:567-623`, `v1/build.php:15`). Yardım metni dengeli, ekonomi ve savaş yönelimli üç kimlik anlatıyor (`v1/faq.php:41-42`). Gerçek sayılar görülemedi; fark eden özel bir kural da bulunamadı.

---

## 6. Harita ve hareket

| Kural | Durum | Kaynak |
| --- | --- | --- |
| 50 x 50 kare: 1459 su, 1008 kara, 33 dağ. Şehir yalnızca karaya kurulur | Var | `v1/map.dat` (satır türleri sayıldı), `v1/antet.php:13`, `v1/create_.php:14-17` |
| Kara ve dağ karelerinin alt türü yalnızca resim seçiyor | Var | `v1/func.php:2721-2729`, `:662-691` |
| Yürüyüş süresi = kuş uçuşu uzaklık / hız. Dağ ve deniz yolu uzatmıyor | Var | `v1/sendt.php:34` |
| Ordu hızı, birliklerin sayıca ağırlıklı **ortalaması**. Hızlı birlik eklemek mancınığı hızlandırıyor | Var | `v1/sendt.php:22`, `:27` |
| Aynı suya kıyısı olan şehirler arasında bir gemi bile varsa tüm ordu gemi hızında gidiyor. Nakliye kapasitesi denetimi yok | Var | `v1/sendt.php:26-28` |
| Kıyısı olmayan şehirler "aynı suda" sayılıyor; aralarındaki gönderi gemi hızında gidiyor | Var, tutarsız | `v1/func.php:2683-2686`, `v1/trade.php:27`; doğru denetim: `v1/o_accept.php:20` |
| Varıştan önce saldırı her an iptal edilebiliyor, ordu anında evde oluyor | Var | `v1/cancel_a.php:7-14`, `v1/func.php:1645-1656` |
| Savunan, gelen ordunun çıkış yerini, türünü ve süresini görüyor; asker sayısını görmüyor | Var | `v1/func.php:1568-1577`, `v1/town.php:149-164` |

---

## 7. Savaş çözümü

İki sürümde aynı. Satırlar `v1/func.php` içindir; v2 karşılığı `v2/include/ronarazoro.php:2789-3075`.

### 7.1 Hesabın adımları

Her taraf için kara birliklerinden (gemiler hariç) üç sayı çıkıyor:

- **Can** = her tür için (temel can + geliştirme) x adet, toplanır.
- **Saldırı** = her tür için (temel saldırı + geliştirme) x adet, toplanır.
- **Zırh %** = 11 kara birliği türünün (temel zırh + geliştirme) **basit ortalaması**. Adet hesaba girmiyor (`:2119-2136`).

Sonra:

1. `TA` = savunanın canı / saldıranın saldırısı x (1 - savunanın zırhı)
2. `TS` = saldıranın canı / savunanın saldırısı x (1 - saldıranın zırhı)
3. `TA < TS` ise saldıran kazanır, değilse savunan (`:2145`, `:2152`).
4. Sonuç, saldırı türüne göre uygulanır:

| Tür | Kaybeden | Kazanan | Kaynak |
| --- | --- | --- | --- |
| Tam saldırı | Tümüyle yok olur | Kalan oranı = 1 - (kaybedenin can x saldırısı / kazananın can x saldırısı) x (1 - zırh) x (1 - zırh) | `:2146`, `:2154-2162`, `:2259-2263` |
| Yağma, casusluk | İki taraf da tek vuruşluk kayıp verir: karşı saldırı x (1 - kendi zırhı) / kendi canı | Aynı | `:2147`, `:2208-2219`, `:2270-2279` |

Kalan asker yukarı yuvarlanır; kazanan tarafta her türden en az bir asker neredeyse hep sağ kalır.

### 7.2 Hangi etken gerçekten hesaba giriyor

| Etken | Durum | Açıklama | Kaynak |
| --- | --- | --- | --- |
| Asker sayısı | **Belirleyici** | Hem canı hem saldırıyı büyüttüğü için etkisi karesel | `:2122-2123` |
| Can ve saldırı geliştirmesi | Giriyor | Seviye başına düz ekleme | `:2122-2123` |
| Zırh geliştirmesi | **Kısmen ters** | Kayıpları azaltıyor, ama kazananı seçerken sahibinin aleyhine. Orduda hiç bulunmayan birliğin zırhı da ortalamayı yükseltiyor | `:2122`, `:2135`, `:2145` |
| Sur | **Ters** | Zırhı artırdığı için aynı hata geçerli. Ekran metni savunmayı artırdığını söylüyor | `:2048`, `:2135`; `v1/language/tr.php:98` |
| Kule | Giriyor, doğru yönde | Savunanın saldırısını yüzde artırıyor | `:2049`, `:2135` |
| Savunanın düzeni | Dolaylı | Yalnızca sur ve kule katkısını %25 oynatıyor. İkisi de yoksa etkisiz | `:2051-2061` |
| Saldıranın düzeni | **Etkisiz** | Sıfır olan katkıyı %25 oynatıyor; sonuç yine sıfır | `:2050`, `:2062-2072` |
| General | Giriyor, zayıf | Seviye x kendi türünün saldırısı kadar ekleniyor; zırh toplamına da giriyor. Canı yok, ölmüyor | `:2125-2134` |
| Silah, zırh, at | Savaşta yok | Yalnızca eğitim maliyeti (bkz. 5) | `v1/train.php:15` |
| Birlik türleri arası üstünlük | Yok | Tüm türler tek toplamda eriyor; mızraklı atlıya karşı özel değil | `:2119-2124` |
| Asker olmayan şehirde sur ve kule | Etkisiz | Savunan asker yoksa saldıran kayıpsız yağmalıyor | `:2284-2325` |
| Deniz savaşı | Var | Yalnızca iki tarafta da gemi varsa. Kaybeden saldıranın bütün ordusu batıyor; kazanan saldıran kara birliklerinden de aynı oranda kaybediyor | `:2074-2116` |
| Moral | Savaşta yok | Yalnızca üretimi etkiliyor | `:951` |
| Şans | Yalnızca kuşatmada | Hangi binanın hasar alacağı rastgele | `:2166` |
| Yükselti, hava, konum, arazi | **Bulunamadı** | Savaş girdileri arasında yok | Girdiler: `:1247-1249`. Arandı: hava, weather, yağmur, rain, arazi, terrain, yükselti, altitude, gece, night (tüm PHP, JS, HTML); yalnızca harita çizim notunda "terrain" geçiyor (`v1/faq.php:84`) |

### 7.3 Sonrası

| Kural | Kaynak |
| --- | --- |
| Her sağ asker **her** kaynaktan 10 ve her teçhizattan 1 taşıyor. Mancınık, gözcü ve gemi de aynı | `:2171-2203` |
| Gizli depo kaynağı koruyor, teçhizatı korumuyor | `:2175`, `:2192-2199` |
| Tam saldırıda en az bir koçbaşı ya da mancınık sağ kalırsa rastgele bir bina 1 seviye düşüyor. Kuşatma silahı sayısının önemi yok | `:2164-2169` |
| Binadan gelen tavan, sur ve kule katkısı hasardan sonra güncellenmiyor. Yıkılan sur savunmaya etki etmeye devam ediyor | `:1257-1270` (yalnızca bina ve nüfus yazılıyor) |
| Tam saldırıda kazananın generali 1 seviye çıkıyor, kaybedenin 1 iniyor. Yağmada değişmiyor | `:2204-2206`, `:2264-2266` |
| Savaş sonunda 100 göçmen sağsa şehir el değiştiriyor. **Galibiyet, saldırı türü ve başkent olup olmadığı denetlenmiyor.** Yağmayı kaybeden de 100 göçmeni sağ kalırsa şehri alıyor | `:1268-1280`; yardım metni galibiyet şart diyor: `v1/faq.php:93-94` |
| Casusluk, yağmayla aynı hesap: ordu savaşıyor ve kaynak taşıyor. Gözcü şartı yok. Her savaş raporu iki tarafın ordusunu zaten gösterdiği için ayrı bir değeri de yok | `:2208-2254`, `:1286-1287` |
| Savaş simülatörü var ve gerçek hesabı kullanıyor. Oyuncudan ham sayı dizileri istiyor | `v1/csim.php:42-76` |

### 7.4 Elle izlenebilir örnek

> **Sayılar uydurma örnektir.** Gerçek birim değerleri depoda yok. Yalnızca formül gerçektir.

Varsayım: iki taraf tek tür asker kullanıyor; can 20, saldırı 8. Bütün türlerde zırh 10, geliştirme yok, general yok. Saldıran 100 asker (can 2000, saldırı 800). Savunan 80 asker (can 1600, saldırı 640).

**Temel durum, tam saldırı**

- `TA` = 1600 / 800 x 0,90 = **1,80**
- `TS` = 2000 / 640 x 0,90 = **2,81**
- 1,80 < 2,81: saldıran kazanır. Kalan oranı = 1 - (1600 x 640) / (2000 x 800) x 0,90 x 0,90 = 0,4816. Saldıranda **49** asker kalır, savunanda 0.

**Aynı ordular, yağma:** saldıran %28,8, savunan %45 kaybeder. Saldıranda 72, savunanda yaklaşık 44 asker kalır. Saldıran her kaynaktan en çok 720 taşır.

**Tek şeyi değiştirince (tam saldırı)**

| Değişiklik | TA | TS | Sonuç |
| --- | --- | --- | --- |
| Temel | 1,80 | 2,81 | Saldıran kazanır, 49 kalır |
| Savunana %50'lik **sur** | 1,70 | 2,81 | Saldıran kazanır, **52** kalır. Sur saldırana yaradı |
| Savunana %50'lik kule | 1,80 | 1,88 | Saldıran kazanır, 23 kalır. Kule işe yaradı |
| Aynı kule + savunan "saldırı" düzeninde | 1,80 | 1,73 | Savunan kazanır, 18 kalır |
| Saldıran herhangi bir düzen seçer | 1,80 | 2,81 | Hiçbir şey değişmez |

**Sur yüzünden kaybetmek:** savunan 104 asker olsun. Sursuz `TA` 2,34 ve `TS` 2,16: savunan kazanır. %100'lük surla `TA` 2,08'e iner: **saldıran kazanır.**

**Okunuşu:** Patron'un istemediği "asker sayısı karşılaştırması" tam olarak bu. Oyuncunun seçtiği düzen boşa gidiyor, diktiği sur geri tepiyor ve rapor bunun nedenini söylemiyor.

---

## 8. Oyuncular arası etkileşim

| Konu | Durum | Kural | Kaynak |
| --- | --- | --- | --- |
| Acemi koruması | Var | Toplam nüfusu 120 ya da altındaki oyuncuya ordu gönderilemez. Korunan oyuncu başkasına saldırabilir | `v1/sendt.php:10-19`, `:48` |
| Kuşatma koruması | Var | İkiden fazla şehri olmayana kuşatma silahı gönderilemez. Göçmen ayrıca denetlenmiyor: tek şehirli oyuncunun tek şehri alınabilir | `v1/sendt.php:24`, `v1/func.php:1268-1280` |
| Güçlüye karşı zayıf, tekrar saldırı, gece ve tatil koruması | Bulunamadı | Hesap kilidi metinleri var ama kullanılmıyor (**adı var**) | Gönderme denetimleri: `v1/sendt.php:18-49`; metinler: `v1/language/tr.php:339-344` |
| Takviye | Var | Asker kalıcı olarak karşı tarafın oluyor; geri çağırma yolu bulunamadı. Farklı fraksiyona giden asker onun değerlerini alıyor | `v1/func.php:1301-1311` |
| İttifak | Var | Davetle katılım, tek kurucu tam yetkili. Rütbe yalnızca metin, yetki vermiyor. Üyeler birbirine saldıramaz | `v1/func.php:2503-2560`, `v1/rank_edit_.php:6-12`, `v1/sendt.php:18` |
| Savaş ilanı | Var | Tek taraflı. İki ittifak arasındaki ticareti kapatıyor | `v1/pact.php:7-8`, `v1/func.php:2590-2600`, `v1/trade.php:23-24` |
| Barış | **Yarım** | Teklif Türkçe başlıkla yazılıyor, kabul İngilizce başlık arıyor. Kabul hiçbir zaman gerçekleşmez; savaş ilanının anlaşmayla bitmesi mümkün değil | `v1/func.php:2585`, `:2610-2616`; v2: `v2/include/ronarazoro.php:2410`, `:2439-2446` |
| İttifak forumu | Var | Yalnızca v1 | `v1/forums_.php:6-12`, `v1/embassy.php:148` |
| Mesaj ve rapor | Var | Oyuncudan oyuncuya mesaj; savaş ve takviye raporu | `v1/writemsg_.php:3-12`, `v1/func.php:1723-1757` |
| Sohbet | **Yarım** | Odalar, fısıltı ve susturma çalışır durumda; menüde bağlantısı bulunamadı | `v1/chat_.php:6-53`, menü: `v1/antet.php:23-80` |
| Vekâlet | **Yarım** | Oyuncu bir vekil adı yazıyor; vekil kendi şifresiyle hesabı tam yetkiyle açıyor. Giriş formuna bağlantı bulunamadı | `v1/sit.php:4-13`, `v1/func.php:142-151`, `v1/profile_view.php:94` |
| Pazar teklifi | Var | Kaynak ve teçhizat takası. Tüccar sayısı = pazar seviyesi; tüccar başına 500 kaynak ya da 50 teçhizat | `v1/trade.php:12`, `v1/func.php:1494-1515` |
| Karşılıksız gönderi | Var | Savaşta olunmayan herkese bedelsiz kaynak ve teçhizat. Çoklu hesaba açık kapı | `v1/trade.php:13-36` |
| Tüccara satış | Var | Anında, %25-75 arası **rastgele** oran. Sunucu pazar binası aramıyor | `v1/npc_trade.php:11-15` |
| Terk edilen şehir | Var (v1) | İlk tıklayan bedelsiz, uzaklık şartı olmadan alıyor. Hesaplar arası şehir aktarmaya açık | `v1/abandon.php:7-11`, `v1/aquire_.php:7-10` |

### Dışarıdan güç dağıtan araçlar

| Araç | Ne yapıyor | Kaynak |
| --- | --- | --- |
| Piyango | Çalıştığında **her şehre** rastgele 100-200 teçhizat, 50-100 şövalye, 5 göçmen, tam altın ve bir kaynakta tam depo veriyor. Dosyada oturum ya da yetki denetimi görülmedi. Şehir başına dağıttığı için çok şehirli olan çok kazanıyor | `v1/piyango.php:13-60` |
| Puan verme | Yönetici seçtiği oyunculara puan ekliyor. Yalnızca görünür bir sayı, oyun gücü değil | `v1/g_points_.php:5-11` |
| Satın alma | Bulunamadı. Arandı: premium, sms, paypal, credit (tüm PHP, JS, HTML). Yalnızca ekip sayfası ve sayfalardaki reklam alanları çıktı | `v1/credits.php:8`, `v1/town.php:44` |

Pazar miktarında eksi sayı denetlenmiyor; bu, kaynak üretmeye açık (`v1/npc_trade.php:11-14`, `v1/trade.php:17`, `:33`). Eğitim ve silah üretiminde denetim var (`v1/train.php:6`).

---

## 9. Korunmaya değer olanlar

| Ne | Neden |
| --- | --- |
| Teçhizat zinciri (5) | Asker görünür bir emeğin ürünü: motto ile bire bir. Ticarete de anlam katıyor |
| Üç ayrı gelişim dalı (5) | Aynı birlik farklı yönde yetişebiliyor; birden çok stratejinin temeli |
| Şehrin küçük bir uzmanlıkla doğması (3) | Komşuyla ticaret için doğal neden |
| Vergi ve moral ikilemi (3) | Tek ekranda anlaşılan gerçek bir karar; yalnızca dengesi bozuk |
| Savaş simülatörü (7.3) | "Önceden kabaca okuyabilme" hedefinin karşılığı; arayüzü yenilenmeli |
| Seviyelenen general (7.2) | Savaşa kişilik katıyor; kaybın ardından yok olmayan bir emek |
| Gizli depo (4) | Çevrimdışı oyuncuyu koruyan sade bir karar |
| Kısa inşaat kuyruğu (1) | v2'nin 3 işlik sınırı günde bir iki girişe uygun bir başlangıç |
| Yerinde kullanılan mizah | Tahmin: hata ve çıkış metinlerindeki şakacı ton (`v1/language/tr.php:561`) oyunun ruhunun parçası. Metin taşınmaz, ton örnek alınır |

## 10. Eskimiş olanlar

| Ne | Neden |
| --- | --- |
| Tek toplamlı savaş (7) | Strateji bırakmıyor; düzen etkisiz, sur ters |
| Sayfa açılınca çözülen savaş (2) | Sonuç, kimin önce girdiğine bağlı |
| Galibiyetsiz ve başkent dahil fetih (7.3) | Tek gecede oyundan düşürebilir |
| Son saniyede bedelsiz iptal (6) | Sürekli çevrimiçi olana sahte saldırı avantajı |
| Nüfustan bağımsız altın, hiç acıkmayan ordu (3) | İki temel karar boşa düşüyor |
| Bedelsiz gönderi, kalıcı takviye, sahipsiz şehir (8) | Üçü de çoklu hesap kanalı |
| Rastgele askerî hediye (8) | Emeği değil, anı ve şehir sayısını ödüllendiriyor |
| Simge düzeyinde harita (6) | Büyük alan var, konumun anlamı yok |
| Flash arayüz | `v1/town.php:20`, `v2/include/flash/kbl.php:32-36`; tarayıcılar artık çalıştırmıyor |

## 11. v3'te gidilmek istenen yön

| Kaynak | Ne söylüyor |
| --- | --- |
| Tanıtım sayfası (`v2/index.html:15-19`) | Ortak, beklenmedik bir düşman; düşmüş bir kale; kabileleri birleştirecek kahraman; yenilenmiş mekanik vaadi |
| Patron'un anlatımı (`ledger/KAON-0001.md`) | Konuma, havaya, teçhizata ve duruşa dayalı savaş; yapay zekânın yönettiği karanlık güç; günde 30-60 dakika; emeğin karşılığı |

Tahmin: v3, oyuncuların yalnız birbirine karşı değil, ortak bir tehdide karşı da oynadığı bir dünya istiyordu. Bunun mekaniğine ait bir iz depoda bulunamadı. Eski fraksiyon adları `v2/register.php:71-73` içinde. Tahmin: en az biri başka bir çevrimiçi oyundaki yer adını çağrıştırıyor; yeniden kullanılmamalı.

Hedefe giden kararlar: [fark-analizi.md](fark-analizi.md).

## 12. Görülemeyenler

| Ne | Nerede arandı |
| --- | --- |
| Birim, bina, silah ve fraksiyon sayıları | `*.sql` dosyası, kurulum sayfaları (`v1/install.php`, `v1/install_.php`), tüm PHP. Kod bunları veritabanından okuyor (`v1/func.php:567-623`) |
| Tabloların tam yapısı | Aynı yerler. Kurulum yalnızca yönetici hesabı ve haritayı ekliyor (`v1/func.php:2712-2740`) |
| Flash dosyalarının içindeki kurallar | `kbl.swf`, `town.swf` derlenmiş dosya; içi okunmadı |
| v2'nin eksik sayfaları, v3 kodu | Depo dosya listesi |
