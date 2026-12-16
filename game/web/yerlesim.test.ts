// Köy sahnesi yerleşimi (KAON-0036): çakışma yok, en küçük bina 64 px, görseller doğal genişliğin üstüne büyütülmez.
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { fileURLToPath } from "node:url";
import { createServer } from "vite";
import { BINA_ENAZ, BINA_ENCOK, BOSLUK, KENAR, ETIKET_YUK, binaSiniri, kesisir, yerlesim } from "./yerlesim.ts";

const render = (ad: string) => fileURLToPath(new URL(`./gorsel/render/${ad}`, import.meta.url));

// WebP başlığından piksel genişliği (VP8, VP8L, VP8X).
function webpGenislik(dosya: string): number {
  const b = readFileSync(dosya);
  const tur = b.toString("latin1", 12, 16);
  if (tur === "VP8X") return b.readUIntLE(24, 3) + 1;
  if (tur === "VP8L") return (b.readUInt32LE(21) & 0x3fff) + 1;
  return b.readUInt16LE(26) & 0x3fff;
}

test("çakışma yok: 390 ve 1366 (ve 320, 600, 960) genişlikte gövde kutuları arası en az 4 px, etiket başka gövdeyle kesişmez", () => {
  for (const gen of [320, 390, 600, 960, 1366]) {
    const sahne = Math.min(gen - 2 * 16, 960); // sahne kutusu: yan boşluk 16, en çok 960
    for (const dpr of [1, 2, 3]) {
      const y = yerlesim(sahne, 9, binaSiniri(dpr));
      assert.ok(BOSLUK >= 4);
      for (let i = 0; i < 9; i++) {
        const g = y.govde[i]!, e = y.etiket[i]!, kap = y.kap[i]!;
        assert.ok(g.gen >= BINA_ENAZ && g.gen >= 64, `${gen}: bina ${g.gen} < 64`);
        assert.ok(g.gen <= BINA_ENCOK);
        assert.ok(kap.gen >= 44 && kap.yuk >= 44, "dokunma alanı");
        assert.equal(e.yuk, ETIKET_YUK);
        // sahne içinde, kenar payıyla
        for (const k of [g, e, kap]) {
          assert.ok(k.x >= 0 && k.x + k.gen <= y.gen, `${gen}: yatay taşma`);
          assert.ok(k.y >= KENAR && k.y + k.yuk <= y.yuk - KENAR + 0, `${gen}: dikey taşma`);
        }
        for (let j = 0; j < 9; j++) {
          if (i === j) continue;
          assert.equal(kesisir(g, y.govde[j]!, 4), false, `${gen}/${dpr}: gövde ${i} ve ${j} kesişiyor ya da 4 px'ten yakın`);
          assert.equal(kesisir(e, y.govde[j]!, 4), false, `${gen}/${dpr}: etiket ${i}, gövde ${j} ile kesişiyor`);
          assert.equal(kesisir(e, y.etiket[j]!, 4), false, `${gen}/${dpr}: etiket ${i} ve ${j} kesişiyor`);
        }
        assert.equal(kesisir(g, e), false, "etiket kendi gövdesinin altında, üstüne binmez");
      }
    }
  }
});

test("bina genişliği: 320'de 64 px'ten küçük olmaz, ekran oranı 3'te 85 px'i aşmaz, 1366'da 112 px; dokuz bina 3x3", () => {
  const dar = yerlesim(390 - 32, 9, binaSiniri(3));
  const genis = yerlesim(960, 9, binaSiniri(1));
  assert.ok(yerlesim(320 - 32, 9, binaSiniri(3)).bina >= 64);
  assert.equal(dar.bina, 85); // 3 x 85 = 255 <= 256
  assert.equal(genis.bina, 112);
  assert.equal(new Set(dar.kap.map((k) => k.x)).size, 3);
  assert.equal(new Set(dar.kap.map((k) => k.y)).size, 3);
  assert.ok(genis.yuk <= 600, `geniş sahne yüksekliği ${genis.yuk}`);
});

test("keskinlik: srcset genişlikleri dosyaların gerçek genişliğidir; gösterim x ekran oranı en büyük dosyayı aşmaz", async () => {
  const sunucu = await createServer({ root: fileURLToPath(new URL("..", import.meta.url)), configFile: false, appType: "custom", logLevel: "silent", server: { middlewareMode: true } });
  try {
    const r = (await sunucu.ssrLoadModule("/web/render.ts")) as typeof import("./render.ts");
    let n = 0;
    for (const y of ["depo", "ambar", "ev", "demirhane", "sarachane", "tarla", "orman", "ocak", "agil"]) {
      for (const irk of ["dugumlu", "yamali"] as const) {
        for (const s of [1, 2, 3]) {
          const b = r.binaRender(y, irk, s);
          assert.ok(b, `${y} ${irk} s${s} render yok`);
          const kume = b.srcSetW.split(", ").map((p) => { const [u, w] = p.split(" ") as [string, string]; return { dosya: u.split("?")[0]!.split("/").pop()!, w: parseInt(w, 10) }; });
          assert.equal(kume.length, 3, `${y}: -64, @1x, @2x üçü de olmalı`);
          for (const { dosya, w } of kume) assert.equal(webpGenislik(render(dosya)), w, `${dosya}: bildirilen ${w}w, gerçek ${webpGenislik(render(dosya))}`);
          const enBuyuk = Math.max(...kume.map((k) => k.w));
          assert.equal(enBuyuk, 256);
          for (const dpr of [1, 1.5, 2, 3]) assert.ok(binaSiniri(dpr) * dpr <= enBuyuk || binaSiniri(dpr) === BINA_ENAZ, `dpr ${dpr}`);
          n++;
        }
      }
    }
    assert.equal(n, 54);
    // İşçi figürü 18 px gösterilir; @1x doğal genişliği bunu karşılar.
    for (const irk of ["dugumlu", "yamali"] as const) {
      const i = r.isciRender(irk)!;
      assert.ok(webpGenislik(render(i.src.split("?")[0]!.split("/").pop()!)) >= 18, "işçi @1x en az 18 px");
    }
    // Sahnede SVG yok: render'ı olmayan bina listesi boş olmalı (kural 7).
    const eksik = ["depo", "ambar", "ev", "demirhane", "sarachane", "tarla", "orman", "ocak", "agil"].filter((y) => !r.binaRender(y, "yamali", 1) || !r.binaRender(y, "dugumlu", 1));
    assert.deepEqual(eksik, []);
  } finally { await sunucu.close(); }
});

test("KoySahne kaynağında kaldırılan öğeler yok (docs 4. bölüm)", () => {
  const kaynak = readFileSync(fileURLToPath(new URL("./KoySahne.tsx", import.meta.url)), "utf8");
  for (const yasak of ["doluluk-rozet", "className=\"rozet", "className=\"karo", "sahne-zemin", "binaSvg", "isci-sayi", "yuva-yazi", "dangerouslySetInnerHTML", "?raw", "×{sayi"]) {
    assert.ok(!kaynak.includes(yasak), `KoySahne.tsx içinde ${yasak} kalmış`);
  }
  assert.match(kaynak, /ISCI_ENCOK = 3/);
});
