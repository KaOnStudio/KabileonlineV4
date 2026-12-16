-- 0003'ü geri alır: hak sırası ve plan numarası anahtarlarını çıkarır, şemayı 1'e indirir.
-- Not: listede bekleyen komut varsa geri alma onları kaybeder (kaynak zaten ayrılmamıştı, yani oyuncunun kaynağı kaybolmaz;
-- yalnızca verilmiş ama başlamamış komutlar silinir). Üretimde geri almadan önce liste boşaltılmalıdır.

UPDATE koy
SET durum = (durum - 'Bekleyenler' - 'PlanNo'),
    durum_sema = 1
WHERE durum_sema = 2;
