Bash Git Bash'tir: komutta ve yolda yalnız düz bölü (KAON-0027). İlk komut: <blender> --background --factory-startup --python-exit-code 1 --python <kaon>/game/art/blender/probe.py

# Render ilerlemesi (KAON-0027, kalem 8)

Bağlam özetlenirse buradan devam edilir. Betik: `game/art/blender/kaon_render.py` (tek dosya: şablon, malzeme ve parça kütüphanesi, Demirhane, işçi, ortam, dışa aktarım, kontrol levhası).

## Durum: ENGELLİ (Blender çalıştırma izni yok)

- Betik yazıldı, hiç çalıştırılmadı. İlk komut, tam izinli biçimde (`<blender> --background --factory-startup --python-exit-code 1 --python <kaon>/game/art/blender/kaon_render.py -- ...`) verildi ve Bash izni reddedildi (iki deneme, ikisi de reddedildi). İzin atlatılmadı.
- Sonuç: hiç render alınmadı, `game/web/gorsel/render/` boş, karşılaştırma sayfası yazılmadı (içeriği render dosyalarına bağlı).
- `.gitignore`: `game/.gitignore` içine `art/tmp/` satırı eklendi.

## Çalıştırma komutu (izin açılınca)

```
<blender> --background --factory-startup --python-exit-code 1 --python <kaon>/game/art/blender/kaon_render.py -- --root <kaon> --samples 64 --jobs bina:duglumu:1
```
Sonra sırayla: `bina:duglumu:2 bina:duglumu:3 bina:yamali:1 bina:yamali:2 bina:yamali:3 isci:duglumu isci:yamali ortam:odun ortam:tekne`
Kontrol levhası (yalnız tmp): `-- --root <kaon> --sheet demirhane-duglumu-s1 ...`

## Sıra
1. [ ] S1 Düğümlü render, PNG'yi aç, P15 sınaması, düzelt
2. [ ] Kalan beş bina
3. [ ] İşçi (iki halk), ortam (odun, tekne)
4. [ ] manifest.json (betik yazar), karşılaştırma sayfası
