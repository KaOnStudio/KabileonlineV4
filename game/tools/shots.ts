// Görsel kabul hattı: sunucuyu --deneme ile açar, ekranları iki genişlikte çeker, ölçer, kapatır.
// Kullanım: npm --prefix game run shots -- <directiveId> <etiket> [ekranAdıFiltresi]
import { chromium, type Page } from "@playwright/test";
import { spawn } from "node:child_process";
import { existsSync, mkdirSync, readFileSync, writeFileSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";

const oyun = resolve(dirname(fileURLToPath(import.meta.url)), "..");
const sirket = resolve(oyun, "..");
const [directiveId = "", etiket = "", filtre = ""] = process.argv.slice(2);
if (!directiveId || !etiket) {
  console.error("Kullanım: npm --prefix game run shots -- <directiveId> <etiket> [ekranFiltresi]");
  process.exit(2);
}
if (!existsSync(join(oyun, "dist", "index.html"))) {
  console.error("dist yok: önce `npm --prefix game run build` çalıştır (eski derleme ile çekmemek için).");
  process.exit(2);
}

const PORT = Number(process.env.SHOTS_PORT ?? 4399);
const taban = `http://127.0.0.1:${PORT}`;
const cikti = join(sirket, "shots", directiveId, etiket);
mkdirSync(cikti, { recursive: true });

const ekranlar: { ad: string; adres: string }[] = JSON.parse(readFileSync(join(oyun, "web", "ekranlar.json"), "utf8")).ekranlar
  .filter((e: { ad: string }) => !filtre || e.ad.includes(filtre));
const genislikler = [
  { w: 1366, h: 768, mobil: false, dpr: 1 },
  { w: 390, h: 844, mobil: true, dpr: 1 },
  { w: 1366, h: 768, mobil: false, dpr: 2 }, // yalnızca ölçüm (srcset DPR'a göre seçer); PNG yok
  { w: 390, h: 844, mobil: true, dpr: 2 },
];

const sunucu = spawn(process.execPath, ["server/main.ts", "--deneme"], {
  cwd: oyun, env: { ...process.env, PORT: String(PORT) }, stdio: ["ignore", "pipe", "pipe"],
});
let sunucuGunlugu = "";
sunucu.stdout.on("data", (d) => { sunucuGunlugu += d; });
sunucu.stderr.on("data", (d) => { sunucuGunlugu += d; });
let kapandi = false;
const kapat = () => { if (!kapandi) { kapandi = true; sunucu.kill(); } };
process.on("exit", kapat);

async function hazirBekle() {
  for (let i = 0; i < 150; i++) {
    if (sunucu.exitCode !== null) throw new Error(`Sunucu kapandı:\n${sunucuGunlugu}`);
    try { if ((await fetch(taban + "/")).ok) return; } catch { /* henüz açık değil */ }
    await new Promise((r) => setTimeout(r, 200));
  }
  throw new Error(`Sunucu hazır olmadı:\n${sunucuGunlugu}`);
}

async function oturt(page: Page, bekle: string) {
  await page.waitForSelector(bekle, { timeout: 15000 });
  await page.evaluate(async () => {
    await document.fonts.ready;
    await Promise.all([...document.images].map((i) => i.decode().catch(() => undefined)));
    await new Promise((r) => requestAnimationFrame(() => requestAnimationFrame(r)));
  });
}

// Tarayıcı içinde çalışır; yalnızca ölçüm döndürür.
function olc(dpr: number) {
  const k = (e: Element) => { const r = e.getBoundingClientRect(); return { x: r.x, y: r.y + scrollY, w: r.width, h: r.height }; };
  const ad = (e: Element) => (e.getAttribute("aria-label") || e.className?.toString() || e.tagName).slice(0, 60);
  const gorunur = (e: Element) => { const r = e.getBoundingClientRect(); const s = getComputedStyle(e); return r.width > 0 && r.height > 0 && s.visibility !== "hidden" && s.display !== "none"; };
  const kes = (a: ReturnType<typeof k>, b: ReturnType<typeof k>, bosluk = 0) =>
    a.x < b.x + b.w + bosluk && b.x < a.x + a.w + bosluk && a.y < b.y + b.h + bosluk && b.y < a.y + a.h + bosluk;

  const gorseller = [...document.images].filter(gorunur).map((i) => {
    const r = i.getBoundingClientRect();
    const src = i.currentSrc || i.src;
    return { kaynak: src.startsWith("data:") ? `data:(${src.length} bayt)` : src.split("/").slice(-2).join("/"), dogal: i.naturalWidth, gosterim: +r.width.toFixed(1), gerekli: +(r.width * dpr).toFixed(1), oran: +(i.naturalWidth / (r.width * dpr || 1)).toFixed(2), bulanik: !/\d+w/.test(i.srcset) && i.naturalWidth < r.width * dpr - 0.5 }; // w-srcset'te naturalWidth yoğunluğa bölünür: tur2.govde.yeterli'ye bak
  });
  const yuvalar = [...document.querySelectorAll(".yuva-dugme")].filter(gorunur);
  const govdeler = yuvalar.map((y) => ({ ad: ad(y), kutu: k(y.querySelector(".bina-yer") ?? y) }));
  const kesisenGovde: string[] = [];
  for (let i = 0; i < govdeler.length; i++) for (let j = i + 1; j < govdeler.length; j++)
    if (kes(govdeler[i].kutu, govdeler[j].kutu, 4)) kesisenGovde.push(`${govdeler[i].ad} <-> ${govdeler[j].ad}`);
  const etiketler = yuvalar.flatMap((y) => { const e = y.querySelector(".bina-etiketi"); return e ? [{ ad: ad(y), kutu: k(e) }] : []; });
  const etiketKesisim: string[] = [];
  for (const e of etiketler) for (const g of govdeler) if (e.ad !== g.ad && kes(e.kutu, g.kutu)) etiketKesisim.push(`etiket(${e.ad}) x govde(${g.ad})`);
  const sahne = document.querySelector(".sahne");
  const sr = sahne ? k(sahne) : null;
  const sahneTasan = sr ? etiketler.filter((e) => e.kutu.x < sr.x || e.kutu.x + e.kutu.w > sr.x + sr.w).map((e) => e.ad) : [];

  const kucukHedef = [...document.querySelectorAll("button, a[href], input, select, textarea, [role=button], summary")]
    .filter(gorunur).map((e) => ({ ad: ad(e), ...k(e) })).filter((e) => e.w < 44 || e.h < 44)
    .map((e) => ({ ad: e.ad, w: +e.w.toFixed(1), h: +e.h.toFixed(1), x: Math.round(e.x), y: Math.round(e.y) }));
  const tasanYazi = [...document.querySelectorAll("body *")].filter(gorunur)
    .filter((e) => e.scrollWidth > e.clientWidth + 1 && getComputedStyle(e).overflowX !== "visible" && e.clientWidth > 0)
    .map((e) => `${ad(e)} (scroll ${e.scrollWidth} > client ${e.clientWidth})`).slice(0, 20);
  const disari = [...document.querySelectorAll("body *")].filter(gorunur)
    .filter((e) => { const r = e.getBoundingClientRect(); return r.right > innerWidth + 1 && getComputedStyle(e).position !== "fixed"; })
    .map((e) => `${ad(e)} sağ=${Math.round(e.getBoundingClientRect().right)}`).slice(0, 20);
  return {
    yatayKaydirma: document.documentElement.scrollWidth > innerWidth,
    scrollWidth: document.documentElement.scrollWidth, innerWidth,
    sayfaYuksekligi: document.documentElement.scrollHeight,
    gorseller, bulanikGorselSayisi: gorseller.filter((g) => g.bulanik).length,
    binaSayisi: yuvalar.length, kesisenGovde, etiketKesisim, sahneTasan, kucukHedef, tasanYazi, viewportDisinaTasan: disari,
  };
}

// Tur2 ek ölçümleri (tarayıcı içinde): opak gövde, karşıtlık, boş/yarı saydam/kesik öğeler, bağlantılar, hizalar.
async function tur2() {
  const gorunur = (e: Element) => { const r = e.getBoundingClientRect(); const s = getComputedStyle(e); return r.width > 0 && r.height > 0 && s.visibility !== "hidden" && s.display !== "none"; };
  const kutu = (e: Element | null) => { if (!e) return null; const r = e.getBoundingClientRect(); return { x: Math.round(r.x), y: Math.round(r.y + scrollY), w: Math.round(r.width), h: Math.round(r.height), alt: Math.round(r.bottom + scrollY) }; };
  const ayr = (c: string) => { const m = c.match(/rgba?\(([^)]+)\)/); if (!m) return null; const p = (m[1] as string).split(/[ ,/]+/).filter(Boolean).map(Number); return { r: p[0] as number, g: p[1] as number, b: p[2] as number, a: p[3] ?? 1 }; };
  const lum = (c: { r: number; g: number; b: number }) => { const f = (v: number) => { v /= 255; return v <= 0.03928 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4; }; return 0.2126 * f(c.r) + 0.7152 * f(c.g) + 0.0722 * f(c.b); };
  const arka = (e: Element) => { let kat = { r: 255, g: 255, b: 255 }; const zincir: Element[] = []; for (let x: Element | null = e; x; x = x.parentElement) zincir.push(x);
    for (const x of zincir.reverse()) { const c = ayr(getComputedStyle(x).backgroundColor); if (c && c.a > 0) kat = { r: c.r * c.a + kat.r * (1 - c.a), g: c.g * c.a + kat.g * (1 - c.a), b: c.b * c.a + kat.b * (1 - c.a) }; } return kat; };
  const oran = (e: Element) => { const f = ayr(getComputedStyle(e).color); if (!f) return null; const b = arka(e); const a = lum({ r: f.r * f.a + b.r * (1 - f.a), g: f.g * f.a + b.g * (1 - f.a), b: f.b * f.a + b.b * (1 - f.a) }), z = lum(b); return +((Math.max(a, z) + 0.05) / (Math.min(a, z) + 0.05)).toFixed(2); };
  // Opak gövde: alfa>32 piksellerin sınır kutusu, gösterim boyutuna çevrilmiş.
  const govde = await Promise.all([...document.querySelectorAll(".bina-kab > img")].filter(gorunur).map(async (i) => {
    const im = i as HTMLImageElement; const r = im.getBoundingClientRect();
    // naturalWidth, srcset w-tanımında yoğunluğa bölünür (384 px dosya 192 görünür); gerçek piksel genişliği dosyadan okunur.
    const bm = await createImageBitmap(await (await fetch(im.currentSrc || im.src)).blob());
    const c = document.createElement("canvas"); c.width = bm.width; c.height = bm.height; const g = c.getContext("2d") as CanvasRenderingContext2D; g.drawImage(bm, 0, 0);
    const d = g.getImageData(0, 0, c.width, c.height).data; let mn = c.width, mx = -1, mny = c.height, mxy = -1;
    for (let y = 0; y < c.height; y++) for (let x = 0; x < c.width; x++) if ((d[(y * c.width + x) * 4 + 3] as number) > 32) { if (x < mn) mn = x; if (x > mx) mx = x; if (y < mny) mny = y; if (y > mxy) mxy = y; }
    const k = r.width / c.width;
    return { yuva: im.closest("[data-yuva]")?.getAttribute("data-yuva"), kaynak: (im.currentSrc || im.src).split("/").pop(), gercekPiksel: c.width, gosterim: +r.width.toFixed(1), dpr: devicePixelRatio, yeterli: c.width >= r.width * devicePixelRatio - 0.5, opakOran: +((mx - mn + 1) / c.width).toFixed(2), govdeGen: +((mx - mn + 1) * k).toFixed(1), govdeYuk: +((mxy - mny + 1) * k).toFixed(1) };
  }));
  const yuvalar = [...document.querySelectorAll(".yuva-dugme")].filter(gorunur);
  const etiketler = yuvalar.map((y) => { const d = y.querySelector(".bina-etiketi__durum"); const h = y.querySelector(".bina-etiketi__hap");
    return { yuva: y.getAttribute("data-yuva"), hap: kutu(h), hapMetin: h?.textContent?.trim(), durumMetin: d?.textContent?.trim() ?? null, durumKutu: kutu(d), durumBos: d ? (d.textContent ?? "").trim() === "" && !d.querySelector("[class*=cubuk]") : false, karsitlik: h ? oran(h) : null }; });
  const sahne = document.querySelector(".sahne"); const sh = sahne ? getComputedStyle(sahne) : null;
  const sahneBilgi = sahne ? { kutu: kutu(sahne), arkaRenk: sh?.backgroundColor, arkaGorsel: (sh?.backgroundImage ?? "").slice(0, 120), yuvarlak: sh?.borderRadius, cerceve: sh?.borderTopWidth, opacity: sh?.opacity } : null;
  const supheli: string[] = [];
  for (const e of document.querySelectorAll(".sahne *, .ust-bilgi *, .panel *, form *")) {
    if (!gorunur(e)) continue; const s = getComputedStyle(e); const r = e.getBoundingClientRect(); if (r.width * r.height < 400) continue;
    const ad = `${e.tagName.toLowerCase()}.${e.className?.toString().slice(0, 40)} ${Math.round(r.width)}x${Math.round(r.height)}@${Math.round(r.x)},${Math.round(r.y + scrollY)}`;
    const bg = ayr(s.backgroundColor); const bosIcerik = !e.textContent?.trim() && !e.querySelector("img,svg,canvas,input,button");
    if (["dashed", "dotted"].includes(s.borderTopStyle) || ["dashed", "dotted"].includes(s.outlineStyle)) supheli.push(`kesik: ${ad}`);
    if (bg && bg.a > 0 && bg.a < 0.95) supheli.push(`yarisaydam(${bg.a.toFixed(2)}): ${ad}`);
    if (bosIcerik && bg && bg.a > 0) supheli.push(`bos-dolgulu: ${ad}`);
    if (+s.opacity < 0.95 && +s.opacity > 0 && (e.textContent?.trim() || bg?.a)) supheli.push(`opacity(${s.opacity}): ${ad}`);
  }
  const baglantilar = [...document.querySelectorAll("a[href]")].filter(gorunur).map((a) => ({ metin: a.textContent?.trim(), href: a.getAttribute("href") }));
  const form = [...document.querySelectorAll("form button, form input, form label")].filter(gorunur).map((e) => ({ etiket: e.tagName.toLowerCase() + (e.getAttribute("type") ? `[${e.getAttribute("type")}]` : ""), metin: (e.textContent || (e as HTMLInputElement).placeholder || e.getAttribute("aria-label") || "").trim().slice(0, 30), ...kutu(e)! }));
  const anaDugme = document.querySelector("form button[type=submit]") ?? document.querySelector("form button");
  const ds = anaDugme ? getComputedStyle(anaDugme) : null;
  const anaDugmeBilgi = anaDugme ? { metin: anaDugme.textContent?.trim(), renk: ds?.color, dolgu: ds?.backgroundColor, cerceve: `${ds?.borderTopWidth} ${ds?.borderTopColor}`, opacity: ds?.opacity, kutu: kutu(anaDugme), karsitlik: oran(anaDugme) } : null;
  const arkaGorseller = [...document.querySelectorAll("body *")].filter(gorunur).filter((e) => getComputedStyle(e).backgroundImage.includes("url(")).map((e) => ({ ad: e.tagName.toLowerCase() + "." + e.className?.toString().slice(0, 30), ...kutu(e)! })).slice(0, 5);
  const buyukImg = [...document.images].filter(gorunur).map((i) => ({ kaynak: (i.currentSrc || i.src).split("/").pop(), ...kutu(i)! })).filter((i) => i.w > 600).slice(0, 3);
  return { govde, etiketler, sahneBilgi, sahneYer: kutu(document.querySelector(".sahne-yer")), supheli, baglantilar, ustBilgi: kutu(document.querySelector(".ust-bilgi")), hedef: kutu(document.querySelector(".ust-bilgi__hedef")), h1: kutu(document.querySelector("h1")), form, anaDugmeBilgi, arkaGorseller, buyukImg, panel: kutu(document.querySelector(".panel")), gorunumYuksekligi: innerHeight };
}

