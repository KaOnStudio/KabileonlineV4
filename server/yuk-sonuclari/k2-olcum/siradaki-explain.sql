-- KAON-0034 K2 ölçümü, madde 1: sıradaki girdi sorgusu, işlenmemiş birikim n iken.
-- Kullanım: psql -v n=10000 -f siradaki-explain.sql   (üretim şemasına dokunmaz; "olcum" şemasında kopya tablolar kurar)
-- Geçmiş (işlenmiş) satır: her tabloda 100000; işlenmemiş: n. Eski sorgu: git 7e3d839, yalnız burada.
DROP SCHEMA IF EXISTS olcum CASCADE;
CREATE SCHEMA olcum;
SET search_path = olcum, public;
CREATE TABLE gelen_kutusu (LIKE public.gelen_kutusu INCLUDING DEFAULTS INCLUDING INDEXES);
CREATE TABLE olay (LIKE public.olay INCLUDING DEFAULTS INCLUDING INDEXES);

-- işlenmiş geçmiş
INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, sira_no, tur, govde, govde_ozeti, kabul_ani, etki_ani, islendi_ani, bolum, kok_sira_no)
SELECT gen_random_uuid(), gen_random_uuid(), i, 'olcum', '{}', '\x00', now() - interval '1 day' + i * interval '1 ms', now(), now(),
       (random() * 255)::int, i
FROM generate_series(1, 100000) i;
INSERT INTO olay (sira_no, an, tur, govde, kural_surumu, neden_sira_no, islendi_ani, bolum, kok_sira_no)
SELECT 1000000 + i, now() - interval '1 day' + i * interval '1 ms', 'olcum', '{}', 'k', i, now(), (random() * 255)::int, i
FROM generate_series(1, 100000) i;

-- işlenmemiş birikim
INSERT INTO gelen_kutusu (oyuncu, istek_kimligi, sira_no, tur, govde, govde_ozeti, kabul_ani, bolum, kok_sira_no)
SELECT gen_random_uuid(), gen_random_uuid(), 2000000 + i, 'olcum', '{}', '\x00', now() - interval '1 hour' + i * interval '1 ms',
       (random() * 255)::int, 2000000 + i
FROM generate_series(1, :n) i;
INSERT INTO olay (sira_no, an, tur, govde, kural_surumu, neden_sira_no, bolum, kok_sira_no)
SELECT 3000000 + i, now() - interval '1 hour' + i * interval '1 ms', 'olcum', '{}', 'k', i, (random() * 255)::int, 3000000 + i
FROM generate_series(1, :n) i;
VACUUM ANALYZE gelen_kutusu;
VACUUM ANALYZE olay;

\echo === n = :n ; ISINMA (sonuc atilir)
\o /dev/null
EXPLAIN (ANALYZE, BUFFERS) SELECT 1;
\o

\echo === YENI (LATERAL), n = :n (tek EXPLAIN ANALYZE, yükleme+VACUUM ANALYZE hemen sonrası)
EXPLAIN (ANALYZE, BUFFERS)
SELECT kaynak, sira_no, an_ms, tur, govde, oyuncu, istek_kimligi FROM (
  SELECT 'komut' AS kaynak, k.sira_no, k.kabul_ani AS an, k.kok_sira_no,
         floor(extract(epoch FROM k.kabul_ani) * 1000)::bigint AS an_ms,
         k.tur, k.govde::text AS govde, k.oyuncu, k.istek_kimligi
  FROM unnest(ARRAY(SELECT generate_series(0,255))::smallint[]) AS b(id) CROSS JOIN LATERAL (
    SELECT sira_no, kabul_ani, kok_sira_no, tur, govde, oyuncu, istek_kimligi FROM gelen_kutusu
    WHERE bolum = b.id AND islendi_ani IS NULL
    ORDER BY kabul_ani, kok_sira_no, sira_no LIMIT 1
  ) k
  UNION ALL
  SELECT 'olay', o.sira_no, o.an, o.kok_sira_no,
         floor(extract(epoch FROM o.an) * 1000)::bigint,
         o.tur, o.govde::text, NULL::uuid, NULL::uuid
  FROM unnest(ARRAY(SELECT generate_series(0,255))::smallint[]) AS b(id) CROSS JOIN LATERAL (
    SELECT sira_no, an, kok_sira_no, tur, govde FROM olay
    WHERE bolum = b.id AND islendi_ani IS NULL AND an <= now()
    ORDER BY an, kok_sira_no, sira_no LIMIT 1
  ) o
) g ORDER BY an, kok_sira_no, sira_no LIMIT 1;

\echo === ESKI (UNION ALL, git 7e3d839), n = :n
EXPLAIN (ANALYZE, BUFFERS)
SELECT kaynak, sira_no, an_ms, tur, govde, oyuncu, istek_kimligi FROM (
  SELECT 'komut' AS kaynak, sira_no, kabul_ani AS an, floor(extract(epoch FROM kabul_ani) * 1000)::bigint AS an_ms,
         tur, govde::text AS govde, oyuncu, istek_kimligi
  FROM gelen_kutusu WHERE islendi_ani IS NULL
  UNION ALL
  SELECT 'olay', sira_no, an, floor(extract(epoch FROM an) * 1000)::bigint, tur, govde::text, NULL::uuid, NULL::uuid
  FROM olay WHERE islendi_ani IS NULL AND floor(extract(epoch FROM an) * 1000)::bigint <= floor(extract(epoch FROM now()) * 1000)::bigint
) g ORDER BY an, sira_no LIMIT 1;

DROP SCHEMA olcum CASCADE;
