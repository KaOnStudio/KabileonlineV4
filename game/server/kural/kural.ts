// Kural çekirdeği: saf işlevler. Saat, veritabanı, çatı ve rastgelelik yok; girdi nesnesi değişmez.
import {
  BASLANGIC, BIRLIK, DEPO_SINIRI, EV_YERI, GELEN_KISI, IS_SINIRI, KISI_BASINA_YIYECEK,
  LISTE_SINIRI, TARIFLER, TEZGAH_PARCALARI, URUN, YAPILAR,
} from "./sayilar.ts";

export type Depo = { odun: number; demir: number; deri: number; yiyecek: number };
export type Parca = "kilic" | "zirh" | "ayakkabi";
export type Yapi = "demirhane" | "sarachane" | "ev";
export type Plan = {
  yapi: number; demirhane: number; sarachane: number; orman: number; ocak: number; agil: number;
  yapiListe: Yapi[]; demirhaneListe: Parca[]; sarachaneListe: Parca[];
};
export type Koy = Depo & {
  gun: number; calisan: number; asker: number; yer: number;
  kilic: number; zirh: number; ayakkabi: number;
  demirhaneHazir: boolean; sarachaneHazir: boolean;
  yapiEmek: number; // ilk yapıya o ana dek verilen emek; 0 = başlamamış
  plan: Plan;
};
export type IsAdi = "yapi" | "demirhane" | "sarachane";
// Malzemesi yetmediği için başlayamayan ilk öge; yalnızca o işte boşta kişi varsa yazılır.
export type Bekleyen = { is: IsAdi; oge: string; eksik: Partial<Depo> };
// Sabah hesabı: once - giden + gelen - sigmayan = sonra
// bosta: o işe yazılıp gerçekte tarlaya giden kişi sayısı.
export type Sabah = {
  gun: number; once: Depo; giden: Depo; gelen: Depo; sigmayan: Depo; sonra: Depo;
  biten: string[]; gelenKisi: number; bosta: Record<IsAdi, number>; bekleyen: Bekleyen[];
};
export type Secim = Record<"tarla" | "yapi" | "demirhane" | "sarachane" | "orman" | "ocak" | "agil", number>;

export const RET_KODLARI = [
  "ESKI_GUN", "GECERSIZ", "IS_SINIRI", "KISI_FAZLA", "LISTE_SINIRI", "TEZGAH_YOK",
  "YAPI_TEKRAR", "BASLAMIS_YAPI", "BIRLIK_EKSIK", "SECIM_HATALI", "BIRLIK_YOK", "SOFRA",
] as const;
export type RetKodu = (typeof RET_KODLARI)[number];
export type Ret = { tamam: false; kod: RetKodu; sayilar: Record<string, number> };
export type Sonuc<T> = ({ tamam: true } & T) | Ret;

const MALZEME = ["odun", "demir", "deri", "yiyecek"] as const;
const ISLER = ["yapi", "demirhane", "sarachane", "orman", "ocak", "agil"] as const;
const PLAN_ANAHTARLARI = [...ISLER, "yapiListe", "demirhaneListe", "sarachaneListe"];

const ret = (kod: RetKodu, sayilar: Record<string, number> = {}): Ret => ({ tamam: false, kod, sayilar });
const duzNesne = (x: unknown): x is Record<string, unknown> => typeof x === "object" && x !== null && !Array.isArray(x);
const tamSayi = (x: unknown): x is number => typeof x === "number" && Number.isInteger(x) && x >= 0;
const topla = (k: Plan | Record<string, number>) => ISLER.reduce((t, i) => t + (k as Record<string, number>)[i], 0);
const sifirDepo = (): Depo => ({ odun: 0, demir: 0, deri: 0, yiyecek: 0 });
const depoOf = (k: Depo): Depo => ({ odun: k.odun, demir: k.demir, deri: k.deri, yiyecek: k.yiyecek });
const tarlaOf = (calisan: number, plan: Plan) => calisan - topla(plan);

const bosPlan = (): Plan => ({
  yapi: 0, demirhane: 0, sarachane: 0, orman: 0, ocak: 0, agil: 0,
  yapiListe: [], demirhaneListe: [], sarachaneListe: [],
});

export function yeniKoy(): Koy {
  return {
    gun: 1, ...BASLANGIC, kilic: 0, zirh: 0, ayakkabi: 0,
    demirhaneHazir: false, sarachaneHazir: false, yapiEmek: 0, plan: bosPlan(),
  };
}

