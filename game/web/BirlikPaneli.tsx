// Birlik kur / dağıt paneli: yerel <dialog>, showModal; kapanınca odağı açan düğmeye Koy.tsx geri verir.
import { useEffect, useRef, useState } from "react";
import type { DeneYaniti, KoyYaniti } from "../server/api.ts";
import type { Secim } from "../server/kural/kural.ts";
import { birlikDagit, birlikDene, birlikKur, eskiGunMu, hataCoz, hataMetni, useKilit, type Hata } from "./istemci.ts";
import { t } from "./metin.ts";
import { Duyuru, Karsilastirma, satirlar } from "./Ortak.tsx";
import { isAdi } from "./saf.ts";

type Props = {
  mod: "kur" | "dagit"; yanit: KoyYaniti;
  kapat: () => void; degistir: (y: KoyYaniti) => void; yenile: () => Promise<void>;
};
type Dene = { durum: "yok" } | { durum: "yukleniyor" } | { durum: "tamam"; y: DeneYaniti } | { durum: "hata"; h: Hata };

const ISLER = ["tarla", "yapi", "demirhane", "sarachane", "orman", "ocak", "agil"] as const;
const BOS_SECIM: Secim = { tarla: 0, yapi: 0, demirhane: 0, sarachane: 0, orman: 0, ocak: 0, agil: 0 };
const KUR_SATIRLARI = ["yiyecek", "kilic", "zirh", "ayakkabi", "calisan", "asker", "nufus"] as const;

