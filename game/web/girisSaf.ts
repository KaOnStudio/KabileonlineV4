// Giriş akışının saf kısmı (KAON-0036): URL'den ekran seçimi, alan doğrulama ve prototip oturum. React ve tarayıcı içermez.
import type { GirisAlanHatasi } from "./ui/Giris.tsx";
import { t } from "./metin.ts";

export type GirisDurum = "hata" | "yukleniyor" | "sunucu-hata";
export type KoyDurum = "yukleniyor" | "baglanti-yok";
export type Ekran = { tur: "giris"; durum: GirisDurum | null } | { tur: "koy-ornek"; durum?: KoyDurum } | { tur: "akis" };

const DURUMLAR: readonly string[] = ["hata", "yukleniyor", "sunucu-hata"];
const KOY_DURUMLARI: readonly string[] = ["yukleniyor", "baglanti-yok"];

// `?ekran=giris[&durum=hata|yukleniyor|sunucu-hata]` ve `?ekran=koy` görüntü aracı içindir (adres listesi ekranlar.json).
// Giriş durumları yalnız form gösterir, yan etkisi yoktur; `?ekran=koy` örnek köyü yalnız sunucu --deneme kipindeyse kurar (Akis).
export function ekranCoz(arama: string, oturumVar: boolean): Ekran {
  const q = new URLSearchParams(arama);
  const ekran = q.get("ekran");
  const durum = q.get("durum");
  if (ekran === "giris") return { tur: "giris", durum: durum !== null && DURUMLAR.includes(durum) ? (durum as GirisDurum) : null };
  if (ekran === "koy") return durum !== null && KOY_DURUMLARI.includes(durum) ? { tur: "koy-ornek", durum: durum as KoyDurum } : { tur: "koy-ornek" };
  return oturumVar ? { tur: "akis" } : { tur: "giris", durum: null };
}

export const PAROLA_EN_AZ = 6;

// Prototipte alan kuralı istemcidedir (gerçek hesap denetimi KT2'de sunucuya geçer).
export function girisDogrula(ad: string, parola: string): GirisAlanHatasi | null {
  if (ad.trim() === "") return { alan: "ad", mesaj: t("giris.ad_bos") };
  if (parola === "") return { alan: "parola", mesaj: t("giris.parola_bos") };
  if (parola.length < PAROLA_EN_AZ) return { alan: "parola", mesaj: t("giris.parola_kisa") };
  return null;
}

export const ORNEK_HATA: GirisAlanHatasi = { alan: "ad", mesaj: t("giris.ad_alinmis") };

// Prototip oturumu: yalnız ad ve oturum bayrağı saklanır; parola hiçbir yere yazılmaz.
// KT2'de gerçek oturumla değişecek.
export const OTURUM_ANAHTARI = "kaon.prototip.oturum";
type Depo = Pick<Storage, "getItem" | "setItem">;

export function oturumYaz(depo: Depo, ad: string): void {
  depo.setItem(OTURUM_ANAHTARI, JSON.stringify({ ad: ad.trim(), oturum: true }));
}

export function oturumSil(depo: Pick<Storage, "removeItem">): void {
  depo.removeItem(OTURUM_ANAHTARI);
}

export function oturumVarMi(depo: Depo): boolean {
  try {
    const ham = depo.getItem(OTURUM_ANAHTARI);
    return ham !== null && (JSON.parse(ham) as { oturum?: unknown }).oturum === true;
  } catch {
    return false;
  }
}
