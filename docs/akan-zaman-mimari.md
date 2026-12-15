# Akan zaman: ekran teknolojisi ve sunucu hesap yolu

Direktif: KAON-0022. **Durum: öneri.** Kalıcı teknoloji kararı Patron'da bekliyor ([teknoloji-karari.md](teknoloji-karari.md)); bu belge onu değiştirmez, yalnızca prototip için yol gösterir. Sunucu işletimi işletme ekibi'nındır, burada yoktur.

## Özet

- **Ekran:** Mevcut React + Vite istemcisine satır içi SVG ve CSS ekle. Çizim kütüphanesi ya da oyun motoru gerekmez.
- **Sunucu:** Döngü (tick) yok. Kaynak "son durum + hız × geçen süre" diye hesaplanır; biten işler (kuyruk) zamanı gelince sırasıyla işlenir.
- **Tutarlılık:** İstemci aynı saf fonksiyonu çalıştırıp sayıyı saniyede bir tahmin eder. Sonucu sunucu belirler; istemci her olayda sunucudan yeniden okur.
- **Düzeltme:** İş emri "düz TS" diyor ama `game/package.json` React 19 kullanıyor. Öneri bu gerçek duruma göre yazıldı.
- **Açık soru (CEO):** Geliştirme planının 10. kalemi "istemcide kural hesabı yok" diyor. Burada istemci tahmin yapıyor. Bölüm 2.4'te nedenini yazdım; kabul ölçütünü ben değiştirmiyorum.

## 1. Ekran teknolojisi

### 1.1 Ne çizilecek?

Bir köy görünümü olacak: onlarca bina ve onlarca işçi, saniyede bir değişen birkaç sayı. Oyunun geri kalanı menü, form ve tablodan oluşuyor. Hedef türde (Travian, OGame) ekranın çoğu formdur. Saniyede 60 kare çizilen, binlerce nesneli bir sahne yok.

### 1.2 Seçenekler

| | A. React + satır içi SVG/CSS | B. Elle yazılmış Canvas 2D | C. PixiJS (WebGL) | D. Phaser (oyun motoru) |
| --- | --- | --- | --- | --- |
| Performans | Birkaç yüz öğeye kadar rahat. Saniyede bir güncelleme hiç yük değil | Binlerce öğe | On binlerce öğe | On binlerce öğe; fizik, sahne, ses de var |
| Erişilebilirlik (WCAG 2.2 AA) | Bina bir öğedir: odaklanır, adı okunur, klavyeyle seçilir | Piksel. Ekran okuyucu için ayrıca paralel DOM gerekir | B ile aynı; yardımcı katmanı kısmi | B ile aynı; formlar yine DOM'da yazılır |
| Paket boyutu | Ek paket yok | Ek paket yok | Yüz KB'lar mertebesi, gzip (ölçülmedi) | Pixi'nin birkaç katı (ölçülmedi) |
| Test | Mevcut DOM testleri ve otomatik a11y taraması doğrudan çalışır | Ekran görüntüsü karşılaştırması gerekir | B ile aynı | B ile aynı, artı motorun döngüsü |
| Öğrenme ve bakım | Yok; bugünkü yığın | Orta: çizim, tıklama ve odak kodunu elle yazarız | Orta; React ile iki ayrı çizim dünyası olur | Yüksek; motorun düzeni uygulamayı sarar, formlar yine React'te kalır |
| Tek kişilik ekibe uygunluk | En uygun | Gereksiz iş | Gerekince ve yalnızca bir parça için | Uygun değil |

### 1.3 Harita ileride gelirse

1000 oyunculu bir dünya haritası bir anda bütünüyle çizilmez. Ekranda yalnızca görünen kare kadar parça olur, örneğin 15 × 15 = 225 hücre. Bu SVG için sorun değildir. Geniş yakınlaştırmada binlerce nesne gerekirse **yalnızca harita bileşeni** Canvas'a ya da PixiJS'e geçer. Sınır nettir: harita "görünen kare" verisini alır ve "hücre seçildi" olayını verir. Uygulamanın geri kalanı değişmez. Bu yüzden haritayı bugünden bir motorla kurmaya gerek yok.

### 1.4 Öneri (prototip)

**Prototipte köy, mevcut React istemcisinde satır içi SVG ve CSS ile çizilir; çizim kütüphanesi ya da oyun motoru eklenmez.**

