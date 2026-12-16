-- KAON-0034 K2 madde 3: her 0,25 sn'de pg_stat_activity örneği (istemci bağlantıları). Tablo olcum şemasındadır.
CREATE SCHEMA IF NOT EXISTS olcum;
DROP TABLE IF EXISTS olcum.bekleme;
CREATE TABLE olcum.bekleme (ts timestamptz DEFAULT clock_timestamp(), durum text, bekleme_turu text, bekleme text, sorgu text);
INSERT INTO olcum.bekleme (durum, bekleme_turu, bekleme, sorgu)
SELECT state, wait_event_type, wait_event, left(regexp_replace(query, '\s+', ' ', 'g'), 40)
FROM pg_stat_activity WHERE backend_type = 'client backend' AND pid <> pg_backend_pid() AND datname = 'kabile' AND state <> 'idle'
\watch i=0.25 c=720
