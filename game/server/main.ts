// Giriş: veritabanını açar, sunucuyu kurar, dinler. Kurma işlevi uygulama.ts'te (test edilebilsin diye).
import fastifyStatic from "@fastify/static";
import type { PGlite } from "@electric-sql/pglite";
import { existsSync } from "node:fs";
import { join, resolve } from "node:path";
import { ac } from "./kayit/kayit.ts";
import { dinle, sunucuKur } from "./uygulama.ts";

const kok = join(import.meta.dirname, "..");
const veriKlasoru = resolve(process.env.KAON_VERI ?? join(kok, ".data"));

// Beklenen hatalar tek cümleyle bildirilir; yığın izi yazılmaz.
function bitir(cumle: string): never {
  console.error(cumle);
  process.exit(1);
}

let db: PGlite;
try {
  db = await ac(veriKlasoru);
} catch {
  bitir(`Veritabanı açılamadı (${veriKlasoru}); klasör başka bir süreçte açık, bozuk ya da yazılamıyor olabilir.`);
}

// İstek başına günlük kapalı: adres satırı terminalde okunsun.
const app = await sunucuKur({ db, deneme: process.argv.includes("--deneme"), logger: false });

const dist = join(kok, "dist");
if (existsSync(dist)) await app.register(fastifyStatic, { root: dist });

const kapat = async () => {
  await app.close();
  await db.close();
  process.exit(0);
};
process.on("SIGINT", kapat);
process.on("SIGTERM", kapat);

const port = Number(process.env.PORT ?? 4310);
try {
  const adres = await dinle(app, port);
  console.log(`Kabile Online: ${adres}`);
  console.log("Kapatmak için Ctrl+C.");
} catch (e) {
  await app.close().catch(() => {});
  await db.close().catch(() => {});
  if ((e as { code?: string }).code === "EADDRINUSE") bitir(`${port} kapısı dolu; başka bir Kabile Online açık olabilir. PORT ile başka kapı seçebilirsin.`);
  bitir(`Sunucu başlatılamadı: ${(e as Error).message}`);
}
