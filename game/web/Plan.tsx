// Plan ekranı: işler, listeler, yarın sabah. Her değişiklikte sunucudan yarın istenir (kaydetmez).
import { useEffect, useRef, useState } from "react";
import type { KoyYaniti, YarinYaniti } from "../server/api.ts";
import type { Parca, Plan as PlanT, Yapi } from "../server/kural/kural.ts";
import {
  eskiGunMu, hataCoz, hataMetni, planKaydet, useKilit, yarinGetir, type Hata,
} from "./istemci.ts";
import { adi, t, type Anahtar } from "./metin.ts";
import { DEPO_RAF_NUFUS, Duyuru, EkranBasligi, Karsilastirma, satirlar } from "./Ortak.tsx";
import { isAdi, listeDurumlari, miktarlar, uyarilar, type Durum } from "./saf.ts";

type Props = { yanit: KoyYaniti; kayitSonrasi: (y: KoyYaniti) => void; geri: () => void; yenile: () => Promise<void> };
type IsK = "yapi" | "demirhane" | "sarachane" | "orman" | "ocak" | "agil";
type YarinDurumu = { y?: YarinYaniti; anahtar?: string; hata?: Hata; yukleniyor: boolean };

const DURUM: Record<Durum, Anahtar> = {
  baslar: "plan.durum_baslar", biter: "plan.durum_biter", basladi: "plan.durum_basladi",
  baslamaz: "plan.durum_baslamaz", yapilmaz: "plan.durum_yapilmaz",
};
const LISTE_ALANI = { yapi: "yapiListe", demirhane: "demirhaneListe", sarachane: "sarachaneListe" } as const;
type ListeAlani = (typeof LISTE_ALANI)[keyof typeof LISTE_ALANI];
const GECIKME_MS = 300;

type Ekle = { oge: string; bedel: string; ekle: () => void };
type ListeProps = {
  baslik: string; liste: readonly string[]; sinir: number; durumlar: Durum[] | null;
  ilkKilitli: boolean; sil: (i: number) => void; ekler: Ekle[];
};

function Liste({ baslik, liste, sinir, durumlar, ilkKilitli, sil, ekler }: ListeProps) {
  const dolu = liste.length >= sinir;
  return (
    <section>
      <div className="liste-baslik">
        <h2>{baslik}</h2>
        <span>
          <span aria-hidden="true">{liste.length}/{sinir}</span>
          <span className="sr-only">{t("erisim.liste_sayaci", { sayi: liste.length, sinir })}</span>
        </span>
      </div>
      <ul className="duz">
        {liste.map((o, i) => {
          const d = durumlar?.[i];
          const metin = d
            ? t("plan.satir", { sira: i + 1, oge: adi(o), durum: t(DURUM[d]) })
            : t("plan.satir_durumsuz", { sira: i + 1, oge: adi(o) });
          return (
            <li key={`${i}-${o}`} className="liste-satir">
              <span>{metin}</span>
              {!(i === 0 && ilkKilitli) && (
                <button type="button" className="ikincil" aria-label={t("erisim.oge_sil", { oge: adi(o), sira: i + 1 })}
                  onClick={() => sil(i)}>{t("plan.sil")}</button>
              )}
            </li>
          );
        })}
      </ul>
      {dolu && <p>{t("plan.liste_dolu", { sayi: liste.length, sinir })}</p>}
      <div className="ekler">
        {ekler.map((e) => (
          <button key={e.oge} type="button" className="ikincil ekle" aria-disabled={dolu}
            aria-label={t("erisim.ekle", { oge: adi(e.oge), bedel: e.bedel })}
            onClick={() => { if (!dolu) e.ekle(); }}>
            <span>{t("plan.ekle", { oge: adi(e.oge) })}</span>
            <small>{e.bedel}</small>
          </button>
        ))}
      </div>
    </section>
  );
}

