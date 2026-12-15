// Akan zaman çekirdeği testleri (docs/akan-zaman.md 8. bölüm, A-D örnekleri birebir). Saat ve rastgelelik yok.
import { test } from "node:test";
import assert from "node:assert/strict";
import {
  RET_KODLARI, birlikDagit, birlikKur, ilerlet, ilerletOlayli, kaynakDurumu, planDenetle, planKaydet, yeniAkisKoy,
} from "./akis.ts";
import type { AkisKoy, AkisPlan, Irk } from "./akis.ts";
import { AKIS_KURALI as C } from "./sayilar.ts";
import { hizDegistir, oyunAni, yeniSaat } from "./saat.ts";

const plan = (isler: Partial<AkisPlan> = {}): AkisPlan => ({
  yapi: 0, demirhane: 0, sarachane: 0, orman: 0, ocak: 0, agil: 0,
  yapiListe: [], demirhaneListe: [], sarachaneListe: [], ...isler,
});
const kur = (irk: Irk, p: AkisPlan, uste: Partial<AkisKoy> = {}): AkisKoy => ({ ...yeniAkisKoy(irk, 0, C), ...uste, plan: p });
const git = (k: AkisKoy, n: number) => ilerlet(k, k.adim + n, C);
const stok = (k: AkisKoy) => [k.odun, k.demir, k.deri, k.yiyecek];
const ekran = (k: AkisKoy) => stok(k).map((p) => Math.floor(p / C.G));
const hata = (r: { tamam: boolean }) => (r.tamam ? "tamam" : (r as unknown as { kod: string }).kod);

// --- Örnek A: 1x'te 60 sn, sonra 5x'te 60 sn = toplam 360 adım ---
const planA = plan({ orman: 2, ocak: 4, agil: 3 }); // tarla 3

test("A: 25. ve 60. adım, Yamalı", () => {
  const k = kur("yamali", planA);
  const a25 = git(k, 25);
  assert.deepEqual(stok(a25), [1350, 440, 390, 675]);
  assert.deepEqual(ekran(a25), [22, 7, 6, 11]);
  const a60 = git(k, 60);
  assert.deepEqual(stok(a60), [1560, 720, 600, 780]);
  assert.deepEqual(ekran(a60), [26, 12, 10, 13]);
});

test("A: 25. ve 60. adım, Düğümlü", () => {
  const k = kur("dugumlu", planA);
  assert.deepEqual(ekran(git(k, 25)), [22, 7, 6, 10]);
  assert.deepEqual(stok(git(k, 60)), [1560, 720, 600, 600]);
  assert.deepEqual(ekran(git(k, 60)), [26, 12, 10, 10]);
});

test("A: 360. adım Yamalı: 30-30-30-28, üçü dolu; dolma adımları 100, 195, 260", () => {
  const k = kur("yamali", planA);
  const s = git(k, 360);
  assert.deepEqual(stok(s), [1800, 1800, 1800, 1680]);
  assert.deepEqual(ekran(s), [30, 30, 30, 28]);
  const d = kaynakDurumu(s, C);
  assert.deepEqual([d.odun.dolu, d.demir.dolu, d.deri.dolu, d.yiyecek.dolu], [true, true, true, false]);
  const doldu = ilerletOlayli(k, 360, C).olaylar.filter((o) => o.tur === "doldu").map((o) => [o.ad, o.adim]);
  assert.deepEqual(doldu, [["odun", 100], ["demir", 195], ["deri", 260]]);
});

test("A: 360. adım Düğümlü: 45-45-40-10; odun ve demir dolu; dolma adımları 250, 308", () => {
  const k = kur("dugumlu", planA);
  const s = git(k, 360);
  assert.deepEqual(stok(s), [2700, 2700, 2400, 600]);
  assert.deepEqual(ekran(s), [45, 45, 40, 10]);
  const d = kaynakDurumu(s, C);
  assert.deepEqual([d.odun.dolu, d.demir.dolu, d.deri.dolu], [true, true, false]);
  const doldu = ilerletOlayli(k, 360, C).olaylar.filter((o) => o.tur === "doldu").map((o) => [o.ad, o.adim]);
  assert.deepEqual(doldu, [["odun", 250], ["demir", 308]]);
});

