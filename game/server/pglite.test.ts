// PGlite duman testi: diske yaz, kapat, yeniden oku, aynı (köy, gün) çiftini reddet.
import { test } from "node:test";
import assert from "node:assert/strict";
import { mkdtemp, rm } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { PGlite } from "@electric-sql/pglite";

test("PGlite diske yazar, yeniden okur, aynı (köy, gün) çiftini reddeder", async () => {
  const klasor = await mkdtemp(join(tmpdir(), "kaon-pglite-"));
  const veri = join(klasor, "veri");
  try {
    const db = new PGlite(veri);
    await db.exec("CREATE TABLE sabah (koy int NOT NULL, gun int NOT NULL, odun int NOT NULL, PRIMARY KEY (koy, gun))");
    await db.query("INSERT INTO sabah (koy, gun, odun) VALUES ($1, $2, $3)", [1, 1, 18]);
    await db.close();

    const yeniden = new PGlite(veri);
    const oku = await yeniden.query<{ odun: number }>("SELECT odun FROM sabah WHERE koy = $1 AND gun = $2", [1, 1]);
    assert.equal(oku.rows[0]?.odun, 18);
    await assert.rejects(yeniden.query("INSERT INTO sabah (koy, gun, odun) VALUES ($1, $2, $3)", [1, 1, 99]), /duplicate key/);
    const say = await yeniden.query<{ n: number }>("SELECT count(*)::int AS n FROM sabah");
    assert.equal(say.rows[0]?.n, 1);
    await yeniden.close();
  } finally {
    await rm(klasor, { recursive: true, force: true });
  }
});
