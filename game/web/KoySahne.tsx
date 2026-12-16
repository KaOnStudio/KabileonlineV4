// Köy sahnesi ve bina paneli (KAON-0022, docs/koy-ekrani.md). Sayılar sunucunun kuralından ve saf işlevlerden gelir.
import { useEffect, useRef, useState, type KeyboardEvent } from "react";
import { koyTarlasi, type AkisKoy, type AkisYapi, type Kaynak, type KaynakDurumu } from "../server/akis/akis.ts";
import type { AkisKurali } from "../server/akis/sayilar.ts";
import type { Parca } from "../server/kural/kural.ts";
import { birlikEksik } from "../server/akis/akis.ts";
import { binaSvg, evGorunum, EV_FIGUR_ENCOK, gunlukHiz, yapiBedeli, yapimKalan, yuvaSeviye, yuvaYapimda, YUVALAR, type Kalan, type Yuva } from "./akisSaf.ts";
import { adi, t } from "./metin.ts";
import iscHam from "./gorsel/isci/isci.svg?raw";
import "./izometrik.css";
import { BIRIM_PX, VARSAYILAN_1X, binaRender, isciRender, zeminRender } from "./render.ts";
import depoHam from "./gorsel/bina/bina-depo.svg?raw";
import ambarHam from "./gorsel/bina/bina-ambar.svg?raw";
import evHam from "./gorsel/bina/bina-ev.svg?raw";
import demirhaneHam from "./gorsel/bina/bina-demirhane.svg?raw";
import sarachaneHam from "./gorsel/bina/bina-sarachane.svg?raw";
import tarlaHam from "./gorsel/bina/bina-tarla.svg?raw";
import ormanHam from "./gorsel/bina/bina-orman.svg?raw";
import ocakHam from "./gorsel/bina/bina-ocak.svg?raw";
import agilHam from "./gorsel/bina/bina-agil.svg?raw";

const BINA: Record<Yuva, string> = {
  ev: evHam, depo: depoHam, ambar: ambarHam, demirhane: demirhaneHam, sarachane: sarachaneHam,
  tarla: tarlaHam, orman: ormanHam, ocak: ocakHam, agil: agilHam,
};
// İzometrik 2:1 ızgara (3x3). Birim: karo genişliği 2, yüksekliği 1; sahne 6 x 5.4 birim.
// Yuva i, satır i/3 ve sütun i%3 hücresine oturur; hücre merkezi binanın taban ortasıdır.
const SAHNE_GEN = 6;
const SAHNE_YUK = 5.4;
const ILK_Y = 2.8;
// Bina kutusu render'ın kendi boyutundan gelir (render.ts: gen/yuk, 40 px = 1 birim); düşüş SVG'si 128x160 ile aynı kutuyu kullanır.
const DUSUS_GEN = VARSAYILAN_1X[0] / BIRIM_PX;
const DUSUS_YUK = VARSAYILAN_1X[1] / BIRIM_PX;
const hucre = (i: number) => {
  const c = i % 3, r = Math.floor(i / 3);
  return { x: 3 + (c - r), y: ILK_Y + (c + r) * 0.5, derinlik: c + r };
};
const yuzdeX = (b: number) => `${(b / SAHNE_GEN) * 100}%`;
const yuzdeY = (b: number) => `${(b / SAHNE_YUK) * 100}%`;
const SAYAC_MS = 750;
const URETEN: Partial<Record<Yuva, Kaynak>> = { orman: "odun", ocak: "demir", agil: "deri", tarla: "yiyecek" };
const ISCI_ENCOK = 5;
type Is = "yapi" | "orman" | "ocak" | "agil" | "demirhane" | "sarachane";

export type Eylem = {
  isDegistir: (is: Is, fark: number) => void;
  buyut: (yapi: AkisYapi) => void;
  parcaEkle: (tezgah: "demirhane" | "sarachane", parca: Parca) => void;
  parcaSil: (tezgah: "demirhane" | "sarachane", sira: number) => void;
  birlikKur: () => void;
};
type Props = {
  k: AkisKoy; kaynaklar: Record<Kaynak, KaynakDurumu>; kural: AkisKurali; hiz: number; mesgul: boolean;
  secili: Yuva | null; sec: (y: Yuva | null) => void; eylem: Eylem;
};

export function kalanMetni(kalan: Kalan): string {
  if (!kalan) return "";
  if (kalan.tur === "sure") return t("sahne.yuva_sn", { sn: kalan.sn });
  if (kalan.tur === "yapici_yok") return t("sahne.yapici_yok");
  if (kalan.tur === "bekliyor") return t("sahne.malzeme_bekliyor", { kaynak: adi(kalan.kaynak).toLowerCase() });
  return t("sahne.duraklatildi");
}

