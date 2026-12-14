// Saf yardımcıların sınaması: metin doldurma, liste durumu, eksikler dizgesi, ret metni.
import assert from "node:assert/strict";
import { test } from "node:test";
import type { Sabah } from "../server/kural/kural.ts";
import { doldur, t } from "./metin.ts";
import { bitenOzet, listeDurumlari, miktarlar, retMetni, uyarilar } from "./saf.ts";

test("doldur: yerleri doldurur, verilmeyeni olduğu gibi bırakır", () => {
  assert.equal(doldur("{a}. gün, {b}", { a: 3, b: "x" }), "3. gün, x");
  assert.equal(doldur("{a} {eksik}", { a: 1 }), "1 {eksik}");
  assert.equal(t("genel.gun_basligi", { gun: 7 }), "7. gün");
});

test("miktarlar: sıra korunur, sıfır atlanır, ad küçük harf", () => {
  assert.equal(miktarlar({ demir: 2, odun: 1 }), "2 demir, 1 odun");
  assert.equal(miktarlar({ kilic: 0, zirh: 3, ayakkabi: 3, yiyecek: 5 }), "3 zırh, 3 ayakkabı, 5 yiyecek");
  assert.equal(miktarlar({ odun: 16, emek: 8 }), "16 odun, 8 emek");
});

test("listeDurumlari: baştan (bugün - yarın) kadarı biter", () => {
  const o = { yapi: false, basladi: false, kisi: 3, bekleyen: false };
  assert.deepEqual(listeDurumlari(["zirh", "zirh", "kilic"], ["kilic"], o), ["biter", "biter", "yapilmaz"]);
  const y = { yapi: true, basladi: false, kisi: 3, bekleyen: false };
  assert.deepEqual(listeDurumlari(["ev", "demirhane"], ["ev", "demirhane"], y), ["baslar", "baslamaz"]);
  assert.deepEqual(listeDurumlari(["ev"], ["ev"], { ...y, basladi: true }), ["basladi"]);
  assert.deepEqual(listeDurumlari(["ev"], ["ev"], { ...y, bekleyen: true }), ["baslamaz"]);
  assert.deepEqual(listeDurumlari(["demirhane"], [], y), ["biter"]);
});

test("retMetni: eksikler dizgesi ve birlikte SOFRA -> SOFRA_BIRLIK", () => {
  assert.match(retMetni("BIRLIK_EKSIK", { zirh: 3, ayakkabi: 3, yiyecek: 5 }), /3 zırh, 3 ayakkabı, 5 yiyecek eksik/);
  assert.match(retMetni("SOFRA", { yiyen: 12, tarlaVerdigi: 8 }), /12 kişi yemek yer, tarla 8 yiyecek verir/);
  assert.match(retMetni("SOFRA", { yiyen: 12, tarlaVerdigi: 8 }, true), /^Birlik kurulamadı/);
  assert.equal(retMetni("SUNUCU_HATASI", {}), t("hatalar.beklenmeyen"));
  assert.doesNotMatch(retMetni("ESKI_GUN", { koyGunu: 4 }), /[{}]/);
});

test("bitenOzet: yapılar ile parça sayıları ayrılır", () => {
  assert.deepEqual(bitenOzet(["sarachane", "kilic", "kilic", "zirh"]), {
    yapilar: ["sarachane"], parcalar: [{ ad: "kilic", sayi: 2 }, { ad: "zirh", sayi: 1 }],
  });
});

test("uyarilar: boş liste, başlayamayan ve sığmayan sabah alanlarından", () => {
  const d = { odun: 0, demir: 0, deri: 0, yiyecek: 0 };
  const sabah: Sabah = {
    gun: 3, once: d, giden: d, gelen: d, sigmayan: { ...d, yiyecek: 16 }, sonra: d, biten: [], gelenKisi: 0,
    bosta: { yapi: 0, demirhane: 3, sarachane: 2 }, bekleyen: [{ is: "sarachane", oge: "ayakkabi", eksik: { deri: 2 } }],
  };
  const plan = {
    yapi: 0, demirhane: 3, sarachane: 2, orman: 0, ocak: 0, agil: 0,
    yapiListe: [], demirhaneListe: [], sarachaneListe: ["ayakkabi" as const],
  };
  const u = uyarilar(sabah, plan);
  assert.equal(u.length, 3);
  assert.match(u[0], /^Demirhane: listesi boş, 3 kişi tarlada çalışır/);
  assert.match(u[1], /Ayakkabı başlayamıyor: 2 deri eksik/);
  assert.match(u[2], /Yiyecek yarın dolu olacak; 16 tanesi sığmaz/);
});
