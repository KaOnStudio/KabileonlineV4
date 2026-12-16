// Halk (ırk) seçimi: iki eşit kart, kural farkı, SVG önizleme, "sonradan değişmez" onayı (docs/koy-ekrani.md 2).
import { useEffect, useRef, useState } from "react";
import type { Irk } from "../server/akis/akis.ts";
import type { AkisKurali } from "../server/akis/sayilar.ts";
import { farkMetni } from "./akisSaf.ts";
import { t } from "./metin.ts";
import { binaRender, isciRender } from "./render.ts";
import evHam from "./gorsel/bina/bina-ev.svg?raw";
import iscHam from "./gorsel/isci/isci.svg?raw";

const IRKLAR: readonly Irk[] = ["dugumlu", "yamali"];

// İki render da varsa işçi + demirhane S3 görünür; biri yoksa eski SVG önizlemeye düşer.
function Onizleme({ irk }: { irk: Irk }) {
  const ad = t(irk === "dugumlu" ? "sahne.dugumlu_resim" : "sahne.yamali_resim");
  const isci = isciRender(irk), bina = binaRender("demirhane", irk, 3);
  if (isci && bina) {
    return (
      <div className="halk-onizleme render" role="img" aria-label={ad}>
        <span className="ev"><img src={bina.src} srcSet={bina.srcSet} alt="" draggable={false} /></span>
        <span className="kisiler"><img src={isci.src} srcSet={isci.srcSet} alt="" draggable={false} /></span>
      </div>
    );
  }
  return (
    <div
      className="halk-onizleme" role="img" aria-label={ad}
      dangerouslySetInnerHTML={{ __html: `<span class="ev">${evHam}</span><span class="kisiler">${iscHam}${iscHam}</span>` }}
    />
  );
}

type Props = { kural: AkisKurali; mesgul: boolean; sec: (irk: Irk) => void };

export function HalkSecimi({ kural, mesgul, sec }: Props) {
  const [secilen, setSecilen] = useState<Irk | null>(null);
  const basla = useRef<HTMLButtonElement>(null);
  useEffect(() => { if (secilen) basla.current?.focus(); }, [secilen]);

  return (
    <section aria-labelledby="halk-baslik">
      <h2 id="halk-baslik">{t("akis.irk_baslik")}</h2>
      <div className="halk-kartlar">
        {IRKLAR.map((irk) => (
          <article key={irk} className="halk-kart" data-halk={irk}>
            <Onizleme irk={irk} />
            <h3>{t(irk === "dugumlu" ? "akis.irk_dugumlu" : "akis.irk_yamali")}</h3>
            <p>{t(irk === "dugumlu" ? "sahne.dugumlu_ozet" : "sahne.yamali_ozet")}</p>
            <p>{farkMetni(irk, kural)}</p>
            <p>{t(irk === "dugumlu" ? "sahne.dugumlu_uygun" : "sahne.yamali_uygun")}</p>
            {secilen === irk ? (
              <div className="onay" role="group" aria-label={t("sahne.onay")}>
                <p>{t("sahne.onay")}</p>
                <button ref={basla} type="button" className="birincil" aria-disabled={mesgul} onClick={() => { if (!mesgul) sec(irk); }}>
                  {t("sahne.onay_basla")}
                </button>{" "}
                <button type="button" aria-disabled={mesgul} onClick={() => { if (!mesgul) setSecilen(null); }}>{t("sahne.onay_geri")}</button>
              </div>
            ) : (
              <button type="button" className="genis" aria-disabled={mesgul} onClick={() => { if (!mesgul) setSecilen(irk); }}>
                {t(irk === "dugumlu" ? "sahne.dugumlu_baslat" : "sahne.yamali_baslat")}
              </button>
            )}
          </article>
        ))}
      </div>
    </section>
  );
}
