# Stil rehberi (KAON-0025)

**Durum: öneri.** Patron yönü onaylayana kadar karar değildir. Yön ve hat seçiminin gerekçesi [gorsel-yon.md](gorsel-yon.md) dosyasında. Bu rehber palet, biçim ve seviye kuralını [gorsel-dil.md](gorsel-dil.md) dosyasından alır, hiçbirini değiştirmez. Yalnızca izdüşüm, ışık, ton ve kontur kuralını ekler.

**Render hattı notu (KAON-0027, P12/P15):** Patron Blender render hattını seçti. Bu yüzden aşağıdaki "Yön", "Işık ve ton", "Yapılmayacaklar" ve "Örnek teslim" maddelerinin bir kısmı sahne varlıkları için geçersizdir; hangileri olduğu en sondaki "Render hattında geçersiz kurallar" tablosundadır. Arayüz SVG'si için bu maddeler aynen geçerlidir.

## Yön
- **Izgara:** 2:1 dimetrik izometri. Zemin kenarı yatayla 26,565° açı yapar, dikey kenarlar dik kalır. Bir karo 64 × 32 birimdir, bir kat 16 birim yüksekliktir.
- **Renk:** düz renk alanları kullanılır. Gradyan, doku, bulanıklık ve SVG filtresi kullanılmaz (filtre mimarın telefon koşuludur).
- **Boyut:** tasarım 1× ölçekte yapılır. En küçük gösterim 64 px genişliktir. Siluet ve seviye farkı bu boyutta okunmalıdır.

## Palet ilkesi
- Her halkın dört rengi vardır: ana, açık, çatı, vurgu ([gorsel-dil.md](gorsel-dil.md)). Yeni bir halk rengi eklenmez.
- Ortak renkler: çizgi `#2a2118`, kâğıt `#fffdf8`, örs ve metal için `#5b4b3a`.
- **Malzemeden renge:** duvar açık renkle, çatı çatı rengiyle, baca ana renkle çizilir. Motif, kıvılcım ve bayrak vurgu rengindedir.
- İki halkın ana renkleri parlaklıkça neredeyse aynıdır. Ayrımı biçim taşır, renk yalnızca yardımcıdır. Gri tonda da okunmalıdır.

## Işık ve ton
- **Işık yönü:** sol üstten gelir, her varlıkta aynıdır.
- **Yüz tonları:** üst yüz malzeme rengindedir. Sol yüze üstten %15, sağ yüze %35 opaklıkta `#2a2118` katman biner. Ton bu tek kuraldan gelir, elle seçilmez. Halk rengi CSS ile değişse de kural geçerli kalır.
- **Gölge:** taban gölgesi `#2a2118` renginde, %20 opaklıkta, bulanıklıksız düz bir çokgendir. Gövdenin sağ yüz tabanından 16 birim sağa ve aşağı düşer.
- **Kontur:** `#2a2118`. Dış siluet 3 birim, iç kenar 1,5 birim kalınlıkta. Köşe birleşimi Düğümlü'de yuvarlak (`round`), Yamalı'da sivridir (`miter`). Bu, yuvarlak ve köşeli biçim ayrımının uzantısıdır.

## Halkların ayrımı
Dayanak yalnızca [gorsel-dil.md](gorsel-dil.md) ve adlardır: Düğümlü yuvarlak, kubbe ve iç içe iki halka; Yamalı köşeli, sivri çatı ve dikişli kare yama. Motife bir anlam yüklenmedi.

| | Düğümlüler | Yamalılar |
| --- | --- | --- |
| Çatı | kubbe | sivri piramit |
| Baca | silindir, ağzı elips | kare kesitli kutu |
| Motif | iç içe iki halka, yüzün düzlemine yatırılmış | dikişli kare yama: kesik çizgi, `stroke-dasharray` 2 2 |
| Köşe | yuvarlak | sivri |

