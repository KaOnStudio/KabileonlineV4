# Üretim planı: Travian ve Forge of Empires çıtası (KAON-0027)

**Durum: öneri.** Yön (izometrik 2.5B) Patron'un kararıdır (KAON-0027, P4). Bu belgedeki hat, araç ve kadro önerileri Patron onaylayana kadar karar değildir. Süre ve boyut sayıları tahmindir. Önceki hat önerisi [gorsel-yon.md](gorsel-yon.md) içindedir, bu belge onun yerini alır.

## Özet

- **Çıta:** Travian ve FoE'nin görselleri ışıklı, malzemesi okunan, ayrıntılı raster görsellerdir. Çıtayı altı ölçüte ayırdım (bölüm 1).
- **Mevcut durum:** Demirhane paftası altı ölçütün beşinde çıtanın çok altında kalıyor. Bu ekip ve telefon koşuluyla SVG bu çıtaya **ulaşamaz**. SVG arayüzde, simgelerde ve harita işaretlerinde kalır.
- **Tavsiye:** Blender'ı Python betiğiyle sürmek. Parça ve malzeme kütüphanesi kodda tutulur. Tek bir render şablonu kullanılır: ortografik 2:1 kamera ve sabit ışık. AO, kontur ve renk düzeltmesi Blender içinde yapılır, çıktı WebP olur. Agent betiği yazar, render'ı alır, çıkan resmi açıp görür ve düzeltir.
- **Neden:** Kalite tavanı ile yüzlerce varlıkta tutarlılığı birlikte veren ve agent'ın gerçekten yürütebildiği tek raster yol bu. Boyalı 2B insan çizer ister. Görüntü üreten YZ'de lisans ve tutarlılık belirsiz.
- **Dürüst sınır:** Bu hat ışıkta ve malzemede FoE'ye yaklaşır. El boyamasının inceliğine ulaşmayabilir. Sonraki örnek bunu ölçecek.
- **Araç eskalasyonu: evet.** Blender LTS, taşınabilir zip, `<araç klasörü>` altına. Tek komut izni gerekir (bölüm 4).
- **Uzman:** yeni `game-art-assets`: Blender Python ile model, malzeme ve izometrik render (bölüm 5).
- **Sonraki örnek:** Demirhane, 3 kademe × 2 halk, 256/128/64 px. Çıtayla yan yana karşılaştırma sayfası, telifli görsel konmaz (bölüm 6).

## 1. Çıtanın tarifi

Kaynaktan okunanlar şunlar. FoE ekibi 3D Studio Max, Maya ve Cinema 4D kullanmış. Hedef doğal bir görünüm, çizgi film abartısı yok. Palet kısıtlı, vurgular hedefli ("We did not want a style that seems sterile or plain"). Her çağın kendi biçim dili var [K1]. FoE'nin bir sanatçı portfolyosunda binanın "render sahnesi" için malzeme ayarlandığı yazıyor [A4]. Bu yüzden FoE binası boyanmış bir çizim değil, modellenip render edilmiş bir görseldir. Travian için kaynak okunamadı [K3]. Travian sütunu benim gözlemim, **doğrulanmadı**.

| Ölçüt | Travian (gözlem) | Forge of Empires | Bizim için sınanabilir eşik |
| --- | --- | --- | --- |
| Işık ve gölge | Yumuşak gün ışığı, zemine düşen yumuşak kenarlı gölge | Sabit render ışığı, köşelerde ortam gölgesi [K1, A4] | Tek anahtar ışık sol üstten gelir, gökyüzü dolgu verir. Yüzlerde geçişli ton, iç köşelerde AO, yumuşak kenarlı taban gölgesi. Gri tonda üç yüz ve AO seçilmeli |
| Malzeme dokusu | Taş, ahşap, saman ve kiremit ayrı okunur | Gerçekçi malzeme ayrıntısı [K1] | 256 px'te en az üç malzeme adıyla söylenebilmeli: duvar, çatı örtüsü, metal veya ahşap |
| Ayrıntı yoğunluğu | Binanın çevresinde eşya ve çit | "Structurally complex" binalar ve onlarca animasyon [K1] | 256 px'te 8-15 okunur öğe: çerçeveli kapı ve pencere, kenar pahı, 2-3 çevre öğesi. 64 px'te siluet bozulmamalı |
| Ölçek | Binalar insan ölçeğinde, kendi aralarında tutarlı | Aynı | Kapı yüksekliği her binada aynı birimdir. Eşyalar kapıya göre boyutlanır |
| Renk derinliği | Toprak tonları, sıcak ışık | Kısıtlı palet ve hedefli vurgu [K1] | Doygunluğu düşük malzeme renkleri. Işık sıcak, gölge soğuk. Halk rengi yalnızca vurgu alanında kullanılır |
| Seviye farkı | Bina, seviye eşiklerinde görünüş değiştirir | Her çağın kendi geometrisi ve biçim dili [K1] | Kademe yalnızca boyu değil, yapıyı ya da malzemeyi de değiştirir. 64 px gri tonda kademe ayırt edilmeli |

