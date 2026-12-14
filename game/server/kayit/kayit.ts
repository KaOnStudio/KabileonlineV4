// Kalıcı kayıt: PGlite. Kural burada yok; her değişiklik tek işlemde köyü kilitler, çekirdeği çağırır, yazar.
import { PGlite } from "@electric-sql/pglite";
import type { Transaction } from "@electric-sql/pglite";
import { readdir, readFile } from "node:fs/promises";
import { join } from "node:path";
import { yeniKoy } from "../kural/kural.ts";
import type { Koy, Sabah, Sonuc } from "../kural/kural.ts";

export type Goruntu = { koy: Koy; sonIslemGunu: number; sabahlar: Sabah[] };

// Veri klasörü çağırandan gelir; verilmezse bellekte açılır.
export async function ac(klasor?: string): Promise<PGlite> {
  const db = new PGlite(klasor);
  await tasimalariYap(db);
  return db;
}

// Numaralı .sql dosyaları sırayla, her biri bir kez ve kendi işleminde uygulanır.
async function tasimalariYap(db: PGlite): Promise<void> {
  await db.exec("CREATE TABLE IF NOT EXISTS tasima (numara integer PRIMARY KEY, dosya text NOT NULL)");
  const yapilan = new Set((await db.query<{ numara: number }>("SELECT numara FROM tasima")).rows.map((r) => r.numara));
  const dosyalar = (await readdir(import.meta.dirname)).filter((d) => /^\d+_.+\.sql$/.test(d)).sort();
  for (const dosya of dosyalar) {
    const numara = Number.parseInt(dosya, 10);
    if (yapilan.has(numara)) continue;
    const sql = await readFile(join(import.meta.dirname, dosya), "utf8");
    await db.transaction(async (tx) => {
      await tx.exec(sql);
      await tx.query("INSERT INTO tasima (numara, dosya) VALUES ($1, $2)", [numara, dosya]);
    });
  }
}

type Satir = { id: number; durum: Koy; son_islem_gunu: number };

// Oyuncunun köyünü bulur; yoksa 1. gün köyünü kurar (kuruluş 1. günün işlemidir).
async function koyuBul(tx: Transaction, oyuncu: string, kilitle: boolean) {
  const sql = `SELECT id, durum, son_islem_gunu FROM koy WHERE oyuncu = $1${kilitle ? " FOR UPDATE" : ""}`;
  let r = await tx.query<Satir>(sql, [oyuncu]);
  if (r.rows.length === 0) {
    await tx.query(
      "INSERT INTO koy (oyuncu, gun, durum, son_islem_gunu) VALUES ($1, 1, $2::jsonb, 1) ON CONFLICT (oyuncu) DO NOTHING",
      [oyuncu, JSON.stringify(yeniKoy())],
    );
    r = await tx.query<Satir>(sql, [oyuncu]);
  }
  const s = r.rows[0];
  if (!s) throw new Error("köy bulunamadı");
  return { id: s.id, koy: s.durum, sonIslem: s.son_islem_gunu };
}

// Köy ve dönüş özeti için gereken sabah hesapları: S ile B-1 arası (S = B ise yalnızca B-1), 1. günde yok.
export function oku(db: PGlite, oyuncu: string): Promise<Goruntu> {
  return db.transaction(async (tx) => {
    const k = await koyuBul(tx, oyuncu, false);
    const bugun = k.koy.gun;
    let sabahlar: Sabah[] = [];
    if (bugun > 1) {
      const r = await tx.query<{ durum: Sabah }>(
        "SELECT durum FROM sabah WHERE koy_id = $1 AND gun BETWEEN $2 AND $3 ORDER BY gun",
        [k.id, Math.min(k.sonIslem, bugun - 1), bugun - 1],
      );
      sabahlar = r.rows.map((s) => s.durum);
    }
    return { koy: k.koy, sonIslemGunu: k.sonIslem, sabahlar };
  });
}

// islemMi: kabul edilen plan kaydı, birlik kurma ve dağıtma true; günü çevirmek false.
export function degistir<T extends { koy: Koy; sabah?: Sabah }>(
  db: PGlite, oyuncu: string, islemMi: boolean, kural: (koy: Koy) => Sonuc<T>,
): Promise<Sonuc<T>> {
  return db.transaction(async (tx) => {
    const k = await koyuBul(tx, oyuncu, true);
    const r = kural(k.koy);
    if (!r.tamam) return r;
    await tx.query("UPDATE koy SET gun = $2, durum = $3::jsonb, son_islem_gunu = $4 WHERE id = $1",
      [k.id, r.koy.gun, JSON.stringify(r.koy), islemMi ? r.koy.gun : k.sonIslem]);
    if (r.sabah) {
      await tx.query("INSERT INTO sabah (koy_id, gun, durum) VALUES ($1, $2, $3::jsonb)", [k.id, r.sabah.gun, JSON.stringify(r.sabah)]);
    }
    return r;
  });
}

// Köyü baştan kurar: geçmiş sabah hesapları silinir.
export function bastanKur(db: PGlite, oyuncu: string): Promise<void> {
  return db.transaction(async (tx) => {
    const k = await koyuBul(tx, oyuncu, true);
    await tx.query("DELETE FROM sabah WHERE koy_id = $1", [k.id]);
    await tx.query("UPDATE koy SET gun = 1, durum = $2::jsonb, son_islem_gunu = 1 WHERE id = $1", [k.id, JSON.stringify(yeniKoy())]);
  });
}