// İsteğin gün numarası: sayı değilse GECERSIZ, köyün gününden farklıysa ESKI_GUN.
function gunDenetle(koy: Koy, gun: unknown): Ret | null {
  if (!tamSayi(gun)) return ret("GECERSIZ");
  return gun !== koy.gun ? ret("ESKI_GUN", { koyGunu: koy.gun }) : null;
}

function sofraDenetle(calisan: number, asker: number, plan: Plan): Ret | null {
  const yiyen = (calisan + asker) * KISI_BASINA_YIYECEK;
  const tarlaVerdigi = URUN.tarla * tarlaOf(calisan, plan);
  return tarlaVerdigi < yiyen ? ret("SOFRA", { yiyen, tarlaVerdigi }) : null;
}

// Dış girdiden plan kopyası; biçim yanlışsa null.
function planOku(g: unknown): Plan | null {
  if (!duzNesne(g) || Object.keys(g).length !== PLAN_ANAHTARLARI.length) return null;
  if (!PLAN_ANAHTARLARI.every((k) => Object.hasOwn(g, k)) || !ISLER.every((k) => tamSayi(g[k]))) return null;
  const liste = (x: unknown, izinli: readonly string[]) =>
    Array.isArray(x) && x.every((e) => typeof e === "string" && izinli.includes(e));
  if (!liste(g.yapiListe, Object.keys(YAPILAR))) return null;
  if (!liste(g.demirhaneListe, TEZGAH_PARCALARI.demirhane)) return null;
  if (!liste(g.sarachaneListe, TEZGAH_PARCALARI.sarachane)) return null;
  return {
    yapi: g.yapi as number, demirhane: g.demirhane as number, sarachane: g.sarachane as number,
    orman: g.orman as number, ocak: g.ocak as number, agil: g.agil as number,
    yapiListe: [...(g.yapiListe as Yapi[])],
    demirhaneListe: [...(g.demirhaneListe as Parca[])],
    sarachaneListe: [...(g.sarachaneListe as Parca[])],
  };
}

// Plan denetimi: ESKI_GUN, GECERSIZ, IS_SINIRI, KISI_FAZLA, LISTE_SINIRI, TEZGAH_YOK, YAPI_TEKRAR, BASLAMIS_YAPI, SOFRA.
export function planDenetle(koy: Koy, gun: unknown, girdi: unknown): Sonuc<{ plan: Plan; tarla: number }> {
  const eski = gunDenetle(koy, gun);
  if (eski) return eski;
  const p = planOku(girdi);
  if (!p) return ret("GECERSIZ");
  if (p.yapi > IS_SINIRI.yapi || p.demirhane > IS_SINIRI.demirhane || p.sarachane > IS_SINIRI.sarachane) return ret("IS_SINIRI");
  if (topla(p) > koy.calisan) return ret("KISI_FAZLA", { toplam: topla(p), calisan: koy.calisan });
  if (p.yapiListe.length > LISTE_SINIRI.yapi || p.demirhaneListe.length > LISTE_SINIRI.tezgah || p.sarachaneListe.length > LISTE_SINIRI.tezgah) {
    return ret("LISTE_SINIRI");
  }
  if ((!koy.demirhaneHazir && (p.demirhane > 0 || p.demirhaneListe.length > 0)) ||
      (!koy.sarachaneHazir && (p.sarachane > 0 || p.sarachaneListe.length > 0))) return ret("TEZGAH_YOK");
  const say = (y: Yapi) => p.yapiListe.filter((e) => e === y).length;
  if ((koy.demirhaneHazir && say("demirhane") > 0) || (koy.sarachaneHazir && say("sarachane") > 0) ||
      say("demirhane") > 1 || say("sarachane") > 1) return ret("YAPI_TEKRAR");
  if (koy.yapiEmek > 0 && p.yapiListe[0] !== koy.plan.yapiListe[0]) return ret("BASLAMIS_YAPI");
  const sofra = sofraDenetle(koy.calisan, koy.asker, p);
  if (sofra) return sofra;
  return { tamam: true, plan: p, tarla: tarlaOf(koy.calisan, p) };
}

export function planKaydet(koy: Koy, gun: unknown, girdi: unknown): Sonuc<{ koy: Koy }> {
  const r = planDenetle(koy, gun, girdi);
  return r.tamam ? { tamam: true, koy: { ...koy, plan: r.plan } } : r;
}

