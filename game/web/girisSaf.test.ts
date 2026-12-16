// Giriş akışı (KAON-0036): URL ile durum açma, alan doğrulama ve prototip oturum.
import assert from "node:assert/strict";
import { test } from "node:test";
import { readFileSync } from "node:fs";
import { ekranCoz, girisDogrula, ORNEK_HATA, OTURUM_ANAHTARI, oturumVarMi, oturumYaz } from "./girisSaf.ts";

test("ekranCoz: köy durumları yalnız bilinen değerlerle açılır", () => {
  assert.deepEqual(ekranCoz("?ekran=koy&durum=yukleniyor", false), { tur: "koy-ornek", durum: "yukleniyor" });
  assert.deepEqual(ekranCoz("?ekran=koy&durum=baglanti-yok", true), { tur: "koy-ornek", durum: "baglanti-yok" });
  assert.deepEqual(ekranCoz("?ekran=koy&durum=bilinmeyen", false), { tur: "koy-ornek" });
});

test("ekranCoz: oturum yoksa giriş, varsa akış; URL durumları oturumdan bağımsız açılır", () => {
  assert.deepEqual(ekranCoz("", false), { tur: "giris", durum: null });
  assert.deepEqual(ekranCoz("", true), { tur: "akis" });
  assert.deepEqual(ekranCoz("?ekran=giris", true), { tur: "giris", durum: null });
  assert.deepEqual(ekranCoz("?ekran=giris&durum=hata", false), { tur: "giris", durum: "hata" });
  assert.deepEqual(ekranCoz("?ekran=giris&durum=yukleniyor", false), { tur: "giris", durum: "yukleniyor" });
  assert.deepEqual(ekranCoz("?ekran=giris&durum=sunucu-hata", false), { tur: "giris", durum: "sunucu-hata" });
  assert.deepEqual(ekranCoz("?ekran=giris&durum=xyz", false), { tur: "giris", durum: null });
  assert.deepEqual(ekranCoz("?ekran=koy", false), { tur: "koy-ornek" });
  assert.deepEqual(ekranCoz("?ekran=bilinmeyen", false), { tur: "giris", durum: null });
});

test("girisDogrula: boş ad, boş ve kısa (<6) parola alanın altında yazıyla reddedilir; geçerli alan geçer", () => {
  assert.equal(girisDogrula("Ayşe", "123456"), null);
  assert.equal(girisDogrula("  ", "123456")?.alan, "ad");
  assert.equal(girisDogrula("Ayşe", "")?.alan, "parola");
  assert.equal(girisDogrula("Ayşe", "12345")?.alan, "parola");
  assert.notEqual(girisDogrula("Ayşe", "")?.mesaj, girisDogrula("Ayşe", "12345")?.mesaj);
  assert.equal(girisDogrula("", "")?.alan, "ad");
  assert.equal(ORNEK_HATA.alan, "ad");
  assert.ok(ORNEK_HATA.mesaj.length > 0);
});

test("oturum: yalnız ad ve bayrak saklanır, parola yazılmaz; bozuk kayıt oturum sayılmaz", () => {
  const kayit = new Map<string, string>();
  const depo = { getItem: (k: string) => kayit.get(k) ?? null, setItem: (k: string, v: string) => void kayit.set(k, v) };
  assert.equal(oturumVarMi(depo), false);
  oturumYaz(depo, "  Ayşe ");
  assert.deepEqual(JSON.parse(kayit.get(OTURUM_ANAHTARI)!), { ad: "Ayşe", oturum: true });
  assert.equal(oturumVarMi(depo), true);
  kayit.set(OTURUM_ANAHTARI, "bozuk{");
  assert.equal(oturumVarMi(depo), false);
});

test("ekranlar.json: her adres ekranCoz ile çözülür", () => {
  const liste = JSON.parse(readFileSync(new URL("./ekranlar.json", import.meta.url), "utf8")) as { ekranlar: { ad: string; adres: string }[] };
  assert.ok(liste.ekranlar.length >= 5);
  for (const e of liste.ekranlar) {
    const s = ekranCoz(new URL(e.adres, "http://x").search, false);
    assert.equal(s.tur === "giris" || s.tur === "koy-ornek", true, e.ad);
  }
});
