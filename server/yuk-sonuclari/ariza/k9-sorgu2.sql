-- K9 ikinci tur: bölüm başına işleme boşluğu (38..48 sn arası, gelen_kutusu + olay). Saatler UTC.
\pset footer off
CREATE TEMP TABLE isl AS
SELECT bolum, islendi_ani AS t FROM gelen_kutusu WHERE islendi_ani BETWEEN '2026-12-16 07:52:38+00' AND '2026-12-16 07:52:48+00'
UNION ALL
SELECT bolum, islendi_ani FROM olay WHERE islendi_ani BETWEEN '2026-12-16 07:52:38+00' AND '2026-12-16 07:52:48+00';
CREATE TEMP TABLE bosluk AS
SELECT bolum, max(t - onceki) AS enb_bosluk,
       (array_agg(onceki ORDER BY t - onceki DESC))[1]::time AS bosluk_basi,
       (array_agg(t ORDER BY t - onceki DESC))[1]::time AS bosluk_sonu
FROM (SELECT bolum, t, lag(t) OVER (PARTITION BY bolum ORDER BY t) AS onceki FROM isl) s
WHERE onceki IS NOT NULL GROUP BY bolum;
-- Boşluk dağılımı
SELECT width_bucket(extract(epoch FROM enb_bosluk), 0, 5, 10) * 0.5 AS bosluk_ust_sn, count(*) AS bolum
FROM bosluk GROUP BY 1 ORDER BY 1;
-- 2 sn üstü boşluğu olanlar: boşluk başı / sonu dağılımı (saniye dilimi)
SELECT date_trunc('second', bosluk_basi) AS bas_sn, date_trunc('second', bosluk_sonu) AS son_sn, count(*)
FROM bosluk WHERE enb_bosluk > interval '2 s' GROUP BY 1, 2 ORDER BY 1, 2;
-- Pencerede 2 sn üstü gecikmeli komutlar: bölümün boşluğu var mı?
SELECT (b.enb_bosluk > interval '2 s') AS bosluklu_bolum, count(*) AS komut, count(DISTINCT g.bolum) AS bolum,
       min(g.islendi_ani)::time AS ilk_isl, max(g.islendi_ani)::time AS son_isl
FROM gelen_kutusu g LEFT JOIN bosluk b USING (bolum)
WHERE g.kabul_ani BETWEEN '2026-12-16 07:52:39.985+00' AND '2026-12-16 07:52:50.230+00'
  AND g.islendi_ani - g.kabul_ani > interval '2 s'
GROUP BY 1;
