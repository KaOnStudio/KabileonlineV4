-- Durdurma anı tahmini: :'alim' sonrasında ilk kez işlenen (yani geç alınan) bölümlerin, :'once' öncesindeki son işlenme anlarının en büyüğü.
-- Bölüm başına ~2 girdi/sn trafikte bu değer ölüm anını birkaç yüz ms içinde verir (alt sınır).
\pset footer off
WITH isl AS (
  SELECT bolum, islendi_ani t FROM gelen_kutusu WHERE islendi_ani IS NOT NULL
  UNION ALL SELECT bolum, islendi_ani FROM olay WHERE islendi_ani IS NOT NULL),
gec AS (
  SELECT bolum FROM isl WHERE t BETWEEN :'once' AND :'alim' GROUP BY bolum HAVING false
  UNION
  SELECT b FROM generate_series(0, 255) b
  WHERE NOT EXISTS (SELECT 1 FROM isl WHERE isl.bolum = b AND isl.t BETWEEN :'once' AND :'alim'))
SELECT count(*) AS gec_bolum, max(son)::time AS durdurma_tahmini, min(son)::time AS en_eski_son
FROM (SELECT g.bolum, max(i.t) AS son FROM gec g JOIN isl i ON i.bolum = g.bolum AND i.t < :'once' GROUP BY g.bolum) s;