const isciSayisi = (k: AkisKoy, yuva: Yuva): number => {
  if (yuva === "tarla") return Math.max(0, koyTarlasi(k));
  if (yuva === "orman" || yuva === "ocak" || yuva === "agil" || yuva === "demirhane" || yuva === "sarachane") return k.plan[yuva];
  return 0;
};
// Yapı işçileri, sıradaki yapının yuvasında (liste boşsa Ev yuvasında) durur.
const yapiYuvasi = (k: AkisKoy): Yuva => (k.plan.yapiListe[0] as Yuva | undefined) ?? "ev";

export function KoySahne(p: Props) {
  const { k, kaynaklar, kural, hiz, secili, sec } = p;
  const [aktif, setAktif] = useState(0);
  const slot = useRef<Array<HTMLButtonElement | null>>([]);
  const kalan = yapimKalan(k, kural, hiz);
  const ev = evGorunum(k, kural);
  const gorSev = (y: Yuva): number => (y === "ev" ? ev.seviye : yuvaSeviye(k, y));

  // Yapım ilerlemesi: sunucu kalan süreyi verir; toplam, bu yapı için görülen en büyük kalan süredir (kural yeniden yazılmaz).
  const yapimTaban = useRef<{ yuva: Yuva | null; sn: number }>({ yuva: null, sn: 0 });
  const ilkYuva = (k.plan.yapiListe[0] as Yuva | undefined) ?? null;
  if (yapimTaban.current.yuva !== ilkYuva) yapimTaban.current = { yuva: ilkYuva, sn: 0 };
  if (kalan?.tur === "sure") yapimTaban.current.sn = Math.max(yapimTaban.current.sn, kalan.sn);
  const ilerleme = kalan?.tur === "sure" && yapimTaban.current.sn > 0 ? 1 - kalan.sn / yapimTaban.current.sn : 0;

  // Yapı bitince (seviye artınca) binaya kısa bir zıplama verilir.
  const [zipla, setZipla] = useState<Yuva | null>(null);
  const onceki = useRef<Partial<Record<Yuva, number>>>({});
  useEffect(() => {
    for (const y of YUVALAR) {
      const s = gorSev(y), o = onceki.current[y];
      if (o !== undefined && s > o) { setZipla(y); setTimeout(() => setZipla((z) => (z === y ? null : z)), SAYAC_MS); }
      onceki.current[y] = s;
    }
  });
  const zemin = zeminRender();

  const git = (i: number) => { const n = (i + YUVALAR.length) % YUVALAR.length; setAktif(n); slot.current[n]?.focus(); };
  const tus = (e: KeyboardEvent, i: number) => {
    const harita: Record<string, number> = { ArrowRight: i + 1, ArrowDown: i + 1, ArrowLeft: i - 1, ArrowUp: i - 1, Home: 0, End: YUVALAR.length - 1 };
    if (e.key in harita) { e.preventDefault(); git(harita[e.key] as number); }
  };
  const kapat = () => { const y = secili; sec(null); if (y) slot.current[YUVALAR.indexOf(y)]?.focus(); };

  const yuvaAdi = (y: Yuva): string => {
    const s = yuvaSeviye(k, y);
    const sirada = k.plan.yapiListe.indexOf(y as AkisYapi);
    if (s === 0 && sirada < 0) return t("sahne.yuva_kurulabilir", { ad: adi(y) });
    const parca = [s === 0 ? adi(y) : t("sahne.yuva_seviye", { ad: adi(y), seviye: s })];
    const n = isciSayisi(k, y);
    if (n > 0 && y !== "tarla") parca.push(t("sahne.yuva_kisi", { kisi: n }));
    const m = URETEN[y];
    if (m && kaynaklar[m].duruyor) parca.push(t("sahne.yuva_duruyor", { kaynak: adi(m).toLowerCase() }));
    if (sirada === 0) parca.push(t("sahne.yuva_yapiliyor"), kalanMetni(kalan));
    else if (sirada > 0) parca.push(t("sahne.yuva_sirada"));
    return parca.filter(Boolean).join(", ");
  };

  return (
    <div className={`sahne-yer${secili ? " panel-acik" : ""}`}>
      <div className="sahne-kutu">
        <div
          className="sahne" role="group" aria-label={t("sahne.sahne_ad")}
          style={{ aspectRatio: `${SAHNE_GEN} / ${SAHNE_YUK}` }}
        >
          <div className="sahne-zemin" aria-hidden="true">
            {YUVALAR.map((y, i) => {
              const h = hucre(i);
              return (
                <span key={y} className="karo" style={{ left: yuzdeX(h.x - 1), top: yuzdeY(h.y - 0.5), width: yuzdeX(2), height: yuzdeY(1) }}>
                  {zemin && <img src={zemin.src} srcSet={zemin.srcSet} alt="" draggable={false} />}
                </span>
              );
            })}
          </div>
          {YUVALAR.map((y, i) => {
            const h = hucre(i);
            const s = yuvaSeviye(k, y);
            const yapimda = yuvaYapimda(k, y);
            const ilk = k.plan.yapiListe[0] === y;
            const sayi = isciSayisi(k, y) + (yapiYuvasi(k) === y ? k.plan.yapi : 0) + (y === "ev" ? ev.figur : 0);
            const gorSeviye = gorSev(y);
            const figurEncok = y === "ev" ? EV_FIGUR_ENCOK : ISCI_ENCOK;
            const r = (s > 0 || yapimda) ? binaRender(y, k.irk, Math.max(1, gorSeviye)) : null;
            const isci = isciRender(k.irk);
            const dolulukKaynak = y === "depo" ? "odun" : y === "ambar" ? "yiyecek" : null;
            const doluluk = dolulukKaynak ? kaynaklar[dolulukKaynak] : null;
            const tx = r?.tabanX ?? 0.5, ty = r?.tabanY ?? 1;
            const bg = r?.gen ?? DUSUS_GEN, by = r?.yuk ?? DUSUS_YUK;
            return (
              <button
                key={y} type="button" ref={(e) => { slot.current[i] = e; }}
                className={`yuva-dugme${zipla === y ? " ziplama" : ""}${yapimda ? " yapimda" : ""}${s === 0 && !yapimda ? " bos" : ""}`}
                data-yuva={y} data-render={r ? "var" : "yok"} aria-label={yuvaAdi(y)} aria-expanded={secili === y}
                tabIndex={i === aktif ? 0 : -1}
                style={{
                  left: yuzdeX(h.x - tx * bg), top: yuzdeY(h.y - ty * by), width: yuzdeX(bg), height: yuzdeY(by),
                  zIndex: h.derinlik + 1,
                }}
                onFocus={() => setAktif(i)} onKeyDown={(e) => tus(e, i)} onClick={() => sec(y)}
              >
                {r ? (
                  <span className="bina-yer" aria-hidden="true">
                    <img src={r.src} srcSet={r.srcSet} alt="" draggable={false} />
                  </span>
                ) : (
                  <span className="bina-yer" aria-hidden="true" dangerouslySetInnerHTML={{ __html: binaSvg(BINA[y], gorSeviye, yapimda) }} />
                )}
                {yapimda && ilk && (
                  <span className="yapim-cubuk" aria-hidden="true" title={t("sahne.yapim_ilerleme")} style={{ ["--oran" as string]: ilerleme }} />
                )}
                {doluluk && dolulukKaynak && s > 0 && (
                  <span className="doluluk-rozet" aria-hidden="true" data-dolu={String(doluluk.dolu)}>
                    <svg className="kaynak-simge"><use href={`#k-${dolulukKaynak}`} /></svg>
                    <span className="doluluk" style={{ ["--oran" as string]: doluluk.kapasite ? doluluk.ekran / doluluk.kapasite : 0 }} />
                  </span>
                )}
                <span className="yuva-yazi" aria-hidden="true">{adi(y)} {s > 0 ? s : ""}</span>
                {s === 0 && !k.plan.yapiListe.includes(y as AkisYapi) && <span className="rozet" aria-hidden="true">{t("sahne.rozet_kurulabilir")}</span>}
                {ilk && kalan && <span className="rozet" aria-hidden="true">{kalan.tur === "sure" ? t("sahne.rozet_sn", { sn: kalan.sn }) : kalanMetni(kalan)}</span>}
                {s > 0 && URETEN[y] && kaynaklar[URETEN[y] as Kaynak].duruyor && <span className="rozet dolu" aria-hidden="true">{t("sahne.rozet_dolu")}</span>}
                {sayi > 0 && (
                  <span className="isciler" aria-hidden="true">
                    {Array.from({ length: Math.min(sayi, figurEncok) }, (_, j) => (isci
                      ? <span key={j} className="isci-yer"><img src={isci.src} srcSet={isci.srcSet} alt="" draggable={false} /></span>
                      : <span key={j} className="isci-yer" dangerouslySetInnerHTML={{ __html: iscHam.replace("<svg ", `<svg data-durum="${y === yapiYuvasi(k) && k.plan.yapiListe.length === 0 ? "bos" : "is"}" `) }} />
                    ))}
                    {sayi > figurEncok && <span className="isci-sayi">×{sayi}</span>}
                  </span>
                )}
              </button>
            );
          })}
        </div>
      </div>
      {secili && <Panel {...p} yuva={secili} kapat={kapat} />}
    </div>
  );
}

