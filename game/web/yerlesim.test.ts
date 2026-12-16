// Köy sahnesi yerleşimi (KAON-0036): tam genişlik küme, 192/112 px bina, çakışma yok, görseller doğal genişliğin üstüne büyütülmez.
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { fileURLToPath } from "node:url";
import { createServer } from "vite";
import { BINA_DAR, BINA_ENAZ, BINA_GENIS, BOSLUK, ETIKET_YUK, KENAR, kesisir, yerlesim } from "./yerlesim.ts";

const render = (ad: string) => fileURLToPath(new URL(`./gorsel/render/bina/${ad}`, import.meta.url));

// WebP başlığından piksel genişliği (VP8, VP8L, VP8X).
function webpGenislik(dosya: string): number {
  const b = readFileSync(dosya);
  const tur = b.toString("latin1", 12, 16);
  if (tur === "VP8X") return b.readUIntLE(24, 3) + 1;
  if (tur === "VP8L") return (b.readUInt32LE(21) & 0x3fff) + 1;
  return b.readUInt16LE(26) & 0x3fff;
}

test("çakışma yok: 320-1366 genişlikte gövde kutuları arası en az 4 px, etiket başka gövdeyle ve etiketle kesişmez, hepsi sahne içinde", () => {
  for (const sahne of [320, 360, 390, 600, 900, 1002, 1366]) {
    const y = yerlesim(sahne);
    assert.ok(BOSLUK >= 4);
    for (let i = 0; i < 9; i++) {
      const g = y.govde[i]!, e = y.etiket[i]!, kap = y.kap[i]!;
      assert.ok(g.gen >= BINA_ENAZ, `${sahne}: bina ${g.gen} < ${BINA_ENAZ}`);
      assert.ok(kap.gen >= 44 && kap.yuk >= 44, "dokunma alanı");
      assert.equal(e.yuk, ETIKET_YUK);
      for (const k of [g, e, kap]) {
        assert.ok(k.x >= 0 && k.x + k.gen <= y.gen, `${sahne}: yatay taşma`);
        assert.ok(k.y >= KENAR && k.y + k.yuk <= y.yuk - KENAR, `${sahne}: dikey taşma`);
      }
      for (let j = 0; j < 9; j++) {
        if (i === j) continue;
        assert.equal(kesisir(g, y.govde[j]!, 4), false, `${sahne}: gövde ${i} ve ${j} kesişiyor ya da 4 px'ten yakın`);
        assert.equal(kesisir(e, y.govde[j]!, 4), false, `${sahne}: etiket ${i}, gövde ${j} ile kesişiyor`);
        assert.equal(kesisir(e, y.etiket[j]!, 4), false, `${sahne}: etiket ${i} ve ${j} kesişiyor`);
      }
      assert.equal(kesisir(g, e), false, "etiket kendi gövdesinin altında, üstüne binmez");
    }
  }
});

test("bina boyu: 1366'da 192, 390'da 112 px; panel açıkken (1002) hâlâ 192; sahne yüksekliği ölçüt içinde", () => {
  const genis = yerlesim(1366), panelli = yerlesim(1002), dar = yerlesim(390);
  assert.equal(genis.bina, BINA_GENIS);
  assert.equal(panelli.bina, BINA_GENIS);
  assert.equal(dar.bina, BINA_DAR);
  assert.ok(genis.yuk >= 480 && genis.yuk <= 600, `geniş sahne ${genis.yuk}`); // 768'e üst bilgi (<=108) ile sığar
  assert.ok(dar.yuk >= 420, `dar sahne ${dar.yuk}`);
  assert.equal(new Set(genis.kap.map((k) => k.y)).size, 2, "geniş: iki sıra");
  assert.equal(new Set(dar.kap.map((k) => k.y)).size, 3, "dar: üç sıra");
  assert.ok(yerlesim(320).bina >= BINA_ENAZ);
});

test("küme sahnenin ortasındadır; panel açık sahnede (daha dar) de ortalanır", () => {
  for (const sahne of [390, 1002, 1366]) {
    const y = yerlesim(sahne);
    const sol = Math.min(...y.kap.map((k) => k.x)), sag = Math.max(...y.kap.map((k) => k.x + k.gen));
    assert.ok(Math.abs(sol - (sahne - sag)) <= 2, `${sahne}: sol ${sol}, sağ boşluk ${sahne - sag}`);
  }
});

