// Giriş: veritabanını açar, sunucuyu kurar, dinler. Kurma işlevi uygulama.ts'te (test edilebilsin diye).
import fastifyStatic from "@fastify/static";
import { existsSync } from "node:fs";
import { join } from "node:path";
import { ac } from "./kayit/kayit.ts";
import { dinle, sunucuKur } from "./uygulama.ts";

const kok = join(import.meta.dirname, "..");
const db = await ac(join(kok, ".data"));
const app = await sunucuKur({ db, deneme: process.argv.includes("--deneme"), logger: true });

const dist = join(kok, "dist");
if (existsSync(dist)) await app.register(fastifyStatic, { root: dist });

const kapat = async () => {
  await app.close();
  await db.close();
  process.exit(0);
};
process.on("SIGINT", kapat);
process.on("SIGTERM", kapat);

const adres = await dinle(app, Number(process.env.PORT ?? 4310));
console.log(`Kabile Online: ${adres}`);
