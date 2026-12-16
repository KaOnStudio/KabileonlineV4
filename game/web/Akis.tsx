// Akan zaman köyü (KAON-0022). Kural yeniden yazılmaz: sayılar sunucunun saf işlevleriyle saniyede bir tahmin edilir,
// sunucudan yeniden okuma hız değişince, iş bitince, sekme görününce ve dakikada bir yapılır.
import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import type { AkisPlan, AkisYapi } from "../server/akis/akis.ts";
import type { AkisYaniti } from "../server/api.ts";
import type { Parca } from "../server/kural/kural.ts";
import { bekleyenIs, bitenler, birlikSecimi, gunlukHiz, kabukHalk, KAYNAKLAR, sonrakiHedef, tahminEt, type Yuva } from "./akisSaf.ts";
import type { KoyDurum } from "./girisSaf.ts";
import { HalkSecimi } from "./HalkSecimi.tsx";
import {
  akisBirlikKur, akisGetir, akisHizYaz, akisIrkSec, akisPlanKaydet, akisYapiEkle, hataCoz, hataMetni, useKilit, type Hata,
} from "./istemci.ts";
import { KoySahne, type Eylem } from "./KoySahne.tsx";
import { adi, t } from "./metin.ts";
import { Duyuru, EkranBasligi } from "./Ortak.tsx";
import { UstBilgi } from "./ui/UstBilgi.tsx";
import simgeHam from "./gorsel/simge/simge-kaynak.svg?raw";

const DAKIKA_MS = 60_000;
const DUYURU_MS = 6000;

