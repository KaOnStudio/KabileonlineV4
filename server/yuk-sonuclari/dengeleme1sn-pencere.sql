-- Dengeleme 1 sn: K9 tek işçi durdurma koşusu sorguları. psql -v t0=<kill anı UTC> -v t1=<die + 10 sn UTC>
-- Kabulden uygulamaya süre = islendi_ani - kabul_ani (PostgreSQL saati).
\pset footer off
SELECT dilim, count(*) AS n,
       round(percentile_cont(0.5) WITHIN GROUP (ORDER BY ms)) AS p50,
       round(percentile_cont(0.95) WITHIN GROUP (ORDER BY ms)) AS p95,
       round(percentile_cont(0.99) WITHIN GROUP (ORDER BY ms)) AS p99,
       round(max(ms)) AS enb
FROM (SELECT CASE WHEN kabul_ani < :'t0'::timestamptz THEN '1 once'
                  WHEN kabul_ani <= :'t1'::timestamptz THEN '2 pencere' ELSE '3 sonra' END AS dilim,
             extract(epoch FROM islendi_ani - kabul_ani) * 1000 AS ms
      FROM gelen_kutusu WHERE islendi_ani IS NOT NULL) s
GROUP BY dilim ORDER BY dilim;
SELECT (SELECT count(*) FROM gelen_kutusu) AS komut,
       (SELECT count(*) FROM gelen_kutusu WHERE islendi_ani IS NULL) AS islenmemis_komut,
       (SELECT count(*) FROM olay WHERE islendi_ani IS NULL AND an <= now()) AS vakti_gelmis_islenmemis_olay,
       (SELECT count(*) FROM gelen_kutusu WHERE hata IS NOT NULL) AS hata_dolu_komut,
       (SELECT count(*) FROM olay WHERE hata IS NOT NULL) AS hata_dolu_olay,
       (SELECT count(*) FROM (SELECT kok_sira_no FROM olay WHERE tur = 'ordu-vardi' GROUP BY kok_sira_no HAVING count(*) > 1) d) AS cift_ordu_vardi;