**Açık öneri, kurgu uzmanının onayı gerekir; örnek teslimde uygulanmaz.** [kurgu.md](kurgu.md) Düğümlü için "ikincisi birincisinden iyi", Yamalı için "ikincisi hep başka çıkar" diyor. Buna göre Düğümlü'de seviye aynı parçayı büyütebilir, Yamalı'da her seviye farklı bir parça ekleyebilir.

## Arayüzle uyum
Sahne izometriktir, arayüz düz ön görünüştür. Kaynak simgeleri gibi arayüz öğeleri izometrik çizilmez. Arayüz ile sahne aynı çizgi rengini ve aynı kontur oranını paylaşır. Halk rengi arayüzde yalnızca vurgu olarak kullanılır. Ekran düzeni `game-design-player-experience` uzmanınındır.

## Yapılmayacaklar
- Gradyan, filtre ve bulanıklık kullanılmaz. 1 birimden ince çizgi kullanılmaz. Metin çizimin içine gömülmez.
- Anlam yalnızca renkle verilmez. Kırmızı-yeşil çifti kullanılmaz.
- Gerçek bayrak, arma ya da gerçek bir topluluğa ait motif çizilmez. Referans oyunların görseli örnek diye kopyalanmaz.
- Kayda girmemiş ya da `belirsiz` durumdaki varlık kullanılmaz ([varlik-kayit.md](varlik-kayit.md)).

## Örnek teslim: Demirhane, 3 seviye, 2 halk
Neden Demirhane: siluetinde iki eksen var (geniş yan oda, uzun baca), seviyeleri [gorsel-dil.md](gorsel-dil.md) içinde tam üç tane (yan oda; daha uzun baca ve kıvılcım).

- **viewBox:** `0 0 128 160`. Taban 2 × 2 karo, her seviyede aynıdır, böylece köydeki yerleşim değişmez. Taban elması: üst (64,96), sağ (128,128), alt (64,160), sol (0,128).
- **Karolar** (üst, sağ, alt, sol köşe): arka (64,96) (96,112) (64,128) (32,112); sol (32,112) (64,128) (32,144) (0,128); sağ (96,112) (128,128) (96,144) (64,128); ön (64,128) (96,144) (64,160) (32,144).
- **Çizim sırası:** arkadan öne. Önce gölge, sonra arka, sol ve sağ karodakiler, en son ön karodakiler.

| Parça | Ölçü | S1 | S2 | S3 |
| --- | --- | --- | --- | --- |
| Ana gövde (arka karo) | Boy 32 (2 kat). Üst yüz (64,64) (96,80) (64,96) (32,80) | var | var | var |
| Çatı | Kubbe: taban elipsi merkez (64,80), yarıçap 24 × 12, tepe y=60. Piramit: tepe (64,52) | var | var | var |
| Kapı | Sağ yüzün sol yarısı, 12 geniş, 18 yüksek, tabanı yüz tabanında | var | var | var |
| Motif | Sağ yüzün sağ yarısının üstü, 10 birim | var | var | var |
| Örs (ön karo) | Gövde: taban 16 × 8 elmas, boy 10. Tabla: 24 × 12 elmas, boy 4. Merkez (64,144) | var | var | var |
| Baca | Taban 16 × 8, merkez (80,80) | tepe y=40 | tepe y=40 | tepe y=16 |
| Yan oda (sol karo) | Boy 16 (1 kat). Üst yüz (32,96) (64,112) (32,128) (0,112). Çatı halkına göre küçük kubbe ya da sivri | yok | var | var |
| Kıvılcım | Vurgu renginde üç elmas, her biri 4 × 2, y 4-14 arası | yok | yok | var |

**Okunurluk kuralı:** her seviye siluetin yalnızca bir eksenini değiştirir. S1'den S2'ye genişlik artar, S2'den S3'e yükseklik.

**Teslim paftası:** 3 seviye × 2 halk, 64 px ve 128 px boyutta, bir de gri tonda. Kabul edilmesi için gri tonda halk ve seviye siluetle ayırt edilmeli. Yeni dosyalar [varlik-kayit.md](varlik-kayit.md) içine girer.

