// Köy ekranı: sabah özeti, sıradaki, depo/raf/nüfus, birlik kartı, kayıtlı planla yarın, deneme bölümü.
import { useEffect, useRef, useState } from "react";
import type { KoyYaniti, Ozet, YarinYaniti } from "../server/api.ts";
import type { Depo } from "../server/kural/kural.ts";
import { BirlikPaneli } from "./BirlikPaneli.tsx";
import {
  bastanKur, eskiGunMu, gunuCevir, hataCoz, hataMetni, useKilit, yarinGetir, type Hata,
} from "./istemci.ts";
import { adi, t } from "./metin.ts";
import { DEPO_RAF_NUFUS, Duyuru, EkranBasligi, Karsilastirma, satirlar } from "./Ortak.tsx";
import { bitenOzet, miktarlar, sabahSatirlari } from "./saf.ts";

type Props = {
  yanit: KoyYaniti | null; hata: Hata | null; yenile: () => Promise<void>; degistir: (y: KoyYaniti) => void;
  planAc: () => void; kayitliGun: number | null; odak: number; bastanKuruldu: () => void;
};
type Hesap = Pick<Ozet["toplam"], "once" | "giden" | "gelen" | "sigmayan" | "sonra">;
const MALZEMELER = ["odun", "demir", "deri", "yiyecek"] as const;

function HesapTablosu({ h }: { h: Hesap }) {
  return (
    <table className="tablo">
      <caption className="sr-only">{t("erisim.tablo_hesap")}</caption>
      <thead>
        <tr>
          <td></td>
          <th scope="col">{t("genel.once")}</th>
          <th scope="col">{t("genel.giden")}</th>
          <th scope="col">{t("genel.gelen")}</th>
          <th scope="col">{t("koy.hesap_sigmayan")}</th>
          <th scope="col">{t("genel.simdi")}</th>
        </tr>
      </thead>
      <tbody>
        {MALZEMELER.map((m) => (
          <tr key={m}>
            <th scope="row">{adi(m)}</th>
            {(["once", "giden", "gelen", "sigmayan", "sonra"] as const).map((s) => <td key={s}>{(h[s] as Depo)[m]}</td>)}
          </tr>
        ))}
      </tbody>
    </table>
  );
}

function BuSabah({ ozet }: { ozet: Ozet }) {
  const [tam, setTam] = useState(false);
  const [gunGun, setGunGun] = useState(false);
  const n = ozet.gunler.length;
  return (
    <section>
      <h2>{ozet.girmedi ? t("koy.son_sabahlar", { sayi: n }) : t("koy.bu_sabah")}</h2>
      {ozet.girmedi && <p>{t("koy.planla_calisti")}</p>}
      <ul className="duz">
        {sabahSatirlari({ ...ozet.toplam, biten: ozet.biten, gelenKisi: ozet.gelenKisi }).map((s) => <li key={s}>{s}</li>)}
      </ul>
      {ozet.girmedi && <p className="ek">{t("koy.sabahlar_toplami", { sayi: n })}</p>}
      <div className="duz-satir">
        <button type="button" className="ikincil" aria-expanded={tam} onClick={() => setTam(!tam)}>{t("koy.hesabin_tamami")}</button>
        {ozet.girmedi && (
          <button type="button" className="ikincil" aria-expanded={gunGun} onClick={() => setGunGun(!gunGun)}>{t("koy.gun_gun_goster")}</button>
        )}
      </div>
      {tam && <HesapTablosu h={ozet.toplam} />}
      {gunGun && ozet.gunler.map((s) => (
        <div key={s.gun}>
          <h3>{t("koy.gunun_sabahi", { gun: s.gun + 1 })}</h3>
          <HesapTablosu h={s} />
        </div>
      ))}
    </section>
  );
}

