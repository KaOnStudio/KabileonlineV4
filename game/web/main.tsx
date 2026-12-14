// Giriş: iki ekran (Köy, Plan) arasında basit durum; yönlendirici ve durum kütüphanesi yok.
import { useCallback, useEffect, useState } from "react";
import { createRoot } from "react-dom/client";
import type { KoyYaniti } from "../server/api.ts";
import { Koy } from "./Koy.tsx";
import { Plan } from "./Plan.tsx";
import { hataCoz, koyGetir, type Hata } from "./istemci.ts";
import { t } from "./metin.ts";
import "./stil.css";

function Uygulama() {
  const [yanit, setYanit] = useState<KoyYaniti | null>(null);
  const [hata, setHata] = useState<Hata | null>(null);
  const [ekran, setEkran] = useState<"koy" | "plan">("koy");
  const [kayitliGun, setKayitliGun] = useState<number | null>(null);
  const [odak, setOdak] = useState(0);

  const yenile = useCallback(async () => {
    try { setYanit(await koyGetir()); setHata(null); } catch (e) { setHata(hataCoz(e)); }
  }, []);
  useEffect(() => { document.title = t("genel.oyun_adi"); void yenile(); }, [yenile]);

  const koyaDon = () => { setEkran("koy"); setOdak((n) => n + 1); };

  if (ekran === "plan" && yanit) {
    return (
      <Plan
        yanit={yanit} yenile={yenile} geri={koyaDon}
        kayitSonrasi={(y) => { setYanit(y); setKayitliGun(y.koy.gun); koyaDon(); }}
      />
    );
  }
  return (
    <Koy
      yanit={yanit} hata={hata} yenile={yenile} degistir={setYanit} kayitliGun={kayitliGun} odak={odak}
      planAc={() => setEkran("plan")} bastanKuruldu={() => setKayitliGun(null)}
    />
  );
}

createRoot(document.getElementById("kok")!).render(<Uygulama />);