// --- Örnek B: Depo büyütme (Yamalı) ---
test("B: depo büyütme 45. adımda biter; 44. adımda seviye 1", () => {
  const k = kur("yamali", plan({ yapi: 4, orman: 2, ocak: 2, agil: 1, yapiListe: ["depo"] }));
  const bir = git(k, 1);
  assert.equal(bir.odun, 1200 - 900 + 6);
  assert.equal(bir.yapiEmek, 4);
  const a44 = git(k, 44);
  assert.equal(a44.yapiEmek, 176);
  assert.equal(a44.depoSeviye, 1);
  const a45 = git(k, 45);
  assert.equal(a45.depoSeviye, 2);
  assert.deepEqual(stok(a45), [570, 420, 330, 735]);
  assert.deepEqual(ekran(a45), [9, 7, 5, 12]);
  assert.equal(kaynakDurumu(a45, C).odun.kapasite, 50);
  assert.deepEqual(a45.plan.yapiListe, []);
});

test("B: Ambar dolu başlar; yeni kapasite büyütmenin bittiği adımın toplamasında geçerli", () => {
  const k = kur("yamali", plan({ yapi: 4, orman: 2, ocak: 2, agil: 1, yapiListe: ["ambar"] }), { yiyecek: 1800 });
  assert.equal(git(k, 44).yiyecek, 1800); // +3/adım ama kapasite 30
  assert.equal(kaynakDurumu(git(k, 44), C).yiyecek.duruyor, true);
  const s = ilerletOlayli(k, 45, C);
  assert.equal(s.durum.ambarSeviye, 2);
  assert.equal(s.durum.yiyecek, 1803); // kapasite 50 (3000) o adımda geçerli
  assert.equal(kaynakDurumu(s.durum, C).yiyecek.duruyor, false);
  assert.deepEqual(s.olaylar.filter((o) => o.tur === "bitti").map((o) => [o.ad, o.adim]), [["ambar", 45]]);
});

// --- Örnek C: malzeme bekleyen tezgâh (Düğümlü) ---
test("C: kılıç 31. adımda başlar, 50. adımda rafa girer", () => {
  const k = kur("dugumlu", plan({ demirhane: 3, ocak: 1, demirhaneListe: ["kilic"] }), { demirhaneHazir: true, demir: 60 });
  const a30 = git(k, 30);
  assert.equal(a30.demirhaneEmek, 0);
  assert.equal(a30.demir, 120);
  const a31 = git(k, 31);
  assert.equal(a31.demirhaneEmek, 3);
  assert.equal(a31.demir, 2);
  assert.equal(git(k, 49).kilic, 0);
  const a50 = git(k, 50);
  assert.equal(a50.kilic, 1);
  assert.deepEqual(a50.plan.demirhaneListe, []);
  assert.deepEqual(stok(a50), [1140, 40, 240, 1960]);
  assert.deepEqual(ekran(a50), [19, 0, 4, 32]);
});

// --- Örnek D: Ev ve gelen kişi ---
test("D: Ev 120. adımda biter, yer 15; kişi 179. adımda gelir", () => {
  const k = kur("dugumlu", plan({ yapi: 4, orman: 5, yapiListe: ["ev"] }));
  const a119 = git(k, 119);
  assert.equal(a119.yer, 12);
  const a120 = git(k, 120);
  assert.equal(a120.yer, 15);
  assert.equal(a120.sayac, 1);
  assert.equal(git(k, 178).calisan, 12);
  assert.equal(git(k, 179).calisan, 13);
  assert.equal(git(k, 179).sayac, 0);
  assert.equal(git(k, 180).plan.orman, 5); // yeni kişi tarlaya: plan değişmez
});

