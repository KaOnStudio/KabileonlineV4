// Beklenen sayılar docs/emek-zinciri.md ve docs/prototip-kurallari.md belgelerinden elle yazıldı.
import { test } from "node:test";
import assert from "node:assert/strict";
import { birlikDagit, birlikKur, gunDonumu, planKaydet, RET_KODLARI, yariniGor, yeniKoy } from "./kural.ts";
import type { Koy, Parca, Plan, Sonuc, Yapi } from "./kural.ts";

const plan = (
  isler: Partial<Omit<Plan, "yapiListe" | "demirhaneListe" | "sarachaneListe">> = {},
  yapiListe: Yapi[] = [], demirhaneListe: Parca[] = [], sarachaneListe: Parca[] = [],
): Plan => ({ yapi: 0, demirhane: 0, sarachane: 0, orman: 0, ocak: 0, agil: 0, ...isler, yapiListe, demirhaneListe, sarachaneListe });
const koyu = (o: Partial<Koy> = {}): Koy => ({ ...yeniKoy(), ...o });
const K3: Parca[] = ["kilic", "kilic", "kilic"];
const Z3: Parca[] = ["zirh", "zirh", "zirh"];
const A3: Parca[] = ["ayakkabi", "ayakkabi", "ayakkabi"];

function ok<T>(r: Sonuc<T>): T {
  if (!r.tamam) assert.fail(JSON.stringify(r));
  return r;
}
const ret = (r: Sonuc<unknown>) => (r.tamam ? "TAMAM" : r.kod);
const bekle = (odun: number, demir: number, deri: number, yiyecek: number, raf: [number, number, number], calisan: number, asker: number, yer: number) =>
  ({ odun, demir, deri, yiyecek, kilic: raf[0], zirh: raf[1], ayakkabi: raf[2], calisan, asker, yer });
const gor = (k: Koy) =>
  bekle(k.odun, k.demir, k.deri, k.yiyecek, [k.kilic, k.zirh, k.ayakkabi], k.calisan, k.asker, k.yer);

// Bir oyun günü: (varsa) önce birlik kur, sonra planı kaydet, sonra günü çevir.
function oyna(k: Koy, p: Plan, secim?: object): Koy {
  if (secim) k = ok(birlikKur(k, k.gun, secim)).koy;
  k = ok(planKaydet(k, k.gun, p)).koy;
  return ok(gunDonumu(k, k.gun)).koy;
}
type Gun = [Plan, object | undefined, ReturnType<typeof bekle>];

const ONCE_TEZGAH: Gun[] = [
  [plan({ yapi: 4, orman: 2, ocak: 2, agil: 1 }, ["demirhane"]), undefined, bekle(18, 8, 6, 10, [0, 0, 0], 12, 0, 12)],
  [plan({ yapi: 2, demirhane: 3, orman: 2, ocak: 2 }, ["sarachane"], K3), undefined, bekle(17, 6, 6, 10, [3, 0, 0], 12, 0, 12)],
  [plan({ yapi: 3, demirhane: 3, sarachane: 3 }, ["ev"], Z3, A3), undefined, bekle(1, 0, 0, 10, [3, 3, 3], 12, 0, 12)],
  [plan({ yapi: 4, ocak: 2 }, ["ev"]), { sarachane: 3 }, bekle(1, 4, 0, 1, [0, 0, 0], 9, 3, 12)],
  [plan({ yapi: 1, orman: 1, ocak: 1, agil: 3 }, ["ev"]), undefined, bekle(4, 6, 6, 1, [0, 0, 0], 10, 3, 15)],
  [plan({ demirhane: 3, ocak: 3 }, [], K3), undefined, bekle(1, 6, 6, 4, [3, 0, 0], 11, 3, 15)],
  [plan({ demirhane: 3, sarachane: 3 }, [], Z3, A3), undefined, bekle(1, 0, 0, 10, [3, 3, 3], 12, 3, 15)],
];

