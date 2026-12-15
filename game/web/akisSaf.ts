// Saniyelik tahmin: kural yeniden yazılmaz; sunucunun saf `ilerlet` ve `kaynakDurumu` işlevleri ile saat hesabı kullanılır.
import { ilerlet, kaynakDurumu, koyTarlasi, yapiBedeli as sunucuBedeli, type AkisKoy, type AkisYapi, type Irk, type Kaynak, type KaynakDurumu } from "../server/akis/akis.ts";
import { adimOf, oyunAni } from "../server/akis/saat.ts";
import type { AkisKurali } from "../server/akis/sayilar.ts";
import type { AkisYaniti } from "../server/api.ts";
import { t } from "./metin.ts";

export type Tahmin = { koy: AkisKoy; kaynaklar: Record<Kaynak, KaynakDurumu> };

// alindiMs: yanıtın istemciye ulaştığı an (Date.now()). Fark = sunucuAni - alindiMs; istemci saati yalnızca geçen süreyi ölçer.
export function tahminEt(y: AkisYaniti & { koy: AkisKoy }, simdiMs: number, alindiMs: number): Tahmin {
  const hedef = adimOf(oyunAni(y.saat, simdiMs + (y.sunucuAni - alindiMs)));
  const koy = ilerlet(y.koy, Math.max(y.koy.adim, hedef), y.kural);
  return { koy, kaynaklar: kaynakDurumu(koy, y.kural) };
}

// Yapı listesi ile iki tezgâh listesinin toplam uzunluğu: kısalırsa bir iş bitmiştir.
export const bekleyenIs = (k: AkisKoy): number =>
  k.plan.yapiListe.length + k.plan.demirhaneListe.length + k.plan.sarachaneListe.length;

// ---- Köy sahnesi (docs/koy-ekrani.md) ----
export const YUVALAR = ["ev", "depo", "ambar", "demirhane", "sarachane", "ocak", "tarla", "orman", "agil"] as const;
export type Yuva = (typeof YUVALAR)[number];
export const KAYNAKLAR: readonly Kaynak[] = ["odun", "demir", "deri", "yiyecek"];

// Kabuğun data-halk değeri: kurulu köyün halkı; kurulu değilse seçim ekranındaki seçili halk.
export const kabukHalk = (koy: { irk: Irk } | null, secilen: Irk | null = null): Irk | null => koy?.irk ?? secilen;

// Bina SVG'sinin kök öğesine data-seviye (ve yapım sürüyorsa data-yapim) işler.
export const binaSvg = (ham: string, seviye: number, yapim: boolean): string =>
  ham.replace("<svg ", `<svg data-seviye="${seviye}"${yapim ? ' data-yapim="1"' : ""} `);

// Halk kartının kural farkı satırı: sayılar sunucunun kural nesnesinden okunur, yazıya gömülü sayı yoktur.
export function farkMetni(irk: Irk, kural: AkisKurali): string {
  const { dugumlu, yamali } = kural.irklar;
  const taban = kural.seviyeler[0]?.kapasite ?? 0;
  if (irk === "dugumlu") {
    const { pay, payda } = dugumlu.kapasiteCarpani;
    return t("sahne.dugumlu_fark", { carpan: String(pay / payda).replace(".", ","), kapasite: Math.floor((taban * pay) / payda), eski: taban });
  }
  return t("sahne.yamali_fark", { tarla: yamali.tarla, eski: dugumlu.tarla });
}

// 0 = yok (yalnız iskele).
export function yuvaSeviye(k: AkisKoy, yuva: Yuva): number {
  if (yuva === "depo") return k.depoSeviye;
  if (yuva === "ambar") return k.ambarSeviye;
  if (yuva === "demirhane") return k.demirhaneHazir ? 1 : 0;
  if (yuva === "sarachane") return k.sarachaneHazir ? 1 : 0;
  return 1;
}

// Yapı listesinin başındaki yapı gerçekten başladıysa o binanın yuvası "yapımda"dır.
export const yuvaYapimda = (k: AkisKoy, yuva: Yuva): boolean => k.yapiEmek > 0 && k.plan.yapiListe[0] === yuva;

// Bir yapının bedeli (kaynak biriminde): Depo ve Ambar bir sonraki seviyenin bedelini ister.
// Formül sunucudadır (`akis.ts`); burada yalnız etiket biçimine çevrilir.
export function yapiBedeli(k: AkisKoy, c: AkisKurali, yapi: AkisYapi): { odun: number; demir: number; emek: number } | null {
  const b = sunucuBedeli(k, c, yapi);
  return b ? { odun: b.malzeme.odun ?? 0, demir: b.malzeme.demir ?? 0, emek: b.emek } : null;
}

