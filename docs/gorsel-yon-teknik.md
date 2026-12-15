# Görsel yön: istemci teknolojisine ve performansa etkisi

Direktif: KAON-0025, kalem 1. **Durum: öneri.** Bu belge sanat yönü tavsiyesi değildir, yalnızca teknik bedeli anlatır. Sayıların hepsi tahmindir, hiçbiri ölçülmedi. Teknoloji kararı ([teknoloji-karari.md](teknoloji-karari.md)) Patron'un onayını bekliyor.

## Özet

- Düz 2B ve vektörle (SVG) çizilmiş izometrik 2.5B, bugünkü React + satır içi SVG yığınıyla sürer. Köy ekranı için çizim kütüphanesi gerekmez.
- Harita her seçenekte oyuncu sayısıyla değil, ekranda görünen pencereyle büyür. 1000 oyuncu ya da sonsuz dünya, istemciye yük getirmez. Yalnızca uzak yakınlaştırmada harita bileşeni Canvas 2D'ye ya da PixiJS'e geçer.
- Raster izometrik (Blender render, pixel art) de DOM'da çalışır, ama indirme on kat ve daha fazla büyür (tahmin) ve harita için PixiJS'e daha erken geçilir.
- Gerçek zamanlı 3B Three.js ister; React yalnızca çevresindeki kabuk olur. Telefonda pil ve ısınma, indirme, erişilebilirlik ve tek kişilik bakım bakımından en pahalı seçenektir.
- Phaser hiçbir seçenekte önerilmez. Kendi döngüsünü ve sahnesini getirir, formlar yine React'te kalır, teknoloji kararındaki "oyun motoru yok" çizgisine ters düşer.
- Sunucu mimarisiyle çelişki yok. Üç seçenekte de istemci TypeScript/React kalır; sunucu aynı veriyi (görünen pencere, savaş olay kaydı) verir.
- Teknik bedel sıralaması, ucuzdan pahalıya: 2B ≈ vektör izo 2.5B < raster izo 2.5B < 3B. Seçim sanat yönü uzmanının ve Patron'undur.

## Her seçenekte aynı kalan

- Sonucu sunucu belirler. Savaş gösterimi, sunucunun yazdığı olay kaydının yeniden oynatılmasıdır; istemci savaşı hesaplamaz.
- Harita verisi "görünen pencere" olarak gelir (ör. 15 × 15 = 225 hücre). Boş karo dünya tohumundan hesaplanır ([oyun-anlayisi-teknik.md](oyun-anlayisi-teknik.md)).
- Yükselti, hava ve konum kural verisidir. 2B'de gölgelendirme ve eş yükselti çizgisiyle de gösterilebilir; bu kural 3B'yi gerektirmez.
- Erişilebilirlik hedefi aynıdır ([akan-zaman-mimari.md](akan-zaman-mimari.md) 1.4). Canvas ya da WebGL ile çizilen her ekranın yanında aynı işi gören bir DOM listesi gerekir.

## Karşılaştırma

| | İstemci katmanı | Telefonda performans | Harita ölçeği | Varlık boyutu ve indirme | React ile uyum | Risk |
| --- | --- | --- | --- | --- | --- | --- |
| **Düz 2B** | React + satır içi SVG/CSS (bugünkü yığın). Harita uzak görünümde yalnız o bileşen Canvas 2D ya da PixiJS | Köy: 20 yapı × 20-50 düğüm ≈ 1000 SVG düğümü; orta telefonda rahat (tahmin). Koşul: SVG filtresi ve bulanıklık yok | 225 hücre SVG'de rahat. ~1000 hücreyi aşan uzak görünüm Canvas ya da PixiJS ister (tahmin) | Yapı başına 2-10 KB SVG, gzip (tahmin). Seviyeler aynı dosyada; bütün set birkaç yüz KB altında | Tam. DOM testleri ve otomatik a11y taraması doğrudan çalışır | En düşük |
| **İzometrik 2.5B** | Vektörse 2B ile aynı. Raster sprite ise köy yine DOM'da (`<img>` ya da SVG `<image>`), harita PixiJS | Ek kod: derinliğe göre çizim sırası ve elmas biçimli tıklama alanı. Karolar üst üste bindiği için aynı alanda daha çok çizim. Raster'da yüksek yoğunluklu ekran için 2× görsel, yani daha çok bellek | Vektörde 2B gibi. Raster karoda birkaç yüz karodan sonra PixiJS (tahmin) | Vektörde 2B gibi. Raster: sprite başına 20-80 KB, WebP, 2× (tahmin). İki halk için ~60 sprite (Depo ve Ambar 5 seviye, öbürleri 3) → 1-5 MB; atlas ve geç yükleme gerekir | Vektörde tam. PixiJS gelirse `@pixi/react` ile bileşen olarak gömülür; iki ayrı çizim dünyası oluşur | Orta. Raster seçilirse istemci üretim hattına bağlanır: her yeni seviye ya da halk yeniden render ister (araç kararı Patron'da, P4) |
| **Gerçek zamanlı 3B** | Three.js (WebGL); React yalnızca kabuk, istersen react-three-fiber ile. Arayüz ve formlar React'te kalır | Sürekli kare çizimi pili tüketir, cihazı ısıtır. Düşük uçta 30 kare/sn altı riski var. WebGL bağlam kaybını kodun ele alması gerekir. Kısa oturumlu bir sekme oyunu için en ağır seçenek | Örnekleme (instancing) ve ayrıntı düzeyi (LOD) gerekir. Yapılabilir, ama başlı başına bir iştir | Three.js ~150 KB gzip (tahmin). Model ve doku başına 50-500 KB, glTF (tahmin). İlk açılış birkaç MB'tan onlarca MB'a çıkar | Yalnızca kabuk düzeyinde; sahne React'in dışında yaşar. Erişilebilirlik için paralel DOM şarttır | En yüksek. Modelleme, ışık, gölgelendirici (shader) ve performans ayarı sürekli iştir. "Az paket" çizgisini zorlar |

## Teknoloji kararını değiştiren eşik

1. **Bir ekranda ~1000 öğe ya da ölçülmüş takılma.** Bir ekrandaki öğe sayısı ~1000'i aşarsa ya da orta sınıf telefonda kaydırma ölçümde 30 kare/sn altına inerse, yalnızca o bileşen (ilk aday harita) Canvas 2D'ye ya da PixiJS'e geçer. Sınır şudur: bileşen "görünen pencere"yi alır, "hücre seçildi" olayını verir. Uygulamanın geri kalanı değişmez.
2. **Canlı savaş oynatması ya da raster sprite.** Savaş gösterimi onlarca birliğin aynı anda hareket ettiği bir oynatma isterse, ya da görseller raster sprite olursa, o gösterim bir PixiJS bileşeni olur. Rapor ve sonuç yine DOM'da kalır.
3. **Kamera döndürme, serbest bakış ya da gerçek ışık.** Bunlardan biri istenirse Three.js gerekir. Bu, 3B'nin kendisidir: istemci katmanı ile üretim hattı birlikte değişir ve Patron'un kararını ister.

## Açık sorular

- **CEO:** Eşik 1 hangi cihazda ölçülecek? Öneri: prototipin köy ekranı, piyasadaki orta sınıf bir Android telefonda ölçülsün. Bu belgedeki sayılar o ölçüme kadar tahmindir.
- **`game-design-player-experience`:** Savaş gösterimi rapor mu, canlı oynatma mı olacak? Eşik 2 bu yanıta bağlıdır.
