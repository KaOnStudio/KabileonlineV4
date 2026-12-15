// Akan zaman uçları: gerçek PGlite (geçici klasör) üzerinde fastify.inject; gerçek an sahte saatten gelir.
import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, rm } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import type { FastifyInstance } from "fastify";
import type { PGlite } from "@electric-sql/pglite";
import { ac } from "../kayit/kayit.ts";
import { sunucuKur } from "../uygulama.ts";
import type { AkisYaniti } from "../api.ts";

type Ortam = { db: PGlite; app: FastifyInstance; klasor: string; saat: { t: number } };

async function ortamKur(deneme = true, klasor?: string, saat = { t: 5_000_000 }): Promise<Ortam> {
  klasor ??= await mkdtemp(join(tmpdir(), "kaon-akis-"));
  const db = await ac(join(klasor, "veri"));
  return { db, app: await sunucuKur({ db, deneme, simdi: () => saat.t }), klasor, saat };
}
async function kapat(o: Ortam, sil = true) {
  await o.app.close();
  await o.db.close();
  if (sil) await rm(o.klasor, { recursive: true, force: true });
}
const istek = (o: Ortam, yol: string, govde?: object) =>
  o.app.inject(govde ? { method: "POST", url: yol, payload: govde } : { method: "GET", url: yol });
const oku = async (o: Ortam) => (await istek(o, "/api/akis")).json<AkisYaniti>();
const ilerle = (o: Ortam, sn: number) => { o.saat.t += sn * 1000; };
const plan = (isler: object = {}, yapiListe: string[] = []) =>
  ({ yapi: 0, demirhane: 0, sarachane: 0, orman: 0, ocak: 0, agil: 0, ...isler, yapiListe, demirhaneListe: [], sarachaneListe: [] });
const ekran = (y: AkisYaniti) => y.kaynaklar && Object.values(y.kaynaklar).map((d) => d.ekran);

async function baslat(o: Ortam, irk: string, p: object) {
  assert.equal((await istek(o, "/api/akis/irk", { irk })).statusCode, 200);
  assert.equal((await istek(o, "/api/akis/plan", { plan: p })).statusCode, 200);
}

test("ırk seçimi oyun başında bir kez; köy yokken eylemler GECERSIZ", async () => {
  const o = await ortamKur();
  try {
    const y0 = await oku(o);
    assert.equal(y0.kurulu, false);
    assert.equal(y0.koy, null);
    assert.equal(y0.hiz, 1);
    assert.equal((await istek(o, "/api/akis/plan", { plan: plan() })).json().kod, "GECERSIZ");
    assert.equal((await istek(o, "/api/akis/irk", { irk: "kaya" })).statusCode, 422);
    const y1 = (await istek(o, "/api/akis/irk", { irk: "dugumlu" })).json<AkisYaniti>();
    assert.equal(y1.kurulu, true);
    assert.equal(y1.koy?.irk, "dugumlu");
    assert.equal(y1.kaynaklar?.odun.kapasite, 45);
    assert.equal((await istek(o, "/api/akis/irk", { irk: "yamali" })).statusCode, 422);
    assert.equal((await oku(o)).koy?.irk, "dugumlu");
  } finally { await kapat(o); }
});

test("hiçbir düğmeye basmadan akar; Örnek A: 1x'te 60 sn, 5x'te 60 sn = 360 adım, Yamalı", async () => {
  const o = await ortamKur();
  try {
    await baslat(o, "yamali", plan({ orman: 2, ocak: 4, agil: 3 }));
    ilerle(o, 25);
    assert.deepEqual(ekran(await oku(o)), [22, 7, 6, 11]);
    ilerle(o, 35);
    const a60 = await oku(o);
    assert.equal(a60.adim, 60);
    assert.deepEqual(ekran(a60), [26, 12, 10, 13]);
    assert.equal((await istek(o, "/api/deneme/hiz", { hiz: 5 })).json<AkisYaniti>().hiz, 5);
    ilerle(o, 60);
    const a360 = await oku(o);
    assert.equal(a360.adim, 360);
    assert.deepEqual(ekran(a360), [30, 30, 30, 28]);
    assert.deepEqual([a360.kaynaklar?.odun.dolu, a360.kaynaklar?.odun.duruyor, a360.kaynaklar?.yiyecek.dolu], [true, true, false]);
    // duraklat: sayılar değişmez
    await istek(o, "/api/deneme/hiz", { hiz: 0 });
    ilerle(o, 600);
    assert.deepEqual((await oku(o)).koy, a360.koy);
  } finally { await kapat(o); }
});