function Panel(p: Props & { yuva: Yuva; kapat: () => void }) {
  const { k, kaynaklar, kural, hiz, mesgul, yuva, kapat, eylem } = p;
  const baslik = useRef<HTMLHeadingElement>(null);
  const listeBaslik = useRef<HTMLParagraphElement>(null);
  useEffect(() => { baslik.current?.focus(); }, [yuva]);
  const s = yuvaSeviye(k, yuva);
  const kalan = yapimKalan(k, kural, hiz);
  const gun = gunlukHiz(k, kural);
  const dugme = (yazi: string, tikla: () => void, ad?: string) => (
    <button type="button" aria-disabled={mesgul} aria-label={ad} onClick={() => { if (!mesgul) tikla(); }}>{yazi}</button>
  );
  const artiEksi = (is: Is, n: number, sinir?: number) => (
    <span className="duz-satir">
      <button type="button" className="kucuk" aria-disabled={mesgul || n === 0}
        aria-label={t("erisim.is_azalt", { is: adi(is), kisi: n })} onClick={() => { if (!mesgul && n > 0) eylem.isDegistir(is, -1); }}>−</button>
      <span className="sayi">{n}</span>
      <button type="button" className="kucuk" aria-disabled={mesgul || (sinir !== undefined && n >= sinir)}
        aria-label={t("erisim.is_artir", { is: adi(is), kisi: n })} onClick={() => { if (!mesgul) eylem.isDegistir(is, 1); }}>+</button>
    </span>
  );

  const yapiKur = (yapi: AkisYapi): { yazi: string; neden: string | null; bedel: string } => {
    const bedel = yapiBedeli(k, kural, yapi);
    const seviyeli = yapi === "depo" || yapi === "ambar";
    const mevcut = seviyeli ? (yapi === "depo" ? k.depoSeviye : k.ambarSeviye) : 0;
    const yazi = seviyeli ? t("sahne.buyut", { seviye: mevcut + 1 }) : yapi === "ev" ? t("sahne.yeni_ev") : t("sahne.kur");
    if (!bedel) return { yazi: t("sahne.buyut_son"), neden: t("sahne.ret_son"), bedel: "" };
    const parcalar = [`${bedel.odun} ${adi("odun").toLowerCase()}`, ...(bedel.demir ? [`${bedel.demir} ${adi("demir").toLowerCase()}`] : [])];
    const bedelYazi = t("sahne.bedel", { bedel: parcalar.join(", "), emek: bedel.emek });
    let neden: string | null = null;
    if (k.plan.yapiListe.includes(yapi)) neden = t("sahne.ret_sirada");
    else if (k.odun < bedel.odun * kural.G || k.demir < bedel.demir * kural.G) {
      const kalemler = (["odun", "demir"] as const).filter((m) => bedel[m] > 0);
      neden = t("sahne.ret_malzeme", {
        ister: kalemler.map((m) => `${bedel[m]} ${adi(m).toLowerCase()}`).join(", "),
        var: kalemler.map((m) => `${Math.floor(k[m] / kural.G)} ${adi(m).toLowerCase()}`).join(", "),
      });
    }
    else if (k.plan.yapi === 0) neden = t("sahne.ret_yapici");
    return { yazi, neden, bedel: bedelYazi };
  };
  const yapiBolumu = (yapi: AkisYapi, tekSefer = false) => {
    const { yazi, neden, bedel } = yapiKur(yapi);
    const sirada = k.plan.yapiListe.includes(yapi);
    const kapali = mesgul || !yapiBedeli(k, kural, yapi) || (tekSefer ? sirada : sirada && (yapi === "demirhane" || yapi === "sarachane"));
    return (
      <div>
        <p>{bedel}</p>
        <button type="button" aria-disabled={kapali} aria-describedby="panel-neden" onClick={() => { if (!kapali) eylem.buyut(yapi); }}>{yazi}</button>
        <p id="panel-neden" className="neden">{neden}</p>
      </div>
    );
  };

  const tezgah = (tz: "demirhane" | "sarachane") => {
    if (!(tz === "demirhane" ? k.demirhaneHazir : k.sarachaneHazir)) return yapiBolumu(tz);
    const liste = k.plan[tz === "demirhane" ? "demirhaneListe" : "sarachaneListe"];
    const parcalar = kural.tezgahParcalari[tz] as Parca[];
    return (
      <div>
        <p className="duz-satir">{t("sahne.usta")} {artiEksi(tz, k.plan[tz], kural.isSiniri[tz])}</p>
        <p>{t("sahne.stok", { liste: parcalar.map((x) => `${k[x]} ${adi(x).toLowerCase()}`).join(", ") })}</p>
        <div className="duz-satir">{parcalar.map((x) => dugme(t("sahne.parca_ekle", { parca: adi(x) }), () => eylem.parcaEkle(tz, x)))}</div>
        <p ref={listeBaslik} tabIndex={-1}>{t("sahne.liste")}:</p>
        {liste.length === 0 ? <p>{t("sahne.liste_bos")}</p> : (
          <ol>{liste.map((x, i) => (
            <li key={`${x}${i}`}>{adi(x)} {dugme("×", () => { listeBaslik.current?.focus(); eylem.parcaSil(tz, i); }, t("sahne.parca_sil", { parca: adi(x) }))}</li>
          ))}</ol>
        )}
      </div>
    );
  };

  const eksik = Object.entries(birlikEksik(k, kural)).map(([m, n]) => `${n} ${adi(m).toLowerCase()}`).join(", ");
  const urunCikti = (is: "orman" | "ocak" | "agil") => {
    const u = kural.urun[is];
    return (
      <div>
        <p>{t("sahne.uretim", { u, n: k.plan[is], t: k.plan[is] * u })}</p>
        {artiEksi(is, k.plan[is])}
      </div>
    );
  };

  return (
    <section className="panel" aria-labelledby="panel-baslik" onKeyDown={(e) => { if (e.key === "Escape") { e.stopPropagation(); kapat(); } }}>
      <div className="liste-baslik">
        <h2 id="panel-baslik" ref={baslik} tabIndex={-1}>
          {s === 0 && !k.plan.yapiListe.includes(yuva as AkisYapi) ? t("sahne.yuva_kurulabilir", { ad: adi(yuva) })
            : s === 0 ? [adi(yuva), k.plan.yapiListe[0] === yuva ? `${t("sahne.yuva_yapiliyor")}, ${kalanMetni(kalan)}` : t("sahne.yuva_sirada")].join(", ")
            : t("sahne.yuva_seviye", { ad: adi(yuva), seviye: s })}
        </h2>
        <button type="button" onClick={kapat}>{t("sahne.kapat")}</button>
      </div>
      {(yuva === "orman" || yuva === "ocak" || yuva === "agil") && urunCikti(yuva)}
      {yuva === "tarla" && (
        <p>{t("sahne.tarla", { n: Math.max(0, koyTarlasi(k)), t: Math.max(0, koyTarlasi(k)) * kural.irklar[k.irk].tarla })}
          {" "}{adi("yiyecek")}: {gun.yiyecek >= 0 ? t("sahne.gunde_art", { n: Math.round(gun.yiyecek * 10) / 10 }) : t("sahne.gunde_eksi", { n: Math.round(-gun.yiyecek * 10) / 10 })}.</p>
      )}
      {(yuva === "depo" || yuva === "ambar") && (
        <div>
          <p>{t("sahne.kapasite", { kap: kaynaklar[yuva === "depo" ? "odun" : "yiyecek"].kapasite })}</p>
          {yapiBolumu(yuva, true)}
        </div>
      )}
      {(yuva === "demirhane" || yuva === "sarachane") && tezgah(yuva)}
      {yuva === "ev" && (
        <div>
          <p>{t("sahne.nufus", { nufus: k.calisan + k.asker, yer: k.yer, asker: k.asker })}</p>
          {yapiBolumu("ev", true)}
          <p>{eksik ? t("sahne.birlik_eksik", { eksikler: eksik }) : t("sahne.birlik_hazir")}</p>
          {dugme(t("sahne.birlik_kur"), eylem.birlikKur)}
        </div>
      )}
      <div className="yapici-bolum">
        <p className="duz-satir">{t("sahne.yapici")} {artiEksi("yapi", k.plan.yapi, kural.isSiniri.yapi)}</p>
        <p>{t("sahne.sira")}: {k.plan.yapiListe.length === 0 ? t("sahne.sira_bos") : k.plan.yapiListe.map((y, i) => (
          t("sahne.sira_ilk", { no: i + 1, yapi: adi(y), durum: i === 0 ? kalanMetni(kalan) : t("sahne.sira_bekliyor") })
        )).join(" ")}</p>
      </div>
    </section>
  );
}