// Sabah hesabı (tek işlev): köyün kayıtlı planıyla bir gün dönümü.
function sabahHesapla(koy: Koy): { koy: Koy; sabah: Sabah } {
  const p = koy.plan;
  const once = depoOf(koy);
  const d = depoOf(koy);
  const giden = sifirDepo();
  const gelen = sifirDepo();
  const sigmayan = sifirDepo();
  const biten: string[] = [];
  const yapiListe = [...p.yapiListe];
  const demirhaneListe = [...p.demirhaneListe];
  const sarachaneListe = [...p.sarachaneListe];
  const bosta: Record<IsAdi, number> = { yapi: 0, demirhane: 0, sarachane: 0 };
  const bekleyen: Bekleyen[] = [];
  const raf = { kilic: koy.kilic, zirh: koy.zirh, ayakkabi: koy.ayakkabi };
  let { yer, yapiEmek, demirhaneHazir, sarachaneHazir } = koy;
  let tarla = tarlaOf(koy.calisan, p); // T: gerçekten tarlada çalışanlar

  const harca = (m: Depo | Partial<Depo>) => {
    for (const k of MALZEME) { const n = m[k] ?? 0; d[k] -= n; giden[k] += n; }
  };

  // 1-4. Yapı: yalnızca ilk yapı.
  const ilk = yapiListe[0];
  if (ilk === undefined || p.yapi === 0 || (yapiEmek === 0 && d.odun < YAPILAR[ilk].odun)) {
    tarla += p.yapi;
    bosta.yapi = p.yapi;
    if (ilk !== undefined && p.yapi > 0) bekleyen.push({ is: "yapi", oge: ilk, eksik: { odun: YAPILAR[ilk].odun - d.odun } });
  } else {
    if (yapiEmek === 0) harca({ odun: YAPILAR[ilk].odun });
    const katki = Math.min(p.yapi, YAPILAR[ilk].emek - yapiEmek);
    yapiEmek += katki;
    tarla += p.yapi - katki;
    bosta.yapi = p.yapi - katki;
    if (yapiEmek >= YAPILAR[ilk].emek) {
      yapiListe.shift();
      yapiEmek = 0;
      biten.push(ilk);
      if (ilk === "ev") yer += EV_YERI;
      else if (ilk === "demirhane") demirhaneHazir = true;
      else sarachaneHazir = true;
    }
  }

  // 5-6. Tezgâhlar: sıra demirhane, saraçhane; malzemesi yetmeyen ilk parçada durur.
  const tezgah = (ad: "demirhane" | "sarachane", usta: number, liste: Parca[]) => {
    let kalan = usta;
    while (kalan > 0 && liste.length > 0) {
      const parca = liste[0];
      const tarif: Partial<Depo> = TARIFLER[parca];
      if (MALZEME.some((k) => d[k] < (tarif[k] ?? 0))) {
        const eksik: Partial<Depo> = {};
        for (const k of MALZEME) if (d[k] < (tarif[k] ?? 0)) eksik[k] = (tarif[k] ?? 0) - d[k];
        bekleyen.push({ is: ad, oge: parca, eksik });
        break;
      }
      harca(tarif);
      raf[parca] += 1;
      liste.shift();
      biten.push(parca);
      kalan -= 1;
    }
    tarla += kalan;
    bosta[ad] = kalan;
  };
  tezgah("demirhane", p.demirhane, demirhaneListe);
  tezgah("sarachane", p.sarachane, sarachaneListe);

  // 7. Toplama
  gelen.odun = URUN.orman * p.orman;
  gelen.demir = URUN.ocak * p.ocak;
  gelen.deri = URUN.agil * p.agil;
  gelen.yiyecek = URUN.tarla * tarla;
  // 8. Sofra, sonra depo sınırı
  giden.yiyecek += (koy.calisan + koy.asker) * KISI_BASINA_YIYECEK;
  const sonra = sifirDepo();
  for (const k of MALZEME) {
    const ham = once[k] - giden[k] + gelen[k];
    sigmayan[k] = Math.max(0, ham - DEPO_SINIRI);
    sonra[k] = ham - sigmayan[k];
  }
  // 9. Nüfus
  const gelenKisi = koy.calisan + koy.asker < yer ? GELEN_KISI : 0;

  const yeni: Koy = {
    ...koy, ...sonra, ...raf, gun: koy.gun + 1, yer, yapiEmek, demirhaneHazir, sarachaneHazir,
    calisan: koy.calisan + gelenKisi,
    plan: { ...p, yapiListe, demirhaneListe, sarachaneListe },
  };
  return { koy: yeni, sabah: { gun: koy.gun, once, giden, gelen, sigmayan, sonra, biten, gelenKisi, bosta, bekleyen } };
}

