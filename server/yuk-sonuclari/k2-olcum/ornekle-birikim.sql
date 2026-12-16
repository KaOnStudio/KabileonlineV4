-- KAON-0034 K2 madde 3: her saniye işlenmemiş birikim (gelen kutusu, vakti gelmiş olay, giden kutusu) ve WAL/tablo boyutu.
CREATE SCHEMA IF NOT EXISTS olcum;
DROP TABLE IF EXISTS olcum.birikim;
CREATE TABLE olcum.birikim (ts timestamptz DEFAULT clock_timestamp(), komut_bekleyen bigint, olay_vakti_gelmis bigint, giden_toplam bigint, gelen_toplam bigint);
INSERT INTO olcum.birikim (komut_bekleyen, olay_vakti_gelmis, giden_toplam, gelen_toplam)
SELECT (SELECT count(*) FROM public.gelen_kutusu WHERE islendi_ani IS NULL),
       (SELECT count(*) FROM public.olay WHERE islendi_ani IS NULL AND an <= now()),
       (SELECT count(*) FROM public.giden_kutusu),
       (SELECT count(*) FROM public.gelen_kutusu)
\watch i=1 c=180