const ONCE_EV: Gun[] = [
  [plan({ yapi: 4, orman: 3, ocak: 2 }, ["ev"]), undefined, bekle(13, 8, 4, 10, [0, 0, 0], 12, 0, 12)],
  [plan({ yapi: 4, orman: 1, ocak: 2, agil: 2 }, ["ev"]), undefined, bekle(16, 12, 8, 10, [0, 0, 0], 13, 0, 15)],
  [plan({ yapi: 4, orman: 1, ocak: 3, agil: 1 }, ["demirhane"]), undefined, bekle(11, 18, 10, 13, [0, 0, 0], 14, 0, 15)],
  [plan({ yapi: 2, demirhane: 3, orman: 2, ocak: 2, agil: 1 }, ["sarachane"], K3), undefined, bekle(10, 16, 12, 15, [3, 0, 0], 15, 0, 15)],
  [plan({ demirhane: 3, sarachane: 3, orman: 4, ocak: 1 }, [], Z3, A3), undefined, bekle(22, 12, 6, 16, [3, 3, 3], 15, 0, 15)],
  [plan({ yapi: 4, demirhane: 3, sarachane: 1 }, ["ev"], K3, ["ayakkabi"]), { sarachane: 3 }, bekle(3, 6, 5, 8, [3, 0, 1], 12, 3, 15)],
  [plan({ yapi: 4, demirhane: 3, sarachane: 1 }, ["ev"], Z3, ["ayakkabi"]), undefined, bekle(3, 0, 1, 9, [3, 3, 2], 13, 3, 18)],
];

async function haftaOyna(t: import("node:test").TestContext, gunler: Gun[]): Promise<Koy> {
  let k = yeniKoy();
  for (const [i, [p, secim, beklenen]] of gunler.entries()) {
    k = oyna(k, p, secim);
    await t.test(`${i + 1}. günün kapanışı`, () => assert.deepEqual(gor(k), beklenen));
  }
  return k;
}

test("önce tezgâh: yedi gün", async (t) => {
  const k = await haftaOyna(t, ONCE_TEZGAH);
  // 8. gün sabahı ikinci birlik kurulur: depo 1-0-0-1
  const k8 = ok(birlikKur(k, 8, { sarachane: 3 })).koy;
  assert.deepEqual(gor(k8), bekle(1, 0, 0, 1, [0, 0, 0], 9, 6, 15));
});

test("önce ev: yedi gün; 8. gün birlikte bir çift ayakkabı eksik", async (t) => {
  const k = await haftaOyna(t, ONCE_EV);
  const r = birlikKur(k, 8, { sarachane: 1 });
  assert.deepEqual(r, { tamam: false, kod: "BIRLIK_EKSIK", sayilar: { ayakkabi: 1 } });
});

test("6. gün girilmeyen: aynı plan sürer, dönünce toparlar", async (t) => {
  let k = yeniKoy();
  for (const [p, secim] of ONCE_TEZGAH.slice(0, 5)) k = oyna(k, p, secim);
  const donum = ok(gunDonumu(k, 6)); // istek yok, yalnızca gün çevrilir
  assert.equal(donum.sabah.gelen.yiyecek, 20); // tarlada 5 kişi
  assert.deepEqual(gor(donum.koy), bekle(7, 8, 12, 8, [0, 0, 0], 11, 3, 15));
  assert.equal(donum.koy.calisan + donum.koy.asker, 14); // 14/15
  k = donum.koy;
  k = oyna(k, plan({ demirhane: 3, ocak: 4 }, [], K3));
  await t.test("7. gün", () => assert.deepEqual(gor(k), bekle(4, 10, 12, 10, [3, 0, 0], 12, 3, 15)));
  k = oyna(k, plan({ demirhane: 3, sarachane: 3, orman: 2 }, [], Z3, A3));
  await t.test("8. gün", () => assert.deepEqual(gor(k), bekle(10, 4, 6, 11, [3, 3, 3], 12, 3, 15)));
  await t.test("9. gün birlik: depo 10-4-6-2", () =>
    assert.deepEqual(gor(ok(birlikKur(k, 9, { sarachane: 3 })).koy), bekle(10, 4, 6, 2, [0, 0, 0], 9, 6, 15)));
});

test("sabah hesabı tutar: önce - giden + gelen - sığmayan = sonra", () => {
  const k = koyu({ odun: 28, demir: 4, deri: 4, yiyecek: 25, plan: plan({ orman: 3, ocak: 5 }) });
  const { sabah } = ok(gunDonumu(k, 1));
  for (const m of ["odun", "demir", "deri", "yiyecek"] as const) {
    assert.equal(sabah.once[m] - sabah.giden[m] + sabah.gelen[m] - sabah.sigmayan[m], sabah.sonra[m]);
  }
});

// ---- Sınır örnekleri (docs/prototip-kurallari.md bölüm 6) ----
const HAZIR = { demirhaneHazir: true, sarachaneHazir: true };