// "Günü çevir": kayıtlı planla bir gün dönümü.
export function gunDonumu(koy: Koy, gun: unknown): Sonuc<{ koy: Koy; sabah: Sabah }> {
  return gunDenetle(koy, gun) ?? { tamam: true, ...sabahHesapla(koy) };
}

// "Yarını gör": planı plan kaydıyla aynı denetimden geçirir, kopyada gün dönümünü çalıştırır; kaydetmez.
export function yariniGor(koy: Koy, gun: unknown, girdi: unknown): Sonuc<{ yarin: Koy; sabah: Sabah }> {
  const r = planDenetle(koy, gun, girdi);
  if (!r.tamam) return r;
  const { koy: yarin, sabah } = sabahHesapla({ ...koy, plan: r.plan });
  return { tamam: true, yarin, sabah };
}

// Bir birlik için köyde eksik olan teçhizat ve yiyecek (boşsa kurulabilir).
export function birlikEksik(koy: Koy): Record<string, number> {
  const eksik: Record<string, number> = {};
  for (const k of ["kilic", "zirh", "ayakkabi", "yiyecek"] as const) {
    if (koy[k] < BIRLIK[k]) eksik[k] = BIRLIK[k] - koy[k];
  }
  return eksik;
}

// Tarlada çalışan kişi sayısı: çalışan - altı işin toplamı.
export const koyTarlasi = (koy: Koy): number => tarlaOf(koy.calisan, koy.plan);

// Birlik kur: ESKI_GUN, GECERSIZ, BIRLIK_EKSIK, SECIM_HATALI, SOFRA. Seçim iş başına kişi sayısıdır (tarla dahil).
export function birlikKur(koy: Koy, gun: unknown, girdi: unknown): Sonuc<{ koy: Koy }> {
  const eski = gunDenetle(koy, gun);
  if (eski) return eski;
  const anahtarlar = ["tarla", ...ISLER];
  if (!duzNesne(girdi) || !Object.keys(girdi).every((k) => anahtarlar.includes(k)) ||
      !Object.values(girdi).every(tamSayi)) return ret("GECERSIZ");
  const sec = Object.fromEntries(anahtarlar.map((k) => [k, (girdi[k] as number | undefined) ?? 0])) as Secim;

  const eksik = birlikEksik(koy);
  if (Object.keys(eksik).length > 0) return ret("BIRLIK_EKSIK", eksik);

  const tarla = tarlaOf(koy.calisan, koy.plan);
  const toplamSecim = topla(sec) + sec.tarla;
  if (toplamSecim !== BIRLIK.kisi || sec.tarla > tarla || ISLER.some((k) => sec[k] > koy.plan[k])) {
    return ret("SECIM_HATALI", { secilen: toplamSecim });
  }

  const plan: Plan = { ...koy.plan };
  for (const k of ISLER) plan[k] -= sec[k];
  const yeni: Koy = {
    ...koy, plan,
    calisan: koy.calisan - BIRLIK.kisi, asker: koy.asker + BIRLIK.kisi,
    kilic: koy.kilic - BIRLIK.kilic, zirh: koy.zirh - BIRLIK.zirh, ayakkabi: koy.ayakkabi - BIRLIK.ayakkabi,
    yiyecek: koy.yiyecek - BIRLIK.yiyecek,
  };
  const sofra = sofraDenetle(yeni.calisan, yeni.asker, plan);
  return sofra ?? { tamam: true, koy: yeni };
}

// Birlik dağıt: teçhizat döner, yiyecek dönmez; üç kişi çalışana eklenir (planda değil, tarlaya düşer). Sofra bakılmaz.
export function birlikDagit(koy: Koy, gun: unknown): Sonuc<{ koy: Koy }> {
  const eski = gunDenetle(koy, gun);
  if (eski) return eski;
  if (koy.asker < BIRLIK.kisi) return ret("BIRLIK_YOK", { asker: koy.asker });
  return {
    tamam: true,
    koy: {
      ...koy, asker: koy.asker - BIRLIK.kisi, calisan: koy.calisan + BIRLIK.kisi,
      kilic: koy.kilic + BIRLIK.kilic, zirh: koy.zirh + BIRLIK.zirh, ayakkabi: koy.ayakkabi + BIRLIK.ayakkabi,
    },
  };
}