## Çelişkiler ([gorsel-dil.md](gorsel-dil.md) ile)
1. **İzdüşüm:** [gorsel-dil.md](gorsel-dil.md) açı tanımlamıyor. Mevcut dosyalar bu işte açılmadı. Bu yön onaylanır ve dosyalar izometrik değilse, 9 bina, işçi ve sahne yeniden çizilir. Simgeler ön görünüş kalır.
2. **Ton ve ışık:** bu bir eklemedir, mevcut kuralla çelişmez. Ancak katmanlı yüz tonlarının kontrastı hesaplanmadı. [gorsel-dil.md](gorsel-dil.md) içindeki tablo yalnızca düz renkleri kapsıyor, ekranda yoklanmalı.
3. **Boyut eşiği:** [gorsel-dil.md](gorsel-dil.md) 48 px altında motifin seçilmediğini söylüyor. Bu rehber en küçük gösterimi 64 px alıyor. Hangisinin geçerli olacağı yerleşim kararıdır ve `game-design-player-experience` uzmanına açık sorudur.

## Sıcaklık ve gülümseme (P15)

**Durum:** Patron'un P12 kararı Blender render hattıdır (KAON-0027). Bu ek render uzmanının girdisidir. Aşağıdaki sayılar başlangıç değeridir, ilk render'da sınanır. Üstteki SVG kuralları sahne varlıkları için sondaki tablodaki gibi değişir; arayüz SVG'si için aynen kalır.

**Patron'un sözü (aynen):** "Umarım biraz daha neşeli, bizleri gülümsetecek karakterler, ortamlar ve akışlar çıkar ortaya."

**Sınır:** Bu ek yalnızca **görünüşü** kurar. Karakterin adı, hikâyesi, ne söylediği ya da neye güldüğü kurgu ve oyun kararıdır; burada uydurulmaz. "Akış" (oyuncunun ekranda yaşadığı sıra) bu rehberin dışındadır, `game-design-player-experience` uzmanınındır.

### Bunu render hattında ne taşır

**1. İşçi karakteri: oran ve duruş** (örnekte her halkta en az bir işçi)
- **Oran:** baş büyük, gövde ve uzuvlar kısa. Boy yaklaşık 3-3,5 baş. Yüz çizgisel (iki göz, küçük bir gülümseme eğrisi); yüz yalnızca 256 px'te okunur, 64 px'te okunması **beklenmez**.
- **Ölçek:** boy kapı yüksekliğinin yaklaşık 0,8 katı. Örs gibi eşyalar işçinin elindeki alet ölçeğinde kalır, kapıdan küçüktür ([uretim-plani.md](uretim-plani.md) bölüm 6).
- **Duruş 64 px'te siluetle okunur:** göğüs açık, çene hafif yukarıda, bir kolda alet ya da yük, ağırlık tek bacakta (hafif oynak). Çökmüş omuz, kollar yanda dümdüz duruş ve savaşçı duruşu kullanılmaz.
- **Yuvarlak biçimler:** pah ve yumuşatma iki halkta da var. Halk farkı yalnızca biçim dilinde kalır: Düğümlü yuvarlak başlık ve gövde, Yamalı köşeli başlık ve kenar. Rengi vurgu alanındadır (yaka, kemer, şapka bandı). Yeni halk özelliği eklenmez.
- İşçinin kıyafetine ya da aletine kurgu anlamı yüklenmez.

**2. Renk sıcaklığı**
- **Anahtar ışık sıcak** (krem-sarı yönünde), **gökyüzü dolgusu hafif soğuk**. Gölge siyah değil, hafif soğuk ve yumuşak. Sıcak-soğuk farkı küçük tutulur; amaç karanlık değil, güneşli bir köy.
- **Sıcaklık iki halkta aynıdır.** Işık halka göre değişmez; iki halk aynı koşulda karşılaştırılır. Halk rengi yalnızca vurgu alanında kalır.
- Malzeme renkleri düşük doygunlukta (toprak, ahşap, saman). Parlak doygunluk yalnızca vurgu ve işçinin küçük bir parçasında.
- Gri tonda hâlâ üç yüz ve halk ayrımı seçilmeli; sıcaklık parlaklık ayrımını ezmez.

