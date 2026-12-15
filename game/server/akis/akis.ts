// Akan zaman çekirdeği (docs/akan-zaman.md). Saf: saat, veritabanı, DOM ve rastgelelik yok; sayılar `kural` parametresinden gelir.
// Stok, emek ve ilerleme tam sayı paydır (1 kaynak = kural.G pay). Kural 1 oyun saniyelik adımla çalışır, hızı bilmez.
// İstemci de aynı işlevi içe aktarıp saniyede bir tahmin gösterebilir; sonucu sunucu belirler.
import type { Depo, Parca } from "../kural/kural.ts";
import type { AkisKurali } from "./sayilar.ts";

export type Irk = "dugumlu" | "yamali";
export type AkisYapi = "demirhane" | "sarachane" | "ev" | "depo" | "ambar";
export type Kaynak = keyof Depo;
export type AkisPlan = {
  yapi: number; demirhane: number; sarachane: number; orman: number; ocak: number; agil: number;
  yapiListe: AkisYapi[]; demirhaneListe: Parca[]; sarachaneListe: Parca[];
};
// Kaynaklar (odun, demir, deri, yiyecek) pay cinsindendir; ekranda pay / G'nin tam kısmı görünür.
export type AkisKoy = Depo & {
  irk: Irk; adim: number; // adim: bitmiş oyun saniyesi sayısı
  calisan: number; asker: number; yer: number; sayac: number; // sayac: gelen kişi için biriken adım
  kilic: number; zirh: number; ayakkabi: number;
  demirhaneHazir: boolean; sarachaneHazir: boolean;
  yapiEmek: number; demirhaneEmek: number; sarachaneEmek: number; // pay; 0 = başlamamış
  depoSeviye: number; ambarSeviye: number;
  duruyor: Record<Kaynak, boolean>; // son adımda kapasiteye indirilen miktar var mı
  plan: AkisPlan;
};
export type Olay = { adim: number; tur: "bitti" | "doldu" | "geldi"; ad: string };
export type KaynakDurumu = { pay: number; ekran: number; kapasite: number; kapasitePay: number; dolu: boolean; duruyor: boolean };

export const RET_KODLARI = [
  "GECERSIZ", "IS_SINIRI", "KISI_FAZLA", "LISTE_SINIRI", "TEZGAH_YOK", "YAPI_TEKRAR",
  "SEVIYE_SON", "BASLAMIS_YAPI", "BIRLIK_EKSIK", "SECIM_HATALI", "BIRLIK_YOK", "SOFRA",
] as const;
export type RetKodu = (typeof RET_KODLARI)[number];
export type AkisRet = { tamam: false; kod: RetKodu; sayilar: Record<string, number> };
export type AkisSonuc<T> = ({ tamam: true } & T) | AkisRet;

const KAYNAKLAR = ["odun", "demir", "deri", "yiyecek"] as const;
const ISLER = ["yapi", "demirhane", "sarachane", "orman", "ocak", "agil"] as const;
const PLAN_ANAHTARLARI = [...ISLER, "yapiListe", "demirhaneListe", "sarachaneListe"];
const SEVIYELI = ["depo", "ambar"];

const ret = (kod: RetKodu, sayilar: Record<string, number> = {}): AkisRet => ({ tamam: false, kod, sayilar });
const duzNesne = (x: unknown): x is Record<string, unknown> => typeof x === "object" && x !== null && !Array.isArray(x);
const tamSayi = (x: unknown): x is number => typeof x === "number" && Number.isInteger(x) && x >= 0;
const topla = (p: AkisPlan | Record<string, number>) => ISLER.reduce((t, i) => t + (p as Record<string, number>)[i], 0);

export const koyTarlasi = (k: AkisKoy): number => k.calisan - topla(k.plan);