Kodcu için notlar:

- **Saat:** Ekranda tek bir saat kancası olur (ör. `useOyunSaati`), saniyede bir oyun zamanını verir. Sayı bileşenleri bu zamanı saf fonksiyona verip gösterir. Yalnızca sayılar yeniden çizilir; köyün SVG'si her saniye yeniden kurulmaz.
- **Bina:** Her bina bir SVG `<g>` öğesidir. Ya içinde odaklanabilir bir öğe (`<a>` ya da `role="button"`, `tabindex="0"`) vardır, ya da üstüne konan bir HTML düğmesi. Adı ve seviyesi erişilebilir addadır. Aynı işler köyün altındaki yapı listesinden de yapılabilir.
- **İşçi hareketi:** CSS animasyonuyla yapılır. `prefers-reduced-motion` açıksa durur.
- **Duyurular:** Saniyede bir değişen sayılar `aria-live` içine **konmaz**; yoksa ekran okuyucu durmadan konuşur. Yalnızca olaylar duyurulur: "Odun deposu doldu", "Depo büyütmesi bitti".
- **Durum rengi:** "Depo dolu" yalnızca renkle anlatılmaz; yanında metin ya da simge de olur.
- **Görseller:** SVG parçaları ayrı dosyalarda durur. Böylece ırk görünüşü yalnızca dosya değiştirerek gelir (7. kalem).

## 2. Sunucuda sürekli üretim

### 2.1 Seçenekler

| | A. Döngü (tick) | B. Tembel hesap (okunurken ya da olay anında) | C. B + zamanı gelen olay kuyruğu |
| --- | --- | --- | --- |
| Nasıl | Her N saniyede bir bütün köyler güncellenip yazılır | Kayıtta değer, hız ve an tutulur. Değer, okunduğu anda formülle bulunur | Kaynak B gibi hesaplanır. Kuyruğun biten işi kendi bitiş anında işlenir |
| Adil zaman | N kadar kayar; çevrimdışı köy de bekler | Kesin. Ama biten bir iş hızı değiştirdiğinde onu bilmesi gerekir | Kesin: her olay olması gereken anda, sırasıyla işlenir |
| 1000 oyuncuda yük | N = 1 sn ise saniyede 1000 yazma, çoğu boşa | Yazma yalnızca oyuncu bir şey yaptığında | B'ye ek olarak biten iş başına bir yazma |
| Test | Saatle iç içe; zor | Saf; saat dışarıdan verilir | Saf; olay sırası testle sınanır |
| Hız çarpanı | Döngü sıklığıyla karışır | Tek dönüşüm: oyun zamanı | B ile aynı |

**Öneri: C.** Bu yol, teknoloji kararındaki düzenle de uyumludur: saf kural, saat dışarıdan verilir, "vakti gelen var mı?" diye soran zamanlayıcı vardır. Sürekli açık bağlantı da gerekmez.

### 2.2 Hesap yolu (kodcu için)

1. **Kayıt:** Her kaynak için `miktar` (tam sayı, binde bir birimle; kayan noktada birikim hatası olmasın diye), `hiz` (saatte), `kapasite` ve `sonAn` (oyun zamanı, ms) tutulur. Kuyruktaki her iş için `bitisAni` (oyun zamanı) ve tekil bir `istekKimligi` tutulur.
2. **Saf çekirdek:** `ilerlet(durum, hedefAn, kural) → durum` fonksiyonu yazılır. Bitiş anı `hedefAn` anına kadar olan işleri bitiş sırasıyla gezer. Her biri için önce kaynakları o ana getirir: `min(kapasite, miktar + hiz × süre)`. Sonra işi uygular (kapasite artar, hız değişir) ve sonuna kadar sürer. Saate, veritabanına ya da hız çarpanına bakmaz.
3. **Depo dolma anı** ayrı bir olay değildir; `min` bunu kapatır. "Ne zaman dolar?" sorusunu yine saf bir fonksiyon yanıtlar: `(kapasite − miktar) / hiz`. Bunu ekran gösterir.
4. **Her istek** önce köyü `şimdi` anına ilerletir, sonra eylemi doğrular ve uygular, ardından tek veritabanı işleminde yazar. Depo büyütme: bedel o anda düşülür, iş kuyruğa `bitisAni` ile girer.
5. **Çift istek:** `istekKimligi` tekildir; ikinci gelen istek ilk yanıtı alır. Ayrıca "köy başına aynı anda tek depo büyütmesi" kuralını veritabanı tekilliği korur. İstemcideki kilit tek başına yetmez.
6. **Zamanlayıcı:** Saniyede bir, bitiş anı geçmiş işi olan köyleri sorar (`bitisAni` üzerinde dizin) ve onları ilerletir. Prototipte tek oyuncu olduğu için bu zorunlu değildir; okurken ilerletmek yeter. Köyler arası olay (savaş, ticaret) gelince zorunlu olur: o olayın iki ucu da aynı ana ilerletilip sırayla işlenir.

