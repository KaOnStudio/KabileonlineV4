// Oyun saati: saf. Gerçek an dışarıdan gelir (ms); çıktı oyun anıdır (ms). Kural hızı hiç bilmez, yalnızca adım sayısını görür.
// Saat tek çapa taşır: oyunAni = capaOyun + (gercekAn - capaGercek) * hiz. Hız değişince çapa o ana taşınır,
// böylece geçmiş eski hızla kalır ve artan kesir (ms) silinmez.
import { AKIS_KURALI } from "./sayilar.ts";

export type Saat = { capaOyunMs: number; capaGercekMs: number; hiz: number };

export const ADIM_MS = 1000; // bir oyun saniyesi

export const yeniSaat = (gercekMs: number, hiz = 1): Saat => ({ capaOyunMs: 0, capaGercekMs: gercekMs, hiz });

export const hizGecerli = (hiz: unknown): hiz is number => typeof hiz === "number" && AKIS_KURALI.hizlar.includes(hiz);

export function oyunAni(saat: Saat, gercekMs: number): number {
  return saat.capaOyunMs + Math.max(0, gercekMs - saat.capaGercekMs) * saat.hiz;
}

// Geçen oyun süresi eski hızla işlenir (çapa taşınır), sonra yeni hız yazılır.
export function hizDegistir(saat: Saat, gercekMs: number, hiz: number): Saat {
  if (!hizGecerli(hiz)) throw new RangeError("geçersiz hız");
  return { capaOyunMs: oyunAni(saat, gercekMs), capaGercekMs: Math.max(gercekMs, saat.capaGercekMs), hiz };
}

// Çekirdeğin hedef adımı: tam oyun saniyeleri.
export const adimOf = (oyunMs: number): number => Math.floor(oyunMs / ADIM_MS);