export function yeniAkisKoy(irk: Irk, adim: number, c: AkisKurali): AkisKoy {
  const b = c.baslangic;
  return {
    irk, adim, calisan: b.calisan, asker: b.asker, yer: b.yer, sayac: 0,
    odun: b.odun * c.G, demir: b.demir * c.G, deri: b.deri * c.G, yiyecek: b.yiyecek * c.G,
    kilic: 0, zirh: 0, ayakkabi: 0, demirhaneHazir: false, sarachaneHazir: false,
    yapiEmek: 0, demirhaneEmek: 0, sarachaneEmek: 0, depoSeviye: 1, ambarSeviye: 1,
    duruyor: { odun: false, demir: false, deri: false, yiyecek: false },
    plan: {
      yapi: 0, demirhane: 0, sarachane: 0, orman: 0, ocak: 0, agil: 0,
      yapiListe: [], demirhaneListe: [], sarachaneListe: [],
    },
  };
}

// Kaynağın kapasitesi, pay cinsinden (seviye tablosu x halk çarpanı).
function kapasitePay(k: AkisKoy, c: AkisKurali, m: Kaynak): number {
  const seviye = m === "yiyecek" ? k.ambarSeviye : k.depoSeviye;
  const { pay, payda } = c.irklar[k.irk].kapasiteCarpani;
  return Math.floor((c.seviyeler[seviye - 1].kapasite * c.G * pay) / payda);
}

export function kaynakDurumu(k: AkisKoy, c: AkisKurali): Record<Kaynak, KaynakDurumu> {
  const d = {} as Record<Kaynak, KaynakDurumu>;
  for (const m of KAYNAKLAR) {
    const kp = kapasitePay(k, c, m);
    d[m] = { pay: k[m], ekran: Math.floor(k[m] / c.G), kapasite: Math.floor(kp / c.G), kapasitePay: kp, dolu: k[m] >= kp, duruyor: k.duruyor[m] };
  }
  return d;
}

export type Bedel = { malzeme: Partial<Depo>; emek: number }; // malzeme kaynak, emek emek birimi (pay değil)

// Sıradaki büyütmenin bedeli; seviye sonundaysa null. İstemci etiketi için dışa açıktır (formül tek yerde).
export function yapiBedeli(k: AkisKoy, c: AkisKurali, ad: AkisYapi): Bedel | null {
  if (ad === "depo" || ad === "ambar") {
    const s = c.seviyeler[ad === "depo" ? k.depoSeviye : k.ambarSeviye];
    return s ? { malzeme: { odun: s.odun, demir: s.demir }, emek: s.emek } : null;
  }
  return { malzeme: { odun: c.yapilar[ad].odun }, emek: c.yapilar[ad].emek };
}