### 2.3 Hız çarpanı (yalnızca prototip)

- Çekirdek yalnızca **oyun zamanı** bilir. Gerçek zamanı oyun zamanına sunucudaki tek bir saat nesnesi çevirir: `oyunAni = capaOyun + (gercekAn − capaGercek) × carpan`.
- Hız değiştiğinde (0, 1, 2, 3 ya da 5) önce köy o ana ilerletilir. Sonra çapa yeni ana taşınır ve yeni çarpan yazılır. Duraklatmak çarpanı 0 yapmaktır. Böylece hız değişse de geçmiş üretim değişmez.
- Hız ayarı, "günü çevir" gibi `--deneme` bayrağının arkasındadır. Canlı oyunda çarpan her zaman 1'dir, ayar kapalıdır.
- **Test edilecek değişmez kural:** 0'dan t'ye tek adımda ilerlemek ile k adımda ilerlemek aynı sonucu verir. Örnek: 10 saniye 1x, ardından 10 saniye 5x, toplam 60 saniyelik oyun üretimi eder. Duraklatılmışken hiçbir sayı değişmez.

### 2.4 İstemci ile tutarlılık

- Sunucu her yanıtta şunları döner: kaynak anlık görüntüsü, `sonAn`, çarpan, çapa, kuyruk bitiş anları ve sunucu saati.
- İstemci, kendi saatiyle sunucu saati arasındaki farkı bir kez hesaplar. Saniyede bir, **çekirdekteki aynı `ilerlet` fonksiyonunu** çağırarak gösterir. Kod ortak modülden gelir; kural iki kez yazılmaz.
- Tahmin yalnızca gösterir, hiçbir şeyi belirlemez. Her eylem sunucuya gider ve sunucu kendi hesabıyla yanıt verir.
- İstemci şu durumlarda yeniden okur: bir kuyruk işinin bitiş anı geçtiğinde, sekme yeniden görünür olduğunda, hız değiştiğinde ve sapma birikmesin diye dakikada bir. WebSocket gerekmez.
- Neden plan 10. kalemle çelişmiyor: oradaki yasak, sonucun istemcide hesaplanmasıdır (yarının sonucu). Burada istemci yetkili hesabı tekrar etmiyor, yalnızca görüntüyü canlandırıyor. Yine de CEO'nun bu okumayı onaylaması gerekir.

### 2.5 1000 oyuncu için kaba yük (tahmin, ölçülmedi)

Oyuncu başına saatte 5 kuyruk işi bitse, 1000 oyuncu için saniyede yaklaşık 1,4 olay işlenir. Buna oyuncu eylemleri eklenir. Tek PostgreSQL ve tek süreç bunu rahat taşır. Döngüyle aynı iş saniyede 1000 yazma olurdu. Sistemi izleyen yapay zekâ da aynı `ilerlet` fonksiyonuyla herhangi bir anın durumunu okur; ona ayrı bir döngü gerekmez.

## 3. Açık sorular

1. **CEO:** 10. kalemdeki "istemcide kural hesabı yok" ölçütü, gösterim için ortak saf fonksiyonla yapılan tahmine izin verecek biçimde mi okunacak?
2. **Patron:** Teknoloji kararı "gün dönümü" üzerine kuruludur ve "saniyelik gerçek zamana dönersek yeniden bakarız" der. Akan üretim, kararın tek uygulama + PostgreSQL + saf çekirdek düzenini **değiştirmiyor**. Değişen yalnızca zamanın birimi; bunu `game-design-systems` uzmanının çelişki listesiyle birlikte görmek gerekir.