test("hız değişimi: 1x'te 90 sn + 3x'te 10 sn = 120 adım; geçersiz hız ret", async () => {
  const o = await ortamKur();
  try {
    await baslat(o, "dugumlu", plan({ orman: 2, ocak: 3, agil: 3 }));
    ilerle(o, 90);
    await istek(o, "/api/deneme/hiz", { hiz: 3 });
    ilerle(o, 10);
    const y = await oku(o);
    assert.equal(y.adim, 120);
    assert.equal(y.koy?.odun, 1200 + 3 * 2 * 120);
    for (const kotu of [4, -1, "2", null]) assert.equal((await istek(o, "/api/deneme/hiz", { hiz: kotu })).statusCode, 422);
    assert.equal((await oku(o)).hiz, 3);
  } finally { await kapat(o); }
});

test("Örnek B: depo büyütme zamanla tamamlanır; kapasite ve ekran değişir", async () => {
  const o = await ortamKur();
  try {
    await baslat(o, "yamali", plan({ yapi: 4, orman: 2, ocak: 2, agil: 1 }));
    assert.equal((await istek(o, "/api/akis/yapi", { yapi: "depo" })).statusCode, 200);
    ilerle(o, 44);
    const a44 = await oku(o);
    assert.equal(a44.koy?.depoSeviye, 1);
    assert.equal(a44.kaynaklar?.odun.kapasite, 30);
    ilerle(o, 1);
    const a45 = await oku(o);
    assert.equal(a45.koy?.depoSeviye, 2);
    assert.equal(a45.kaynaklar?.odun.kapasite, 50);
    assert.deepEqual(ekran(a45), [9, 7, 5, 12]);
    assert.deepEqual(a45.koy?.plan.yapiListe, []);
  } finally { await kapat(o); }
});

test("kimlikli istek ikinci kez etki doğurmaz; eşzamanlı iki büyütme biri geçer, öteki YAPI_TEKRAR", async () => {
  const o = await ortamKur();
  try {
    await baslat(o, "yamali", plan({ yapi: 2, orman: 2 }));
    const a = await istek(o, "/api/akis/plan", { plan: plan({ orman: 5 }), istek: "k-1" });
    assert.equal(a.json<AkisYaniti>().tekrar, false);
    const b = await istek(o, "/api/akis/plan", { plan: plan({ orman: 1 }), istek: "k-1" }); // aynı kimlik, başka içerik
    assert.equal(b.statusCode, 200);
    assert.equal(b.json<AkisYaniti>().tekrar, true);
    assert.equal((await oku(o)).koy?.plan.orman, 5);
    assert.equal((await istek(o, "/api/akis/plan", { plan: plan(), istek: "kötü kimlik!" })).statusCode, 422);

    const [x, y] = await Promise.all([
      istek(o, "/api/akis/yapi", { yapi: "ambar", istek: "e-1" }),
      istek(o, "/api/akis/yapi", { yapi: "ambar", istek: "e-2" }),
    ]);
    assert.deepEqual([x.statusCode, y.statusCode].sort(), [200, 422]);
    assert.equal((x.statusCode === 422 ? x : y).json().kod, "YAPI_TEKRAR");
    assert.deepEqual((await oku(o)).koy?.plan.yapiListe, ["ambar"]);
  } finally { await kapat(o); }
});

test("kapatıp aynı klasörden açınca köy ve saat aynı; taşıma yinelenmez; canlıda hız 1", async () => {
  const o = await ortamKur();
  try {
    await baslat(o, "dugumlu", plan({ orman: 2, ocak: 2, agil: 2 }));
    await istek(o, "/api/deneme/hiz", { hiz: 5 });
    ilerle(o, 20);
    const once = await oku(o);
    assert.equal(once.adim, 100);
    const tasima = (await o.db.query<{ n: number }>("SELECT count(*)::int AS n FROM tasima")).rows[0]?.n;
    assert.ok((tasima ?? 0) >= 2);
    await kapat(o, false);

    const yeni = await ortamKur(true, o.klasor, o.saat);
    Object.assign(o, yeni);
    assert.deepEqual(await oku(yeni), once);
    assert.equal((await yeni.db.query<{ n: number }>("SELECT count(*)::int AS n FROM tasima")).rows[0]?.n, tasima);
    await kapat(yeni, false);

    // bayraksız açılış: hız 1'e iner, geçmiş korunur, deneme uçları yok
    const canli = await ortamKur(false, o.klasor, o.saat);
    Object.assign(o, canli);
    const c = await oku(canli);
    assert.equal(c.hiz, 1);
    assert.equal(c.adim, 100);
    ilerle(canli, 10);
    assert.equal((await oku(canli)).adim, 110);
    assert.equal((await istek(canli, "/api/deneme/hiz", { hiz: 2 })).statusCode, 404);
    assert.equal((await istek(canli, "/api/deneme/akis-bastan-kur", { onay: true })).statusCode, 404);
  } finally { await kapat(o); }
});