Türün ortak hattı da kaynakta yazıyor [K2]. Herkes aynı render şablonunu (aynı kamera ve ışık ayarları) kullanınca tutarlılık sağlanır ("You may share a same rendering template file across all the artists"). Render ihtiyacın üç katı boyda alınıp küçültülür ("always render at triple size of that you need"). Işık yönü bozulmasın diye görsel aynalanmaz, bina döndürülüp yeniden render edilir. Ardından 2B'de üstten boyama (paint-over) yapılır.

## 2. Mevcut hat çıtanın neresinde

`game/web/gorsel/ornek/demirhane-pafta.svg` dosyasını açtım. Puan 0-3 arasındadır, 3 çıta düzeyi demektir.

| Ölçüt | Paftada ne var (dosyadan) | Puan |
| --- | --- | --- |
| Işık ve gölge | Ton tek formülden geliyor: sol yüze %15, sağ yüze %35 düz koyu katman. Gölge %20 opaklıkta düz bir çokgen. AO, geçiş ve yumuşak kenar yok | 1 |
| Malzeme dokusu | Yok. Duvar tek düz renk (`--acik`). Malzeme yalnızca renk adı olarak var | 0 |
| Ayrıntı yoğunluğu | Bina başına 5-9 parça: gövde, çatı, kapı, motif, baca, örs, yan oda, kıvılcım. Pencere, pah ve çevre öğesi yok | 0-1 |
| Ölçek | Kapı 12 birim geniş, örs tablası 24 birim. Örs kapının iki katı genişlikte, ölçek bozuk | 0 |
| Renk derinliği | Halk başına 4 düz renk, ortak 3 renk. Sıcak-soğuk ayrımı yok | 1 |
| Seviye farkı | S2'de bir yan kutu, S3'te uzun baca ve üç elmas kıvılcım. Siluet kuralı işliyor ama malzeme değişmiyor | 1-2 |

**Paftada korunacak olanlar:** 2:1 ızgara doğru. İki halk gri tonda biçimden ayrılıyor (kubbe ve piramit, yuvarlak ve sivri köşe). "Her kademe siluetin tek eksenini değiştirir" kuralı 64 px'te çalışıyor. Bu üç kural yeni hatta aynen taşınır.

**SVG bu çıtaya ulaşabilir mi? Bu ekiple ulaşamaz.** Dört nedeni var:
1. Stil rehberi gradyanı, dokuyu ve filtreyi yasaklıyor. Gerekçe telefondaki çalışma zamanı maliyeti. Bu yasak kaldırılsa bile malzeme dokusunu vektörle vermek bina başına binlerce yol demek. Dosya 2-10 KB'tan yüzlerce KB'a çıkar, DOM da ağırlaşır.
2. Agent SVG'yi göremeden yazıyor. Bugünkü araç setinde SVG'yi resme çeviren bir araç yok, `visual` sonucu görmeden koordinat yazıyor. Blender'da ise render bir PNG dosyasıdır ve agent onu açıp görebilir. Kaliteyi asıl belirleyen bu görme ve düzeltme döngüsüdür.
3. Elle çizilen zengin vektörde açı ve ton dosyadan dosyaya kayar. Yüzlerce varlıkta tutarlılık düşüktür ([gorsel-yon.md](gorsel-yon.md), B.1).
4. Paftadaki zayıflığın sebebi kötü uygulama değil, seçilen dilin kendisi. Düz renk ve az parça bilerek seçilmişti. Çıta ise tam tersini, yani ışık, doku ve ayrıntıyı istiyor.

