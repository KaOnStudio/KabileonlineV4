// Sunucu testleri: gerçek PGlite (geçici klasör) üzerinde fastify.inject. Saat ve rastgelelik yok.
import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, rm } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import type { AddressInfo } from "node:net";
import type { FastifyInstance } from "fastify";
import type { PGlite } from "@electric-sql/pglite";
import { ac } from "./kayit/kayit.ts";
import { dinle, sunucuKur } from "./uygulama.ts";
import type { KoyYaniti, YarinYaniti } from "./api.ts";

type Ortam = { db: PGlite; app: FastifyInstance; klasor: string };

async function ortamKur(deneme = true, klasor?: string): Promise<Ortam> {
  klasor ??= await mkdtemp(join(tmpdir(), "kaon-sunucu-"));
  const db = await ac(join(klasor, "veri"));
  return { db, app: await sunucuKur({ db, deneme }), klasor };
}
async function ortamKapat(o: Ortam, sil = true) {
  await o.app.close();
  await o.db.close();
  if (sil) await rm(o.klasor, { recursive: true, force: true });
}
const istek = (app: FastifyInstance, yol: string, govde?: object) =>
  app.inject(govde ? { method: "POST", url: yol, payload: govde } : { method: "GET", url: yol });
const koyAl = async (app: FastifyInstance) => (await istek(app, "/api/koy")).json<KoyYaniti>();
const sayi = async (db: PGlite, sql: string) => ((await db.query<{ n: number }>(sql)).rows[0]?.n ?? -1);

const plan = (isler: object = {}, yapiListe: string[] = [], demirhaneListe: string[] = [], sarachaneListe: string[] = []) =>
  ({ yapi: 0, demirhane: 0, sarachane: 0, orman: 0, ocak: 0, agil: 0, ...isler, yapiListe, demirhaneListe, sarachaneListe });
const K3 = ["kilic", "kilic", "kilic"];
const Z3 = ["zirh", "zirh", "zirh"];
const A3 = ["ayakkabi", "ayakkabi", "ayakkabi"];

// "Önce tezgâh" yedi günü (docs/emek-zinciri.md): [plan, birlik seçimi]
const ONCE_TEZGAH: [object, object | undefined][] = [
  [plan({ yapi: 4, orman: 2, ocak: 2, agil: 1 }, ["demirhane"]), undefined],
  [plan({ yapi: 2, demirhane: 3, orman: 2, ocak: 2 }, ["sarachane"], K3), undefined],
  [plan({ yapi: 3, demirhane: 3, sarachane: 3 }, ["ev"], Z3, A3), undefined],
  [plan({ yapi: 4, ocak: 2 }, ["ev"]), { sarachane: 3 }],
  [plan({ yapi: 1, orman: 1, ocak: 1, agil: 3 }, ["ev"]), undefined],
  [plan({ demirhane: 3, ocak: 3 }, [], K3), undefined],
  [plan({ demirhane: 3, sarachane: 3 }, [], Z3, A3), undefined],
];

// Bir oyun günü API üzerinden: (varsa) birlik kur, planı kaydet, günü çevir.
async function gunOyna(app: FastifyInstance, p: object, secim?: object) {
  const gun = (await koyAl(app)).koy.gun;
  if (secim) assert.equal((await istek(app, "/api/birlik/kur", { gun, secim })).statusCode, 200);
  assert.equal((await istek(app, "/api/plan", { gun, plan: p })).statusCode, 200);
  assert.equal((await istek(app, "/api/deneme/gunu-cevir", { gun })).statusCode, 200);
}
const depo = (k: { odun: number; demir: number; deri: number; yiyecek: number }) => [k.odun, k.demir, k.deri, k.yiyecek];

test("1. aynı gün için iki eşzamanlı günü çevir: biri geçer, öteki ESKI_GUN", async () => {
  const o = await ortamKur();
  try {
    await koyAl(o.app);
    const [a, b] = await Promise.all([
      istek(o.app, "/api/deneme/gunu-cevir", { gun: 1 }),
      istek(o.app, "/api/deneme/gunu-cevir", { gun: 1 }),
    ]);
    assert.deepEqual([a.statusCode, b.statusCode].sort(), [200, 409]);
    const red = (a.statusCode === 409 ? a : b).json();
    assert.equal(red.kod, "ESKI_GUN");
    assert.equal(await sayi(o.db, "SELECT count(*)::int AS n FROM sabah WHERE gun = 1"), 1);
    assert.equal(await sayi(o.db, "SELECT count(*)::int AS n FROM sabah"), 1);
    assert.equal((await koyAl(o.app)).koy.gun, 2);
  } finally { await ortamKapat(o); }
});