test("D: yer doluyken sayaç bekler", () => {
  const s = git(kur("dugumlu", plan({ orman: 1 })), 500);
  assert.equal(s.sayac, 0);
  assert.equal(s.calisan, 12);
});

// --- Değişmezler ---
test("tek adımda ilerlemek = k adımda ilerlemek (karmaşık plan, her iki halk)", () => {
  for (const irk of ["dugumlu", "yamali"] as const) {
    const k = kur(irk, plan({
      yapi: 3, demirhane: 2, orman: 1, ocak: 1, agil: 1,
      yapiListe: ["ev", "depo"], demirhaneListe: ["kilic", "zirh", "kilic"],
    }), { demirhaneHazir: true });
    const bir = ilerlet(k, 700, C);
    let parca = k;
    for (const hedef of [1, 2, 17, 60, 61, 333, 700]) parca = ilerlet(parca, hedef, C);
    assert.deepEqual(parca, bir);
    // girdi değişmez
    assert.equal(k.adim, 0);
  }
});

test("uzun çevrimdışı aralık: bir hafta (604800 adım) tek çağrıda; her şey kapasitede, hiçbir şey eksiye düşmez", (t) => {
  const baslangic = performance.now();
  const s = git(kur("dugumlu", plan({ orman: 4, ocak: 2 })), 7 * 24 * 3600);
  t.diagnostic(`604800 adım: ${Math.round(performance.now() - baslangic)} ms`);
  assert.equal(s.adim, 604800);
  assert.deepEqual(stok(s), [2700, 2700, 240, 2700]);
});

test("geride kalan hedef: durum olduğu gibi döner", () => {
  const k = kur("yamali", plan({ orman: 3 }));
  assert.deepEqual(ilerlet(k, 0, C), k);
  assert.deepEqual(ilerlet(git(k, 10), 5, C), git(k, 10));
});

test("depo dolunca üretim durur ve 'duruyor' görünür; fazlası birikmez", () => {
  assert.equal(git(kur("dugumlu", plan({ orman: 4 })), 300).odun, 2700); // 1200 + 12n, 125. adımda dolar
  const k2 = kur("yamali", plan({ orman: 6 })); // +18/adım: 33. adımda 1794, 34. adımda 1812 -> 1800
  const s = git(k2, 34);
  assert.equal(s.odun, 1800);
  assert.equal(kaynakDurumu(s, C).odun.duruyor, true);
  assert.equal(kaynakDurumu(git(k2, 33), C).odun.duruyor, false);
  assert.equal(kaynakDurumu(git(k2, 33), C).odun.dolu, false);
  assert.equal(git(k2, 400).odun, 1800);
  // üretimi olmayan dolu kaynak 'duruyor' değildir
  assert.equal(kaynakDurumu(git(k2, 400), C).demir.duruyor, false);
});

test("Ambar doluyken yiyecek kapasitede kalır; tarla yalnızca açığı doldurur", () => {
  const k = kur("yamali", plan({ orman: 4 }), { yiyecek: 1800 }); // tarla 8 kişi: +40-12
  const s = git(k, 50);
  assert.equal(s.yiyecek, 1800);
  assert.equal(kaynakDurumu(s, C).yiyecek.duruyor, true);
});

test("Yamalı tarla 5, Düğümlü tarla 4; Düğümlü kapasite 1,5 kat", () => {
  const p = plan({ orman: 4, ocak: 4 }); // tarla 4
  assert.equal(git(kur("yamali", p), 10).yiyecek, 600 + 10 * (20 - 12));
  assert.equal(git(kur("dugumlu", p), 10).yiyecek, 600 + 10 * (16 - 12));
  assert.equal(kaynakDurumu(kur("dugumlu", p), C).odun.kapasite, 45);
  assert.equal(kaynakDurumu(kur("yamali", p), C).odun.kapasite, 30);
  assert.equal(yeniAkisKoy("yamali", 0, C).irk, "yamali");
});

