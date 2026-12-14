// Saf yardımcılar: yalnızca sunucudan gelen değerleri metne çevirir; kural hesabı yapmaz.
import type { Depo, IsAdi, Plan, Sabah } from "../server/kural/kural.ts";
import metinler from "./metinler.json" with { type: "json" };
import { adi, doldur, retSablonu, retVarMi, t } from "./metin.ts";

const kucuk = (s: string) => s.toLocaleLowerCase("tr");

// {odun: 16, emek: 8} -> "16 odun, 8 emek" (sıfırlar atlanır, sıra nesnenin sırası).
export function miktarlar(r: Record<string, number | undefined>): string {
  return Object.entries(r)
    .filter(([, n]) => (n ?? 0) > 0)
    .map(([k, n]) => `${n} ${kucuk(adi(k))}`)
    .join(", ");
}

// Ret kodu ve sayılarından ekran metni. Birlik uçlarında SOFRA, SOFRA_BIRLIK olur.
export function retMetni(kod: string, sayilar: Record<string, number>, birlik = false): string {
  const k = birlik && kod === "SOFRA" ? "SOFRA_BIRLIK" : kod;
  if (!retVarMi(k)) return t("hatalar.beklenmeyen");
  const ek: Record<string, string> = k === "BIRLIK_EKSIK" ? { eksikler: miktarlar(sayilar) } : {};
  return doldur(retSablonu(k), { ...sayilar, ...ek });
}

export type Durum = "baslar" | "biter" | "basladi" | "baslamaz" | "yapilmaz";

// Bugünkü listeyi yarınki listeyle karşılaştırır: baştan (bugün - yarın) kadarı bugün biter.
export function listeDurumlari(
  bugun: readonly string[], yarin: readonly string[],
  o: { yapi: boolean; basladi: boolean; kisi: number; bekleyen: boolean },
): Durum[] {
  const biter = Math.max(0, bugun.length - yarin.length);
  return bugun.map((_, i): Durum => {
    if (i < biter) return "biter";
    if (!o.yapi) return "yapilmaz";
    if (i > 0) return "baslamaz";
    if (o.basladi) return "basladi";
    return o.kisi > 0 && !o.bekleyen ? "baslar" : "baslamaz";
  });
}

const YAPI_ADLARI = ["ev", "demirhane", "sarachane"];

// Sabahın biten listesi: yapılar ve parça sayıları.
export function bitenOzet(biten: readonly string[]): { yapilar: string[]; parcalar: { ad: string; sayi: number }[] } {
  const parcalar: { ad: string; sayi: number }[] = [];
  for (const b of biten) {
    if (YAPI_ADLARI.includes(b)) continue;
    const var_ = parcalar.find((p) => p.ad === b);
    if (var_) var_.sayi += 1; else parcalar.push({ ad: b, sayi: 1 });
  }
  return { yapilar: biten.filter((b) => YAPI_ADLARI.includes(b)), parcalar };
}

const MALZEMELER = ["odun", "demir", "deri", "yiyecek"] as const;

// "Bu sabah" satırları.
export function sabahSatirlari(
  o: { biten: readonly string[]; gelenKisi: number; gelen: Depo; giden: Depo; sigmayan: Depo },
): string[] {
  const { yapilar, parcalar } = bitenOzet(o.biten);
  const s: string[] = [];
  for (const y of yapilar) s.push(t("koy.yapi_bitti", { yapi: adi(y) }));
  for (const p of parcalar) s.push(t("koy.parca_yapildi", { oge: adi(p.ad), sayi: p.sayi }));
  s.push(t("koy.yiyecek_toplandi_yenildi", { toplanan: o.gelen.yiyecek, yenilen: o.giden.yiyecek }));
  if (o.gelenKisi > 0) s.push(t("koy.gelen_kisi", { sayi: o.gelenKisi }));
  for (const m of MALZEMELER) {
    if (o.sigmayan[m] > 0) s.push(t("koy.sigmadi", { malzeme: adi(m), miktar: o.sigmayan[m] }));
  }
  return s;
}

const LISTE_ADI = { yapi: "plan.yapi_listesi", demirhane: "plan.demirhane_listesi", sarachane: "plan.sarachane_listesi" } as const;
const LISTELER = { yapi: "yapiListe", demirhane: "demirhaneListe", sarachane: "sarachaneListe" } as const;
export const isAdi = (k: keyof typeof metinler.isler): string => t(`isler.${k}`);

// Yarın için notlar: sunucunun sabah.bosta, bekleyen ve sigmayan alanlarından.
export function uyarilar(sabah: Sabah, plan: Plan): string[] {
  const u: string[] = [];
  for (const is of ["yapi", "demirhane", "sarachane"] as const satisfies readonly IsAdi[]) {
    const liste = plan[LISTELER[is]];
    const bosta = sabah.bosta[is];
    const bekleyen = sabah.bekleyen.find((b) => b.is === is);
    if (plan[is] === 0 && liste.length > 0) u.push(t("uyarilar.kisisiz_liste", { is: isAdi(is) }));
    else if (bosta > 0 && bekleyen) {
      u.push(t("uyarilar.baslayamayan", { oge: adi(bekleyen.oge), eksikler: miktarlar(bekleyen.eksik), kisi: bosta }));
    } else if (bosta > 0 && liste.length === 0) u.push(t("uyarilar.liste_bos", { is: isAdi(is), kisi: bosta }));
    else if (bosta > 0) {
      u.push(t("uyarilar.fazla_yapici", { oge: is === "yapi" ? adi(liste[0] ?? "") : t(LISTE_ADI[is]), kisi: bosta }));
    }
  }
  for (const m of MALZEMELER) {
    if (sabah.sigmayan[m] > 0) u.push(t("uyarilar.sigmayan", { malzeme: adi(m), miktar: sabah.sigmayan[m] }));
  }
  return u;
}
