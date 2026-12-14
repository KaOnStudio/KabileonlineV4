# Eski sürüm: savaş çözümü, oyuncular arası etkileşim ve sonuçlar

## Özet

- Savaş çözümü iki sürümde aynı: can ve saldırı toplamları, zırh ortalaması. Birlik düzeni, yükselti, hava ve konum hesapta yok; sur ters, kule doğru yönde çalışıyor.
- Savaş sonrası kurallar: kayıp, yağma, bina hasarı, general ve şehir el değiştirme. Galibiyet ve başkent denetlenmiyor.
- Oyuncular arası etkileşim: acemi koruması, ittifak, takviye, yarım kalmış barış ve sohbet, pazar ile bedelsiz gönderi; dışarıdan güç dağıtan piyango ve puan araçları.
- Sonda korunmaya değer ve eskimiş olanların listesi, v3 yönü ve görülemeyen kaynaklar var.
Ana belge: [eski-surum-inceleme](eski-surum-inceleme.md)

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