**3. Ortamdaki küçük ayrıntı** (köyden bir parça; örnekte en az bir)
- Bir tane, bina siluetini bozmayan, 64 px'te silinebilen, 256 px'te okunan nesne: odun yığını, su teknesi, alet askısı, kapı önünde ters çevrilmiş kova ([uretim-plani.md](uretim-plani.md) bölüm 6'daki liste).
- **Kasıtlı bir küçük düzensizlik** tavsiye edilir: yığında yamuk duran bir kütük, hafif eğik asılmış bir alet. Bu yalnızca görünüştür, bir anlam ya da şaka olarak yazılmaz.
- Ayrıntı halk motifini taşımaz; motifin yeri ve anlamı bu ekte kurulmaz.

**Sınama (render uzmanı):** (a) 256 px'te işçinin duruşu ve ayrıntı okunuyor mu, (b) 64 px gri tonda işçi siluetle seçiliyor mu, (c) sıcaklık iki halkta aynı mı. "Gülümsetiyor mu" Patron'un gözüne bırakılır, agent puan vermez.

### Render hattında geçersiz kurallar

Dayanak: [uretim-plani.md](uretim-plani.md) bölüm 7. Üstteki metin SVG hattına göre yazıldı ve bu tablo onun yerine geçer; arayüz SVG'si değişmez.

| Kural (bu rehberde) | Render hattında | Not |
| --- | --- | --- |
| "Düz renk alanları", "Gradyan, doku, bulanıklık, filtre yok" (Yön, Yapılmayacaklar) | **Geçersiz** | Işık, AO ve prosedürel malzeme zorunlu. Yasağın gerekçesi çalışma zamanı maliyetiydi, raster'da maliyet üretimde ödenir. Arayüz SVG'sinde kalır |
| Yüz tonu: sol %15, sağ %35 katman | **Geçersiz** | Yerini şablondaki sabit ışık alır. İlke (tek ışık, sol üst) kalır |
| Taban gölgesi: bulanıklıksız düz çokgen, 16 birim sağ-aşağı | **Geçersiz** | Yumuşak kenarlı render gölgesi. Yön sağ-aşağı kalır |
| Kontur 3 ve 1,5 birim, `round` ve `miter` | **Yeniden tanımlanır** | Piksel cinsinden; köşe farkı (yuvarlak, sivri) modelin pah geometrisine geçer. 1 birimden ince çizgi yok kuralı piksel olarak yoklanır |
| Boyut: tasarım 1×, SVG viewBox ve karo koordinatları | **Geçersiz** | 3× render (768 px), 256 px ve 128 px WebP, 64 px pafta. Koordinat tablosu SVG içindir |
| Işık yönü sol üst | Geçerli | |
| Palet (halk başına dört renk, ortak renkler), renkle anlam yok, kırmızı-yeşil yok | Geçerli | Işık rengi palet sayılmaz; yeni halk rengi yine eklenmez |
| Halkların ayrımı tablosu, seviye siluet kuralı, gri tonda okunurluk | Geçerli | Taban 2 × 2 karo ve Demirhane seviye parçaları aynen taşınır |
| Gerçek bayrak, arma, referans görseli yok; kayıt zorunlu | Geçerli | Render'lar "özgün, KAON (Blender render)" diye girer ([varlik-kayit.md](varlik-kayit.md)) |
| 48 ve 64 px eşiği | Açık | `game-design-player-experience` kararı |

Mevcut `isci.svg` ve sahne dosyaları bu işte açılmadı; render işçisi ve ortam parçası yeni dosyadır, eskilerin yerine geçip geçmeyeceği Patron kararıdır.
