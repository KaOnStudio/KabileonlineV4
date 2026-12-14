# Fark analizi: eski sürümden bugünkü hedefe

## Özet

- **Omurga taşınabilir:** şehir, beş kaynak, teçhizat zinciri, gelişim dalları, ittifak, pazar.
- **Dört şey baştan tasarlanmalı:** savaş, haritanın anlamı, çevrimdışı oyuncunun korunması, yapay zekâ gücü. İlk üçünün eski karşılığı hedefle çelişiyor, dördüncüsünün karşılığı yok.
- Bu belge karar vermez. Her konu için seçenek, öneri ve gerekçe verir.
- 18 tasarım kararı çıktı. Bunların 6'sı Patron'un açık sorularına bağlı. Henüz listede olmayan 4 yeni soru en altta.
- Sayı geçen her yerde değer **başlangıç varsayımıdır**.

## Giriş

Direktif: KAON-0001. Dayanak: [eski-surum-inceleme.md](eski-surum-inceleme.md) ve `ledger/KAON-0001.md` içindeki Patron anlatımı.

> **KAON-0003 notu (2026-12-13):** Patron'un yanıtları bazı önerileri değiştirdi; aşağıdaki metin o günkü hâliyle duruyor. **Geçersiz:** sezon (T11, T15'teki "sezon boyunca" ölçüsü) ve "başkent alınamaz" (T8). **Değişti:** T6, yerine [uyuyan-oyuncu-onerisi.md](uyuyan-oyuncu-onerisi.md) (Patron'un onayını bekliyor); T8'de fetih artık çok günlük kuşatma, lojistik ve şehir yıkımıyla birlikte düşünülür; T15'te üçüncü güç ödül de verir. **Doğrulandı:** üçüncü gücü yalnızca yapay zekâ yönetir, baskısı güçlüye daha çoktur (T15). Ayrıntı: [gerilimler.md](gerilimler.md).

## 1. Hedef ile eski sürüm yan yana

| Patron'un istediği | Eski sürümdeki hâli | Açık | Karar |
| --- | --- | --- | --- |
| Birden çok geçerli strateji | Asker sayısı karesel belirleyici, birlikler arası üstünlük yok | Büyük | T1, T2 |
| Yükselti ve konum | Yok; harita alt türleri yalnızca resim | Yok | T3 |
| Hava | Yok | Yok | T4 |
| Teçhizat | Var ama yalnızca eğitim maliyeti | Orta | T2 |
| Saldırı ya da savunma duruşu | Seçenek var; saldıranda etkisiz, savunanda dolaylı | Büyük | T5 |
| Günde 30-60 dakika | Gece koruması yok, savaş giriş anına bağlı, son anda iptal bedelsiz | Büyük | T6, T7, T10 |
| Üçüncüsü yapay zekâ olan üç fraksiyon | Üçü de oyuncuya açık, farkları yalnızca sayı | Büyük | T14, T15 |
| Parayla ve araçla öne geçilmemesi | Satın alma yok; bedelsiz gönderi, kalıcı takviye ve rastgele hediye var | Orta | T12, T16 |
| Emeğin karşılığı | Teçhizat zinciri güçlü; tek yenilgi her şeyi silebiliyor | Orta | T8 |
| Orta halli tek sunucu | 2500 karelik harita, sayfa açılınca hesap | Küçük | T7, T13 |

## 2. Savaş

### T1. Savaş nasıl çözülsün?

| Seçenek | Artı | Eksi |
| --- | --- | --- |
| A. Eski formülü düzelt, çarpan ekle | En ucuz | Bütün etkiler tek sayıda erir; oyuncu neden kaybettiğini göremez |
| B. **Aşamalı savaş:** menzil, çarpışma, takip | Her etken belli bir aşamada görünür; elle hesaplanabilir | Üç küçük kural seti ister |
| C. Oyuncunun birlik oynattığı taktik savaş | En derin | Çevrimiçi olmayı zorunlu kılar; 30 dakikaya sığmaz |

**Öneri: B.** Hava menzil aşamasını, konum çarpışmayı, hız ve duruş takibi etkiler. Rapor her aşamayı ayrı söyler. Sonuçta şans olmamalı: eski savaş da şanssızdı ve simülatör bu yüzden çalışıyordu.

### T2. Teçhizat savaşa nasıl girsin, birlikler birbirine nasıl üstün olsun?

| Seçenek | Artı | Eksi |
| --- | --- | --- |
| A. Eskisi gibi yalnızca eğitim maliyeti | Basit | Teçhizat kararı savaşta görünmez |
| B. Sabit üstünlük çemberi (mızrak > atlı > okçu > mızrak) | Hemen anlaşılır | Teçhizattan bağımsız, çabuk ezberlenir |
| C. **Üstünlük teçhizattan gelir:** mızrak atlıyı durdurur, kalkan oku keser, ağır zırh yağmurda yavaşlar | Var olan zincire anlam verir | Teçhizat türü az tutulmalı |

**Öneri: C**, ilk sürümde en çok 6 savaş teçhizatıyla. Eski sürümün en iyi fikri savaşın merkezine taşınır.

### T3. Yükselti ve konum

| Seçenek | Artı | Eksi |
| --- | --- | --- |
| A. Her karenin yükseklik değeri | Ayrıntılı | Haritada okunması zor |
| B. **Dört arazi sınıfı:** ova, orman, tepe, geçit | Bir bakışta okunur; yükselti "tepe" olarak yaşar | Daha kaba |
| C. Yalnızca şehrin konumu önemli | En basit | Yol seçimi anlamsız kalır |

**Öneri: B.** Her arazi **tek** ve farklı bir şeyi değiştirir (örnek: tepe savunanın menzilini, orman atlı takibini). Yol araziye göre uzamalı ki konum gerçek bir karar olsun.

### T4. Hava

| Seçenek | Artı | Eksi |
| --- | --- | --- |
| A. Savaş anında rastgele | Sürprizli | Kaybettiren şans; emek ilkesine aykırı |
| B. **Bölgesel ve önceden duyurulan hava** (varsayım: 24 saatlik tahmin) | "Yarın sis var, okçuyu beklet" kararı doğar | Tahmin ekranı ister |
| C. Yalnızca mevsim | Basit | Günlük karar üretmez |

**Öneri: B**, üç havayla başla: açık, yağış, sis. Tahmin varış saatini kapsamalı; saldıran da savunan da aynı bilgiyi görür.

### T5. Duruş

Eski sürümde düzen boşa seçiliyordu. Seçenekler: (A) kaldır, (B) **üç duruş: saldırı, denge, savunma**, (C) birlik başına ayrı duruş.

**Öneri: B.** Duruş bir yüzde değil, bir takas olmalı. Örnek: saldırı duruşu çarpışmada güç verir, takipte kaybı artırır. Saldıran da savunan da seçer. C, az zamanı olan oyuncuyu ekran başında tutar.

## 3. Çevrimdışı oyuncu ve kayıplar

### T6. Uyuyan oyuncu nasıl korunsun? ([soru 6](patrona-sorular.md))

| Seçenek | Artı | Eksi |
| --- | --- | --- |
| A. Herkese aynı saatte gece ateşkesi | Basit, adil görünür | Vardiyalı çalışanı korumaz; bitiş anında yığılma olur |
| B. **Oyuncunun seçtiği 8 saatlik koruma** (haftada en çok bir kez değişir) | Her yaşama uyar | Saldırı sırasında açılarak kullanılmamalı |
| C. Yalnızca kayıp sınırı | En serbest | Kötü haberle uyanma sürer |

**Öneri: B ile kayıp sınırı birlikte.** Yoldaki saldırı korumadan etkilenmez; koruma sırasında varacak saldırı baştan gönderilemez. Korunan oyuncu da o sürede saldıramaz.

### T7. Sonuç ne zaman belirlensin?

Seçenekler: (A) eskisi gibi sayfa açılınca, (B) **varış anındaki durum esas alınarak**.

**Öneri: B.** Kural şudur: sonuç, kimin ne zaman girdiğinden bağımsızdır. Nasıl hesaplanacağı mimarinin işidir. Ayrıca iptal, ancak yolun ilk bölümünde yapılabilmeli (varsayım: ilk %25) ve ordu geldiği süre kadar sürede dönmeli.

### T8. Yenilgi ne kadar acıtsın? ([soru 7](patrona-sorular.md))

| Konu | Öneri | Gerekçe |
| --- | --- | --- |
| Asker kaybı | Kaybedenin bir bölümü yaralı olarak döner (varsayım: %30) | Aylık emek bir gecede silinmemeli |
| Yağma | Aynı hedefe art arda saldırının getirisi düşer | Zayıf oyuncu düzenli gelir kapısı olmaz |
| Fetih | Galibiyet şart, başkent alınamaz, hazırlığı birden çok gün sürer ve görünür | Eskisi tek dalgada ve yenilgiyle bile mümkündü |
| Sur ve kule | Zırh yönü düzeltilmiş yeni modelde, birbirinden ayrı iki iş yapar | Eski hata taşınmamalı |

## 4. Ekonomi ve günlük oyun

### T9. Ekonomi ikilemleri

| Konu | Seçenekler | Öneri |
| --- | --- | --- |
| Vergi | Sabit getiri; **nüfusla orantılı getiri**; vergiyi kaldır | Nüfusla orantılı. Bedel de getiri de şehirle büyür, ikilem her dönemde yaşar |
| Ordunun bakımı | Hiç acıkmaz; açlıktan ölür; **açken eğitim durur, moral düşer** | Üçüncüsü. Gerçek bir sınır olur, ama tatildeki oyuncu ordusunu kaybetmez |
| Yoldaki ordu | Tavanda sayılmaz; **sayılır** | Sayılır; eski boşluk kapanır |
| Altın | Yalnızca vergi; **vergi ve ticaret** | İkincisi. Ekonomi oyuncusuna savaşsız yol açar |

### T10. Günde 30-60 dakika

| Seçenek | Artı | Eksi |
| --- | --- | --- |
| A. Sınırsız kuyruk | Az giriş yeter | Karar kalmaz |
| B. Tek iş, sürekli giriş | Karar sık | Bekleme oyunu; bot kazanır |
| C. **Kısa kuyruk** (varsayım: 3 iş) ve bir günü karşılayan depo | Günde iki giriş yeter | Süre ayarı dikkat ister |

**Öneri: C.** Sınama ölçütü: günde iki kez giren oyuncu, sürekli girenin ilerlemesinin en az %85'ine ulaşmalı (varsayım). Akışın kendisi oyuncu deneyimi belgesinin işidir.

### T11. Geç katılan ve öne geçen

Eski sürümde tek eşik vardı: 120 nüfusa kadar koruma. Korunan oyuncu saldırabiliyordu.

Seçenekler: (A) tek eşik, (B) **süre ve güç farkına bağlı kademeli koruma**, (C) yalnızca sezonla sıfırlama.

**Öneri: B, ayrıca sezon** ([soru 5](patrona-sorular.md)). Korunan oyuncu saldırırsa koruması biter. Çok güçsüze saldırının getirisi azalır. Geç katılan, sezonun yaşına göre hızlandırılmış inşa alır; hazır güç almaz.

### T12. Çoklu hesap ve ticaret

| Kanal | Öneri |
| --- | --- |
| Karşılıksız gönderi | Günlük sınır ve değer dengesi; yalnızca ittifak içinde, sınırlı yardım |
| Takviye | Asker sahibinin kalır, bakımını o öder, geri çağırabilir |
| Sahipsiz şehir | Bedelsiz alınamaz; yerleşim kuralına uyar |
| Vekâlet | Yalnızca ittifak üyesine, süreli; saldırı, gönderi ve fetih yapamaz |
| Tüccara satış | Sabit ve görünür oran; şans yok |

**Gerekçe:** hesap yasağı tek başına yetmez. Kural, ikinci hesabın **kazancını** kaldırmalı.

## 5. Dünya, fraksiyonlar ve üçüncü güç

### T13. Harita boyutu ([soru 13](patrona-sorular.md))

Eski harita 1008 şehir yeri veriyordu. Seçenekler: (A) aynı boy, (B) **oyuncu sayısıyla açılan bölgeler**, (C) çok büyük sabit harita.

**Öneri: B.** Az oyuncuda harita boş, çok oyuncuda sıkışık kalmaz. Yeni gelen, kendi yaşıtlarının yanına düşer.

### T14. Oyuncu fraksiyonları nasıl ayrışsın? ([soru 10](patrona-sorular.md))

| Seçenek | Artı | Eksi |
| --- | --- | --- |
| A. Eskisi gibi yalnızca sayı farkı | Dengesi kolay | Hissedilmez |
| B. **Ortak taban, fraksiyon başına iki özel kural** | Kimlik verir, dengelenebilir | Her kuralın karşılığı olmalı |
| C. Tümüyle ayrı birlik ve binalar | En zengin | Hobi projesi için fazla |

**Öneri: B.** İki taraf da her stratejiyi oynayabilmeli; fark "nasıl" olmalı, "ne kadar güçlü" değil. Hangi kuralın hangi fraksiyona yakışacağı anlatı belgesinden sonra seçilir.

### T15. Yapay zekâ gücü ([soru 8](patrona-sorular.md), [soru 9](patrona-sorular.md))

Eski karşılığı yok. En riskli karar budur: yanlış kurulursa en iyi oyuncunun başarısı herkesi cezalandırır.

| Seçenek | Artı | Eksi |
| --- | --- | --- |
| A. Gücü ve baskısı herkese aynı | Basit | Yeni oyuncu ezilir |
| B. **Gelişimi en iyi oyuncuya bağlı, baskısı hedefin gücüne göre** | Patron'un isteğine uyar, geridekini korur | İki ayrı ayar ister |
| C. Sabit takvimle büyür | Öngörülebilir | En iyi oyuncuya göre ayarlanmaz |

**Öneri: B.** Önerilen sınırlar:

- **Gelişim:** en iyi oyuncunun gücünü gecikmeyle izler (varsayım: 3 gün önceki değerin %90'ı). Ani sıçramaya anında yanıt vermez.
- **Baskı:** bir hedefe gönderdiği güç, hedefin kendi savunmasıyla orantılıdır (varsayım: en çok %80'i; en güçlü onda birde %110'a kadar).
- **Bilgi:** yalnızca bir oyuncunun da görebileceğini görür; gözcü gönderir, hava tahminini okur.
- **Mantık:** saldırısının nedeni raporda yazar (örnek: "deposu dolu, gözcüsü yoktu"). Kazanamayacağı savaşa girmez.
- **Uyarı:** hedefini oyuncunun bir oturumuna yetecek kadar önceden belli eder.

> **Örnek, varsayım değerlerle:** en iyi oyuncunun gücü 1000, yeni oyuncunun savunması 50. Karanlık gücün toplamı yaklaşık 900 olur. Yeni oyuncuya en çok 40, en iyi oyuncuya en çok 1100'lük ordu yöneltmek ister; toplamı yetmediği için en fazla 900 gönderebilir.

**Kötüye kullanım:** en iyi oyuncu gücünü saklayarak karanlık gücü yavaşlatabilir. Önlem: ölçü anlık ordu değil, sezon boyunca ulaşılan en yüksek güç olsun.

### T16. Emek dışı ödüller

Eski piyango her şehre rastgele asker dağıtıyordu. Seçenekler: (A) rastgele askerî hediye, (B) **yalnızca süs ve anı ödülü**, (C) hiç ödül yok.

**Öneri: B.** Gülümsetir, dengeyi bozmaz. Günlük giriş zorunluluğu yaratan ödül zinciri olmamalı.

## 6. İttifak ve ertelenebilecekler

| Karar | Seçenekler | Öneri ve gerekçe |
| --- | --- | --- |
| T17. İttifak ve diplomasi | Eskisi gibi tek kurucu yetkili; **görev bazlı yetki, çalışan barış ve ateşkes**; tam diplomasi | İkincisi. Barış eski sürümde hiç kabul edilemiyordu. Karanlık güce karşı ortak savunma, ittifakların ilk ortak işi olur |
| T18. Deniz, general, casusluk | Hepsi ilk sürümde; **general ve gözcü ilk sürümde, deniz sonra**; hepsi sonra | İkincisi. General savaşa yüz verir. Casusluk ancak savaş raporu gözcüsüz her şeyi göstermezse değer kazanır. Deniz ikinci bir savaş modeli demektir |

## 7. İki stratejinin ayakta kalması

Önerilerin tümü seçilirse beklenen tablo. Sayısal kanıt değildir; 4. adımdaki kural belgesinde örnek savaşla sınanacak.

| | Tüccar savunmacı | Hızlı akıncı |
| --- | --- | --- |
| Gelir | Ticaret, nüfus vergisi | Yağma |
| Konum | Tepe, dar geçit | Ovaya açılan yol kenarı |
| Güçlü yanı | Menzil ve sur; açık hava | Hızlı takip; sis |
| Zayıf yanı | Yavaş; pazar yolu kesilebilir | Tekrarlanan yağmanın getirisi düşer, ordusu pahalı |
| Karşılığı | Siste ve ovada yakalanır | Hava açıkken tepeye saldırırsa erir |

## 8. Patron'un yanıtlaması gerekenler

### Zaten sorulmuş olanlar

| Karar | Soru |
| --- | --- |
| T6 Gece koruması | [6](patrona-sorular.md) |
| T8 Şehir kaybı | [7](patrona-sorular.md) |
| T11 Sezon | [5](patrona-sorular.md) |
| T13 Oyuncu sayısı | [13](patrona-sorular.md) |
| T14 İthaf fraksiyonları | [10](patrona-sorular.md) |
| T15 Üçüncü güç | [8](patrona-sorular.md), [9](patrona-sorular.md), [12](patrona-sorular.md) |

Gerçek denge sayılarını görmek ayrıca [2](patrona-sorular.md) numaralı soruya bağlı.

### Yeni sorular

`patrona-sorular.md` dosyasına eklenmek üzere CEO'ya bildirildi.

| # | Soru | Önerim |
| --- | --- | --- |
| Y1 | Depodaki v2.0 eksik: pazar işlemi, mesaj, rapor ve giriş sayfaları yok. Tam kopyası duruyor mu? | Yoksa v1 sayfaları ve v2'nin farkları birlikte esas alınır |
| Y2 | v2'de general ve deniz ekrandan kaldırılmış. Bilerek mi, vakit yetmediği için mi? İkisini de özlüyor musun? | General dönsün, deniz sonraki sürüme kalsın |
| Y3 | Eski piyango herkese asker ve altın dağıtıyordu. Böyle sürpriz günler oyunun sevilen bir parçası mıydı? | Sürpriz kalsın, ama askerî güç değil süs ve ortak etkinlik versin |
| Y4 | Eski sürümde morali yükselten yapı gerçek bir ibadethaneydi. Yeni oyunda gerçek bir inanca bağlı yapı olsun mu? | Olmasın; moral meydan, çeşme ya da şenlik gibi yöresel bir yerden gelsin |

Diğer bütün kararlar (T1-T5, T7, T9, T10, T12, T16-T18) ekip içinde verilebilir. Yeni sorulardan Y2 T18'i, Y3 T16'yı etkiler.