## 3. Çıtaya ulaşan hatlar ve tavsiye

| Hat | Kalite tavanı | Yüzlerce varlıkta tutarlılık | Varlık başı süre ve maliyet (tahmin) | Gereken araç | 64 px okunurluk | Dosya boyutu | Sürdürülebilirlik | Agent gerçekten yapabilir mi |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| A. Parça setinden SVG (bugünkü) | Düşük-orta | Yüksek | Bina başına 1 çağrı | Yok | İyi | 2-10 KB | İyi | Evet |
| B. Zengin SVG (gradyan, desen, çok yol) | Orta | Düşük | Bina başına 2-4 çağrı | Yok | Orta | 50-300 KB | Zayıf | Kör çizer, sınırlı |
| **C. Blender + Python: parça ve malzeme kütüphanesi, tek render şablonu** | Yüksek (ışık, AO, malzeme) | Çok yüksek. Kamera, ışık ve malzeme koddadır | Kurulum ve şablon 2-4 çağrı. İlk bina 3-5, sonrakiler 1-2 çağrı. Render başına dakikalar | Blender (Patron kararı) | İyi. 3× render edilip küçültülür | 256 px WebP 15-60 KB | İyi. Betikler metin olarak depoda durur, ışık tek yerden değişir | **Evet**. Betik yazar, render alır, PNG'yi görür |
| D. C + insan eliyle 2B üstten boyama | Çok yüksek, FoE düzeyi | Yüksek | C'ye ek olarak varlık başına insan saati | Blender ve boyama programı | Çok iyi | C ile aynı | Bir kişiye bağlı | Boyama kısmını yapamaz |
| E. Boyalı 2B dijital illüstrasyon (insan) | Çok yüksek | Çizere bağlı, orta | Varlık başına saatler, en pahalı yol | Boyama programı | Çok iyi | C ile aynı | Bir kişiye bağlı | **Hayır**. Agent piksel boyayamaz |
| F. Görüntü üreten YZ | Yüksek ama değişken | Düşük. Aynı halk motifini her seferinde tutturmak zor | Ücretli servis | Dış servis veya model | Değişken | C ile aynı | Servise bağlı | Araç ister. Lisans ve eğitim verisi belirsiz |