test("2. aynı (köy, gün) sabahını ikinci kez yazmayı veritabanı reddeder, işlem geri alınır", async () => {
  const o = await ortamKur();
  try {
    const once = await koyAl(o.app);
    const id = await sayi(o.db, "SELECT id AS n FROM koy");
    await o.db.query("INSERT INTO sabah (koy_id, gun, durum) VALUES ($1, 1, '{}'::jsonb)", [id]);
    const r = await istek(o.app, "/api/deneme/gunu-cevir", { gun: 1 });
    assert.equal(r.statusCode, 500);
    assert.deepEqual(Object.keys(r.json()).sort(), ["ileti", "kod", "sayilar"]);
    assert.doesNotMatch(r.body, /duplicate|sabah|pkey/i); // ayrıntı sızmaz
    const sonra = await koyAl(o.app);
    assert.deepEqual(sonra.koy, once.koy);
    assert.equal(sonra.koy.gun, 1);
    assert.equal(await sayi(o.db, "SELECT count(*)::int AS n FROM sabah"), 1);
  } finally { await ortamKapat(o); }
});

test("3. önce tezgâh: yedi gün API üzerinden", async () => {
  const o = await ortamKur();
  try {
    for (const [p, secim] of ONCE_TEZGAH) await gunOyna(o.app, p, secim);
    const { koy } = await koyAl(o.app);
    assert.equal(koy.gun, 8);
    assert.deepEqual(depo(koy), [1, 0, 0, 10]);
    assert.deepEqual([koy.kilic, koy.zirh, koy.ayakkabi], [3, 3, 3]);
    assert.equal(koy.calisan, 12);
    assert.equal(koy.asker, 3);
    assert.equal(koy.yer, 15);
  } finally { await ortamKapat(o); }
});

test("4. 6. gün girmeyen: 7. gün dönüş özeti iki sabah", async () => {
  const o = await ortamKur();
  try {
    assert.equal((await koyAl(o.app)).ozet, null); // 1. günde özet yok
    for (const [p, secim] of ONCE_TEZGAH.slice(0, 5)) await gunOyna(o.app, p, secim);
    assert.equal((await istek(o.app, "/api/deneme/gunu-cevir", { gun: 6 })).statusCode, 200);
    const k = await koyAl(o.app);
    assert.equal(k.koy.gun, 7);
    const ozet = k.ozet;
    assert.ok(ozet);
    assert.equal(ozet.girmedi, true);
    assert.equal(ozet.gunler.length, 2);
    assert.deepEqual(depo(ozet.toplam.once), [1, 4, 0, 1]);
    assert.equal(ozet.toplam.giden.yiyecek, 25);
    assert.deepEqual(depo(ozet.toplam.gelen), [6, 4, 12, 32]);
    assert.deepEqual(depo(ozet.toplam.sonra), [7, 8, 12, 8]);
    assert.equal(ozet.gelenKisi, 2);
    assert.ok(ozet.biten.includes("ev"));
  } finally { await ortamKapat(o); }
});

test("5. yarını gör kaydetmez; günü çevirince aynı depo; reddedilen plan kaydı değiştirmez", async () => {
  const o = await ortamKur();
  try {
    const once = await koyAl(o.app);
    const p = ONCE_TEZGAH[0]?.[0] ?? {};
    const y = await istek(o.app, "/api/yarin", { gun: 1, plan: p });
    assert.equal(y.statusCode, 200);
    const yarin = y.json<YarinYaniti>();
    assert.deepEqual(depo(yarin.yarin), [18, 8, 6, 10]);
    assert.equal(yarin.tarla, 3);
    assert.deepEqual(await koyAl(o.app), once);

    await gunOyna(o.app, p);
    assert.deepEqual((await koyAl(o.app)).koy, yarin.yarin);

    const simdi = await koyAl(o.app);
    const sofra = await istek(o.app, "/api/plan", { gun: 2, plan: plan({ yapi: 4, orman: 4, ocak: 4 }) });
    assert.equal(sofra.statusCode, 422);
    assert.equal(sofra.json().kod, "SOFRA");
    const yarinRet = await istek(o.app, "/api/yarin", { gun: 2, plan: plan({ orman: 12 }) });
    assert.equal(yarinRet.statusCode, 422);
    assert.deepEqual(await koyAl(o.app), simdi);
  } finally { await ortamKapat(o); }
});