// Tek adım, sırayla (belge: "Bir adım, sırayla"). k çalışma kopyasıdır ve yerinde değişir.
function adimYap(k: AkisKoy, c: AkisKurali, olay: Olay[] | null): void {
  const G = c.G;
  const p = k.plan;
  const adim = k.adim + 1;
  const yaz = (tur: Olay["tur"], ad: string) => { olay?.push({ adim, tur, ad }); };
  const yeter = (m: Partial<Depo>) => KAYNAKLAR.every((x) => k[x] >= (m[x] ?? 0) * G);

  // Ortak iş kuralı (yapı ve tezgâhlar): başlamamışsa kişi ve malzeme yeterse malzeme düşer, sonra e kadar emek eklenir.
  // Dönüş: işe yazılıp işlemeyen (boşta) kişi sayısı.
  const isYurut = (kisi: number, ilk: string | undefined, emek: "yapiEmek" | "demirhaneEmek" | "sarachaneEmek",
    bedel: Bedel | null | undefined, bitir: () => void): number => {
    if (ilk === undefined || !bedel) return kisi;
    if (k[emek] === 0) {
      if (kisi < 1 || !yeter(bedel.malzeme)) return kisi;
      for (const x of KAYNAKLAR) k[x] -= (bedel.malzeme[x] ?? 0) * G;
    }
    const e = Math.min(kisi, bedel.emek * G - k[emek]);
    k[emek] += e;
    if (k[emek] >= bedel.emek * G) { k[emek] = 0; bitir(); }
    return kisi - e;
  };

  // 1. T: tarlada çalışanlar
  let T = k.calisan - topla(p);

  // 2. Yapı
  const ilkYapi = p.yapiListe[0];
  T += isYurut(p.yapi, ilkYapi, "yapiEmek", ilkYapi && yapiBedeli(k, c, ilkYapi), () => {
    p.yapiListe.shift();
    yaz("bitti", ilkYapi as string);
    if (ilkYapi === "ev") k.yer += c.evYeri;
    else if (ilkYapi === "demirhane") k.demirhaneHazir = true;
    else if (ilkYapi === "sarachane") k.sarachaneHazir = true;
    else if (ilkYapi === "depo") k.depoSeviye += 1;
    else if (ilkYapi === "ambar") k.ambarSeviye += 1;
  });

  // 3-4. Demirhane, saraçhane
  for (const ad of ["demirhane", "sarachane"] as const) {
    const liste = ad === "demirhane" ? p.demirhaneListe : p.sarachaneListe;
    const parca = liste[0];
    const tarif: Partial<Depo> | undefined = parca && c.tarifler[parca];
    T += isYurut(p[ad], parca, ad === "demirhane" ? "demirhaneEmek" : "sarachaneEmek",
      tarif && { malzeme: tarif, emek: c.parcaEmek }, () => {
        liste.shift();
        k[parca as Parca] += 1;
        yaz("bitti", parca as string);
      });
  }

  // 5. Toplama ve sofra, sonra kapasiteye indirme
  const urun: Depo = { odun: c.urun.orman * p.orman, demir: c.urun.ocak * p.ocak, deri: c.urun.agil * p.agil, yiyecek: c.irklar[k.irk].tarla * T };
  const tuketim = (k.calisan + k.asker) * c.kisiBasinaYiyecek;
  for (const m of KAYNAKLAR) {
    const once = k[m];
    const ham = once + urun[m] - (m === "yiyecek" ? tuketim : 0);
    const kap = kapasitePay(k, c, m);
    k[m] = Math.min(ham, kap);
    k.duruyor[m] = ham > kap;
    if (once < kap && k[m] === kap) yaz("doldu", m);
  }

  // 6. Nüfus: yer varken sayaç artar; G'ye varınca bir kişi gelir
  if (k.calisan + k.asker < k.yer) {
    k.sayac += c.gelenKisi;
    if (k.sayac >= G) { k.sayac = 0; k.calisan += 1; yaz("geldi", "kisi"); }
  }
  k.adim = adim;
}

function calistir(durum: AkisKoy, hedefAdim: number, c: AkisKurali, olay: Olay[] | null): AkisKoy {
  if (!Number.isInteger(hedefAdim)) throw new RangeError("hedef adım tam sayı olmalı");
  const k = structuredClone(durum); // girdi değişmez
  while (k.adim < hedefAdim) adimYap(k, c, olay);
  return k;
}

// durum + hedef adım -> yeni durum. Hedef geride kalıyorsa durum olduğu gibi döner.
export const ilerlet = (durum: AkisKoy, hedefAdim: number, kural: AkisKurali): AkisKoy => calistir(durum, hedefAdim, kural, null);

// Aynısı; ek olarak ara adımlarda olanları (biten iş, dolan depo, gelen kişi) sırayla döner.
export function ilerletOlayli(durum: AkisKoy, hedefAdim: number, kural: AkisKurali): { durum: AkisKoy; olaylar: Olay[] } {
  const olaylar: Olay[] = [];
  return { durum: calistir(durum, hedefAdim, kural, olaylar), olaylar };
}

// ---- Plan ve birlik: eski kuralla aynı denetimler, gün numarası yok ----

function sofraDenetle(calisan: number, asker: number, p: AkisPlan, irk: Irk, c: AkisKurali): AkisRet | null {
  const yiyen = (calisan + asker) * c.kisiBasinaYiyecek;
  const tarlaVerdigi = c.irklar[irk].tarla * (calisan - topla(p));
  return tarlaVerdigi < yiyen ? ret("SOFRA", { yiyen, tarlaVerdigi }) : null;
}