**Tavsiye: C.** Nedenleri:
- **Çıtaya yakınlık.** FoE'nin kendisi modelle ve render ile üretiliyor [K1, A4]. C aynı ailedendir. Işık, AO ve malzeme ölçütlerinde (1, 2, 5) çıtaya ulaşır.
- **Tutarlılık.** Türün tutarlılık yöntemi tek render şablonu [K2]. Bizde bu şablon bir Python dosyası olur. Kamera X 60°, Z 45° döner ve ortografiktir. Zemin karesi 2:1 çıkar, çünkü sin 30° = 0,5. Bugünkü ızgarayla aynıdır.
- **Agent'ın yapabildiği.** Model, malzeme (gürültü, tuğla ve voronoi düğümleri) ve render tamamen kodla yürür. Çıktı PNG olduğu için agent sonucu görüp düzeltebilir.
- **Lisans yükü yok.** Dokular prosedüreldir, dışarıdan doku indirilmez, kayıtta yalnızca "özgün, KAON" satırları olur. CC0 doku gerekirse [varlik-kayit.md](varlik-kayit.md) kuralıyla girer.
- **Bedel.** İndirme 2-10 KB'tan 15-60 KB'a çıkar. 10 bina × 3 kademe × 2 halk × 2 boyut yaklaşık 2-4 MB eder ve tarayıcı önbelleğinde durur. Raster görselin istemci bedeli (atlas, harita için PixiJS'e erken geçiş) mimarın [gorsel-yon-teknik.md](gorsel-yon-teknik.md) belgesindeki koşuludur. Bu konuda mimara açık soru var (bölüm 7).

**Neden diğerleri değil:**
- A ve B çıtaya ulaşmıyor (bölüm 2).
- D, C'nin üstüne bir insan ekler. Şirketin kadrosu agent'lardan oluşuyor. Patron bir çizer bulursa C'nin çıktısı D'ye girdi olur. Yani D, C'nin devamıdır, rakibi değildir.
- E, Travian görünümünün en doğrudan yolu ama agent bunu yapamaz (`capability_gap`).
- F'de lisans ve eğitim verisi sorusunu yanıtlayacak hukuki görüş sahibi yok. İki halkın motifinde tutarlılık zor. Çıta oyunları adıyla istem yazmak taklide kayar. Önerilmez.

**Dürüst sınır:** Koddan kurulan geometri kolayca "temiz ama oyuncak gibi" görünür. Ağaç, kumaş ve figür gibi organik biçimler en zor kısımdır. Ayrıntı yoğunluğu (ölçüt 3) yinelemeyle gelir. İlk örnekte FoE'den bir puan geride kalmak olasıdır. Bu yüzden karşılaştırma sayfası açık puan verir (bölüm 6).

### Hat adımları (C)

1. **Şablon:** sahneyi `.blend` dosyası değil Python betiği kurar, çünkü metin dosyası git'te farkı gösterir. İçinde kamera, sol üstten güneş, gökyüzü dolgusu, saydam arka plan ve sabit render ayarı vardır.
2. **Parça kütüphanesi (Python fonksiyonları):** duvar (taş, sıva, ahşap), çatı (kubbe, piramit, kırma), baca, kapı, pencere, kiriş, çit, fıçı, odun yığını, örs. Kenarlara pah (bevel) verilir. Halk farkı parametredir: Düğümlü yuvarlak, kubbe ve iç içe iki halka; Yamalı köşeli, sivri çatı ve dikişli kare yama ([stil-rehberi.md](stil-rehberi.md)). Halklara yeni bir özellik eklenmez.
3. **Malzeme kütüphanesi:** prosedürel düğümler. Halk başına dört renk [gorsel-dil.md](gorsel-dil.md) dosyasından gelir ve yalnızca vurgu, çatı ve motifte kullanılır.
4. **Render:** önce Cycles CPU, sabit örnek sayısı ve gürültü giderme. Belirlenimci olduğu ve GPU istemediği için seçildi. Makinede GPU varsa EEVEE denenir. Renk ve AO geçişleri alınır, kontur ve renk düzeltmesi compositor'da yapılır. Kontur yönteminin (compositor ya da Freestyle) kurulan sürümde bulunup bulunmadığı ilk betikte yoklanır.
5. **Boyut:** 3× render alınır (768 px), 2× (256 px) ve 1× (128 px) WebP çıkarılır, 64 px pafta için de küçültülür [K2].
6. **Sınama:** agent her render'ı açıp bölüm 1'deki eşik listesini doldurur. Pafta 256, 128 ve 64 px'te, renkli ve gri tonda hazırlanır.
7. **Kayıt:** yeni dosyalar teslimde listelenir. Yönetmen her birini [varlik-kayit.md](varlik-kayit.md) içine "özgün, KAON (Blender render)" diye girer.

## 4. Araç eskalasyonu girdisi

| Alan | İçerik |
| --- | --- |
| Araç | Blender, Windows x64, taşınabilir zip |
| Sürüm | Kurulum günü blender.org'daki güncel **LTS** sürümü. Arama özetinde 5.2.4 LTS görünüyor [A1], ama blender.org indirme sayfası 403 verdi, **doğrulanmadı**. LTS seçilmesinin nedeni: kılavuza göre LTS iki yıl desteklenir ve yeni özellik ya da API değişikliği almaz [A2]. Böylece betikler kırılmaz |
| Neden gerekli | Bölüm 2 ve 3. Çıtaya ulaşan, agent'ın yürütebildiği tek hat bu |
| Lisans | Kaynak deposundaki COPYING dosyası: "Blender uses the GNU General Public License, which describes the rights to distribute or change the code." ve "Apart from the GNU GPL, Blender is not available under other licenses." [K4]. GPL'in sürümü ve Blender ile üretilen çıktının hakları bu dosyada yazmıyor. blender.org lisans sayfası 403 verdi. **Kurulumdan önce o sayfa okunup kayda geçmeli.** Hukuki yorum yapmıyorum. Biz Blender'ı dağıtmıyoruz, depoya yalnızca kendi betiklerimiz ve çıktılarımız girer |
| Kurulum yeri | Zip `<araç klasörü>\blender-<sürüm>\` altına açılır. Kılavuza göre zip yönteminde Başlat menüsü öğesi oluşmaz ve yönetici izni gerekmez [A2] |
| C: koruması | Blender klasörünün yanına `portable` adlı bir klasör açılır. Kılavuza göre tercihler, başlangıç dosyası, eklentiler ve hazır ayarlar orada tutulur [A3]. Geçici dizin betik içinde şirket klasörü altına (`game/art/tmp/`) ayarlanır (`preferences.filepaths.temporary_directory`). Render doğrudan şirket klasöründeki hedef dosyaya yazılır. Blender'ın sistem TEMP'ine başka bir şey yazıp yazmadığı ilk çalıştırmada yoklanmalı |
| Taşınabilir sürüm | Var. Zip resmi dağıtımdır [A2]. Klasör silinince Blender da kalkar, işlem geri alınabilir |
| Agent nasıl çalıştırır | `<araç klasörü>\blender-<sürüm>\blender.exe --background --factory-startup --python-exit-code 1 --python <betik.py> -- <bina> <halk> <kademe>`. Blender'ın gömülü Python'u kullanılır, ayrı Python, pip ya da `.venv` gerekmez. Argüman adları bilgime dayanıyor, kılavuz sayfası 403 verdi. Kurulumda `blender.exe --help` ile doğrulanır |
| Gereken izinler | (1) Yalnızca bu `blender.exe` yoluna tek bir komut izni kuralı. Kuralı HR en dar biçimde yazar. (2) Yazma izni yalnızca şirket klasöründeki betik ve render çıktı dizinine. (3) Ağ yok: eklenti ve doku indirilmez. (4) Çıktı PNG ve WebP'yi okuma, bu izin bugün zaten var |
| Donanım | GPU şart değil (Cycles CPU). Disk ve süre ilk kurulumda ölçülür, bu belgede tahmin verilmedi |
| Depoya girmeyenler | Blender ikilisi, `portable` klasörü, 3× ara render'lar. `.gitignore` satırı CEO'nun ya da web uzmanının işidir |

## 5. Gereken üretici uzmanlık

`game-development-visual` yalnızca SVG ve CSS çizer, Blender ve boyalı illüstrasyon kapsamı dışındadır. [sanat-ekibi-plani.md](../org/sanat-ekibi-plani.md) içindeki ikinci dalganın `game-art-assets` satırı tam bu durum için yazılmıştı. Ön koşulu ise "SVG dışı hat ve araç onayı". Yeni bir ad uydurmuyorum. HR'a gidecek tanım:

**`game-art-assets` (departman `game-art`).** Blender'ı Python betiğiyle sürerek izometrik bina ve dekor varlığı modeller ve render eder.
- Render şablonunu (kamera, ışık, render ve compositor ayarı) betik olarak kurar ve korur.
- Parça ve prosedürel malzeme kütüphanesini [stil-rehberi.md](stil-rehberi.md) ve [gorsel-dil.md](gorsel-dil.md) dosyalarına bağlı kalarak yazar.
- Bina × kademe × halk varlıklarını modeller, 3× render alır, 2× ve 1× WebP çıkarır.
- Her render'ı açıp görür, bölüm 1'deki eşik listesiyle kendini denetler. Paftayı hazırlar: 256, 128 ve 64 px, renkli ve gri ton.
- Yeni dosyaları teslimde listeler. Kaydı yönetmen tutar.
- **Yapmaz:** yön ya da stil kararı (yönetmen), arayüz simgesi ve SVG (`visual`), ekran kodu (`web`), araç kurmak (Patron), dışarıdan varlık indirmek, görüntü üreten YZ kullanmak, ses.
- **Araç kuralı:** yalnızca bölüm 4'teki tek Blender komutu.

`visual` kapsamı değişmeden kalır: arayüz, kaynak simgeleri ve harita işaretleri SVG ile çizilir. `org/` altındaki plan dosyasını HR günceller. Ben oraya yazmıyorum.

## 6. Sonraki örnek ve karşılaştırma sayfası

**Varlık:** Demirhane, 3 kademe × 2 halk, toplam 6 render. Aynı binanın seçilmesinin nedeni eski paftayla doğrudan önce-sonra karşılaştırması yapılabilmesi. Kademe kuralları [gorsel-dil.md](gorsel-dil.md) içinde hazır.
- **Taban:** 2 × 2 karo, her kademede aynı.
- **Kademe:** S1'den S2'ye genişlik artar (yan oda), S2'den S3'e yükseklik (uzun baca ve kıvılcım). Bunlara ek olarak **öneri:** S1 ahşap ve sıva, S3 taş temel. Bu öneri gorsel-dil'e eklemedir, Patron onayı ister.
- **Ölçek:** örs kapıdan küçük olur.
- **Çevre öğeleri:** odun yığını, su teknesi, alet askısı. Bunlara kurgu anlamı yüklenmez.
- **Halk motifi:** yüzeyde kabartma ya da levha olarak verilir.

**Boyut:** 768 px render, 256 px (2×) ve 128 px (1×) WebP, 64 px pafta.

**Karşılaştırma sayfası:** `game/web/gorsel/ornek/karsilastirma.html`, tek ve statik bir dosya. Render'ı ve paftayı `game-art-assets` üretir. Sayfayı kimin yazacağını CEO atar.
1. **Çıta şeridi:** Travian ve FoE'nin resmi sayfalarına yalnızca bağlantı verilir, altında bölüm 1'deki altı ölçütün tarifi durur. Ekran görüntüsü ya da kopya depoya **konmaz**. Patron referansları yan sekmede açar.
2. **Üç sütun:** eski SVG (`demirhane-pafta.svg`), yeni render ve altı ölçüt için 0-3 puanı. Puanı yönetmen bölüm 2'deki gibi verir.
3. **Bağlam satırı:** köy zemininde birkaç karo üzerinde iki halkın S3'ü yan yana. Altında 64 px renkli ve gri tonda altı varlık.
4. **Bedel satırı:** dosya boyutları ve render süresi.

**Kabul önerisi:** her ölçütte puan en az 2 olmalı, gri tonda halk ve kademe ayırt edilmeli, 256 px WebP 60 KB'ı geçmemeli. Son söz Patron'un gözüdür. Bu kabul önerisi CEO'nun kabul kriterinin yerine geçmez.

## 7. Stil rehberiyle çelişkiler

[stil-rehberi.md](stil-rehberi.md) SVG hattına göre yazılmıştı. Bu plan onaylanırsa aşağıdaki maddeler değişir. Rehberi örnek kabul edildikten sonra yeniden yazarım. Şimdi sessizce üzerine yazmıyorum.
1. **"Gradyan, doku, bulanıklık yok; düz renk":** render hattında doku ve yumuşak gölge zorunludur. Sahne varlıkları için kalkar, arayüz SVG'si için kalır. Yasağın gerekçesi telefondaki çalışma zamanı maliyetiydi. Raster görselde bu maliyet çalışma zamanında değil, üretim sırasında ödenir.
2. **Ton formülü (%15 ve %35 katman):** yerini şablondaki sabit ışık alır. İlke (tek ışık, sol üst) korunur.
3. **Kontur (3 ve 1,5 birim, `round` ve `miter`):** render'da piksel cinsinden yeniden tanımlanır. Halklar arasındaki köşe farkı modelin geometrisine geçer.
4. **Dosya boyutu (2-10 KB):** 15-60 KB WebP olur. Atlas ve harita için PixiJS'e erken geçiş kararı mimarındır, [gorsel-yon-teknik.md](gorsel-yon-teknik.md) belgesine bağlı açık sorudur.
5. **48 px ve 64 px eşiği:** açık soru olmaya devam ediyor (`game-design-player-experience`).

## Kaynaklar

Okuma tarihi 2026-12-16. K ile işaretlenenler sayfanın kendisinden, A ile işaretlenenler yalnızca arama özetinden alındı.

- K1: Forge of Empires sanat ve tasarım haberi: https://mmohuts.com/news/forge-of-empires-discusses-art-and-design/
- K2: İzometrik varlık hazırlama: https://gamedeveloper.com/design/how-to-prepare-isometric-assets-for-your-games
- K3: Travian 2B sanatçı röportajı: https://blog.travian.com/tw/2018/08/interview-kaj-new-buildings-path-to-pandora (sertifika hatası verdi, **okunamadı**)
- K4: Blender COPYING: https://raw.githubusercontent.com/blender/blender/main/COPYING
- A1: Sürüm listesi: https://www.softpedia.com/get/Multimedia/Graphic/Graphic-Editors/Blender.shtml (ikinci el)
- A2: Windows kurulumu (zip, LTS): https://docs.blender.org/manual/en/latest/getting_started/installing/
- A3: Dizin düzeni (`portable`): https://docs.blender.org/manual/en/5.2/advanced/blender_directory_layout.html
- A4: FoE sanatçı portfolyoları: https://gustavnordgren.artstation.com/projects/8elW16 ve https://manuel_vormwald.artstation.com/projects/1NyV28
- 403 verdi, okunamadı: https://www.blender.org/download/ , https://www.blender.org/about/license/ , komut satırı kılavuzu

## 8. İlk render turu (KAON-0027)

Tarih 2026-12-16. Puanı sanat yönetmeni verdi, bölüm 1'deki eşiklere göre, 0-3. Puanlar sayfada da var: `game/web/gorsel/ornek/karsilastirma.html`. Çıta (Travian, FoE) sayfaları bu turda açılmadı; karşılaştırma bölüm 1'deki yazılı tarife göre. Travian sütunu hâlâ gözlem, doğrulanmadı.

**Neyi açıp gördüm:** Düğümlü S1, S2, S3 ve Yamalı S1, S2, S3 (256 px), iki işçi, odun yığını, tekne, altı bina için 64 px gri. **Açmadığım:** 128 px dosyalar, renkli 64 px dosyalar (yalnızca Düğümlü işçi açıldı), ortam ve Yamalı işçinin 64 px'i. **Ölçmedim:** piksel parlaklığı, gölge rengi, kapı-işçi oranı. Bu araçla piksel ölçülemiyor; ilgili puan notlarında "gözle" yazıyor.

### Puan tablosu

| Ölçüt | Eski SVG | Yeni render | Gerekçe (render'dan) |
| --- | --- | --- | --- |
| Işık ve gölge | 1 | 2 | Sol üst sıcak güneş (betikte 1,0-0,88-0,70), sağa yumuşak taban gölgesi, kubbe ve baca gövdesinde geçişli ton, kapı altında koyulaşma. Gri 64 px'te üç yüz tam seçilmiyor: çatı ve gövde parlaklığı yakın |
| Malzeme dokusu | 0 | 2 | Taş döşeme çatı, sıva, ahşap kuşak ve kapı, tuğla ya da taş baca adıyla söylenir. Çatı iki halkta da tek ve aynı tür desen; kiremit sırası yok. FoE'nin "gerçekçi ayrıntı"sı değil |
| Ayrıntı yoğunluğu | 0-1 | 2 | 256 px'te yaklaşık 12 öğe: çerçeveli pencere, kapı kasası, kuşak, tepe süsü, baca, örs, odun, tekne, işçi, kıvılcım (S3). Pah var. Zemin kaidesi ve çit yok |
| Ölçek | 0 | 2 | Örs kapıdan çok küçük, tekne ve odun kapıya göre makul. Kapı her kademede aynı birim (betikte `DOOR_H`). İşçi gözle kapıdan biraz kısa; betikteki "isci_boy~1,68" sabit yazı, ölçüm değil |
| Renk derinliği | 1 | 2 (sınırda) | Krem ve tuğla sıcak, malzeme doygunluğu düşük, halk rengi çatıda ve vurguda. Betikte gökyüzü dolgusu soğuk mavi, ama gölge gözle nötr koyu görünüyor; soğuk fark zayıf |
| Seviye farkı | 1-2 | 2 | S2'de yan oda, S3'te taş temel, taş ve daha uzun baca, kıvılcım: yapı ve malzeme değişiyor. 64 px gri'de S1, S2 ve S3 ayrılıyor; S2 ile S3 farkı yalnızca baca boyu ve yan odanın temeli, küçük |

Eski puanlar bölüm 2'deki tablodan alındı, değiştirilmedi. Hiçbir ölçüte 3 verilmedi: bina temiz ve oyuncak gibi, el boyası inceliği yok; bölüm 3'teki dürüst sınır doğrulandı.

### Kabul önerisi kontrolü (bölüm 6)

- **Her ölçüt en az 2:** 6 ölçütte 6'sı geçti. Renk derinliği sınırda (ölçülmedi); ölçümde 1'e düşerse tek eksik o olur.
- **Gri tonda halk ve kademe ayırt edilmeli:** halk evet (kubbe ve piramit çatı, iki halkta farklı silüt). Kademe evet, S2-S3 sınırda.
- **256 px WebP 60 KB altında:** evet. En büyüğü Yamalı S3, 17.754 bayt (manifest).
- Son söz Patron'un gözüdür; bu kontrol kabul kriterinin yerine geçmez.

### P15 ek ölçütleri (gülümsetiyor mu: puan verilmedi, Patron'un gözü)

| Ölçüt (stil-rehberi, P15) | Sonuç |
| --- | --- |
| İşçi oranı (baş büyük, gövde kısa) | Karşılandı, hatta fazla: boy gözle 2-2,5 baş, eşik 3-3,5 baş; bebeksi |
| İşçi ölçeği (kapının yaklaşık 0,8'i) | Betik 1,68 / 2,0 = 0,84 diyor, ölçülmedi; gözle uygun |
| Duruş | Bir kol havada (alet), ağırlık tek bacakta, yüz hafif yukarıda: karşılandı. 64 px'te şapka, baş ve gövde okunuyor, kalkık kol ayrı seçilmiyor |
| Halk farkı | Düğümlü yuvarlak kubbe şapka, Yamalı sivri koni şapka, ikisinde sarı bant vurgu: karşılandı, yeni özellik yok |
| Yüz | 256 px'te göz ve burun seçiliyor; ağız eğrisi çok ince, okunurluğu Patron değerlendirir |
| Sıcak ışık | Karşılandı (güneş rengi, krem ve tuğla tonları). Soğuk gölge zayıf (yukarıda) |
| Ortam parçası | Odun yığını ve tekne var, bina siluetini bozmuyor, 256 px'te okunuyor. Kasıtlı düzensizlik: odunda yamuk kütük (betik satır 420-421), görüntüde sağda öne çıkık; teknede yok |

### Bir sonraki turda düzeltilecekler (en çok 6)

1. **Gri tonda yüz ayrımı:** sağ yüzün albedosunu yaklaşık %10-15 koyulaştır ya da güneş açısını kıs; betiğe sol yüz, sağ yüz ve çatı için ortalama parlaklık çıktısı ekle, üçü arasında en az bir kademe fark ara.
2. **Soğuk gölge:** gölge rengini piksel örnekle; nötr çıkarsa gökyüzü dolgu gücünü ya da mavisini artır, hedef: gölge sıcak yüzden belirgin soğuk.
3. **Çatı malzemesi:** iki halkta aynı taş döşeme deseni. Çatı için sıralı (kiremit ya da çıta) bir malzeme ekle, halk farkı biçimde kalsın (kubbe ve piramit); motif eklenmez.
4. **Ölçek ölçümü:** `isci_boy~1,68` sabit yazısını sınırlayıcı kutudan hesaplanan değerle değiştir; işçi boyu kapı yüksekliğinin 0,8 ±0,05'i, çıktı manifest'e yazılsın. Oran için baş %10 küçülsün ya da gövde uzasın (hedef 3 baş).
5. **Zemin ve çevre:** binanın altına küçük kaide (toprak ya da ot) ve bir çit ya da alet askısı ekle; ayrıntı yoğunluğunu 3'e yaklaştırır, 64 px'te silinebilir kalsın.
6. **Kademe S2-S3 farkı:** S3'ün baca boyunu ve taş temel bandını 64 px gri'de iki kademe okunacak kadar belirginleştir (kademe kuralı tek eksen kalır, [gorsel-dil.md](gorsel-dil.md)).
