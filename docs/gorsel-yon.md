# Görsel yön ve üretim hattı (KAON-0025)

**Durum: yön onaylandı (KAON-0027), hat yerini `docs/uretim-plani.md` aldı.** Aşağıdaki B bölümü (SVG hattı) tarihsel kayıttır. Teknik bedel [gorsel-yon-teknik.md](gorsel-yon-teknik.md) belgesinden alındı, burada yeniden hesaplanmadı. Süre ve boyut sayıları tahmindir.

## Özet

- **Tavsiye (A):** vektörle çizilmiş izometrik 2.5B. 2:1 dimetrik ızgara, düz renk, sabit ışık yönü, üç ton yüz.
- **Neden:** köy ile harita aynı ızgarayı kullanır, yükselti haritada çizimin kendisinden okunur, teknik bedeli düz 2B ile aynıdır (React + satır içi SVG), telefonda hafiftir ve bugün araçsız üretilir.
- **Hat (B):** ortak parça setinden kurulan SVG. Bir kez çizilen kutu, çatı, baca ve motif parçaları her binada yeniden kullanılır, halk farkını CSS sınıfı açar. Araç gerekmez.
- **Seçilmeyenler:** düz 2B yükseltiyi ve yerleşimi göstermez. Raster izometrik ve Blender araç kurulumu ister, indirmeyi büyütür. 3B en pahalı seçenektir. Pixel art telefonun kesirli ölçeğinde bulanıklaşır. CC0 setleri iki halkın dilini taşımaz.
- **Araçla seçenek (Patron'a karar):** Blender ile render. Bugün önerilmiyor. Ayrıntı B.3'te.
- **Çelişki:** mevcut 9 bina izometrik değilse yeniden çizilir (bkz. [stil-rehberi.md](stil-rehberi.md), Çelişkiler).
- Lisans kaydı: [varlik-kayit.md](varlik-kayit.md). Bugünkü 15 dosyanın hepsi "özgün, KAON".

## A. Yön: 2B, izometrik 2.5B, 3B

### Tür örnekleri

| Oyun | Kaynaktan okunan | Bize dersi |
| --- | --- | --- |
| Travian | Tarayıcıda çalışan, kalıcı dünyalı, çok oyunculu gerçek zamanlı strateji oyunu. Köyde bir merkez ve çevresinde 18 kaynak alanı var. Bir eleştirmen önce "ilkel çizgi film" demiş, sonra "functional rather than beautiful" | Türde oyuncuyu tutan şey okunurluktur, süs değil. Köy, sabit yuvaları olan bir yerleşim planıdır |
| Forge of Empires | Tarayıcı, iOS ve Android'de oynanıyor. "More than 50% of players play the game on mobile devices." | Telefon birinci ekrandır. Varlık 64 px'te okunmalıdır |
| Illyriad | Tarayıcıda şehir kurulan, kalıcı dünyalı bir strateji oyunu (2010) | Tür bugün de tarayıcıda yaşıyor |
| Genel izometrik | Oyunlarda en yaygın açı, 2:1 piksel oranlı dimetrik izdüşümdür. Zemin kenarı yatayla arctan(1/2) ≈ 26,565° açı yapar | Ölçü uydurmayız, türün ortak ızgarasını kullanırız |
| Tarayıcıda izometrik HTML5 | Masaüstü ve mobil web için yapılmış izometrik bir HTML5 oyununun ekibi, işin yaklaşık yarısının CSS olduğunu yazmış | DOM ve CSS ile izometrik gerçekçi bir yoldur |

Doğrulanmadı (yalnızca bilgim): Forge of Empires'ın şehri ön-render izometrik, Travian'ın köyü hafif perspektifli resimli 2B. Kaynaklar bu sayfalarda görünümü yazmıyor.

### Karşılaştırma

| Ölçüt | Düz 2B (bugünkü) | Vektör izometrik 2.5B | Raster izometrik 2.5B | Gerçek zamanlı 3B |
| --- | --- | --- | --- | --- |
| Tür uyumu (köy, harita, savaş) | Köy olur. Harita için ayrı bir tepeden görünüm dili gerekir | Köy ve harita aynı ızgarayı kullanır, yükselti karo boyu olarak görünür | Vektördekiyle aynı | Kamera serbesttir, ama tür bunu istemez |
| İstemci ve telefon | En hafif seçenek | 2B ile aynı. Ek iş: derinlik sırası ve elmas biçimli tıklama alanı | DOM'da çalışır. Harita için PixiJS'e erken geçilir, 2× görsel gerekir | Pili ve ısıyı en çok bu tüketir, Three.js ister |
| İndirme | Yapı başına 2-10 KB | Yapı başına 2-10 KB | 1-5 MB, atlas gerekir | Birkaç MB'tan onlarca MB'a |
| Üretim maliyeti | Düşük | Düşük-orta. Çizim mevcut parçaları dizmeye iner | Orta-yüksek. Her seviye yeniden render ister | En yüksek |
| Bugün araçsız üretilebilir mi | Evet | Evet | Hayır, Blender gerekir | Hayır |
| Küçük ekranda okunurluk | İyi | İyi. Üç ton yüz derinlik verir | Çok iyi, ama 64 px'te ayrıntı kaybolur | Kameraya bağlı |
| **Sonuç** | Yedek | **Tavsiye** | Araçla, sonra | Önerilmez |

**Neden düz 2B değil:** Bugün en ucuz yol odur, ama savaşta yükselti ve konum kuraldır ([oyun-yonu.md](oyun-yonu.md), KAON-0001). Düz 2B'de harita için ikinci bir görsel dil gerekir. İzometride ise aynı ızgara hem köye hem haritaya yeter. Fark tek seferlik bir maliyettir: mevcut binalar yeniden çizilir.
**Neden raster değil:** Kalite tavanı daha yüksek olsa da indirme mimarın tahminiyle on kat ve daha fazla büyür. Ayrıca her yeni seviye ya da halk render ister ve bu, kurulu olmayan bir araca bağlıdır.
**Neden 3B değil:** Tür kamera döndürmeyi istemiyor. Bedeli en yüksek seçenek budur (mimarın eşik 3'ü).

## B. Üretim hattı

### B.1 Karşılaştırma

| Yöntem | Kalite tavanı | Yüzlerce varlıkta tutarlılık | Varlık başı süre ve maliyet (tahmin) | Gereken araç | 64 px'te okunurluk | Dosya boyutu | Sürdürülebilirlik |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Elle SVG (her bina sıfırdan) | Orta-iyi, çizerin elinde | Düşük. Açı ve ton her dosyada kayar | Bina × 3 seviye × 2 halk için 1-2 çizim çağrısı | Yok | İyi | 2-10 KB | Zayıf. Bir ölçü değişince her dosya elle düzeltilir |
| **Parça setinden SVG** | Orta-iyi | Yüksek. Açı, ton ve kontur paylaşılan parçalardadır | İlk set 2-3 çağrı, sonrası bina başına 1 çağrı | Yok | İyi | 2-10 KB (`<use>` ile daha küçük) | İyi. Ton bir yerde değişir, hepsine yansır |
| Kodla sprite ve pixel art | Orta. Küçük ölçekte cana yakın | Orta. Palet sabit, ama piksel kararları elle verilir | Yüksek. Piksel piksel çizim, model için zor bir iş | Yok, ama CSS `image-rendering` ve tam sayı ölçek gerekir | Tam sayı ölçekte iyi, kesirli ölçekte bulanık | Küçük PNG | Orta. Her boyut ayrı çizim ister |
| Blender Python ile model ve izometrik render | Yüksek. Gerçek ışık ve gölge | Çok yüksek. Kamera ve ışık betikte sabittir | Kurulumdan sonra düşük. İlk kurulum, model ve doku işi yüksek | Blender ve onu çalıştıracak komut izni (Patron'a karar) | İyi, ama ince ayrıntı kaybolur | Sprite başına 20-80 KB, 2× | Orta. Hat bir araca ve bir kişiye bağlanır |
| Shader ve prosedürel doku | Zemin ve suda yüksek, binada düşük | Yüksek (formül) | Orta. Her etki ayrı kod | WebGL ya da PixiJS. SVG filtresi mimarın koşuluna ters | Zemin için iyi | Çok küçük | Zayıf. Bina dili olarak uygun değil |
| CC0 kütüphaneleri | Pakete bağlı, çoğu zaman iyi | Paket içinde yüksek, bizim dilimizle düşük | Arama ve varlık başına lisans okuma | Yok | Pakete bağlı | Pakete bağlı | Zayıf. Halk motifi yok, başka oyunlarda da görülür |

### B.2 Önerilen hat: parça setinden SVG (araçsız, şimdi)

1. **Set:** izometrik kutu, kubbe ve sivri çatı, yuvarlak ve köşeli baca, örs, kapı, halka ve yama motifi. Her parça `<symbol>` olarak çizilir, binalar `<use>` ile dizer. Yüzlerin tonu tek bir kuraldan gelir ([stil-rehberi.md](stil-rehberi.md)).
2. **Halk farkı:** tek dosyada iki halkın parçaları durur, `data-halk` ve CSS hangisinin görüneceğini seçer. Bugünkü düzen korunur.
3. **Sınama:** her teslimde bir pafta hazırlanır: 64 px'te, gri tonda, iki halk yan yana. Sonra [varlik-kayit.md](varlik-kayit.md) satırları eklenir.
4. **Ölçek:** elle dizmek hata üretmeye başlarsa set küçük bir TypeScript üreticisine çevrilir. Bugün gerek yok.
5. **Çizen:** `game-development-visual`. Yeni uzman gerekmez ([sanat-ekibi-plani.md](../org/sanat-ekibi-plani.md)).

### B.3 Araçla seçenek (Patron'a karar)

Blender, yalnızca daha yüksek ayrıntı istenirse ve önce kurulumu onaylanırsa devreye girer. Sabit kamera (2:1 dimetrik), sabit ışık ve halk başına malzeme betikte tutulur. Bedeli üç kalemdir: kurulum ve komut izni, ikinci dalgada varlık uzmanı, harita için PixiJS'e erken geçiş. Bu seçenek önerilmiyor. B.2 ile kurulan ızgara ve ışık yönü korunduğu için sonradan geçiş yine mümkündür.

### B.4 CC0 kullanımı

Ana dil için kullanılmaz. Gerekirse yalnızca dolgu öğesi (taş, ot) için ve yalnızca [varlik-kayit.md](varlik-kayit.md) kuralıyla alınır. Kenney ve Poly Haven sayfaları CC0 diyor. Kenney ayrıca paketin kendi lisans dosyasına bakılmasını istiyor. OpenGameArt'ın sayfası okunamadı, o kaynak `belirsiz` sayılır.

## Kaynaklar

Okuma tarihi 2026-12-15.

- Travian: https://en.wikipedia.org/wiki/Travian
- Forge of Empires: https://en.wikipedia.org/wiki/Forge_of_Empires
- Illyriad: https://www.wikipedia.org/wiki/Illyriad (yalnızca arama özetinden)
- 2:1 dimetrik açı: https://www.wikipedia.org/wiki/File:Isometric_camera_view_30_degrees_color.png ve https://en.wikipedia.com/wiki/Quarter_view (yalnızca arama özetinden)
- HTML5 izometrik: https://developers.facebook.com/blog/post/2012/04/17/making-a-speedy-html5-game/ (yalnızca arama özetinden)
- Lisans sayfaları: [varlik-kayit.md](varlik-kayit.md), Kütüphane notları