test("sınır 1: sofradan dönen plan", () => {
  const k = koyu();
  const r = planKaydet(k, 1, plan({ yapi: 4, orman: 3, ocak: 2, agil: 1 }, ["demirhane"]));
  assert.deepEqual(r, { tamam: false, kod: "SOFRA", sayilar: { yiyen: 12, tarlaVerdigi: 8 } });
  assert.deepEqual(k.plan, plan()); // kayıtlı plan boş kalır
});

test("sınır 2: listesi boş usta sofrada sayılmaz", () => {
  const k = koyu({ odun: 17, demir: 6, deri: 6, ...HAZIR });
  const r = planKaydet(k, 1, plan({ yapi: 4, demirhane: 3, sarachane: 3 }));
  assert.deepEqual(r, { tamam: false, kod: "SOFRA", sayilar: { yiyen: 12, tarlaVerdigi: 8 } });
});

test("sınır 3: kısmen yeten üç usta", () => {
  const k = koyu({ odun: 5, demir: 4, deri: 2, demirhaneHazir: true, plan: plan({ demirhane: 3, ocak: 2, agil: 3 }, [], ["kilic", "kilic", "zirh"]) });
  const s = ok(gunDonumu(k, 1));
  assert.deepEqual(gor(s.koy), bekle(3, 4, 8, 18, [2, 0, 0], 12, 0, 12));
  assert.equal(s.sabah.gelen.yiyecek, 20); // tarlada 5 kişi
  assert.deepEqual(s.koy.plan.demirhaneListe, ["zirh"]);
});

test("sınır 4: ortak deri", () => {
  const k = koyu({ odun: 0, demir: 6, deri: 3, ...HAZIR, plan: plan({ demirhane: 3, sarachane: 3 }, [], Z3, A3) });
  const s = ok(gunDonumu(k, 1));
  assert.deepEqual(gor(s.koy), bekle(0, 0, 0, 30, [0, 3, 0], 12, 0, 12));
  assert.deepEqual(s.koy.plan.sarachaneListe, A3);
  assert.equal(s.sabah.sigmayan.yiyecek, 4);
});

test("sınır 5: odunu yetmeyen yapı; ertesi gün başlar", () => {
  const k = koyu({ odun: 10, plan: plan({ yapi: 4, orman: 5 }, ["ev", "demirhane"]) });
  const s1 = ok(gunDonumu(k, 1));
  assert.deepEqual(gor(s1.koy), bekle(25, 4, 4, 26, [0, 0, 0], 12, 0, 12));
  assert.deepEqual(s1.koy.plan.yapiListe, ["ev", "demirhane"]);
  const s2 = ok(gunDonumu(s1.koy, 2));
  assert.deepEqual(gor(s2.koy), bekle(24, 4, 4, 26, [0, 0, 0], 12, 0, 12));
  assert.equal(s2.koy.yapiEmek, 4); // Ev 4/8
});

test("sınır 6: fazla yapıcı tarlaya gider", () => {
  const k = koyu({ plan: plan({ yapi: 4, orman: 5 }, ["sarachane", "ev"]) });
  const s = ok(gunDonumu(k, 1));
  assert.deepEqual(gor(s.koy), bekle(30, 4, 4, 18, [0, 0, 0], 12, 0, 12));
  assert.equal(s.sabah.sigmayan.odun, 1);
  assert.equal(s.koy.sarachaneHazir, true);
  assert.deepEqual(s.koy.plan.yapiListe, ["ev"]);
  assert.equal(s.koy.yapiEmek, 0); // Ev başlamaz
});

test("sınır 7: 30 sınırını aşan depo", () => {
  const k = koyu({ odun: 28, yiyecek: 25, plan: plan({ orman: 3, ocak: 5 }) });
  const s = ok(gunDonumu(k, 1));
  assert.deepEqual(gor(s.koy), bekle(30, 14, 4, 29, [0, 0, 0], 12, 0, 12));
  assert.equal(s.sabah.sigmayan.odun, 7);
});

