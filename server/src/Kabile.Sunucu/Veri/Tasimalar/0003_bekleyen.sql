-- Bekleyen komut (docs/bekleyen-komut.md): köy durumuna hak sırası listesi ve plan numarası eklenir.
-- Durum şeması 1 -> 2. Mevcut hiçbir değer silinmez ya da değişmez; yalnızca iki anahtar eklenir.
-- Başlamış yapım kayıtlarında IstekKimligi yoktur; okuyucu bunu boş kimlik sayar (iptal edilemez, kayıp yok).

UPDATE koy
SET durum = durum || '{"Bekleyenler": [], "PlanNo": 0}'::jsonb,
    durum_sema = 2
WHERE durum_sema = 1;
