// Ekranların ortak parçaları: başlık, canlı duyuru, karşılaştırma tablosu.
import type { ReactNode, Ref } from "react";
import type { Koy } from "../server/kural/kural.ts";
import { adi, t } from "./metin.ts";

export function EkranBasligi({ metin, ek, ref }: { metin: string; ek?: string; ref?: Ref<HTMLHeadingElement> }) {
  return (
    <header className="ust">
      <h1 ref={ref} tabIndex={-1}>{metin}</h1>
      {ek && <span className="ust-ek">{ek}</span>}
    </header>
  );
}

// Her zaman sayfada duran, içi değişince kibarca okunan alan. Görünür metin de burada durur.
export function Duyuru({ children, gizli = false }: { children?: ReactNode; gizli?: boolean }) {
  return <div className={gizli ? "sr-only" : "duyuru"} role="status" aria-live="polite">{children}</div>;
}

export type Satir = [ad: string, sol: string, sag: string];

export function Karsilastirma(
  { aciklama, solBaslik, sagBaslik, satirlar }: { aciklama: string; solBaslik: string; sagBaslik?: string; satirlar: Satir[] },
) {
  return (
    <table className="tablo">
      <caption className="sr-only">{aciklama}</caption>
      <thead>
        <tr>
          <td></td>
          <th scope="col">{solBaslik}</th>
          {sagBaslik && <th scope="col">{sagBaslik}</th>}
        </tr>
      </thead>
      <tbody>
        {satirlar.map(([ad, sol, sag]) => (
          <tr key={ad}>
            <th scope="row">{ad}</th>
            <td>{sol}</td>
            {sagBaslik && <td>{sag}</td>}
          </tr>
        ))}
      </tbody>
    </table>
  );
}

const MALZEME = ["odun", "demir", "deri", "yiyecek"];
const sayi = (k: Koy, a: string) => (k as unknown as Record<string, number>)[a] ?? 0;
export const nufus = (k: Koy): string => `${k.calisan + k.asker}/${k.yer}`;

// Depo dolduysa sayının yanına "dolu" yazılır (renge dayanmaz).
const hucre = (k: Koy, a: string, sinir: number): string =>
  MALZEME.includes(a) && sayi(k, a) >= sinir ? `${sayi(k, a)} (${t("genel.dolu")})` : String(sayi(k, a));

export function satirlar(sol: Koy, sag: Koy, anahtarlar: readonly string[], sinir: number): Satir[] {
  return anahtarlar.map((a): Satir =>
    a === "nufus" ? [t("genel.nufus_yer"), nufus(sol), nufus(sag)] : [adi(a), hucre(sol, a, sinir), hucre(sag, a, sinir)]);
}

export const DEPO_RAF_NUFUS = ["odun", "demir", "deri", "yiyecek", "kilic", "zirh", "ayakkabi", "nufus"] as const;