function Siradaki({ yanit, planAc, kayitli }: { yanit: KoyYaniti; planAc: () => void; kayitli: boolean }) {
  const { plan } = yanit.koy;
  const bos = !plan.yapiListe.length && !plan.demirhaneListe.length && !plan.sarachaneListe.length;
  const ozet = yanit.ozet;
  const yeniKisi = !!ozet && !kayitli && ozet.gelenKisi > 0;
  const yapiciTarlada = !!ozet && !kayitli && plan.yapi > 0 && !plan.yapiListe.length && bitenOzet(ozet.biten).yapilar.length > 0;
  return (
    <section>
      <h2>{t("koy.siradaki")}</h2>
      {bos || yeniKisi || yapiciTarlada ? (
        <ul className="duz">
          {bos && <li>{t("koy.siradaki_listeler_bos")}</li>}
          {yeniKisi && <li>{t("koy.siradaki_yeni_kisi", { sayi: ozet.gelenKisi })}</li>}
          {yapiciTarlada && <li>{t("koy.siradaki_yapici_tarlada")}</li>}
        </ul>
      ) : <p>{t("koy.siradaki_bos")}</p>}
      <button type="button" className="birincil" onClick={planAc}>{t("koy.plani_ac")}</button>
    </section>
  );
}

function BirlikKarti(
  { yanit, ac }: { yanit: KoyYaniti; ac: (mod: "kur" | "dagit", dugme: HTMLButtonElement) => void },
) {
  const { koy, birlikEksik, sabitler } = yanit;
  const hazir = Object.keys(birlikEksik).length === 0;
  const kurulu = Math.floor(koy.asker / sabitler.birlik.kisi);
  const satir = (k: "kilic" | "zirh" | "ayakkabi" | "yiyecek") => {
    const eksik = birlikEksik[k] ?? 0;
    const d = { mevcut: koy[k], gereken: sabitler.birlik[k], sayi: eksik };
    return t(eksik > 0 ? "koy.kart_satir_eksik" : "koy.kart_satir_tamam", d);
  };
  return (
    <section>
      <h2>
        {t("koy.birlik")} <span className="ek">{t(hazir ? "koy.birlik_hazir" : "koy.birlik_eksik")}</span>
      </h2>
      <table className="tablo">
        <caption className="sr-only">{t("erisim.tablo_kart")}</caption>
        <tbody>
          {(["kilic", "zirh", "ayakkabi", "yiyecek"] as const).map((k) => (
            <tr key={k}><th scope="row">{adi(k)}</th><td>{satir(k)}</td></tr>
          ))}
        </tbody>
      </table>
      {kurulu > 0 && <p>{t("koy.birlik_kurulu", { sayi: kurulu })}</p>}
      {kurulu > 0 && !hazir && <p>{t("koy.kart_yenisi_eksik", { eksikler: miktarlar(birlikEksik) })}</p>}
      <div className="duz-satir">
        {hazir && <button type="button" className="birincil" onClick={(e) => ac("kur", e.currentTarget)}>{t("koy.birlik_kur")}</button>}
        {kurulu > 0 && <button type="button" className="ikincil" onClick={(e) => ac("dagit", e.currentTarget)}>{t("koy.birlik_dagit")}</button>}
      </div>
    </section>
  );
}