// Dış girdiden plan kopyası; biçim yanlışsa null.
function planOku(g: unknown, c: AkisKurali): AkisPlan | null {
  if (!duzNesne(g) || Object.keys(g).length !== PLAN_ANAHTARLARI.length) return null;
  if (!PLAN_ANAHTARLARI.every((k) => Object.hasOwn(g, k)) || !ISLER.every((k) => tamSayi(g[k]))) return null;
  const liste = (x: unknown, izinli: readonly string[]) =>
    Array.isArray(x) && x.every((e) => typeof e === "string" && izinli.includes(e));
  if (!liste(g.yapiListe, [...Object.keys(c.yapilar), ...SEVIYELI])) return null;
  if (!liste(g.demirhaneListe, c.tezgahParcalari.demirhane)) return null;
  if (!liste(g.sarachaneListe, c.tezgahParcalari.sarachane)) return null;
  return {
    yapi: g.yapi as number, demirhane: g.demirhane as number, sarachane: g.sarachane as number,
    orman: g.orman as number, ocak: g.ocak as number, agil: g.agil as number,
    yapiListe: [...(g.yapiListe as AkisYapi[])],
    demirhaneListe: [...(g.demirhaneListe as Parca[])],
    sarachaneListe: [...(g.sarachaneListe as Parca[])],
  };
}

// Denetim sırası: GECERSIZ, IS_SINIRI, KISI_FAZLA, LISTE_SINIRI, TEZGAH_YOK, YAPI_TEKRAR, SEVIYE_SON, BASLAMIS_YAPI, SOFRA.
export function planDenetle(koy: AkisKoy, girdi: unknown, c: AkisKurali): AkisSonuc<{ plan: AkisPlan; tarla: number }> {
  const p = planOku(girdi, c);
  if (!p) return ret("GECERSIZ");
  if (p.yapi > c.isSiniri.yapi || p.demirhane > c.isSiniri.demirhane || p.sarachane > c.isSiniri.sarachane) return ret("IS_SINIRI");
  if (topla(p) > koy.calisan) return ret("KISI_FAZLA", { toplam: topla(p), calisan: koy.calisan });
  if (p.yapiListe.length > c.listeSiniri.yapi || p.demirhaneListe.length > c.listeSiniri.tezgah || p.sarachaneListe.length > c.listeSiniri.tezgah) {
    return ret("LISTE_SINIRI");
  }
  if ((!koy.demirhaneHazir && (p.demirhane > 0 || p.demirhaneListe.length > 0)) ||
      (!koy.sarachaneHazir && (p.sarachane > 0 || p.sarachaneListe.length > 0))) return ret("TEZGAH_YOK");
  const say = (y: AkisYapi) => p.yapiListe.filter((e) => e === y).length;
  if ((koy.demirhaneHazir && say("demirhane") > 0) || (koy.sarachaneHazir && say("sarachane") > 0) ||
      say("demirhane") > 1 || say("sarachane") > 1 || say("depo") > 1 || say("ambar") > 1) return ret("YAPI_TEKRAR");
  const son = c.seviyeler.length;
  if ((say("depo") > 0 && koy.depoSeviye >= son) || (say("ambar") > 0 && koy.ambarSeviye >= son)) return ret("SEVIYE_SON");
  if ((koy.yapiEmek > 0 && p.yapiListe[0] !== koy.plan.yapiListe[0]) ||
      (koy.demirhaneEmek > 0 && p.demirhaneListe[0] !== koy.plan.demirhaneListe[0]) ||
      (koy.sarachaneEmek > 0 && p.sarachaneListe[0] !== koy.plan.sarachaneListe[0])) return ret("BASLAMIS_YAPI");
  const sofra = sofraDenetle(koy.calisan, koy.asker, p, koy.irk, c);
  if (sofra) return sofra;
  return { tamam: true, plan: p, tarla: koy.calisan - topla(p) };
}

export function planKaydet(koy: AkisKoy, girdi: unknown, c: AkisKurali): AkisSonuc<{ koy: AkisKoy }> {
  const r = planDenetle(koy, girdi, c);
  return r.tamam ? { tamam: true, koy: { ...koy, plan: r.plan } } : r;
}