test("sınır 8: birlik ve sofra, dağıtma", () => {
  const k = koyu({ odun: 1, demir: 0, deri: 0, yiyecek: 10, kilic: 3, zirh: 3, ayakkabi: 3, plan: plan({ yapi: 4, ocak: 2, agil: 3 }) });
  assert.deepEqual(birlikKur(k, 1, { tarla: 3 }), { tamam: false, kod: "SOFRA", sayilar: { yiyen: 12, tarlaVerdigi: 0 } });
  const kurulu = ok(birlikKur(k, 1, { agil: 3 })).koy;
  assert.deepEqual(gor(kurulu), bekle(1, 0, 0, 1, [0, 0, 0], 9, 3, 12));
  assert.deepEqual(kurulu.plan, plan({ yapi: 4, ocak: 2 })); // tarla 3
  const dagitik = ok(birlikDagit(kurulu, 1)).koy;
  assert.deepEqual(gor(dagitik), bekle(1, 0, 0, 1, [3, 3, 3], 12, 0, 12));
  assert.deepEqual(dagitik.plan, kurulu.plan); // plandaki sayılar değişmez: tarla 12 - 6 = 6
});

// ---- Yarını gör ----
test("yarını gör: gün dönümüyle aynı sonuç, hiçbir şey kaydetmez", () => {
  const k = yeniKoy();
  const p = plan({ yapi: 4, orman: 2, ocak: 2, agil: 1 }, ["demirhane"]);
  const y = ok(yariniGor(k, 1, p));
  assert.deepEqual(gor(y.yarin), bekle(18, 8, 6, 10, [0, 0, 0], 12, 0, 12));
  assert.deepEqual(y.yarin, oyna(k, p));
  assert.deepEqual(k, yeniKoy());
  assert.equal(ret(yariniGor(k, 1, plan({ yapi: 4, orman: 3, ocak: 2, agil: 1 }, ["demirhane"]))), "SOFRA");
});

// ---- Ret kodları ----
test("ret kodları belgedeki sırada ve on iki tane", () => {
  assert.deepEqual([...RET_KODLARI], [
    "ESKI_GUN", "GECERSIZ", "IS_SINIRI", "KISI_FAZLA", "LISTE_SINIRI", "TEZGAH_YOK",
    "YAPI_TEKRAR", "BASLAMIS_YAPI", "BIRLIK_EKSIK", "SECIM_HATALI", "BIRLIK_YOK", "SOFRA",
  ]);
});

test("ESKI_GUN: her istekte, ve GECERSIZ'den önce", () => {
  const k = koyu(HAZIR);
  assert.deepEqual(planKaydet(k, 2, plan()), { tamam: false, kod: "ESKI_GUN", sayilar: { koyGunu: 1 } });
  assert.equal(ret(planKaydet(k, 2, null)), "ESKI_GUN");
  assert.equal(ret(yariniGor(k, 0, plan())), "ESKI_GUN");
  assert.equal(ret(birlikKur(k, 2, {})), "ESKI_GUN");
  assert.equal(ret(birlikDagit(k, 2)), "ESKI_GUN");
  assert.equal(ret(gunDonumu(k, 2)), "ESKI_GUN");
});

test("GECERSIZ: dış girdi", () => {
  const k = koyu(HAZIR);
  const kotu: unknown[] = [
    null, undefined, [], "plan", 5, plan({ orman: NaN }), plan({ orman: -1 }), plan({ orman: 1.5 }),
    plan({ orman: Infinity }), { ...plan(), yapiListe: ["kale"] }, { ...plan(), demirhaneListe: ["ayakkabi"] },
    { ...plan(), sarachaneListe: ["kilic"] }, { ...plan(), yapiListe: "ev" }, { ...plan(), bilinmeyen: 1 },
    { yapi: 0 },
  ];
  for (const p of kotu) assert.equal(ret(planKaydet(k, 1, p)), "GECERSIZ", JSON.stringify(p));
  assert.equal(ret(planKaydet(k, NaN, plan())), "GECERSIZ");
  assert.equal(ret(planKaydet(k, "1", plan())), "GECERSIZ");
  assert.equal(ret(yariniGor(k, 1, null)), "GECERSIZ");
  for (const s of [null, [], 3, { tarla: -1 }, { tarla: 1.5 }, { tarla: NaN }, { demirci: 3 }]) {
    assert.equal(ret(birlikKur(k, 1, s)), "GECERSIZ", JSON.stringify(s));
  }
  assert.equal(ret(birlikDagit(k, NaN)), "GECERSIZ");
  assert.equal(ret(gunDonumu(k, null)), "GECERSIZ");
  assert.equal(ret(gunDonumu(k, undefined)), "GECERSIZ");
});

