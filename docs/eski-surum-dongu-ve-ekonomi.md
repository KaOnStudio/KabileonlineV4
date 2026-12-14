# Eski sürüm: sürümler, oyun döngüsü, ekonomi ve binalar

## Özet

- Depodaki iki sürüm farkı, oyun döngüsü ve zamanın nasıl işlediği; kaynak, ekonomi, bina, birlik ve teçhizat ile harita ve hareket kuralları.
- Öne çıkan: teçhizat zinciri sunucuda çalışıyor. Vergi-moral ikilemi v1'de işliyor, v2'de katsayı yüzünden dengesiz.
- Adı var ama işlevi yok olanlar: kuşatma atölyesi ve liman hızlandırma değeri, v2'de günlük hediye.
- Savaş çözümü ve oyuncular arası etkileşim ayrı belgede; bu parçada yalnızca tespitler var.
Ana belge: [eski-surum-inceleme](eski-surum-inceleme.md)

---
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

