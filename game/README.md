# Kabile Online: prototip

Tek oyunculu, tarayıcıdan oynanan ilk prototip: Köy ve Plan ekranları, birlik paneli.

## Gerekenler

- Node 24

## Kurulum ve açma

1. Kurulum: `npm --prefix game ci --ignore-scripts` (şirket klasöründen)
2. Açma: `npm --prefix game run dev`, sonra tarayıcıda http://127.0.0.1:4310
3. Patron'un açacağı tek adres: http://127.0.0.1:4310. Köy izometrik Blender render'larıyla görünür
   (render dosyası olmayan bina eski çizimle gösterilir). Sayfanın en altındaki "Sanat karşılaştırması"
   bağlantısı karşılaştırma sayfasını açar: http://127.0.0.1:4310/gorsel/ornek/karsilastirma.html
4. Kapatma: terminalde Ctrl+C
5. Kapı değiştirmek için `PORT` ortam değişkenini ver. PowerShell'de:
   `$env:PORT=4400`, sonra aynı açma komutu (`npm --prefix game run dev`); adreslerdeki 4310 yerine 4400 yazılır.

## Baştan başlama

Sayfanın en altındaki Deneme bölümünden "Köyü baştan kur" (onay ister). Sunucu kapalıyken
`game/.data` klasörünü silmek de aynı işi görür.

## Testler

- `npm --prefix game run build`
- `npm --prefix game run typecheck`
- `npm --prefix game test` (önce build çalışmış olmalı: sunucu testi `dist` ister)

## Denenebilecek kısa yol

İlk günün planı, emek zinciri "önce tezgâh":

1. Planı aç. Yapı işi 4, Orman 2, Ocak 2, Ağıl 1 yap; tarlada 3 kişi kalır.
2. Yapı listesine Demirhane'yi ekle ve kaydet.
3. Köy'de "yarın sabah" 18-8-6-10 (odun-demir-deri-yiyecek) görünür.

Bir gün girmemeyi denemek: Deneme bölümünde "Günü çevir"e iki kez bas. Köy iki sabahı da
kayıtlı planla geçirir; dönüş özeti ikisini birlikte gösterir.

## Akan zaman (KAON-0022)

Üretim sürekli akar (kural `game/server/akis/`, belge `docs/akan-zaman.md`). Hız yalnızca `--deneme` ile açılan sunucuda
değişir (`npm --prefix game run dev` bunu verir): `POST /api/deneme/hiz {"hiz": 0|1|2|3|5}`. Bayraksız açılışta hız her zaman 1'dir.
Oyun saati kayıtlıdır: sunucu kapalıyken de akar. Baştan başlamak için `POST /api/deneme/akis-bastan-kur {"onay": true}`; köy yokken önce `POST /api/akis/irk`.

## Bilinen eksikler

Savaş yok, hesap ve giriş yok, gerçek zaman yok (gün yalnızca düğmeyle döner), resim yok.
Bütün sayılar deneme sayılarıdır.

Denenmeyenler:

- Terminalde Ctrl+C ile kapatma.
- Ekran okuyucu.
- Renk karşıtlığı ölçümü.
- 320 pikselde "Hesabın tamamı" açıkken görünüm.
- "Köyü baştan kur" düğmesinin tarayıcıda denenmesi (sunucu ucu testlidir).

Teknoloji yalnızca bu prototip için seçildi; kalıcı karar verilmedi.
