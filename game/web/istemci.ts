// Sunucu arayüzü: tek fetch yeri, hata sınıfları ve çift gönderimi önleyen kilit.
import { useCallback, useRef, useState } from "react";
import type { AkisPlan, AkisYapi, Irk } from "../server/akis/akis.ts";
import type { AkisYaniti, DeneYaniti, KoyYaniti, RetYaniti, YarinYaniti } from "../server/api.ts";
import type { Plan, Secim } from "../server/kural/kural.ts";
import { t, type Anahtar } from "./metin.ts";
import { retMetni } from "./saf.ts";

export class AgHatasi extends Error {}
export class RetHatasi extends Error {
  durum: number;
  yanit: RetYaniti;
  constructor(durum: number, yanit: RetYaniti) {
    super(yanit.kod);
    this.durum = durum;
    this.yanit = yanit;
  }
}

async function istek<T>(yol: string, govde?: unknown): Promise<T> {
  let yanit: Response;
  try {
    yanit = await fetch(
      yol,
      govde === undefined ? {} : { method: "POST", headers: { "content-type": "application/json" }, body: JSON.stringify(govde) },
    );
  } catch {
    throw new AgHatasi("ag");
  }
  let icerik: unknown = null;
  try { icerik = await yanit.json(); } catch { /* gövde JSON değil */ }
  if (yanit.ok && icerik !== null) return icerik as T;
  const r = icerik as Partial<RetYaniti> | null;
  throw new RetHatasi(yanit.status, {
    kod: typeof r?.kod === "string" ? r.kod : "SUNUCU_HATASI",
    sayilar: r?.sayilar ?? {},
  });
}

export const koyGetir = () => istek<KoyYaniti>("/api/koy");
export const yarinGetir = (gun: number, plan: Plan) => istek<YarinYaniti>("/api/yarin", { gun, plan });
export const planKaydet = (gun: number, plan: Plan) => istek<KoyYaniti>("/api/plan", { gun, plan });
export const birlikDene = (gun: number, secim: Secim) => istek<DeneYaniti>("/api/birlik/dene", { gun, secim });
export const birlikKur = (gun: number, secim: Secim) => istek<KoyYaniti>("/api/birlik/kur", { gun, secim });
export const birlikDagit = (gun: number) => istek<KoyYaniti>("/api/birlik/dagit", { gun });
export const gunuCevir = (gun: number) => istek<KoyYaniti>("/api/deneme/gunu-cevir", { gun });
export const bastanKur = () => istek<KoyYaniti>("/api/deneme/bastan-kur", { onay: true });

// Akan zaman uçları. `kimlik` aynı hamlenin yeniden denemesinde aynı kalır; sunucu ikinci kez uygulamaz.
export const akisGetir = () => istek<AkisYaniti>("/api/akis");
export const akisIrkSec = (irk: Irk) => istek<AkisYaniti>("/api/akis/irk", { irk });
export const akisHizYaz = (hiz: number) => istek<AkisYaniti>("/api/deneme/hiz", { hiz });
export const akisYapiEkle = (yapi: AkisYapi, kimlik: string) => istek<AkisYaniti>("/api/akis/yapi", { yapi, istek: kimlik });
export const akisBirlikKur = (secim: Record<string, number>, kimlik: string) =>
  istek<AkisYaniti>("/api/akis/birlik/kur", { secim, istek: kimlik });
export const akisPlanKaydet =(plan: AkisPlan, kimlik: string) => istek<AkisYaniti>("/api/akis/plan", { plan, istek: kimlik });

export type Hata = { ag: true } | { ag: false; kod: string; sayilar: Record<string, number> };

export function hataCoz(e: unknown): Hata {
  if (e instanceof AgHatasi) return { ag: true };
  if (e instanceof RetHatasi) return { ag: false, kod: e.yanit.kod, sayilar: e.yanit.sayilar };
  return { ag: false, kod: "SUNUCU_HATASI", sayilar: {} };
}

export const eskiGunMu = (h: Hata): boolean => !h.ag && h.kod === "ESKI_GUN";

// agMetni: bağlantı yokken söylenecek metin. ESKI_GUN'de köy zaten yenilenir; yazılanın durduğu söylenir.
export function hataMetni(h: Hata, agMetni: Anahtar, birlik = false): string {
  if (h.ag) return t(agMetni);
  if (h.kod === "ESKI_GUN") return t("hatalar.gun_degisti");
  return retMetni(h.kod, h.sayilar, birlik);
}

// İstek sürerken ikinci istek göndermez (ref eşzamanlı korur); düğmeler aria-disabled ile kilitlenir.
export function useKilit() {
  const ref = useRef(false);
  const [mesgul, setMesgul] = useState(false);
  const calistir = useCallback(async <T,>(is: () => Promise<T>): Promise<T | undefined> => {
    if (ref.current) return undefined;
    ref.current = true;
    setMesgul(true);
    try { return await is(); } finally { ref.current = false; setMesgul(false); }
  }, []);
  return { mesgul, calistir };
}
