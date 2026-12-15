-- Akan zaman (KAON-0022): tek oyun saati, oyuncu başına akan köy, kimlikli istekler. Eski tablolara dokunmaz.

-- Tek satır: { capaOyunMs, capaGercekMs, hiz }
CREATE TABLE oyun_saati (
  id integer PRIMARY KEY CHECK (id = 1),
  durum jsonb NOT NULL
);

CREATE TABLE akis_koy (
  id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  oyuncu text NOT NULL UNIQUE,
  durum jsonb NOT NULL
);

-- Aynı kimlikli istek ikinci kez etki doğurmaz.
CREATE TABLE akis_istek (
  koy_id integer NOT NULL REFERENCES akis_koy (id) ON DELETE CASCADE,
  kimlik text NOT NULL,
  PRIMARY KEY (koy_id, kimlik)
);