function Deneme(
  { yanit, degistir, bastanKuruldu, basaDon }: Pick<Props, "degistir" | "bastanKuruldu"> & { yanit: KoyYaniti; basaDon: () => void },
) {
  const kilit = useKilit();
  const [onay, setOnay] = useState(false);
  const [hata, setHata] = useState<Hata | null>(null);
  const calis = async (is: () => Promise<KoyYaniti>, sonra?: () => void) => {
    const y = await kilit.calistir(async () => {
      setHata(null);
      try { return await is(); } catch (e) { setHata(hataCoz(e)); return undefined; }
    });
    if (y) { degistir(y); sonra?.(); setOnay(false); }
  };
  return (
    <section className="deneme" aria-label={t("erisim.bolum_deneme")}>
      <h2>{t("deneme.baslik")}</h2>
      <p>{t("deneme.aciklama")}</p>
      <p className="ek">{t("deneme.ipucu")}</p>
      <div className="duz-satir">
        <button type="button" className="ikincil" aria-disabled={kilit.mesgul}
          onClick={() => { if (!kilit.mesgul) void calis(() => gunuCevir(yanit.koy.gun), basaDon); }}>{t("deneme.gunu_cevir")}</button>
        <button type="button" className="ikincil" aria-expanded={onay} onClick={() => setOnay(!onay)}>{t("deneme.koyu_bastan_kur")}</button>
      </div>
      {onay && (
        <div className="onay">
          <p>{t("deneme.onay_soru")}</p>
          <div className="duz-satir">
            <button type="button" className="birincil" aria-disabled={kilit.mesgul}
              onClick={() => { if (!kilit.mesgul) void calis(bastanKur, () => { bastanKuruldu(); basaDon(); }); }}>{t("deneme.onay_evet")}</button>
            <button type="button" className="ikincil" onClick={() => setOnay(false)}>{t("genel.vazgec")}</button>
          </div>
        </div>
      )}
      <Duyuru>{hata && <p className="ret">{hataMetni(hata, "hatalar.koy_ulasilamadi")}</p>}</Duyuru>
    </section>
  );
}