test("depo seviye zinciri: 5. seviyede SEVIYE_SON, YAPI_TEKRAR'dan hemen sonra", () => {
  const son = kur("yamali", plan(), { depoSeviye: 5 });
  assert.equal(hata(planDenetle(son, plan({ yapi: 1, yapiListe: ["depo"] }), C)), "SEVIYE_SON");
  assert.equal(hata(planDenetle(son, plan({ yapi: 1, yapiListe: ["ambar"] }), C)), "tamam");
  assert.equal(hata(planDenetle(son, plan({ yapi: 1, yapiListe: ["depo", "depo"] }), C)), "YAPI_TEKRAR");
  assert.equal(hata(planDenetle(kur("yamali", plan()), plan({ yapi: 1, yapiListe: ["depo", "depo"] }), C)), "YAPI_TEKRAR");
});

test("bedel ve süre tablosu: seviye 3 bedeli 25 odun + 4 demir, 5 emek (4 yapıcıyla 75 sn)", () => {
  const k = kur("yamali", plan({ yapi: 4, orman: 2, ocak: 2, yapiListe: ["depo"] }), { depoSeviye: 2, odun: 1500, demir: 240 });
  const bir = git(k, 1);
  assert.equal(bir.odun, 1500 - 1500 + 6);
  assert.equal(bir.demir, 240 - 240 + 4);
  assert.equal(git(k, 74).depoSeviye, 2);
  assert.equal(git(k, 75).depoSeviye, 3);
  // demir yetmiyorsa başlamaz: yapıcılar tarlaya geçer
  const az = kur("yamali", plan({ yapi: 4, yapiListe: ["depo"] }), { depoSeviye: 2, odun: 1500, demir: 239 });
  assert.equal(git(az, 5).yapiEmek, 0);
  assert.equal(git(az, 5).odun, 1500);
});

test("başlamış yapı: kişisi 0 ise bekler, ilerleme ve düşen malzeme korunur", () => {
  const k = git(kur("yamali", plan({ yapi: 4, orman: 4, yapiListe: ["ev"] })), 10);
  assert.equal(k.yapiEmek, 40);
  const durdu = planKaydet(k, plan({ yapi: 0, orman: 4, yapiListe: ["ev"] }), C);
  assert.ok(durdu.tamam);
  if (!durdu.tamam) return;
  const s = ilerlet(durdu.koy, 100, C);
  assert.equal(s.yapiEmek, 40);
  assert.equal(s.odun, k.odun + 90 * 12);
  assert.equal(hata(planKaydet(k, plan({ yapi: 4, orman: 4, yapiListe: ["demirhane"] }), C)), "BASLAMIS_YAPI");
});

test("ret kodları on iki ve ESKI_GUN yok; sofra kuralı halka göre", () => {
  assert.equal(RET_KODLARI.length, 12);
  assert.ok(!(RET_KODLARI as readonly string[]).includes("ESKI_GUN"));
  assert.ok((RET_KODLARI as readonly string[]).includes("SEVIYE_SON"));
  assert.equal(hata(planDenetle(kur("yamali", plan()), plan({ orman: 12 }), C)), "SOFRA");
  assert.equal(hata(planDenetle(kur("dugumlu", plan()), plan({ orman: 10 }), C)), "SOFRA"); // tarla 2 * 4 < 12
  assert.equal(hata(planDenetle(kur("dugumlu", plan()), plan({ orman: 9 }), C)), "tamam"); // 3 * 4 = 12
  assert.equal(hata(planDenetle(kur("yamali", plan()), plan({ orman: 9 }), C)), "tamam"); // 3 * 5 = 15
  assert.equal(hata(planDenetle(kur("yamali", plan()), plan({ orman: 10 }), C)), "SOFRA"); // 2 * 5 < 12
});