test("IS_SINIRI", () => {
  const k = koyu(HAZIR);
  for (const isler of [{ yapi: 5 }, { demirhane: 4 }, { sarachane: 4 }]) {
    assert.equal(ret(planKaydet(k, 1, plan(isler))), "IS_SINIRI");
  }
  assert.equal(ret(planKaydet(k, 1, plan({ yapi: 4, demirhane: 3, sarachane: 3 }, [], K3, A3))), "SOFRA"); // sınırda: IS_SINIRI değil
});

test("KISI_FAZLA", () => {
  assert.deepEqual(planKaydet(koyu(), 1, plan({ orman: 7, ocak: 6 })), { tamam: false, kod: "KISI_FAZLA", sayilar: { toplam: 13, calisan: 12 } });
});

test("LISTE_SINIRI", () => {
  const k = koyu(HAZIR);
  assert.equal(ret(planKaydet(k, 1, plan({}, ["ev", "ev", "ev", "ev"]))), "LISTE_SINIRI");
  assert.equal(ret(planKaydet(k, 1, plan({ demirhane: 3 }, [], [...K3, ...Z3, "kilic"]))), "LISTE_SINIRI");
  assert.equal(ret(planKaydet(k, 1, plan({ sarachane: 3 }, [], [], [...A3, ...A3, "ayakkabi"]))), "LISTE_SINIRI");
  assert.equal(ret(planKaydet(k, 1, plan({ yapi: 4 }, ["ev", "ev", "ev"], [...K3, ...Z3]))), "TAMAM");
});

test("TEZGAH_YOK: bitmemiş tezgâha usta ya da parça", () => {
  const k = koyu();
  assert.equal(ret(planKaydet(k, 1, plan({ demirhane: 1 }))), "TEZGAH_YOK");
  assert.equal(ret(planKaydet(k, 1, plan({}, [], ["kilic"]))), "TEZGAH_YOK");
  assert.equal(ret(planKaydet(k, 1, plan({ sarachane: 1 }))), "TEZGAH_YOK");
  assert.equal(ret(planKaydet(k, 1, plan({}, [], [], ["ayakkabi"]))), "TEZGAH_YOK");
  assert.equal(ret(planKaydet(koyu({ demirhaneHazir: true }), 1, plan({ demirhane: 1 }, [], ["kilic"]))), "TAMAM");
});

test("YAPI_TEKRAR: Ev yinelenebilir", () => {
  assert.equal(ret(planKaydet(koyu({ demirhaneHazir: true }), 1, plan({}, ["demirhane"]))), "YAPI_TEKRAR");
  assert.equal(ret(planKaydet(koyu({ sarachaneHazir: true }), 1, plan({}, ["sarachane"]))), "YAPI_TEKRAR");
  assert.equal(ret(planKaydet(koyu(), 1, plan({}, ["demirhane", "demirhane"]))), "YAPI_TEKRAR");
  assert.equal(ret(planKaydet(koyu(), 1, plan({}, ["sarachane", "ev", "sarachane"]))), "YAPI_TEKRAR");
  assert.equal(ret(planKaydet(koyu(), 1, plan({}, ["ev", "ev"]))), "TAMAM");
});

test("BASLAMIS_YAPI: başlamış yapı ilk sırada kalır", () => {
  const k = koyu({ yapiEmek: 3, plan: plan({ yapi: 4 }, ["ev"]) });
  assert.equal(ret(planKaydet(k, 1, plan({ yapi: 4 }, []))), "BASLAMIS_YAPI");
  assert.equal(ret(planKaydet(k, 1, plan({ yapi: 4 }, ["demirhane", "ev"]))), "BASLAMIS_YAPI");
  assert.equal(ret(planKaydet(k, 1, plan({ yapi: 4 }, ["ev", "demirhane"]))), "TAMAM");
  assert.equal(ret(planKaydet(koyu({ plan: plan({ yapi: 4 }, ["ev"]) }), 1, plan())), "TAMAM"); // başlamamış: bedelsiz silinir
});

test("BIRLIK_EKSIK: eksikler sayıyla", () => {
  const dolu = { kilic: 3, zirh: 3, ayakkabi: 3, yiyecek: 9 };
  assert.deepEqual(birlikKur(koyu({ ...dolu, ayakkabi: 2 }), 1, { tarla: 3 }), { tamam: false, kod: "BIRLIK_EKSIK", sayilar: { ayakkabi: 1 } });
  assert.deepEqual(birlikKur(koyu(), 1, { tarla: 3 }), { tamam: false, kod: "BIRLIK_EKSIK", sayilar: { kilic: 3, zirh: 3, ayakkabi: 3 } });
  assert.deepEqual(birlikKur(koyu({ ...dolu, yiyecek: 8 }), 1, { tarla: 3 }), { tamam: false, kod: "BIRLIK_EKSIK", sayilar: { yiyecek: 1 } });
});

