-- 0001 başlangıç şeması (tarif bölüm 4). Geri alma: 0001_baslangic.geri.sql

CREATE SEQUENCE girdi_sira;                                   -- komut ve olay için ortak sıra no

CREATE TABLE koy (
  id uuid PRIMARY KEY,
  sahip uuid NOT NULL,
  surum bigint NOT NULL,
  durum jsonb NOT NULL,
  durum_sema smallint NOT NULL,
  kural_surumu text NOT NULL
);

CREATE TABLE gelen_kutusu (
  oyuncu uuid,
  istek_kimligi uuid,
  PRIMARY KEY (oyuncu, istek_kimligi),
  sira_no bigint NOT NULL UNIQUE DEFAULT nextval('girdi_sira'),
  tur text NOT NULL,
  govde jsonb NOT NULL,
  govde_ozeti bytea NOT NULL,
  kabul_ani timestamptz NOT NULL DEFAULT now(),
  etki_ani timestamptz,
  islendi_ani timestamptz,
  sonuc jsonb,
  hata text
);

CREATE TABLE olay (
  sira_no bigint PRIMARY KEY DEFAULT nextval('girdi_sira'),
  an timestamptz NOT NULL,
  tur text NOT NULL,
  govde jsonb NOT NULL,
  kural_surumu text NOT NULL,
  neden_sira_no bigint NOT NULL,
  islendi_ani timestamptz,
  hata text
);

CREATE TABLE rapor (
  id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  an timestamptz NOT NULL,
  saldiran_koy uuid NOT NULL,
  savunan_koy uuid NOT NULL,
  govde jsonb NOT NULL
);

CREATE TABLE giden_kutusu (
  id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  tur text NOT NULL,
  govde jsonb NOT NULL,
  yaratildi timestamptz NOT NULL DEFAULT now(),
  gonderildi_ani timestamptz
);

CREATE INDEX gelen_kutusu_islenmemis ON gelen_kutusu (kabul_ani, sira_no) WHERE islendi_ani IS NULL;
CREATE INDEX olay_islenmemis ON olay (an, sira_no) WHERE islendi_ani IS NULL;
CREATE INDEX giden_kutusu_gonderilmemis ON giden_kutusu (id) WHERE gonderildi_ani IS NULL;
