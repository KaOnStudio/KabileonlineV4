// main.ts giriş testi: gerçek süreç, PORT=0, geçici veri klasörü. Süreç her durumda öldürülür.
import { test } from "node:test";
import assert from "node:assert/strict";
import { spawn } from "node:child_process";
import type { ChildProcess } from "node:child_process";
import { existsSync } from "node:fs";
import { mkdtemp, rm } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import type { KoyYaniti } from "./api.ts";

const MAIN = join(import.meta.dirname, "main.ts");
const INDEX = join(import.meta.dirname, "..", "dist", "index.html");
const SINIR = 60_000;

type Cocuk = { p: ChildProcess; cikti: () => string; bitti: Promise<number | null> };

function baslat(veri: string, port: string): Cocuk {
  const p = spawn(process.execPath, [MAIN, "--deneme"], {
    env: { ...process.env, PORT: port, KAON_VERI: veri },
    stdio: ["ignore", "pipe", "pipe"],
  });
  let metin = "";
  p.stdout?.on("data", (d) => (metin += d));
  p.stderr?.on("data", (d) => (metin += d));
  const bitti = new Promise<number | null>((coz) => p.once("close", (kod) => coz(kod)));
  return { p, cikti: () => metin, bitti };
}

async function bekle<T>(is: Promise<T>, ms: number, ne: string): Promise<T> {
  let zaman: NodeJS.Timeout | undefined;
  const sinir = new Promise<never>((_, red) => (zaman = setTimeout(() => red(new Error(`${ne}: zaman aşımı`)), ms)));
  try {
    return await Promise.race([is, sinir]);
  } finally {
    clearTimeout(zaman);
  }
}

// Çıktıda desen görünene kadar bekler; satırlar ayrı yazımlarla geldiği için tek bir satırın görünmesi ötekini garanti etmez.
async function ciktiBekle(c: Cocuk, desen: RegExp, ne: string): Promise<RegExpExecArray> {
  const bul = async (): Promise<RegExpExecArray> => {
    for (;;) {
      const m = desen.exec(c.cikti());
      if (m) return m;
      if (c.p.exitCode !== null) throw new Error(`süreç erken bitti: ${c.cikti()}`);
      await new Promise((r) => setTimeout(r, 50));
    }
  };
  return bekle(bul(), 30_000, ne);
}

async function adresBekle(c: Cocuk): Promise<string> {
  const m = await ciktiBekle(c, /Kabile Online: (http:\/\/127\.0\.0\.1:\d+)/, "adres satırı");
  return m[1]!;
}

async function oldur(c: Cocuk | undefined) {
  if (!c) return;
  if (c.p.exitCode === null) c.p.kill();
  await bekle(c.bitti, 10_000, "süreç çıkışı").catch(() => {
    c.p.kill("SIGKILL");
    return c.bitti;
  });
}

test("main.ts: adres satırı, /api/koy, statik kök ve dolu kapı", { timeout: SINIR }, async () => {
  const klasor = await mkdtemp(join(tmpdir(), "kaon-main-"));
  let a: Cocuk | undefined;
  let b: Cocuk | undefined;
  try {
    a = baslat(join(klasor, "a"), "0");
    const adres = await adresBekle(a);
    await ciktiBekle(a, /Ctrl\+C/, "Ctrl+C satırı");

    const koy = await fetch(`${adres}/api/koy`);
    assert.equal(koy.status, 200);
    assert.equal(((await koy.json()) as KoyYaniti).koy.gun, 1);

    const kok = await fetch(`${adres}/`);
    if (existsSync(INDEX)) {
      assert.equal(kok.status, 200);
      assert.match(kok.headers.get("content-type") ?? "", /html/);
    } else {
      assert.equal(kok.status, 404);
    }

    // Aynı kapıya ikinci süreç: farklı veri klasörü, çıkış kodu 1, yığın izi yok.
    b = baslat(join(klasor, "b"), new URL(adres).port);
    const kod = await bekle(b.bitti, 30_000, "dolu kapı çıkışı");
    assert.equal(kod, 1);
    assert.match(b.cikti(), /dolu/);
    assert.doesNotMatch(b.cikti(), /\bat .*\(/);
  } finally {
    await oldur(a);
    await oldur(b);
    await rm(klasor, { recursive: true, force: true, maxRetries: 5, retryDelay: 200 });
  }
});