test("yuva sırası: son iki konum (demirhane, saraçhane) kümenin dış kenarındaki arka köşelerdedir; ilk yedi ortada ve önde", () => {
  for (const sahne of [390, 1366]) {
    const y = yerlesim(sahne);
    const ustSira = Math.min(...y.kap.map((k) => k.y));
    const arka = y.kap.map((k, i) => (k.y === ustSira ? i : -1)).filter((i) => i >= 0);
    assert.ok(arka.includes(7) && arka.includes(8), `${sahne}: 7. ve 8. yuva arka sırada değil`);
    const arkaX = arka.map((i) => y.kap[i]!.x);
    assert.ok([7, 8].every((i) => y.kap[i]!.x === Math.min(...arkaX) || y.kap[i]!.x === Math.max(...arkaX)), `${sahne}: 7. ve 8. yuva arka sıranın uçlarında değil`);
  }
});

test("keskinlik: bina dosyaları tam 192 ve 384 px, manifest en=192; DPR 1-3'te doğal genişlik >= gösterim x DPR", async () => {
  const sunucu = await createServer({ root: fileURLToPath(new URL("..", import.meta.url)), configFile: false, appType: "custom", logLevel: "silent", server: { middlewareMode: true } });
  try {
    const r = (await sunucu.ssrLoadModule("/web/render.ts")) as typeof import("./render.ts");
    let n = 0;
    for (const y of ["depo", "ambar", "ev", "demirhane", "sarachane", "tarla", "orman", "ocak", "agil"]) {
      for (const irk of ["dugumlu", "yamali"] as const) {
        for (const s of [1, 2, 3]) {
          const b = r.binaRender(y, irk, s);
          assert.ok(b, `${y} ${irk} s${s} render yok`);
          assert.equal(b.en, 192);
          const kume = b.srcSet.split(", ").map((p) => { const [u, w] = p.split(" ") as [string, string]; return { dosya: u.split("?")[0]!.split("/").pop()!, w: parseInt(w, 10) }; });
          assert.deepEqual(kume.map((k) => k.w), [192, 384]);
          for (const { dosya, w } of kume) assert.equal(webpGenislik(render(dosya)), w, `${dosya}: bildirilen ${w}w, gerçek ${webpGenislik(render(dosya))}`);
          // Tarayıcı sizes = gösterim px ve DPR'a göre en küçük yeterli dosyayı seçer; 384, 112x3 ve 192x2 için yeter, 192x3 için ölçüt dışıdır.
          for (const [gosterim, dpr] of [[192, 1], [192, 2], [112, 1], [112, 2], [112, 3]] as const) {
            const secilen = kume.find((k) => k.w >= gosterim * dpr);
            assert.ok(secilen, `${y}: ${gosterim}px x DPR ${dpr} için yeterli dosya yok`);
          }
          n++;
        }
      }
    }
    assert.equal(n, 54);
    for (const irk of ["dugumlu", "yamali"] as const) {
      const i = r.isciRender(irk)!;
      assert.ok(webpGenislik(fileURLToPath(new URL(`./gorsel/render/${i.src.split("?")[0]!.split("/").pop()!}`, import.meta.url))) >= 18, "işçi @1x en az 18 px");
    }
    assert.equal(r.binaRender("yok", "yamali", 1), null);
  } finally { await sunucu.close(); }
});

test("KoySahne kaynağında eski etiket ve rozet işaretlemesi yok; yerine BinaEtiketi ve seçim halkası kullanılır", () => {
  const kaynak = readFileSync(fileURLToPath(new URL("./KoySahne.tsx", import.meta.url)), "utf8");
  for (const yasak of ["doluluk-rozet", "className=\"rozet", "className=\"etiket\"", "etiket-ad", "etiket-durum", "yapim-cubuk", "className=\"karo", "sahne-zemin", "binaSvg", "isci-sayi", "yuva-yazi", "dangerouslySetInnerHTML", "?raw", "×{sayi", "binaSiniri"]) {
    assert.ok(!kaynak.includes(yasak), `KoySahne.tsx içinde ${yasak} kalmış`);
  }
  assert.match(kaynak, /<BinaEtiketi /);
  assert.match(kaynak, /secim-halkasi/);
  assert.match(kaynak, /ISCI_ENCOK = 3/);
});

test("Akis kaynağında geliştirici bağlantısı ve eski şerit yok; UstBilgi kullanılır", () => {
  const kaynak = readFileSync(fileURLToPath(new URL("./Akis.tsx", import.meta.url)), "utf8");
  for (const yasak of ["sanat-baglanti", "karsilastirma", "serit-tablo", "hedef-kutu", "hiz-satir", "className=\"zaman\""]) {
    assert.ok(!kaynak.includes(yasak), `Akis.tsx içinde ${yasak} kalmış`);
  }
  assert.match(kaynak, /<UstBilgi/);
});
