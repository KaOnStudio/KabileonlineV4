// Blender render dosyaları (game/web/gorsel/render). Dosya yoksa null döner; çağıran SVG'ye düşer.
// Ad sözleşmesi: <bina>-<halk>-s<1|2|3>@1x|@2x.webp; işçi: isci-<halk>@1x|@2x.webp; zemin: zemin-cimen@1x|@2x.webp.
import type { Irk } from "../server/akis/akis.ts";

type RenderGirdi = { taban_px?: [number, number]; boyut_1x?: [number, number]; boyut_3x?: [number, number] };

const url = import.meta.glob("./gorsel/render/*@[12]x.webp", { eager: true, query: "?url", import: "default" }) as Record<string, string>;
const manifestHam = import.meta.glob("./gorsel/render/manifest.json", { eager: true, import: "default" }) as Record<string, Record<string, RenderGirdi>>;
const manifest = Object.values(manifestHam)[0] ?? {};

// Tek ölçek katsayısı: zemin karosu @1x 80 px genişliğinde ve 2 ızgara birimidir; bina görüntüsü de aynı katsayıyla çizilir.
export const BIRIM_PX = 40; // @1x piksel / ızgara birimi
export const VARSAYILAN_1X: [number, number] = [128, 160];

// @1x boyutu: boyut_1x; yoksa boyut_3x / 6 (betik 3x'i 6'ya bölerek @1x yazar); yoksa 128x160. taban_px bu piksellerdedir.
export function boyut1x(m?: RenderGirdi): [number, number] {
  if (m?.boyut_1x) return m.boyut_1x;
  if (m?.boyut_3x) return [m.boyut_3x[0] / 6, m.boyut_3x[1] / 6];
  return VARSAYILAN_1X;
}

// Dosya adlarındaki halk yazımı ("duglumu") koddaki "dugumlu" ile aynı değildir; sözleşme dosya adını izler.
export const halkDosya = (irk: Irk): string => (irk === "dugumlu" ? "duglumu" : "yamali");

// gen/yuk: görüntü kutusu, ızgara birimi cinsinden.
// srcSetW: genişlik tanımlı küme (64w = "-64", 1x genişliği = "@1x", iki katı = "@2x"); tarayıcı gösterim genişliği x ekran oranına en yakın
// ve onu karşılayan dosyayı seçer, doğal genişliğin üstüne büyütmez. Varlığı olmayan dosya kümeye girmez.
export type RenderKaynak = { src: string; srcSet: string; srcSetW: string; tabanX: number; tabanY: number; gen: number; yuk: number };

const url64 = import.meta.glob("./gorsel/render/*-64.webp", { eager: true, query: "?url", import: "default" }) as Record<string, string>;

export function renderBul(ad: string, anahtar = ad): RenderKaynak | null {
  const x1 = url[`./gorsel/render/${ad}@1x.webp`];
  if (!x1) return null;
  const x2 = url[`./gorsel/render/${ad}@2x.webp`];
  const x64 = url64[`./gorsel/render/${ad}-64.webp`];
  const m = manifest[anahtar];
  const [g, y] = boyut1x(m);
  const [px, py] = m?.taban_px ?? [g / 2, y];
  const kume = [x64 && `${x64} ${g / 2}w`, `${x1} ${g}w`, x2 && `${x2} ${g * 2}w`].filter(Boolean).join(", ");
  return { src: x1, srcSet: x2 ? `${x1} 1x, ${x2} 2x` : x1, srcSetW: kume, tabanX: px / g, tabanY: py / y, gen: g / BIRIM_PX, yuk: y / BIRIM_PX };
}

// Bina görselleri (KAON-0036): bina/<bina>-<halk>-s<k>-192.webp ve -384.webp; genişlikleri tam 192 ve 384'tür.
// Boyut ve taban manifestin "bina" anahtarından gelir (192 genişlikte piksel). Gösterim 192 ya da 112 px; srcset 192w/384w tarayıcıya seçtirilir.
export type BinaKaynak = { src: string; srcSet: string; en: number; boy: number; taban: number };
type BinaGirdi = { en: number; boy: number; taban: number };
const binaUrl = import.meta.glob("./gorsel/render/bina/*-{192,384}.webp", { eager: true, query: "?url", import: "default" }) as Record<string, string>;
const binaManifest = (Object.values(manifestHam)[0] as unknown as { bina?: Record<string, BinaGirdi> } | undefined)?.bina ?? {};

export function binaRender(bina: string, irk: Irk, seviye: number): BinaKaynak | null {
  const ad = `${bina}-${halkDosya(irk)}-s${Math.min(3, Math.max(1, seviye))}`;
  const k192 = binaUrl[`./gorsel/render/bina/${ad}-192.webp`];
  const k384 = binaUrl[`./gorsel/render/bina/${ad}-384.webp`];
  const m = binaManifest[ad];
  if (!k192 || !k384 || !m) return null;
  return { src: k192, srcSet: `${k192} 192w, ${k384} 384w`, en: m.en, boy: m.boy, taban: m.taban };
}
export const isciRender = (irk: Irk): RenderKaynak | null => renderBul(`isci-${halkDosya(irk)}`);
export const zeminRender = (): RenderKaynak | null => renderBul("zemin-cimen");
