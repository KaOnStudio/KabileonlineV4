-- Deney koşusu pencere sorgusu. psql değişkenleri: t0 = durdurma anı tahmini (UTC), t1 = t0 + 10.2 sn.
-- Kullanım: psql -v t0='...' -v t1='...' ; t0 bilinmiyorsa ilk bölüm alımından aralık kadar önce alınır (en kötü durum).
\pset footer off
SELECT count(*) AS n,
       round(percentile_cont(0.5) WITHIN GROUP (ORDER BY ms)) AS p50,
       round(percentile_cont(0.95) WITHIN GROUP (ORDER BY ms)) AS p95,
       round(percentile_cont(0.99) WITHIN GROUP (ORDER BY ms)) AS p99,
       round(max(ms)) AS enb
FROM (SELECT extract(epoch FROM islendi_ani - kabul_ani) * 1000 AS ms FROM gelen_kutusu
      WHERE kabul_ani BETWEEN :'t0' AND :'t1' AND islendi_ani IS NOT NULL) s;
-- Saniye dilimleri (t0 - 5 .. t1 + 5): kabul, p95, en büyük.
SELECT date_trunc('second', kabul_ani)::time AS sn, count(*) AS n,
       round(percentile_cont(0.95) WITHIN GROUP (ORDER BY extract(epoch FROM islendi_ani - kabul_ani) * 1000)) AS p95,
       round(max(extract(epoch FROM islendi_ani - kabul_ani) * 1000)) AS enb
FROM gelen_kutusu
WHERE kabul_ani BETWEEN :'t0'::timestamptz - interval '5 s' AND :'t1'::timestamptz + interval '5 s' AND islendi_ani IS NOT NULL
GROUP BY 1 ORDER BY 1;
-- 10 sn dilimleri, tüm koşu: kabul, p50/p95/p99, girdi işleme hızı (komut + olay / sn).
WITH k AS (
  SELECT to_timestamp(floor(extract(epoch FROM kabul_ani) / 10) * 10) AS d, extract(epoch FROM islendi_ani - kabul_ani) * 1000 AS ms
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
       round((SELECT girdi FROM ii WHERE ii.d = k.d) / 10) AS girdi_sn
FROM k GROUP BY k.d ORDER BY k.d;
