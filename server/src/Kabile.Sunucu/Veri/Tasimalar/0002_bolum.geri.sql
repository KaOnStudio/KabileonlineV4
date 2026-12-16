-- 0002'yi geri alır: yalnızca bölüm ve kök sütunlarını düşürür, 0001'in verisine dokunmaz.

DROP INDEX olay_islenmemis;
DROP INDEX gelen_kutusu_islenmemis;

DROP TRIGGER olay_bolum_kok ON olay;
DROP TRIGGER gelen_kutusu_bolum_kok ON gelen_kutusu;
DROP FUNCTION olay_bolum_kok();
DROP FUNCTION gelen_kutusu_bolum_kok();

ALTER TABLE olay DROP COLUMN kok_sira_no, DROP COLUMN bolum;
ALTER TABLE gelen_kutusu DROP COLUMN kok_sira_no, DROP COLUMN bolum;
ALTER TABLE koy DROP COLUMN bolum;

CREATE INDEX gelen_kutusu_islenmemis ON gelen_kutusu (kabul_ani, sira_no) WHERE islendi_ani IS NULL;
CREATE INDEX olay_islenmemis ON olay (an, sira_no) WHERE islendi_ani IS NULL;
