// Bütün ekran metinleri metinler.json'dan okunur; anahtar tiptir, yazım hatası derlemede yakalanır.
import metinler from "./metinler.json" with { type: "json" };

type Metinler = typeof metinler;
export type Anahtar = { [G in keyof Metinler]: `${G & string}.${keyof Metinler[G] & string}` }[keyof Metinler];
export type Degerler = Record<string, string | number>;

// {ad} yerlerini doldurur; verilmeyen yer olduğu gibi kalır.
export function doldur(sablon: string, degerler: Degerler = {}): string {
  return sablon.replace(/\{(\w+)\}/g, (hepsi, ad: string) => (ad in degerler ? String(degerler[ad]) : hepsi));
}

const grup = (g: string): Record<string, string> => (metinler as Record<string, Record<string, string>>)[g] ?? {};

export function t(anahtar: Anahtar, degerler?: Degerler): string {
  const [g, k] = anahtar.split(".") as [string, string];
  return doldur(grup(g)[k] ?? "", degerler);
}

// Kural anahtarının (odun, kilic, ev...) görünen adı.
export function adi(k: string): string {
  return grup("genel")[k] ?? grup("yapilar")[k] ?? grup("isler")[k] ?? k;
}

export const retVarMi = (kod: string): boolean => kod in grup("retler");
export const retSablonu = (kod: string): string => grup("retler")[kod] ?? "";