// ornekKoy: prototip deneme kipi (`?ekran=koy`); köy yoksa örnek köy (Düğümlü) kurulur, halk seçimi atlanır.
// durum: görüntü aracı için (`?ekran=koy&durum=yukleniyor|baglanti-yok`); sunucuya hiç gitmeden o durumu gösterir.
export function Akis({ ornekKoy = false, durum, onHesap }: { ornekKoy?: boolean; durum?: KoyDurum; onHesap?: () => void } = {}) {
  const [y, setY] = useState<AkisYaniti | null>(null);
  const [simdi, setSimdi] = useState(() => Date.now());
  const [hata, setHata] = useState<Hata | null>(durum === "baglanti-yok" ? { ag: true } : null);
  const [bekleyen, setBekleyen] = useState<(() => Promise<AkisYaniti>) | null>(null);
  const [duyuru, setDuyuru] = useState("");
  const [secili, setSecili] = useState<Yuva | null>(null);
  const alindi = useRef(Date.now());
  const okuyor = useRef(false);
  const oncekiDolu = useRef<Record<string, boolean> | null>(null);
  const oncekiKoy = useRef<AkisYaniti["koy"]>(null);
  const { mesgul, calistir } = useKilit();

  const uygula = useCallback((yn: AkisYaniti) => {
    alindi.current = Date.now();
    setSimdi(alindi.current); setY(yn); setHata(null); setBekleyen(null);
  }, []);

  const yenile = useCallback(async () => {
    if (okuyor.current || durum) return;
    okuyor.current = true;
    try {
      const yn = await akisGetir();
      uygula(ornekKoy && yn.deneme && !yn.kurulu ? await akisIrkSec("dugumlu") : yn);
    } catch (e) { setHata(hataCoz(e)); } finally { okuyor.current = false; }
  }, [uygula, ornekKoy, durum]);

  useEffect(() => {
    void yenile();
    const saniye = setInterval(() => setSimdi(Date.now()), 1000);
    const dakika = setInterval(() => void yenile(), DAKIKA_MS);
    const gorunur = () => { if (document.visibilityState === "visible") void yenile(); };
    document.addEventListener("visibilitychange", gorunur);
    return () => { clearInterval(saniye); clearInterval(dakika); document.removeEventListener("visibilitychange", gorunur); };
  }, [yenile]);

  // Duyuru şeridin altında 6 saniye görünür; sonra silinir.
  useEffect(() => {
    if (!duyuru) return;
    const z = setTimeout(() => setDuyuru(""), DUYURU_MS);
    return () => clearTimeout(z);
  }, [duyuru]);

  // Hamle: ağ kopsa da `is` (aynı istek kimliğiyle) bekleyen olarak durur; tek tıkla yeniden denenir.
  const gonder = useCallback((is: () => Promise<AkisYaniti>) => {
    void calistir(async () => {
      setBekleyen(() => is);
      try { uygula(await is()); } catch (e) {
        const h = hataCoz(e);
        setHata(h);
        if (!h.ag) setBekleyen(null);
      }
    });
  }, [calistir, uygula]);

  const tahmin = useMemo(() => (y?.kurulu && y.koy ? tahminEt({ ...y, koy: y.koy }, simdi, alindi.current) : null), [y, simdi]);

  // Yalnız iki an duyurulur: depo doldu, yapım bitti. Her saniye değişen sayılar duyurulmaz.
  useEffect(() => {
    if (!tahmin || !y?.koy) return;
    const onceki = oncekiDolu.current;
    const yeni: Record<string, boolean> = {};
    for (const m of KAYNAKLAR) {
      yeni[m] = tahmin.kaynaklar[m].dolu;
      if (onceki && !onceki[m] && yeni[m]) setDuyuru(t("akis.depo_doldu", { kaynak: adi(m) }));
    }
    oncekiDolu.current = yeni;
    const eski = oncekiKoy.current;
    if (eski) {
      const b = bitenler(eski, tahmin.koy)[0];
      if (b) {
        setDuyuru(b.yuva === "ev" ? t("sahne.bitti_ev", { yer: tahmin.koy.yer })
          : b.yuva === "depo" || b.yuva === "ambar" ? t("sahne.bitti_seviye", { yapi: adi(b.yuva), seviye: b.seviye })
          : t("sahne.bitti", { yapi: adi(b.yuva) }));
      }
    }
    oncekiKoy.current = tahmin.koy;
    if (bekleyenIs(tahmin.koy) < bekleyenIs(y.koy)) void yenile(); // bir iş bitti
  }, [tahmin, y, yenile]);

  const hataKutusu = hata && (
    <div role="alert" className="hata-kutu">
      <p>{hataMetni(hata, "akis.ag_yok", !!secili && secili === "ev")}</p>
      <button type="button" onClick={() => (bekleyen ? gonder(bekleyen) : void yenile())}>{t("akis.yeniden_dene")}</button>
    </div>
  );

  // Yer ayrılmış, üste yapışık kutu: ileti çıkıp kaybolurken sayfa zıplamaz; alttan açılan panel onu örtmez.
  const bildirim = <div className="bildirim"><Duyuru>{duyuru}</Duyuru>{hataKutusu}</div>;

  if (!y) {
    return (
      <main>
        <EkranBasligi metin={t("akis.baslik")} />
        {hataKutusu ?? <p role="status" className="yukleniyor-yer">{t("genel.yukleniyor")}</p>}
      </main>
    );
  }

  if (!y.kurulu || !y.koy || !tahmin) {
    return (
      <main>
        <EkranBasligi metin={t("akis.baslik")} />
        {bildirim}
        <HalkSecimi kural={y.kural} mesgul={mesgul} sec={(irk) => gonder(() => akisIrkSec(irk))} />
      </main>
    );
  }

  const { koy: k, kaynaklar } = tahmin;
  const kural = y.kural;
  const gun = gunlukHiz(k, kural);
  const hedef = sonrakiHedef(k, kural);
  // Oyun saati: köyün adımı (oyun saniyesi) ve kuralın gün uzunluğu (G) sunucudan gelir; yalnız gösterim için bölünür.
  const gunNo = Math.floor(k.adim / kural.G) + 1;
  const saat = Math.floor(((k.adim % kural.G) / kural.G) * 24);

  const kayitPlan = (plan: AkisPlan) => { if (!mesgul) { const kimlik = crypto.randomUUID(); gonder(() => akisPlanKaydet(plan, kimlik)); } };
  const eylem: Eylem = {
    isDegistir: (is, fark) => { const n = k.plan[is] + fark; if (n >= 0) kayitPlan({ ...k.plan, [is]: n }); },
    buyut: (yapi: AkisYapi) => { if (!mesgul) { const kimlik = crypto.randomUUID(); gonder(() => akisYapiEkle(yapi, kimlik)); } },
    parcaEkle: (tz, parca: Parca) => {
      const ad = tz === "demirhane" ? "demirhaneListe" : "sarachaneListe";
      kayitPlan({ ...k.plan, [ad]: [...k.plan[ad], parca] });
    },
    parcaSil: (tz, sira) => {
      const ad = tz === "demirhane" ? "demirhaneListe" : "sarachaneListe";
      kayitPlan({ ...k.plan, [ad]: k.plan[ad].filter((_, i) => i !== sira) });
    },
    birlikKur: () => { if (!mesgul) { const kimlik = crypto.randomUUID(); const secim = birlikSecimi(k, kural); gonder(() => akisBirlikKur(secim, kimlik)); } },
  };

  return (
    <main data-halk={kabukHalk(k)} className="koy">
      <div className="sprite" aria-hidden="true" dangerouslySetInnerHTML={{ __html: simgeHam }} />
      <UstBilgi
        kaynaklar={KAYNAKLAR.map((m) => ({
          anahtar: m, ad: adi(m), miktar: kaynaklar[m].ekran, kapasite: kaynaklar[m].kapasite,
          gunluk: kaynaklar[m].duruyor ? 0 : Math.round(gun[m] * 10) / 10, // sunucunun verdiği hız; yalnız gösterim için yuvarlanır
        }))}
        gunMetni={t("sahne.zaman_gun", { gun: gunNo, saat: String(saat).padStart(2, "0") })}
        hiz={y.hiz}
        hizlar={y.deneme ? kural.hizlar : [y.hiz]} // hız uçları yalnız deneme kipinde var
        onHiz={(h) => { if (y.deneme && !mesgul && y.hiz !== h) gonder(() => akisHizYaz(h)); }}
        onHesap={onHesap ?? (() => undefined)}
        hedef={hedef ? { metin: t("sahne.hedef", { n: hedef.n, metin: t(`sahne.hedef_${hedef.n}` as "sahne.hedef_1") }), onGoster: () => setSecili(hedef.yuva) } : undefined}
      />
      {bildirim}
      <KoySahne k={k} kaynaklar={kaynaklar} kural={kural} hiz={y.hiz} mesgul={mesgul} secili={secili} sec={setSecili} eylem={eylem} />
    </main>
  );
}