test("6. kapatıp aynı klasörden açınca köy aynı; taşıma yinelenmez", async () => {
  const o = await ortamKur();
  try {
    for (const [p, secim] of ONCE_TEZGAH.slice(0, 4)) await gunOyna(o.app, p, secim);
    const once = await koyAl(o.app);
    const tasima = await sayi(o.db, "SELECT count(*)::int AS n FROM tasima");
    assert.ok(tasima >= 1);
    await ortamKapat(o, false);

    const yeni = await ortamKur(true, o.klasor);
    Object.assign(o, yeni);
    assert.deepEqual(await koyAl(yeni.app), once);
    assert.equal(await sayi(yeni.db, "SELECT count(*)::int AS n FROM tasima"), tasima);
    assert.equal(await sayi(yeni.db, "SELECT count(*)::int AS n FROM sabah"), 4);
  } finally { await ortamKapat(o); }
});

test("7. iki oyuncunun köyü birbirini etkilemez", async () => {
  const klasor = await mkdtemp(join(tmpdir(), "kaon-sunucu-"));
  const db = await ac(join(klasor, "veri"));
  const a = await sunucuKur({ db, deneme: true, oyuncu: "oyuncu-a" });
  const b = await sunucuKur({ db, deneme: true, oyuncu: "oyuncu-b" });
  try {
    await gunOyna(a, ONCE_TEZGAH[0]?.[0] ?? {});
    const kb = await koyAl(b);
    assert.equal(kb.koy.gun, 1);
    assert.deepEqual(depo(kb.koy), [20, 4, 4, 10]);
    assert.equal(await sayi(db, "SELECT count(*)::int AS n FROM koy"), 2);
    await gunOyna(b, plan());
    assert.deepEqual(depo((await koyAl(a)).koy), [18, 8, 6, 10]);
    // baştan kur yalnızca kendi köyünü sıfırlar
    assert.equal((await istek(b, "/api/deneme/bastan-kur", { onay: true })).statusCode, 200);
    assert.equal((await koyAl(b)).koy.gun, 1);
    assert.equal((await koyAl(a)).koy.gun, 2);
  } finally {
    await a.close(); await b.close(); await db.close();
    await rm(klasor, { recursive: true, force: true });
  }
});

test("8. bayraksız deneme uçları 404", async () => {
  const o = await ortamKur(false);
  try {
    assert.equal((await istek(o.app, "/api/deneme/gunu-cevir", { gun: 1 })).statusCode, 404);
    assert.equal((await istek(o.app, "/api/deneme/bastan-kur", { onay: true })).statusCode, 404);
    const k = await koyAl(o.app);
    assert.equal(k.deneme, false);
    assert.equal(k.koy.gun, 1);
  } finally { await ortamKapat(o); }
});

test("9. yabancı Host 403, JSON olmayan gövde ret, büyük gövde ret", async () => {
  const o = await ortamKur();
  try {
    const yabanci = await o.app.inject({ method: "GET", url: "/api/koy", headers: { host: "kotu.example" } });
    assert.equal(yabanci.statusCode, 403);
    const yerel = await o.app.inject({ method: "GET", url: "/api/koy", headers: { host: "127.0.0.1:4310" } });
    assert.equal(yerel.statusCode, 200);
    const metin = await o.app.inject({
      method: "POST", url: "/api/plan", headers: { "content-type": "text/plain" }, payload: JSON.stringify({ gun: 1, plan: plan() }),
    });
    assert.equal(metin.statusCode, 415);
    assert.equal((await koyAl(o.app)).koy.gun, 1);
    const buyuk = await o.app.inject({ method: "POST", url: "/api/plan", payload: { gun: 1, dolgu: "x".repeat(17 * 1024) } });
    assert.equal(buyuk.statusCode, 413);
  } finally { await ortamKapat(o); }
});

test("10. yalnızca 127.0.0.1 dinlenir", async () => {
  const o = await ortamKur();
  try {
    await dinle(o.app, 0);
    const adres = o.app.server.address() as AddressInfo;
    assert.equal(adres.address, "127.0.0.1");
    const r = await fetch(`http://127.0.0.1:${adres.port}/api/koy`);
    assert.equal(r.status, 200);
    assert.equal(((await r.json()) as KoyYaniti).koy.gun, 1);
  } finally { await ortamKapat(o); }
});
