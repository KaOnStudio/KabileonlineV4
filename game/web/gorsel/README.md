# gorsel/ (KAON-0022, görsel tasarım)

Her SVG tek kök, `viewBox` var, satır içi kullanılır (React'ta içe alıp gömün). Renk yalnız `halk/halk.css` değişkenlerinden gelir.

## Kullanım
- Kabuğa `data-halk="dugumlu"` ya da `"yamali"` koyun; tema ve ırk şekilleri (`.hd` / `.hy`) buna bağlıdır. `halk.css` ve `gosterge/gosterge.css` içe alınır.
- Bina: kök `<svg>`ye `data-seviye="0..5"` ve gerekirse `data-yapim="1"` verin. 0 = yok (yalnız iskele); yapim=1 iskeleyi üste ekler.
- Seviye sayısı: Depo ve Ambar 1-5 (`sayilar.ts`); diğerlerinde 1-3 çizildi (kural dosyasında seviye yok, bkz. docs/gorsel-dil.md).
- Binalar `aria-hidden`; adı ve seviyeyi web metni yazar (SVG'de Türkçe metin yok).

## Dosyalar
- `halk/halk.css`: ırk renkleri, seviye ve yapım kuralları, ortak sınıflar
- `sahne/sahne-koy.svg`: köy zemini, yol, 9 yuva (90x90, viewBox 420x350)
- `bina/bina-{depo,ambar,ev,demirhane,sarachane,tarla,orman,ocak,agil}.svg`: yapılar (viewBox 100x100, tüm seviyeler ve iskele tek dosyada)
- `isci/isci.svg`: işçi; `data-durum="is"` (alet havada) veya `"bos"` (kollar aşağıda)
- `simge/simge-kaynak.svg`: sayfaya bir kez gömülen sprite: `#k-odun #k-demir #k-deri #k-yiyecek`
- `gosterge/gosterge.css`: `.kaynak-simge`, `.doluluk` (`--oran`, `data-dolu`)

## Yuva id'leri (sahne-koy.svg)
`yuva-ev`, `yuva-depo`, `yuva-ambar`, `yuva-demirhane`, `yuva-sarachane`, `yuva-ocak`, `yuva-tarla`, `yuva-orman`, `yuva-agil`

## Irk değişkenleri
`--halk-ana`, `--halk-acik`, `--halk-cati`, `--halk-vurgu`, `--halk-zemin`, `--halk-yol` (`[data-halk]` altında); ortak: `--gor-cizgi`, `--gor-soluk`, `--gor-iz`, `--gor-uyari`.

## Not
Ayrı seviye ve ırk dosyası yoktur (tekrar çizim yok): seviye `data-seviye`, ırk `data-halk` ile seçilir.