export function Koy({ yanit, hata, yenile, degistir, planAc, kayitliGun, odak, bastanKuruldu }: Props) {
  const baslik = useRef<HTMLHeadingElement>(null);
  const acan = useRef<HTMLButtonElement | null>(null);
  const [panel, setPanel] = useState<"kur" | "dagit" | null>(null);
  const [yarin, setYarin] = useState<{ y?: YarinYaniti; hata?: Hata; yukleniyor: boolean }>({ yukleniyor: true });
  const sira = useRef(0);

  useEffect(() => { if (odak > 0) baslik.current?.focus(); }, [odak]);

  // Panel kapanınca odak açan düğmeye; düğme kalktıysa (ör. birlik kuruldu) başlığa.
  useEffect(() => {
    if (panel !== null) return;
    const d = acan.current;
    acan.current = null;
    if (d) (d.isConnected ? d : baslik.current)?.focus();
  }, [panel]);

  useEffect(() => {
    if (!yanit) return;
    const s = ++sira.current;
    setYarin((o) => ({ y: o.y, yukleniyor: true }));
    yarinGetir(yanit.koy.gun, yanit.koy.plan).then(
      (y) => { if (s === sira.current) setYarin({ y, yukleniyor: false }); },
      (e) => {
        if (s !== sira.current) return;
        const h = hataCoz(e);
        setYarin({ hata: h, yukleniyor: false });
        if (eskiGunMu(h)) void yenile();
      },
    );
  }, [yanit, yenile]);

  const yenidenDene = () => { void yenile(); };
  const basaDon = () => { baslik.current?.focus(); window.scrollTo?.(0, 0); };
  if (!yanit) {
    return (
      <main>
        <EkranBasligi metin={t("koy.baslik")} ref={baslik} />
        {hata ? (
          <>
            <Duyuru><p className="ret">{t("hatalar.koy_ulasilamadi")}</p></Duyuru>
            <button type="button" className="birincil" onClick={yenidenDene}>{t("genel.yeniden_dene")}</button>
          </>
        ) : (
          <p>{t("genel.yukleniyor")}</p>
        )}
      </main>
    );
  }

  const { koy, sabitler } = yanit;
  const kayitli = kayitliGun === koy.gun;
  const y = yarin.y;
  const bosta = y ? Object.values(y.sabah.bosta).reduce((a, b) => a + b, 0) : 0;
  const ozel =(y?.sabah.biten ? bitenOzet(y.sabah.biten).yapilar : []);

  return (
    <main>
      <EkranBasligi metin={t("koy.baslik")} ek={t("genel.gun_basligi", { gun: koy.gun })} ref={baslik} />
      {hata && (
        <div className="ret-kutu">
          <Duyuru><p className="ret">{t("hatalar.koy_ulasilamadi")}</p></Duyuru>
          <button type="button" className="ikincil" onClick={yenidenDene}>{t("genel.yeniden_dene")}</button>
        </div>
      )}
      <div className="iki">
        <div className="sol">
          {kayitli ? (
            <section>
              <h2>{t("koy.planin_kayitli")}</h2>
              <p>{t("koy.bugunluk_tamam")}</p>
              {yanit.deneme && <p>{t("baslangic.cumle_3")}</p>}
            </section>
          ) : koy.gun === 1 && (
            <section>
              <p>{t("baslangic.cumle_1")}</p>
              <p>{t("baslangic.cumle_2")}</p>
              {yanit.deneme && <p>{t("baslangic.cumle_3")}</p>}
            </section>
          )}
          {yanit.ozet && <BuSabah ozet={yanit.ozet} />}
          <Siradaki yanit={yanit} planAc={planAc} kayitli={kayitli} />
        </div>
        <div className="sag">
          <section>
            <h2>{t("koy.depo", { sinir: sabitler.depoSiniri })}</h2>
            <Karsilastirma
              aciklama={t("erisim.tablo_depo_raf")} solBaslik={t("genel.simdi")}
              satirlar={satirlar(koy, koy, DEPO_RAF_NUFUS.slice(0, 4), sabitler.depoSiniri)}
            />
            <h2>{t("koy.raf")}</h2>
            <Karsilastirma
              aciklama={t("koy.raf")} solBaslik={t("genel.simdi")}
              satirlar={satirlar(koy, koy, DEPO_RAF_NUFUS.slice(4, 7), sabitler.depoSiniri)}
            />
            <h2>{t("koy.nufus")}</h2>
            <p>{t(koy.calisan + koy.asker >= koy.yer ? "koy.nufus_satiri_dolu" : "koy.nufus_satiri",
              { calisan: koy.calisan, asker: koy.asker, nufus: koy.calisan + koy.asker, yer: koy.yer })}</p>
          </section>
          <BirlikKarti yanit={yanit} ac={(mod, d) => { acan.current = d; setPanel(mod); }} />
          <section aria-busy={yarin.yukleniyor}>
            <h2>{t(kayitli ? "koy.yarin_goreceklerin" : "koy.kayitli_yarin")}</h2>
            {yarin.hata && !eskiGunMu(yarin.hata) && (
              <>
                <Duyuru><p className="ret">{hataMetni(yarin.hata, "hatalar.koy_ulasilamadi")}</p></Duyuru>
                <button type="button" className="ikincil" onClick={yenidenDene}>{t("genel.yeniden_dene")}</button>
              </>
            )}
            {yarin.yukleniyor && <p>{t("genel.yukleniyor")}</p>}
            {y && !yarin.hata && (
              <>
                {ozel.map((o) => <p key={o}>{t("koy.yapi_bitmis_olacak", { yapi: adi(o) })}</p>)}
                <Karsilastirma
                  aciklama={t("erisim.tablo_yarin")} solBaslik={t("genel.simdi")} sagBaslik={t("genel.yarin")}
                  satirlar={satirlar(koy, y.yarin, DEPO_RAF_NUFUS, sabitler.depoSiniri)}
                />
                {bosta > 0 && <p>{t("koy.kayitli_tarla", { kisi: bosta })}</p>}
                {koy.gun === 1 && y.yarin.demirhaneHazir && <p>{t("koy.ilk_karar")}</p>}
              </>
            )}
            {kayitli && (
              <>
                <h3>{t("koy.merak_baslik")}</h3>
                <button type="button" className="ikincil" onClick={planAc}>{t("koy.baska_plan")}</button>
                <p className="ek">{t("koy.baska_plan_not")}</p>
              </>
            )}
          </section>
        </div>
      </div>
      {panel && (
        <BirlikPaneli mod={panel} yanit={yanit} kapat={() => setPanel(null)} degistir={degistir} yenile={yenile} />
      )}
      {yanit.deneme && <Deneme yanit={yanit} degistir={degistir} bastanKuruldu={bastanKuruldu} basaDon={basaDon} />}
    </main>
  );
}