export function BirlikPaneli({ mod, yanit, kapat, degistir, yenile }: Props) {
  const ref = useRef<HTMLDialogElement>(null);
  const kilit = useKilit();
  const { koy, sabitler } = yanit;
  const gereken = sabitler.birlik.kisi;
  const [secim, setSecim] = useState<Secim>(BOS_SECIM);
  const [dene, setDene] = useState<Dene>({ durum: "yok" });
  const [hata, setHata] = useState<Hata | null>(null);
  const [yeniden, setYeniden] = useState(0);
  const sira = useRef(0);
  const hataKutusu = useRef<HTMLDivElement>(null);
  const toplam = ISLER.reduce((n, k) => n + secim[k], 0);
  const kur = mod === "kur";

  useEffect(() => {
    const d = ref.current;
    if (d && !d.open) d.showModal();
    return () => { if (d?.open) d.close(); };
  }, []);

  // Seçim tam olunca sunucuya sor; geç gelen eski yanıt yenisinin üstüne yazmaz.
  useEffect(() => {
    if (!kur) return;
    const s = ++sira.current;
    if (toplam !== gereken) { setDene({ durum: "yok" }); return; }
    setDene({ durum: "yukleniyor" });
    birlikDene(koy.gun, secim).then(
      (y) => { if (s === sira.current) setDene({ durum: "tamam", y }); },
      (e) => {
        if (s !== sira.current) return;
        const h = hataCoz(e);
        setDene({ durum: "hata", h });
        if (eskiGunMu(h)) void yenile();
      },
    );
  }, [kur, toplam, gereken, secim, koy.gun, yeniden, yenile]);

  const kisiSayisi = (k: (typeof ISLER)[number]) => (k === "tarla" ? yanit.tarla : koy.plan[k]);
  const degis = (k: (typeof ISLER)[number], fark: number) => {
    const yeni = secim[k] + fark;
    if (yeni < 0 || yeni > kisiSayisi(k) || toplam + fark > gereken) return;
    setHata(null);
    setSecim({ ...secim, [k]: yeni });
  };

  const eylem = async (is: () => Promise<KoyYaniti>) => {
    const y = await kilit.calistir(async () => {
      setHata(null);
      try { return await is(); } catch (e) {
        const h = hataCoz(e);
        setHata(h);
        if (eskiGunMu(h)) await yenile();
        return undefined;
      }
    });
    if (y) { degistir(y); kapat(); }
  };

  const hazir = dene.durum === "tamam";
  const kurTikla = () => {
    if (!hazir || kilit.mesgul) return;
    void eylem(() => birlikKur(koy.gun, secim));
  };
  const dagitTikla = () => { if (!kilit.mesgul) void eylem(() => birlikDagit(koy.gun)); };
  const deneHata = dene.durum === "hata" ? dene.h : null;
  const gorunenHata = hata ?? deneHata;

  // Panel kaydırılabilir: hata (ESKI_GUN dahil) görünür alana gelir. Odak yalnızca eylem hatasında
  // ve gün değişiminde taşınır; seçim sırasındaki başka hata, + / − düğmesinden odağı almaz.
  useEffect(() => {
    if (!gorunenHata) return;
    const k = hataKutusu.current;
    if (hata || eskiGunMu(gorunenHata)) k?.focus();
    k?.scrollIntoView?.({ block: "nearest" });
  }, [gorunenHata, hata]);

  return (
    <dialog ref={ref} onClose={kapat} aria-labelledby="birlik-baslik" className="panel">
      <div className="ust">
        <h2 id="birlik-baslik">{t(kur ? "birlik.kur_baslik" : "birlik.dagit_baslik")}</h2>
        <span className="ust-ek">{t("genel.gun_basligi", { gun: koy.gun })}</span>
      </div>

      {kur ? (
        <>
          <Karsilastirma
            aciklama={t("erisim.tablo_birlik_kur")}
            solBaslik={t("genel.simdi")}
            sagBaslik={hazir ? t("birlik.kurunca") : undefined}
            satirlar={satirlar(koy, hazir ? dene.y.koy : koy, KUR_SATIRLARI, sabitler.depoSiniri)}
          />
          <h3>
            {t("birlik.kim_asker")}{" "}
            <span className="ek">{t("birlik.secilen", { secilen: toplam, gereken })}</span>
          </h3>
          <ul className="isler">
            {ISLER.filter((k) => kisiSayisi(k) > 0).map((k) => {
              const liste = k === "tarla" || k === "orman" || k === "ocak" || k === "agil" ? null : koy.plan[`${k}Liste`];
              const ad = isAdi(k);
              return (
                <li key={k} className="is-satiri">
                  <span className="is-ad">{ad}</span>
                  <span className="is-ek">
                    {t(liste !== null && liste.length === 0 ? "birlik.is_satiri_bos" : "birlik.is_satiri", { kisi: kisiSayisi(k) })}
                  </span>
                  <button type="button" className="kucuk" aria-label={t("erisim.sec_azalt", { is: ad, sayi: secim[k] })}
                    aria-disabled={secim[k] === 0} onClick={() => degis(k, -1)}>−</button>
                  <span className="sayi">{secim[k]}</span>
                  <button type="button" className="kucuk" aria-label={t("erisim.sec_artir", { is: ad, sayi: secim[k] })}
                    aria-disabled={secim[k] >= kisiSayisi(k) || toplam >= gereken} onClick={() => degis(k, 1)}>+</button>
                </li>
              );
            })}
          </ul>
          {dene.durum === "yukleniyor" && <p>{t("genel.yukleniyor")}</p>}
          {hazir && <p className="tamam">{t("birlik.sofra_tamam")}</p>}
          <p>{t("birlik.bedel_uyarisi")}</p>
        </>
      ) : (
        <p>{t("birlik.dagitma_aciklamasi")}</p>
      )}

      <Duyuru>
        {gorunenHata && (
          <div className="hata-kutu" ref={hataKutusu} tabIndex={-1}>
            <p className="ret">{hataMetni(gorunenHata, "hatalar.koy_ulasilamadi", true)}</p>
          </div>
        )}
      </Duyuru>
      {gorunenHata?.ag && (
        <button type="button" className="ikincil" aria-disabled={kilit.mesgul}
          onClick={() => {
            if (kilit.mesgul) return;
            if (hata) kur ? kurTikla() : dagitTikla(); else setYeniden((n) => n + 1);
          }}>{t("genel.yeniden_dene")}</button>
      )}

      <div className="eylemler">
        <button type="button" className="birincil" aria-disabled={kur ? !hazir || kilit.mesgul : kilit.mesgul}
          onClick={kur ? kurTikla : dagitTikla}>
          {kilit.mesgul ? t("genel.kaydediliyor") : t(kur ? "birlik.kur_dugme" : "birlik.dagit_dugme")}
        </button>
        <button type="button" className="ikincil" onClick={() => ref.current?.close()}>{t("genel.vazgec")}</button>
      </div>
    </dialog>
  );
}