export function Plan({ yanit, kayitSonrasi, geri, yenile }: Props) {
  const { koy, sabitler } = yanit;
  const baslik = useRef<HTMLHeadingElement>(null);
  const yarinBaslik = useRef<HTMLHeadingElement>(null);
  const cikisKutusu = useRef<HTMLDivElement>(null);
  const hataKutusu = useRef<HTMLDivElement>(null);
  const sira = useRef(0);
  const kilit = useKilit();
  const [taslak, setTaslak] = useState<PlanT>(() => structuredClone(koy.plan));
  const [hata, setHata] = useState<Hata | null>(null);
  const [gunDegisti, setGunDegisti] = useState(false);
  const [gunUyarisi, setGunUyarisi] = useState(0); // her ESKI_GUN'de artar: uyarı yeniden odaklanır ve görünür alana gelir
  const [cikisSor, setCikisSor] = useState(false);
  const [degisim, setDegisim] = useState("");
  const [guncelleme, setGuncelleme] = useState(0);
  const [tekrar, setTekrar] = useState(0);
  const [yarin, setYarin] = useState<YarinDurumu>({ yukleniyor: true });

  const gunUyar = () => { setGunDegisti(true); setGunUyarisi((n) => n + 1); };
  const anahtar = JSON.stringify(taslak);
  const kirli = anahtar !== JSON.stringify(koy.plan);
  const toplamIs = taslak.yapi + taslak.demirhane + taslak.sarachane + taslak.orman + taslak.ocak + taslak.agil;
  const tarla = koy.calisan - toplamIs; // yalnızca gösterim: işe yazılmayan herkes tarlada

  useEffect(() => { baslik.current?.focus(); }, []);
  useEffect(() => { if (cikisSor) cikisKutusu.current?.focus(); }, [cikisSor]);
  useEffect(() => {
    if (!hata || eskiGunMu(hata)) return;
    hataKutusu.current?.focus();
    hataKutusu.current?.scrollIntoView?.({ block: "center" });
  }, [hata]);
  useEffect(() => {
    if (gunUyarisi === 0) return;
    hataKutusu.current?.focus();
    hataKutusu.current?.scrollIntoView?.({ block: "center" });
  }, [gunUyarisi]);
  useEffect(() => {
    if (!kirli) return;
    const dur = (e: BeforeUnloadEvent) => e.preventDefault();
    window.addEventListener("beforeunload", dur);
    return () => window.removeEventListener("beforeunload", dur);
  }, [kirli]);

  // Yarını sor: kısa gecikmeyle; sıra numarası geç gelen eski yanıtın yenisini ezmesini önler.
  useEffect(() => {
    const s = ++sira.current;
    setYarin((o) => ({ ...o, yukleniyor: true }));
    const z = setTimeout(() => {
      yarinGetir(koy.gun, taslak).then(
        (y) => {
          if (s !== sira.current) return;
          setYarin({ y, anahtar, yukleniyor: false });
          setGuncelleme((n) => n + 1);
        },
        (e) => {
          if (s !== sira.current) return;
          const h = hataCoz(e);
          setYarin({ hata: h, yukleniyor: false }); // eski yarın sayıları kalmaz
          if (eskiGunMu(h)) { gunUyar(); void yenile(); }
        },
      );
    }, GECIKME_MS);
    return () => clearTimeout(z);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [anahtar, koy.gun, tekrar]);

  // gosterilen: son başarılı yanıt (yeni yanıt gelene dek soluk durur); guncel: yalnızca bu taslağın yanıtı.
  const gosterilen = yarin.y !== undefined && !yarin.hata ? yarin.y : null;
  const guncel = gosterilen !== null && yarin.anahtar === anahtar ? gosterilen : null;
  const soluk = gosterilen !== null && (yarin.yukleniyor || guncel === null);
  const solukSinif = soluk ? "soluk" : "";

  const sinirOf = (k: IsK): number | null => (k === "yapi" || k === "demirhane" || k === "sarachane" ? sabitler.isSiniri[k] : null);
  const degistir = (k: IsK, fark: number) => {
    const yeni = taslak[k] + fark;
    const sinir = sinirOf(k);
    if (yeni < 0 || (fark > 0 && (tarla <= 0 || (sinir !== null && yeni > sinir)))) return;
    const kalan = tarla - fark;
    setTaslak({ ...taslak, [k]: yeni });
    setDegisim(`${isAdi(k)}, ${t("birlik.is_satiri", { kisi: yeni })}. ${isAdi("tarla")}, ${t("birlik.is_satiri", { kisi: kalan })}`);
  };
  const listeDegis = (alan: ListeAlani, yeni: string[]) => setTaslak({ ...taslak, [alan]: yeni } as PlanT);

  const kaydet = async () => {
    const y = await kilit.calistir(async () => {
      setHata(null);
      try { return await planKaydet(koy.gun, taslak); } catch (e) {
        const h = hataCoz(e);
        setHata(h);
        if (eskiGunMu(h)) {
          gunUyar();
          await yenile();
          gunUyar(); // köy değişti, yarın yeniden isteniyor: uyarı yine görünür alanda kalsın
        }
        return undefined;
      }
    });
    if (y) kayitSonrasi(y);
  };
  const kaydetTikla = () => { if (!kilit.mesgul) void kaydet(); };
  const geriTikla = () => { if (kirli) setCikisSor(true); else geri(); };
  const tabloyaGit = () => { yarinBaslik.current?.scrollIntoView?.(); yarinBaslik.current?.focus(); };

  const isler: IsK[] = ["yapi", ...(koy.demirhaneHazir ? ["demirhane" as const] : []),
    ...(koy.sarachaneHazir ? ["sarachane" as const] : []), "orman", "ocak", "agil"];

  const bekleyen = (is: "yapi" | "demirhane" | "sarachane") => guncel?.sabah.bekleyen.some((b) => b.is === is) ?? false;
  const durumlar = (is: "yapi" | "demirhane" | "sarachane") => guncel === null ? null : listeDurumlari(
    taslak[LISTE_ALANI[is]], guncel.yarin.plan[LISTE_ALANI[is]],
    { yapi: is === "yapi", basladi: is === "yapi" && koy.yapiEmek > 0, kisi: taslak[is], bekleyen: bekleyen(is) },
  );

  const yapiEkle = (y: Yapi): Ekle => ({
    oge: y, bedel: miktarlar(sabitler.yapilar[y]),
    ekle: () => listeDegis("yapiListe", [...taslak.yapiListe, y]),
  });
  const yapiEklemeleri: Ekle[] = [
    ...(!koy.demirhaneHazir && !taslak.yapiListe.includes("demirhane") ? [yapiEkle("demirhane")] : []),
    ...(!koy.sarachaneHazir && !taslak.yapiListe.includes("sarachane") ? [yapiEkle("sarachane")] : []),
    yapiEkle("ev"),
  ];
  const parcaEkle = (tez: "demirhane" | "sarachane"): Ekle[] => sabitler.tezgahParcalari[tez].map((ad) => {
    const p = ad as Parca;
    return {
      oge: p, bedel: miktarlar(sabitler.tarifler[p]),
      ekle: () => listeDegis(LISTE_ALANI[tez], [...taslak[LISTE_ALANI[tez]], p]),
    };
  });
  const silici = (alan: ListeAlani) => (i: number) => listeDegis(alan, taslak[alan].filter((_, j) => j !== i));

  const y = gosterilen?.yarin;
  const sofraHata = yarin.hata && !yarin.hata.ag && yarin.hata.kod === "SOFRA" ? yarin.hata : null;
  const digerHata = yarin.hata && !sofraHata && !eskiGunMu(yarin.hata) ? yarin.hata : null;
  const ilkYapi = y?.plan.yapiListe[0];
  const notlar = gosterilen ? uyarilar(gosterilen.sabah, taslak) : [];
  const biten = gosterilen?.sabah.biten ?? [];
  const birlikEksikMetni = gosterilen ? miktarlar(gosterilen.birlikEksik) : "";

  const seritMetni = y ? { odun: y.odun, demir: y.demir, deri: y.deri, yiyecek: y.yiyecek } : null;

  return (
    <main className="plan-sayfa">
      <EkranBasligi metin={t("plan.baslik")} ek={t("plan.ust", { gun: koy.gun, calisan: koy.calisan })} ref={baslik} />
      <div className="duz-satir">
        <button type="button" className="ikincil" onClick={geriTikla}>{t("plan.koye_don")}</button>
      </div>
      {cikisSor && (
        <div className="onay" ref={cikisKutusu} tabIndex={-1} role="group" aria-label={t("plan.cikis_soru")}>
          <p>{t("plan.cikis_soru")}</p>
          <div className="duz-satir">
            <button type="button" className="birincil" aria-disabled={kilit.mesgul}
              onClick={kaydetTikla}>{t("plan.cikis_kaydet")}</button>
            <button type="button" className="ikincil" onClick={geri}>{t("plan.cikis_birak")}</button>
            <button type="button" className="ikincil" onClick={() => setCikisSor(false)}>{t("plan.cikis_kal")}</button>
          </div>
        </div>
      )}
      <Duyuru>
        {(gunDegisti || (hata && !eskiGunMu(hata))) && (
          <div className="hata-kutu" ref={hataKutusu} tabIndex={-1}>
            {gunDegisti && <p className="ret">{t("hatalar.gun_degisti")}</p>}
            {hata && !eskiGunMu(hata) && <p className="ret">{hataMetni(hata, "hatalar.plan_kaydedilemedi")}</p>}
            {hata?.ag && (
              <button type="button" className="birincil" aria-disabled={kilit.mesgul} onClick={kaydetTikla}>{t("plan.kaydet_yeniden")}</button>
            )}
          </div>
        )}
      </Duyuru>
      <Duyuru gizli>
        {degisim && <span key={degisim}>{degisim}</span>}
        {guncelleme > 0 && <span key={`g${guncelleme}`}>{t("erisim.yarin_guncellendi")}</span>}
      </Duyuru>

      <div className="plan-iki">
        <div className="plan-sol">
          <section>
            <h2>{t("plan.isler_baslik")}</h2>
            <ul className="isler">
              <li className="is-satiri">
                <span className="is-ad">{isAdi("tarla")}</span>
                <span className="is-ek">{t("plan.kalan_herkes_tarlada")}</span>
                <span className="sayi">{tarla}</span>
              </li>
              {isler.map((k) => {
                const sinir = sinirOf(k);
                const dolu = sinir !== null && taslak[k] >= sinir;
                return (
                  <li key={k} className="is-satiri">
                    <span className="is-ad">{isAdi(k)}</span>
                    <span className="is-ek">{dolu && sinir !== null ? t("plan.sinir_dolu", { sinir }) : ""}</span>
                    <button type="button" className="kucuk" aria-label={t("erisim.is_azalt", { is: isAdi(k), kisi: taslak[k] })}
                      aria-disabled={taslak[k] === 0} onClick={() => degistir(k, -1)}>−</button>
                    <span className="sayi">{taslak[k]}{sinir !== null && `/${sinir}`}</span>
                    <button type="button" className="kucuk" aria-label={t("erisim.is_artir", { is: isAdi(k), kisi: taslak[k] })}
                      aria-disabled={tarla <= 0 || dolu} onClick={() => degistir(k, 1)}>+</button>
                  </li>
                );
              })}
            </ul>
            <Duyuru>
              {gosterilen && <p className={`tamam ${solukSinif}`}>{t("birlik.sofra_tamam")}</p>}
              {sofraHata && <p className="ret">{hataMetni(sofraHata, "hatalar.plan_kaydedilemedi")}</p>}
            </Duyuru>
          </section>

          <Liste
            baslik={t("plan.yapi_listesi")} liste={taslak.yapiListe} sinir={sabitler.listeSiniri.yapi}
            durumlar={durumlar("yapi")} ilkKilitli={koy.yapiEmek > 0} sil={silici("yapiListe")} ekler={yapiEklemeleri}
          />
          {koy.demirhaneHazir && (
            <Liste
              baslik={t("plan.demirhane_listesi")} liste={taslak.demirhaneListe} sinir={sabitler.listeSiniri.tezgah}
              durumlar={durumlar("demirhane")} ilkKilitli={false} sil={silici("demirhaneListe")} ekler={parcaEkle("demirhane")}
            />
          )}
          {koy.sarachaneHazir && (
            <Liste
              baslik={t("plan.sarachane_listesi")} liste={taslak.sarachaneListe} sinir={sabitler.listeSiniri.tezgah}
              durumlar={durumlar("sarachane")} ilkKilitli={false} sil={silici("sarachaneListe")} ekler={parcaEkle("sarachane")}
            />
          )}
        </div>

        <div className="plan-sag">
          <section className="yarin" aria-busy={yarin.yukleniyor}>
            <div className="liste-baslik">
              <h2 ref={yarinBaslik} tabIndex={-1}>{t("plan.yarin_sabah")}</h2>
              <span className="ek">{t(kirli ? "plan.kayit_kaydedilmedi" : "plan.kayit_kaydedildi")}</span>
            </div>
            <p className="yukleniyor-yer" aria-hidden={!yarin.yukleniyor}>{t("genel.yukleniyor")}</p>
            <Duyuru>{digerHata && <p className="ret">{hataMetni(digerHata, "hatalar.koy_ulasilamadi")}</p>}</Duyuru>
            {digerHata?.ag && (
              <button type="button" className="ikincil" onClick={() => setTekrar((n) => n + 1)}>{t("plan.yarin_yeniden")}</button>
            )}
            {gosterilen && y && (
              <div className={solukSinif}>
                <Karsilastirma
                  aciklama={t("erisim.tablo_yarin")} solBaslik={t("genel.simdi")} sagBaslik={t("genel.yarin")}
                  satirlar={satirlar(koy, y, DEPO_RAF_NUFUS, sabitler.depoSiniri)}
                />
                <ul className="duz">
                  {ilkYapi && y.yapiEmek > 0 && (
                    <li>{t("plan.yapi_emek", { yapi: adi(ilkYapi), emek: y.yapiEmek, toplam: sabitler.yapilar[ilkYapi].emek })}</li>
                  )}
                  {biten.filter((b) => b === "ev" || b === "demirhane" || b === "sarachane")
                    .map((b) => <li key={b}>{t("plan.yarin_yapi_biter", { yapi: adi(b) })}</li>)}
                  {gosterilen.sabah.gelenKisi > 0 && <li>{t("plan.yarin_kisi_gelecek", { sayi: gosterilen.sabah.gelenKisi })}</li>}
                  <li>{birlikEksikMetni === "" ? t("birlik.yarin_kurulabilir") : t("birlik.yarin_eksik", { eksikler: birlikEksikMetni })}</li>
                </ul>
                {notlar.length > 0 && (
                  <div>
                    <h3>{t("uyarilar.baslik")}</h3>
                    <ul className="duz">{notlar.map((n) => <li key={n}>{n}</li>)}</ul>
                    <p className="ek">{t("uyarilar.engel_degil")}</p>
                  </div>
                )}
              </div>
            )}
            <button type="button" className="birincil genis" aria-disabled={kilit.mesgul} onClick={kaydetTikla}>
              {kilit.mesgul ? t("genel.kaydediliyor") : t("plan.kaydet")}
            </button>
          </section>
        </div>
      </div>

      <div className="serit">
        {seritMetni ? (
          <button type="button" className={`serit-metin ${solukSinif}`} aria-label={t("erisim.serit", seritMetni)} onClick={tabloyaGit}>
            {t("plan.serit", seritMetni)}
          </button>
        ) : sofraHata ? <span className="serit-metin">{t("plan.serit_sofra")}</span> : <span className="serit-metin">{yarin.yukleniyor ? t("genel.yukleniyor") : ""}</span>}
        <button type="button" className="birincil" aria-disabled={kilit.mesgul} onClick={kaydetTikla}>
          {kilit.mesgul ? t("genel.kaydediliyor") : t("plan.kaydet")}
        </button>
      </div>
    </main>
  );
}
