// Bina etiketi: yalnız sunum (KAON-0036). Durum ve veri yok; hepsi props ile gelir.
import metin from "./koy-metin.json" with { type: "json" };
import "./belirtecler.css";
import "./bina-etiketi.css";
import "./secim.css";

export type BinaDurumu = { tur: "yapim"; kalanMetin: string; oran: number } | { tur: "duruyor" };

export interface BinaEtiketiProps {
  ad: string;
  seviye: number;
  durum?: BinaDurumu;
  secili: boolean;
}

export function BinaEtiketi({ ad, seviye, durum, secili }: BinaEtiketiProps) {
  const oran = durum?.tur === "yapim" ? Math.min(1, Math.max(0, durum.oran)) : 0;
  return (
    <span className={`bina-etiketi${secili ? " bina-etiketi--secili" : ""}`}>
      <span className="bina-etiketi__hap">
        {ad} · {seviye}
      </span>
      {durum ? (
        <span className="bina-etiketi__durum">
          {durum.tur === "yapim" ? durum.kalanMetin : metin.duruyor}
          {durum.tur === "yapim" ? (
            <span className="bina-etiketi__cubuk" aria-hidden="true">
              <span style={{ width: `${Math.round(oran * 100)}%` }} />
            </span>
          ) : null}
        </span>
      ) : null}
    </span>
  );
}
