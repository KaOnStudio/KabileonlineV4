-- K9 tek işçi durdurma koşusu (kabile0034, 2026-12-16) üzerinde tanı sorguları. Saatler UTC.
-- SIGTERM 07:52:39.985, die 07:52:40.230; pencere: kabul 39.985 .. 50.230.
\pset footer off
-- 1) Yetim bölüm: die'dan ilk alıma (43.94) kadar hiç girdisi işlenmeyen bölüm.
CREATE TEMP TABLE yetim AS
SELECT b::smallint AS b FROM generate_series(0, 255) b
WHERE NOT EXISTS (SELECT 1 FROM gelen_kutusu g WHERE g.bolum = b AND g.islendi_ani BETWEEN '2026-12-16 07:52:40.30+00' AND '2026-12-16 07:52:43.90+00')
  AND NOT EXISTS (SELECT 1 FROM olay o WHERE o.bolum = b AND o.islendi_ani BETWEEN '2026-12-16 07:52:40.30+00' AND '2026-12-16 07:52:43.90+00');
SELECT count(*) AS yetim_bolum FROM yetim;

-- 2) Pencerede kabul edilen komutların gecikmesi, yetim / diğer.
SELECT (g.bolum IN (SELECT b FROM yetim)) AS yetim, count(*) AS n,
       round(percentile_cont(0.5) WITHIN GROUP (ORDER BY extract(epoch FROM g.islendi_ani - g.kabul_ani) * 1000)) AS p50,
       round(percentile_cont(0.95) WITHIN GROUP (ORDER BY extract(epoch FROM g.islendi_ani - g.kabul_ani) * 1000)) AS p95,
       round(percentile_cont(0.99) WITHIN GROUP (ORDER BY extract(epoch FROM g.islendi_ani - g.kabul_ani) * 1000)) AS p99,
       round(max(extract(epoch FROM g.islendi_ani - g.kabul_ani) * 1000)) AS enb,
       min(g.islendi_ani)::time AS ilk_islenen
FROM gelen_kutusu g
WHERE g.kabul_ani BETWEEN '2026-12-16 07:52:39.985+00' AND '2026-12-16 07:52:50.230+00' AND g.islendi_ani IS NOT NULL
GROUP BY 1 ORDER BY 1;

-- 3) Yetim bölümlerde ilk işlenen girdi anı (bölüm alım satırlarıyla karşılaştırma için), 10 dilim.
SELECT date_trunc('second', ilk)::time AS saniye, count(*) AS bolum, min(ilk)::time AS ilk, max(ilk)::time AS son
FROM (SELECT y.b, min(g.islendi_ani) AS ilk FROM yetim y JOIN gelen_kutusu g ON g.bolum = y.b
      WHERE g.islendi_ani > '2026-12-16 07:52:40.30+00' GROUP BY y.b) t
GROUP BY 1 ORDER BY 1;

-- 4) 10 sn dilimlerde: kabul edilen komut, p95/p99 gecikme, işlenen komut + olay (girdi işleme hızı).
WITH k AS (
  SELECT to_timestamp(floor(extract(epoch FROM kabul_ani) / 10) * 10) AS d,
         extract(epoch FROM islendi_ani - kabul_ani) * 1000 AS ms
  FROM gelen_kutusu WHERE islendi_ani IS NOT NULL),
i AS (
  SELECT to_timestamp(floor(extract(epoch FROM islendi_ani) / 10) * 10) AS d, count(*) AS n FROM gelen_kutusu WHERE islendi_ani IS NOT NULL GROUP BY 1
  UNION ALL
  SELECT to_timestamp(floor(extract(epoch FROM islendi_ani) / 10) * 10), count(*) FROM olay WHERE islendi_ani IS NOT NULL GROUP BY 1),
ii AS (SELECT d, sum(n) AS girdi FROM i GROUP BY d)
SELECT k.d::time AS dilim, count(*) AS komut,
       round(percentile_cont(0.5) WITHIN GROUP (ORDER BY ms)) AS p50,
       round(percentile_cont(0.95) WITHIN GROUP (ORDER BY ms)) AS p95,
       round(percentile_cont(0.99) WITHIN GROUP (ORDER BY ms)) AS p99,
       (SELECT girdi FROM ii WHERE ii.d = k.d) / 10 AS girdi_sn
FROM k GROUP BY k.d ORDER BY k.d;