test("SECIM_HATALI", () => {
  const k = koyu({ kilic: 3, zirh: 3, ayakkabi: 3, plan: plan({ sarachane: 3 }) });
  for (const s of [{}, { sarachane: 2 }, { sarachane: 4 }, { ocak: 3 }, { tarla: 1, sarachane: 3 }, { tarla: 10 }]) {
    assert.equal(ret(birlikKur(k, 1, s)), "SECIM_HATALI", JSON.stringify(s));
  }
  assert.equal(ret(birlikKur(k, 1, { tarla: 1, sarachane: 2 })), "TAMAM");
});

test("BIRLIK_YOK", () => {
  assert.equal(ret(birlikDagit(yeniKoy(), 1)), "BIRLIK_YOK");
  assert.equal(ret(birlikDagit(koyu({ asker: 2 }), 1)), "BIRLIK_YOK");
});

test("SOFRA: birlik kurarken en son bakılır", () => {
  const k = koyu({ kilic: 3, zirh: 3, ayakkabi: 3, yiyecek: 9, plan: plan({ orman: 9 }) });
  assert.deepEqual(birlikKur(k, 1, { tarla: 3 }), { tamam: false, kod: "SOFRA", sayilar: { yiyen: 12, tarlaVerdigi: 0 } });
});

// ---- Girdi değişmez ----
function dondur<T>(x: T): T {
  if (typeof x === "object" && x !== null) { Object.values(x).forEach(dondur); Object.freeze(x); }
  return x;
}

test("girdi nesneleri değişmez", () => {
  const k = dondur(koyu({ kilic: 3, zirh: 3, ayakkabi: 3, yiyecek: 20, demirhaneHazir: true, asker: 3, calisan: 15, yer: 18,
    plan: plan({ yapi: 4, demirhane: 3, orman: 1 }, ["ev"], K3) }));
  const kopya = structuredClone(k);
  const p = dondur(plan({ yapi: 4, demirhane: 3, orman: 1 }, ["ev"], K3));
  const secim = dondur({ orman: 1, yapi: 2 });
  ok(planKaydet(k, 1, p));
  ok(yariniGor(k, 1, p));
  ok(gunDonumu(k, 1));
  ok(birlikKur(k, 1, secim));
  ok(birlikDagit(k, 1));
  assert.deepEqual(k, kopya);
  assert.deepEqual(p, plan({ yapi: 4, demirhane: 3, orman: 1 }, ["ev"], K3));
});

// ---- Boşta kalanlar ve bekleyen öğeler (ekran kural hesaplamasın diye) ----
test("boşta: malzemesi yetmeyen Ev, 15 odun eksik", () => {
  const k = koyu({ odun: 1, demir: 6, deri: 6, yiyecek: 4, plan: plan({ yapi: 1 }, ["ev"]) });
  const { sabah } = ok(gunDonumu(k, 1));
  assert.deepEqual(sabah.bosta, { yapi: 1, demirhane: 0, sarachane: 0 });
  assert.deepEqual(sabah.bekleyen, [{ is: "yapi", oge: "ev", eksik: { odun: 15 } }]);
});

test("boşta: deri yetmeyen zırh, üç usta boşta, 1 deri eksik", () => {
  const k = koyu({ odun: 1, demir: 4, deri: 0, yiyecek: 1, zirh: 3, demirhaneHazir: true, plan: plan({ demirhane: 3, agil: 3 }, [], Z3) });
  const { sabah } = ok(gunDonumu(k, 1));
  assert.deepEqual(sabah.bosta, { yapi: 0, demirhane: 3, sarachane: 0 });
  assert.deepEqual(sabah.bekleyen, [{ is: "demirhane", oge: "zirh", eksik: { deri: 1 } }]);
});

test("boşta: liste bitince ya da yapı sürerken bekleyen yok", () => {
  const k = koyu({ demirhaneHazir: true, plan: plan({ yapi: 4, demirhane: 3 }, ["ev"], ["kilic"]) });
  const { sabah } = ok(gunDonumu(k, 1));
  assert.deepEqual(sabah.bosta, { yapi: 0, demirhane: 2, sarachane: 0 });
  assert.deepEqual(sabah.bekleyen, []);
});