// "Depo büyüt" / "Ambar büyüt": yapı listesinin sonuna yazar; denetim planla aynıdır (SEVIYE_SON, YAPI_TEKRAR, LISTE_SINIRI...).
export function yapiEkle(koy: AkisKoy, yapi: unknown, c: AkisKurali): AkisSonuc<{ koy: AkisKoy }> {
  if (typeof yapi !== "string" || ![...Object.keys(c.yapilar), ...SEVIYELI].includes(yapi)) return ret("GECERSIZ");
  return planKaydet(koy, { ...koy.plan, yapiListe: [...koy.plan.yapiListe, yapi] }, c);
}

// Bir birlik için eksikler, kaynak biriminde (boşsa kurulabilir). Yiyecek pay ile denetlenir.
export function birlikEksik(koy: AkisKoy, c: AkisKurali): Record<string, number> {
  const eksik: Record<string, number> = {};
  for (const m of ["kilic", "zirh", "ayakkabi"] as const) if (koy[m] < c.birlik[m]) eksik[m] = c.birlik[m] - koy[m];
  const gerek = c.birlik.yiyecek * c.G;
  if (koy.yiyecek < gerek) eksik.yiyecek = Math.ceil((gerek - koy.yiyecek) / c.G);
  return eksik;
}

// Birlik kur: GECERSIZ, BIRLIK_EKSIK, SECIM_HATALI, SOFRA. Seçim iş başına kişi sayısıdır (tarla dahil).
export function birlikKur(koy: AkisKoy, girdi: unknown, c: AkisKurali): AkisSonuc<{ koy: AkisKoy }> {
  const anahtarlar = ["tarla", ...ISLER];
  if (!duzNesne(girdi) || !Object.keys(girdi).every((k) => anahtarlar.includes(k)) ||
      !Object.values(girdi).every(tamSayi)) return ret("GECERSIZ");
  const sec = Object.fromEntries(anahtarlar.map((k) => [k, (girdi[k] as number | undefined) ?? 0])) as Record<string, number>;
  const eksik = birlikEksik(koy, c);
  if (Object.keys(eksik).length > 0) return ret("BIRLIK_EKSIK", eksik);
  const toplamSecim = topla(sec) + (sec.tarla ?? 0);
  if (toplamSecim !== c.birlik.kisi || (sec.tarla ?? 0) > koyTarlasi(koy) ||
      ISLER.some((k) => (sec[k] ?? 0) > koy.plan[k])) return ret("SECIM_HATALI", { secilen: toplamSecim });
  const plan: AkisPlan = { ...koy.plan };
  for (const k of ISLER) plan[k] -= sec[k] ?? 0;
  const yeni: AkisKoy = {
    ...koy, plan,
    calisan: koy.calisan - c.birlik.kisi, asker: koy.asker + c.birlik.kisi,
    kilic: koy.kilic - c.birlik.kilic, zirh: koy.zirh - c.birlik.zirh, ayakkabi: koy.ayakkabi - c.birlik.ayakkabi,
    yiyecek: koy.yiyecek - c.birlik.yiyecek * c.G,
  };
  return sofraDenetle(yeni.calisan, yeni.asker, plan, yeni.irk, c) ?? { tamam: true, koy: yeni };
}

// Birlik dağıt: teçhizat döner, yiyecek dönmez; kişiler çalışana eklenir (tarlaya düşer). Sofra bakılmaz.
export function birlikDagit(koy: AkisKoy, c: AkisKurali): AkisSonuc<{ koy: AkisKoy }> {
  if (koy.asker < c.birlik.kisi) return ret("BIRLIK_YOK", { asker: koy.asker });
  return {
    tamam: true,
    koy: {
      ...koy, asker: koy.asker - c.birlik.kisi, calisan: koy.calisan + c.birlik.kisi,
      kilic: koy.kilic + c.birlik.kilic, zirh: koy.zirh + c.birlik.zirh, ayakkabi: koy.ayakkabi + c.birlik.ayakkabi,
    },
  };
}
