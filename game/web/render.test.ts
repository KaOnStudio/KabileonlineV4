// render.ts: glob tüm render dosyalarını yakalar; taban kesri ve kutu boyutu manifestten gelir.
import assert from "node:assert/strict";
import { test } from "node:test";
import { fileURLToPath } from "node:url";
import { createServer } from "vite";

const kok = fileURLToPath(new URL("..", import.meta.url));

async function yukle(): Promise<{ r: typeof import("./render.ts"); kapat: () => Promise<void> }> {
  const sunucu = await createServer({ root: kok, configFile: false, appType: "custom", logLevel: "silent", server: { middlewareMode: true } });
  return { r: (await sunucu.ssrLoadModule("/web/render.ts")) as typeof import("./render.ts"), kapat: () => sunucu.close() };
}

test("render.ts: 9 bina x 3 seviye x 2 halk, işçi ve zemin yakalanır; taban kesri doğrudur", async () => {
  const { r, kapat } = await yukle();
  try {
    const a = r.binaRender("ambar", "yamali", 2);
    assert.ok(a, "ambar-yamali-s2 bulunmalı");
    assert.ok(Math.abs(a.tabanX - 0.5) < 0.02, `tabanX ${a.tabanX}`);
    assert.ok(a.tabanY > 0.7 && a.tabanY < 1, `tabanY ${a.tabanY}`);
    assert.equal(a.gen, 3.2);
    assert.equal(a.yuk, 4);
    let n = 0;
    for (const y of ["depo", "ambar", "ev", "demirhane", "sarachane", "tarla", "orman", "ocak", "agil"]) {
      for (const irk of ["dugumlu", "yamali"] as const) {
        for (const s of [1, 2, 3]) { assert.ok(r.binaRender(y, irk, s), `${y} ${irk} s${s}`); n++; }
      }
    }
    for (const irk of ["dugumlu", "yamali"] as const) { assert.ok(r.isciRender(irk)); n++; }
    assert.ok(r.zeminRender()); n++;
    assert.ok(r.renderBul("zemin-yol")); n++;
    assert.equal(n, 58);
    assert.equal(r.binaRender("yok", "yamali", 1), null);
  } finally { await kapat(); }
});

test("boyut1x: boyut_1x, boyut_3x / 6, varsayılan sırası", async () => {
  const { r, kapat } = await yukle();
  try {
    assert.deepEqual(r.boyut1x({ boyut_1x: [80, 40], boyut_3x: [480, 240] }), [80, 40]);
    assert.deepEqual(r.boyut1x({ boyut_3x: [768, 960] }), [128, 160]);
    assert.deepEqual(r.boyut1x(undefined), [128, 160]);
  } finally { await kapat(); }
});
