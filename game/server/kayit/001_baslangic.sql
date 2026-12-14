CREATE TABLE koy (
  id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  oyuncu text NOT NULL UNIQUE,
  gun integer NOT NULL CHECK (gun >= 1),
  durum jsonb NOT NULL,
  son_islem_gunu integer NOT NULL CHECK (son_islem_gunu >= 1)
);

-- Her bitmiş günün sabah hesabı; aynı (köy, gün) iki kez yazılamaz.
CREATE TABLE sabah (
  koy_id integer NOT NULL REFERENCES koy (id) ON DELETE CASCADE,
  gun integer NOT NULL CHECK (gun >= 1),
  durum jsonb NOT NULL,
  PRIMARY KEY (koy_id, gun)
);
