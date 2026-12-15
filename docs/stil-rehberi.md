# Stil rehberi (KAON-0025)

**Durum: öneri.** Patron yönü onaylayana kadar karar değildir. Yön ve hat seçiminin gerekçesi [gorsel-yon.md](gorsel-yon.md) dosyasında. Bu rehber palet, biçim ve seviye kuralını [gorsel-dil.md](gorsel-dil.md) dosyasından alır, hiçbirini değiştirmez. Yalnızca izdüşüm, ışık, ton ve kontur kuralını ekler.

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
