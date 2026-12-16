-- 0002 bölüm ve kök sıra no (KAON-0034 K1). Geri alma: 0002_bolum.geri.sql
-- Bölüm = oyuncu kimliğinin son baytı: get_byte(uuid_send(sahip), 15). C# karşılığı Bolumler.Hesapla.
-- Mevcut satırlar doldurulur; veri kaybı yoktur.

ALTER TABLE koy ADD COLUMN bolum smallint GENERATED ALWAYS AS (get_byte(uuid_send(sahip), 15)::smallint) STORED;

ALTER TABLE gelen_kutusu ADD COLUMN bolum smallint, ADD COLUMN kok_sira_no bigint;
UPDATE gelen_kutusu SET bolum = get_byte(uuid_send(oyuncu), 15), kok_sira_no = sira_no;
ALTER TABLE gelen_kutusu ALTER COLUMN bolum SET NOT NULL, ALTER COLUMN kok_sira_no SET NOT NULL;

-- Olayın kökü: neden_sira_no zincirinin ucundaki komut. Köküne ulaşılamayan olay kendi sıra numarasını kök sayar,
-- bölümü 0 olur (sahibi bilinmiyor).
ALTER TABLE olay ADD COLUMN bolum smallint, ADD COLUMN kok_sira_no bigint;
WITH RECURSIVE z(sira_no, cur, derinlik) AS (
  SELECT sira_no, neden_sira_no, 1 FROM olay
  UNION ALL
  SELECT z.sira_no, o.neden_sira_no, z.derinlik + 1 FROM z JOIN olay o ON o.sira_no = z.cur
),
uc AS (
  SELECT DISTINCT ON (sira_no) sira_no, cur FROM z ORDER BY sira_no, derinlik DESC
)
UPDATE olay o
SET kok_sira_no = coalesce(g.sira_no, o.sira_no), bolum = coalesce(g.bolum, 0)
FROM uc LEFT JOIN gelen_kutusu g ON g.sira_no = uc.cur
WHERE o.sira_no = uc.sira_no;
ALTER TABLE olay ALTER COLUMN bolum SET NOT NULL, ALTER COLUMN kok_sira_no SET NOT NULL;

-- Eski yazma yolları (ve mevcut testler) bölüm ile kökü vermeden ekler; boş kalanları satır kendisi türetir.
CREATE FUNCTION gelen_kutusu_bolum_kok() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
  NEW.bolum := coalesce(NEW.bolum, get_byte(uuid_send(NEW.oyuncu), 15));
  NEW.kok_sira_no := coalesce(NEW.kok_sira_no, NEW.sira_no);
  RETURN NEW;
END $$;

CREATE FUNCTION olay_bolum_kok() RETURNS trigger LANGUAGE plpgsql AS $$
DECLARE b smallint; k bigint;
BEGIN
  IF NEW.bolum IS NULL OR NEW.kok_sira_no IS NULL THEN
    SELECT o.bolum, o.kok_sira_no INTO b, k FROM olay o WHERE o.sira_no = NEW.neden_sira_no;
    IF NOT FOUND THEN
      SELECT g.bolum, g.kok_sira_no INTO b, k FROM gelen_kutusu g WHERE g.sira_no = NEW.neden_sira_no;
    END IF;
    IF NOT FOUND THEN b := NULL; k := NULL; END IF;
    NEW.bolum := coalesce(NEW.bolum, b, 0);
    NEW.kok_sira_no := coalesce(NEW.kok_sira_no, k, NEW.sira_no);
  END IF;
  RETURN NEW;
END $$;

CREATE TRIGGER gelen_kutusu_bolum_kok BEFORE INSERT ON gelen_kutusu FOR EACH ROW EXECUTE FUNCTION gelen_kutusu_bolum_kok();
CREATE TRIGGER olay_bolum_kok BEFORE INSERT ON olay FOR EACH ROW EXECUTE FUNCTION olay_bolum_kok();

DROP INDEX gelen_kutusu_islenmemis;
DROP INDEX olay_islenmemis;
CREATE INDEX gelen_kutusu_islenmemis ON gelen_kutusu (bolum, kabul_ani, kok_sira_no, sira_no) WHERE islendi_ani IS NULL;
CREATE INDEX olay_islenmemis ON olay (bolum, an, kok_sira_no, sira_no) WHERE islendi_ani IS NULL;
