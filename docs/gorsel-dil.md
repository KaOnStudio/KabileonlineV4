# Görsel dil (KAON-0022)

Dosya listesi ve kullanım: `game/web/gorsel/README.md`. Çizim özgündür; referans görsel kullanılmadı. Oran değerleri elle hesaplandı (WCAG göreli parlaklık); ekranda yoklanmadı.

## Halkların ayrımı
Dayanak yalnız `docs/kurgu.md` ve `docs/akan-zaman.md`: adlar (düğüm, yama) ve kural farkı (Düğümlü büyük depo, Yamalı bol tarla). Motif anlamı yazılmadı; düğüm ve yama yalnızca adın düz karşılığı olarak çizildi. Kurgu uzmanı onaylamalı.

| | Düğümlüler | Yamalılar |
| --- | --- | --- |
| Ana biçim | yuvarlak: kubbe çatı, yuvarlak ağaç ve ekin, yuvarlak yuva | köşeli: sivri çadır çatı, üçgen ağaç ve ekin, köşeli yuva |
| Motif | duvarda iç içe iki halka (düğüm) | duvarda dikişli kare yama |
| Sahne kenarı | halka dizisi | zikzak dizisi |
| İşçi | yuvarlak başlık | sivri başlık |
| Palet | ana #2f5d62, açık #cfe3e0, çatı #1d4347, vurgu #e3b341 | ana #8a3b12, açık #f1d3b0, çatı #6b2a0c, vurgu #e8a04a |

İki halkın ana renkleri parlaklıkça neredeyse aynıdır (1,05:1); ayrım biçim ve motifle yapılır, renk yardımcıdır.

## Seviye kuralı
Seviye yalnızca şekil ekler: Depo ve Ambar 1-5; öbürleri 1-3. Ek kanat, ikinci silo, sandık, çit, bayrak, baca, kule gibi. Renk değişmez. Seviye 0: yapı yok. Yapım sürüyor: bütün yapılarda aynı kafes iskele (`data-yapim`).

| Yapı | Siluet (gri tonda ayırt eder) | Seviye eklemeleri |
| --- | --- | --- |
| Depo | geniş alçak kutu | yan kanat, ikinci kanat ve bayrak, sandık, çit |
| Ambar | bacaklı yuvarlak kule | yan silolar, merdiven basamağı, bayrak |
| Ev | bacalı ev | ek oda, bayrak ve çit |
| Demirhane | uzun baca, önünde örs | yan oda, daha uzun baca ve kıvılcım |
| Saraçhane | kulübe, yanında deri askısı | 2. ve 3. deri, bayrak |
| Tarla | yassı yamuk, sıra çizgileri | çit, bostan korkuluğu |
| Orman | ağaç öbeği | 3. ve 4. ağaç, kütük yığını |
| Ocak | tümsek, kapılı mağara | ray ve vagon, maden kulesi |
| Ağıl | çitli dikdörtgen, hayvanlar | barınak, bayrak ve çit |

## Kontrast (elle hesap)
| Çift | Oran | Eşik |
| --- | --- | --- |
| Metin #2a2118 / kâğıt #fffdf8 | 15,5 | 4,5 geçti |
| Soluk metin #5b4b3a / kâğıt | 8,2 | 4,5 geçti |
| Çizgi #2a2118 / Düğümlü zemin #e4eedf | 13,2 | 3 geçti |
| Çizgi / Yamalı zemin #f3e5c8 | 12,7 | 3 geçti |
| Çizgi / Düğümlü yol #c9b890 | 8,1 | 3 geçti |
| Yuva kesik çizgisi #5b4b3a / Düğümlü zemin; Yamalı zemin | 7,0; 6,7 | 3 geçti |
| Ana #2f5d62 / kâğıt; #8a3b12 / kâğıt | 7,2; 7,6 | 3 geçti |
| Açık / ana (Düğümlü; Yamalı) | 5,5; 5,4 | 3 geçti |
| Vurgu / ana (#e3b341 / #2f5d62; #e8a04a / #8a3b12) | 3,8; 3,5 | 3 geçti |
| Vurgu / çizgi (Düğümlü; Yamalı) | 8,1; 7,2 | 3 geçti |
| Doluluk çubuğu #5b4b3a / iz #efe4d0 | 6,7 | 3 geçti |
| Dolu deseni #8a1c1c / iz | 7,4 | 3 geçti |

## Erişilebilirlik ve göstergeler
- Doluluk: çubuk uzunluğu, 25/50/75 çentik, dolu iken çizgili desen ve kalın kenar; sayı ve "dolu" yazısı web metninde. Kırmızı-yeşil çifti yoktur; desen koyu-açık çizgidir.
- Kaynak simgeleri farklı siluet: odun kütük, demir külçe, deri kürk, yiyecek başak.

## Bilinen sınırlar
- `game/server/kural/sayilar.ts` okunmadı; yapı listesi `akis/sayilar.ts` ve `akan-zaman.md`'den alındı (depo, ambar, ev, demirhane, saraçhane + tarla, orman, ocak, ağıl işleri). Ev ve tezgâhlar için seviye kuralı yok; 1-3 çizildi, kural gelirse yeniden bakılır.
- Dosya adına ırk ve seviye konmadı; seçim `data-halk` ve `data-seviye` ile (adlandırma sapması, tekrar çizimi önlemek için).
- Küçük boyutta (yaklaşık 48 px altı) motifler ve çit seçilmez; siluet ve seviye eklemeleri kalır.
- Ekranda yoklanacak: iki halkın yan yana görünümü, 48 px bina boyu, gri tona çevirme, yüksek kontrast kipi, SVG içinde `var()` ve `.hd/.hy` gizleme, `rx` CSS özelliği (eski tarayıcıda yuva köşeli kalır).