test("birlik kur / dağıt, pay hesabıyla", () => {
  const k = kur("yamali", plan({ orman: 3, ocak: 3 }), { kilic: 3, zirh: 3, ayakkabi: 3, yiyecek: 9 * C.G - 1 });
  assert.equal(hata(birlikKur(k, { tarla: 3 }, C)), "BIRLIK_EKSIK");
  const yeter = { ...k, yiyecek: 9 * C.G };
  const r = birlikKur(yeter, { tarla: 3 }, C);
  assert.ok(r.tamam);
  if (!r.tamam) return;
  assert.equal(r.koy.asker, 3);
  assert.equal(r.koy.calisan, 9);
  assert.equal(r.koy.yiyecek, 0);
  const geri = birlikDagit(r.koy, C);
  assert.ok(geri.tamam);
  if (geri.tamam) assert.equal(geri.koy.calisan, 12);
  assert.equal(hata(birlikDagit(yeter, C)), "BIRLIK_YOK");
});

test("saat: hız değişince o ana kadarki süre eski hızla işlenir; duraklatmada sayı değişmez", () => {
  // Ormanda 2 kişi; 1x'te 90 sn, sonra 3x'te 10 sn = 90 + 30 = 120 adım = 720 pay odun.
  let s = yeniSaat(0); // gerçek an 0 ms, oyun ani 0, 1x
  s = hizDegistir(s, 90_000, 3);
  assert.equal(oyunAni(s, 100_000), 120_000);
  const k = kur("dugumlu", plan({ orman: 2, ocak: 3, agil: 3 }));
  const uretim = (k2: AkisKoy) => k2.odun - 1200;
  const adim = Math.floor(oyunAni(s, 100_000) / 1000);
  assert.equal(uretim(ilerlet(k, adim, C)), 3 * 2 * 120);
  const duz = yeniSaat(0);
  assert.equal(Math.floor(oyunAni(duz, 120_000) / 1000), adim);
  // duraklat
  const dur = hizDegistir(s, 100_000, 0);
  assert.equal(oyunAni(dur, 100_000), 120_000);
  assert.equal(oyunAni(dur, 999_999), 120_000);
  // kesir hız değişince silinmez
  const yarim = hizDegistir(yeniSaat(0), 1_500, 5);
  assert.equal(oyunAni(yarim, 1_500), 1_500);
  assert.equal(oyunAni(yarim, 2_100), 1_500 + 3_000);
  // geçersiz hız
  assert.throws(() => hizDegistir(duz, 0, 4));
});

test("hız değişimi: aynı toplam oyun süresi, farklı hız dizileri aynı köyü verir", () => {
  const k = kur("yamali", plan({ yapi: 4, orman: 2, ocak: 2, agil: 1, yapiListe: ["depo"] }));
  // 1x'te 60 gerçek sn + 5x'te 12 gerçek sn = 120 oyun sn; 3x'te 40 sn aynı
  let a = yeniSaat(0);
  a = hizDegistir(a, 60_000, 5);
  const adimA = Math.floor(oyunAni(a, 72_000) / 1000);
  let b = yeniSaat(0);
  b = hizDegistir(b, 0, 3);
  const adimB = Math.floor(oyunAni(b, 40_000) / 1000);
  assert.equal(adimA, 120);
  assert.equal(adimB, 120);
  assert.deepEqual(ilerlet(k, adimA, C), ilerlet(k, adimB, C));
});

test("planKaydet girdiyi değiştirmez; GECERSIZ girdiler", () => {
  const k = kur("yamali", plan());
  const p = plan({ orman: 2, yapiListe: ["ev"], yapi: 1 });
  const kopya = structuredClone(p);
  const r = planKaydet(k, p, C);
  assert.ok(r.tamam);
  assert.deepEqual(p, kopya);
  assert.equal(hata(planKaydet(k, null, C)), "GECERSIZ");
  assert.equal(hata(planKaydet(k, { ...p, yapiListe: ["kale"] }, C)), "GECERSIZ");
  assert.equal(hata(planKaydet(k, { ...p, orman: -1 }, C)), "GECERSIZ");
  assert.equal(hata(planKaydet(k, plan({ yapi: 5 }), C)), "IS_SINIRI");
  assert.equal(hata(planKaydet(k, plan({ orman: 13 }), C)), "KISI_FAZLA");
});
