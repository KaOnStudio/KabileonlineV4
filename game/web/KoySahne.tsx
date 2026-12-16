// Köy sahnesi ve bina paneli (KAON-0022, docs/koy-ekrani.md). Sayılar sunucunun kuralından ve saf işlevlerden gelir.
import { useEffect, useLayoutEffect, useRef, useState, type KeyboardEvent } from "react";
import { koyTarlasi, type AkisKoy, type AkisYapi, type Kaynak, type KaynakDurumu } from "../server/akis/akis.ts";
import type { AkisKurali } from "../server/akis/sayilar.ts";
import type { Parca } from "../server/kural/kural.ts";
import { birlikEksik } from "../server/akis/akis.ts";
import { evGorunum, gunlukHiz, yapiBedeli, yapimKalan, yuvaSeviye, yuvaYapimda, YUVALAR, type Kalan, type Yuva } from "./akisSaf.ts";
import { adi, t } from "./metin.ts";
import "./izometrik.css";
import { binaRender, isciRender } from "./render.ts";
import { BinaEtiketi, type BinaDurumu } from "./ui/BinaEtiketi.tsx";
import { yerlesim } from "./yerlesim.ts";

const SAYAC_MS = 750;
const URETEN: Partial<Record<Yuva, Kaynak>> = { orman: "odun", ocak: "demir", agil: "deri", tarla: "yiyecek" };
const ISCI_ENCOK = 3;
// Kümedeki konum sırası, merkezden dışa: köyün ilk kurulu yedi yapısı ortayı ve önü doldurur, geç açılan tezgâhlar dış kenarda kalır.
const KUME_SIRASI: readonly Yuva[] = ["ev", "depo", "ambar", "ocak", "tarla", "orman", "agil", "demirhane", "sarachane"];
const ISCI_PX = 18;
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
  const [aktif, setAktif] = useState<Yuva>("ev");
  const slot = useRef<Partial<Record<Yuva, HTMLButtonElement | null>>>({});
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

  // Sahne genişliği ölçülür; yerleşim piksel cinsinden saf işlevden gelir (yerlesim.ts). Zoom ve yön değişimi de ResizeObserver'dan geçer.
  const sahneEl = useRef<HTMLDivElement>(null);
  const [sahneGen, setSahneGen] = useState(360);
  useLayoutEffect(() => {
    const e = sahneEl.current;
    if (!e) return;
    const ol = () => setSahneGen(Math.floor(e.clientWidth) || 360);
    ol();
    const ro = new ResizeObserver(ol);
    ro.observe(e);
    return () => ro.disconnect();
  }, []);
  const yer = yerlesim(sahneGen, YUVALAR.length);

  // Sahnede yalnız kurulmuş ya da yapımda olan bina durur; kalanlar "Kurulabilir" satırındadır.
  const kurulu = (y: Yuva) => yuvaSeviye(k, y) > 0 || yuvaYapimda(k, y);
  const gorunen = YUVALAR.filter(kurulu);
  const kurulabilir = YUVALAR.filter((y) => !kurulu(y));
  const aktifYuva = gorunen.includes(aktif) ? aktif : gorunen[0];

  const git = (i: number) => { const n = (i + gorunen.length) % gorunen.length; const y = gorunen[n] as Yuva; setAktif(y); slot.current[y]?.focus(); };
  const tus = (e: KeyboardEvent, i: number) => {
    const harita: Record<string, number> = { ArrowRight: i + 1, ArrowDown: i + 1, ArrowLeft: i - 1, ArrowUp: i - 1, Home: 0, End: gorunen.length - 1 };
    if (e.key in harita) { e.preventDefault(); git(harita[e.key] as number); }
  };
  // Dar ekranda panel alttan açılır; seçilen bina panelin üstünde kalsın diye sahne kayar (kaydırma payı koy.css'te).
  useEffect(() => { if (secili) slot.current[secili]?.scrollIntoView?.({ block: "nearest", inline: "nearest" }); }, [secili]);
  const kapat = () => { const y = secili; sec(null); if (y) slot.current[y]?.focus(); };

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
          ref={sahneEl} className="sahne" role="group" aria-label={t("sahne.sahne_ad")}
          style={{ height: yer.yuk }}
        >
          {gorunen.map((y, i) => {
            const n = KUME_SIRASI.indexOf(y);
            const kap = yer.kap[n] as ReturnType<typeof yerlesim>["kap"][number];
            const gv = yer.govde[n] as typeof kap;
            const s = yuvaSeviye(k, y);
            const yapimda = yuvaYapimda(k, y);
            const ilk = k.plan.yapiListe[0] === y;
            const sayi = isciSayisi(k, y) + (yapiYuvasi(k) === y ? k.plan.yapi : 0) + (y === "ev" ? ev.figur : 0);
            const gorSeviye = gorSev(y);
            const r = binaRender(y, k.irk, Math.max(1, gorSeviye));
            const isci = isciRender(k.irk);
            const duruyor = s > 0 && URETEN[y] !== undefined && kaynaklar[URETEN[y] as Kaynak].duruyor;
            const durum: BinaDurumu | undefined = ilk && kalan
              ? { tur: "yapim", kalanMetin: kalan.tur === "sure" ? t("sahne.rozet_sn", { sn: kalan.sn }) : kalanMetni(kalan), oran: ilerleme }
              : duruyor ? { tur: "duruyor" } : undefined;
            return (
              <button
                key={y} type="button" ref={(e) => { slot.current[y] = e; }}
                className={`yuva-dugme${zipla === y ? " ziplama" : ""}${yapimda ? " yapimda" : ""}`}
                data-yuva={y} data-render={r ? "var" : "yok"} aria-label={yuvaAdi(y)} aria-expanded={secili === y}
                tabIndex={y === aktifYuva ? 0 : -1}
                style={{ left: kap.x, top: kap.y, width: kap.gen, height: kap.yuk }}
                onFocus={() => setAktif(y)} onKeyDown={(e) => tus(e, i)} onClick={() => sec(y)}
              >
                <span className="bina-yer" aria-hidden="true" style={{ height: gv.yuk }}>
                  <span className="bina-kab">
                    {r && <img src={r.src} srcSet={r.srcSet} sizes={`${gv.gen}px`} width={r.en} height={r.boy} alt="" draggable={false} />}
                    {secili === y && <span className="secim-halkasi" aria-hidden="true" />}
                    {sayi > 0 && isci && (
                      <span className="isciler">
                        {Array.from({ length: Math.min(sayi, ISCI_ENCOK) }, (_, j) => (
                          <span key={j} className="isci-yer"><img src={isci.src} srcSet={isci.srcSet} width={ISCI_PX} alt="" draggable={false} /></span>
                        ))}
                      </span>
                    )}
                  </span>
                </span>
                <span className="etiket-yer" aria-hidden="true" style={{ top: gv.yuk }}>
                  <BinaEtiketi ad={adi(y)} seviye={Math.max(1, gorSeviye)} durum={durum} secili={secili === y} />
                </span>
              </button>
            );
          })}
        </div>
        {kurulabilir.length > 0 && (
          <p className="kurulabilir">
            <span>{t("sahne.kurulabilir_satir")}</span>
            {kurulabilir.map((y) => (
              <button key={y} type="button" ref={(e) => { slot.current[y] = e; }} aria-label={yuvaAdi(y)} aria-expanded={secili === y} onClick={() => sec(y)}>{adi(y)}</button>
            ))}
          </p>
        )}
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
