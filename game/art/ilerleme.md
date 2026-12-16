# Render ilerlemesi (KAON-0027, kalem 8)

Bağlam özetlenirse buradan devam edilir. Betik: `game/art/blender/kaon_render.py` (tek dosya: şablon, malzeme ve parça kütüphanesi, Demirhane, işçi, ortam, dışa aktarım, kontrol levhası). Probe sonucu: Blender 5.3.1, Cycles, WEBP, Freestyle ve compositor mevcut.

## Durum: TAMAM (ilk tur)

Komut (BİREBİR, düz bölü):
`<blender>/blender.exe --background --factory-startup --python-exit-code 1 --python <şirket kökü>/game/art/blender/kaon_render.py -- --root <şirket kökü> --samples 128 --jobs bina:duglumu:1 ... isci:yamali ortam:odun ortam:tekne`
Kontrol levhası: `-- --root ... --sheet <aynı boyutlu adlar>` (yalnız tmp; bina ile işçi karıştırılmaz).

## Sıra
1. [x] S1 Düğümlü: kapı kemerinde z-fight ve bevel kararması düzeltildi, çerçeve açıldı, ışık ve metal ayarlandı
2. [x] Kalan beş bina (S2 genişlik, S3 yükseklik ve taş)
3. [x] İşçi iki halk (büyük baş x1.3, gülümseme, hafif oynak duruş), ortam odun ve tekne
4. [x] manifest.json (`render/manifest.json`), `ornek/karsilastirma.html`

## Çıkan dersler (API)
- Blender 5.3.1: `use_nodes` ve `compositing_node_group` uyarı verir ama çalışır; `Scene.use_nodes` 6.0'da kalkacak.
- Düz kapaklı silindirde `smooth` yalnız <=4 köşeli yüzlere verilir (aksi halde kapak kararır).
- Aynı düzlemde iki parça (kapı kutusu + kemer silindiri) z-fight verir; kalınlıkları farklı olsun.

## Açık zayıflıklar (sonraki tur)
- 64 px'te bina küçük kalıyor (çerçevede boşluk); pafta için ayrı sıkı kadraj düşünülebilir.
- İşçinin ağzı yüz kenarına yakın, yamalı işçide şapka orantısız büyük.
- Tekne düz; ağaç ve çit yok. Köy zemini karo dokusu yok (sayfada CSS zemin).