const olcum: Record<string, unknown> = {};
let hata = 0;
try {
  await hazirBekle();
  const tarayici = await chromium.launch({ channel: "msedge" });
  try {
    for (const g of genislikler) {
      const ctx = await tarayici.newContext({
        viewport: { width: g.w, height: g.h }, deviceScaleFactor: g.dpr, isMobile: g.mobil, hasTouch: g.mobil, serviceWorkers: "block",
      });
      for (const e of ekranlar.filter((x) => g.dpr === 1 || x.ad === "koy")) {
        const page = await ctx.newPage();
        const konsol: string[] = [];
        page.on("pageerror", (x) => konsol.push(`pageerror: ${x.message}`));
        page.on("console", (m) => { if (m.type() === "error") konsol.push(m.text()); });
        page.on("response", (r) => { if (r.status() >= 400) konsol.push(`HTTP ${r.status()} ${r.url().replace(taban, "")}`); });
        const koy = e.ad === "koy";
        const adlar = [{ ad: e.ad, tikla: false }, ...(koy ? [{ ad: "koy-panel", tikla: true }] : [])];
        try {
          await page.goto(taban + e.adres, { waitUntil: "load" });
          await oturt(page, koy ? ".yuva-dugme" : e.ad.startsWith("koy-") ? "main" : "form"); // koy-* durum ekranları sahnesizdir
          if (g.dpr !== 1) { olcum[`${e.ad}-${g.w}-dpr${g.dpr}`] = { ...(await page.evaluate(olc, g.dpr)), tur2: await page.evaluate(tur2), konsolHatalari: konsol.slice() }; await page.close(); continue; }
          for (const a of adlar) {
            if (a.tikla) {
              await page.locator(".yuva-dugme").first().click();
              await page.waitForSelector(".panel", { timeout: 5000 });
              await oturt(page, ".yuva-dugme");
            }
            const dosya = `${a.ad}-${g.w}`;
            await page.screenshot({ path: join(cikti, `${dosya}.png`), fullPage: true, animations: "disabled", caret: "hide" });
            olcum[dosya] = { ...(await page.evaluate(olc, 1)), tur2: await page.evaluate(tur2), konsolHatalari: konsol.slice() };
            if (a.tikla) {
              // Panel açıkken görünüm penceresi (fullPage değil): panel 60vh'yi aşıyor mu, seçili bina ve üst bilgi nerede?
              await page.waitForTimeout(300);
              await page.screenshot({ path: join(cikti, `${dosya}-gorunum.png`), animations: "disabled", caret: "hide" });
              olcum[`${dosya}-gorunum`] = await page.evaluate(() => {
                const r = (s: string) => { const e = document.querySelector(s); if (!e) return null; const b = e.getBoundingClientRect(); return { x: Math.round(b.x), y: Math.round(b.y), w: Math.round(b.width), h: Math.round(b.height) }; };
                return { gorunumYuksekligi: innerHeight, kaydirmaY: Math.round(scrollY), ustBilgi: r(".ust-bilgi"), sahne: r(".sahne"), panel: r(".panel"), seciliBina: r(".yuva-dugme[aria-expanded=true] .bina-kab"), seciliKap: r(".yuva-dugme[aria-expanded=true]") };
              });
            }
            console.log("çekildi:", dosya);
          }
        } catch (x) {
          hata++;
          olcum[`${e.ad}-${g.w}`] = { hata: String(x), konsolHatalari: konsol };
          console.error(`BAŞARISIZ ${e.ad}-${g.w}:`, x);
        }
        await page.close();
      }
      await ctx.close();
    }
  } finally { await tarayici.close(); }
} finally { kapat(); }
writeFileSync(join(cikti, "olcum.json"), JSON.stringify(olcum, null, 2));
// Kısa özet: büyük olcum.json'u okumadan gözden geçirmek için (yalnız ölçüm).
{
  const j = (x: unknown) => JSON.stringify(x);
  const s: string[] = [];
  for (const [k, raw] of Object.entries(olcum)) {
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    const v = raw as any; const t = v.tur2 ?? {};
    if (k.endsWith("-gorunum")) { s.push(`${k} ${j(v).slice(0, 400)}`); continue; }
    s.push(j({ k, yatay: v.yatayKaydirma, sayfaY: v.sayfaYuksekligi, bulanik: v.bulanikGorselSayisi, bina: v.binaSayisi, kesGovde: v.kesisenGovde?.length, etKes: v.etiketKesisim?.length, sahneTasan: v.sahneTasan?.length, kucukHedef: v.kucukHedef, tasanYazi: v.tasanYazi?.length, disari: v.viewportDisinaTasan?.length, konsol: v.konsolHatalari, hata: v.hata }));
    if (t.govde) s.push("  govde[yuva,gosterim,govdeGen,yeterli,opak,piksel]: " + j(t.govde.map((g: any) => [g.yuva, g.gosterim, g.govdeGen, g.yeterli, g.opakOran, g.gercekPiksel])));
    if (t.etiketler) s.push("  etiket[yuva,hap,durum,bos,karsit]: " + j(t.etiketler.map((e: any) => [e.yuva, e.hapMetin, e.durumMetin, e.durumBos, e.karsitlik])));
    s.push(`  sahne: ${j(t.sahneBilgi)} sahneYer: ${j(t.sahneYer)}`);
    s.push(`  supheli: ${j(t.supheli)} bagl: ${j(t.baglantilar)}`);
    s.push(`  ustBilgi: ${j(t.ustBilgi)} hedef: ${j(t.hedef)} h1: ${j(t.h1)} panel: ${j(t.panel)} gorunumY: ${t.gorunumYuksekligi}`);
    s.push(`  anaDugme: ${j(t.anaDugmeBilgi)} arkaGorsel: ${j(t.arkaGorseller)} buyukImg: ${j(t.buyukImg)}`);
    if (t.form?.length) s.push("  form[etiket,x,w,h]: " + j(t.form.map((f: any) => [f.etiket, f.x, f.w, f.h])));
  }
  writeFileSync(join(cikti, "olcum-ozet.txt"), s.join("\n"));
}
console.log(`olcum.json yazıldı; ${hata} hata`);
process.exit(hata ? 1 : 0);