// Ev yuvasının görünüşü (kural değil, eşleme): bitmiş her Ev bir seviye; figür sayısı nüfusla artar.
export const EV_GORSEL_ENCOK = 3;
export const EV_FIGUR_ENCOK = 6;
export function evGorunum(k: AkisKoy, c: AkisKurali): { seviye: number; figur: number } {
  const eklenen = Math.max(0, Math.floor((k.yer - c.baslangic.yer) / c.evYeri));
  return { seviye: Math.min(1 + eklenen, EV_GORSEL_ENCOK), figur: Math.min(EV_FIGUR_ENCOK, Math.ceil((k.calisan + k.asker) / 3)) };
}

export type Kalan =
  | { tur: "sure"; sn: number } | { tur: "yapici_yok" } | { tur: "bekliyor"; kaynak: Kaynak } | { tur: "duraklatildi" } | null;

// Sıradaki yapının gerçek saniye cinsinden kalan süresi: oyun saniyesi hıza bölünür.
export function yapimKalan(k: AkisKoy, c: AkisKurali, hiz: number): Kalan {
  const yapi = k.plan.yapiListe[0] as AkisYapi | undefined;
  const bedel = yapi ? yapiBedeli(k, c, yapi) : null;
  if (!yapi || !bedel) return null;
  if (k.plan.yapi === 0) return { tur: "yapici_yok" };
  if (k.yapiEmek === 0) {
    if (k.odun < bedel.odun * c.G) return { tur: "bekliyor", kaynak: "odun" };
    if (k.demir < bedel.demir * c.G) return { tur: "bekliyor", kaynak: "demir" };
  }
  if (hiz <= 0) return { tur: "duraklatildi" };
  const oyunSn = Math.ceil((bedel.emek * c.G - k.yapiEmek) / k.plan.yapi);
  return { tur: "sure", sn: Math.ceil(oyunSn / hiz) };
}

// Günlük hız (pay/adım = birim/gün, çünkü bir günde G adım vardır): yapı ve tezgâh harcaması dışarıda bırakılır
// (listeler boş) ve stok her kaynak için kapasitenin yarısına alınır; böylece ne harcama sıçraması ne kırpma karışır.
export function gunlukHiz(k: AkisKoy, c: AkisKurali): Record<Kaynak, number> {
  const kd = kaynakDurumu(k, c);
  const olc: AkisKoy = {
    ...k, plan: { ...k.plan, yapiListe: [], demirhaneListe: [], sarachaneListe: [] }, yapiEmek: 0, demirhaneEmek: 0, sarachaneEmek: 0,
    ...Object.fromEntries(KAYNAKLAR.map((m) => [m, Math.floor(kd[m].kapasitePay / 2)])),
  };
  const s = ilerlet(olc, olc.adim + 1, c);
  return Object.fromEntries(KAYNAKLAR.map((m) => [m, s[m] - olc[m]])) as Record<Kaynak, number>;
}

// Beş hedef (docs/akan-zaman.md 7): sıra dışı yapılan hedef de tamamdır; sıradaki tamamlanmamışı döner.
export const HEDEF_YUVA: readonly Yuva[] = ["demirhane", "sarachane", "depo", "ev", "ev"];
export function sonrakiHedef(k: AkisKoy, c: AkisKurali): { n: number; yuva: Yuva } | null {
  const tamam = [
    k.demirhaneHazir, k.sarachaneHazir, k.depoSeviye >= 2, k.asker >= c.birlik.kisi,
    k.calisan + k.asker > c.baslangic.calisan + c.baslangic.asker,
  ];
  const i = tamam.indexOf(false);
  return i < 0 ? null : { n: i + 1, yuva: HEDEF_YUVA[i] as Yuva };
}

// Birlik için seçim: önce işlerden (sofra bozulmasın), sonra tarladan; sunucu yine denetler.
export function birlikSecimi(k: AkisKoy, c: AkisKurali): Record<string, number> {
  const secim: Record<string, number> = {};
  let kalan = c.birlik.kisi;
  for (const is of ["orman", "ocak", "agil"] as const) {
    const al = Math.min(kalan, k.plan[is]);
    if (al > 0) secim[is] = al;
    kalan -= al;
  }
  const tarla = Math.min(kalan, Math.max(0, koyTarlasi(k)));
  if (tarla > 0) secim.tarla = tarla;
  return secim;
}

// İki durum arasında biten yapılar ("yapım bitti" duyurusu için).
export function bitenler(a: AkisKoy, b: AkisKoy): { yuva: Yuva; seviye: number }[] {
  const o: { yuva: Yuva; seviye: number }[] = [];
  if (b.depoSeviye > a.depoSeviye) o.push({ yuva: "depo", seviye: b.depoSeviye });
  if (b.ambarSeviye > a.ambarSeviye) o.push({ yuva: "ambar", seviye: b.ambarSeviye });
  if (b.demirhaneHazir && !a.demirhaneHazir) o.push({ yuva: "demirhane", seviye: 1 });
  if (b.sarachaneHazir && !a.sarachaneHazir) o.push({ yuva: "sarachane", seviye: 1 });
  if (b.yer > a.yer) o.push({ yuva: "ev", seviye: 1 });
  return o;
}
