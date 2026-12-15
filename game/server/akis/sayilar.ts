// Akan zaman kuralının sayıları (docs/akan-zaman.md; hepsi deneme). Eski günlük sayılar ../kural/sayilar.ts içindedir;
// burada onlara bağlanılır, yeniden yazılmaz. Çekirdek bu nesneyi dışarıdan alır (kural parametresi).
import { BASLANGIC, BIRLIK, EV_YERI, GELEN_KISI, IS_SINIRI, KISI_BASINA_YIYECEK, LISTE_SINIRI, TARIFLER, TEZGAH_PARCALARI, URUN, YAPILAR } from "../kural/sayilar.ts";

// Depo ve Ambar aynı tabloyu kullanır (4. bölüm). Dizinin 0. öğesi 1. seviyedir; bedel "bu seviyeye büyütme" bedelidir.
const SEVIYELER = [
  { kapasite: 30, odun: 0, demir: 0, emek: 0 },
  { kapasite: 50, odun: 15, demir: 0, emek: 3 },
  { kapasite: 80, odun: 25, demir: 4, emek: 5 },
  { kapasite: 120, odun: 40, demir: 8, emek: 7 },
  { kapasite: 170, odun: 60, demir: 12, emek: 10 },
];

export const IRKLAR = {
  // Depo ve Ambar kapasitesi 3/2 kat (tablodaki Düğümlü sütunu); tarla günlük sayısı eskisi gibi.
  dugumlu: { kapasiteCarpani: { pay: 3, payda: 2 }, tarla: URUN.tarla },
  // Tarla kişi başına günde 5 yiyecek.
  yamali: { kapasiteCarpani: { pay: 1, payda: 1 }, tarla: 5 },
};

export const AKIS_KURALI = {
  G: 60, // bir oyun günündeki adım sayısı; pay = 1/G kaynak
  baslangic: BASLANGIC,
  urun: { orman: URUN.orman, ocak: URUN.ocak, agil: URUN.agil }, // kişi başına günlük; tarla IRKLAR içinde
  irklar: IRKLAR,
  kisiBasinaYiyecek: KISI_BASINA_YIYECEK,
  gelenKisi: GELEN_KISI,
  evYeri: EV_YERI,
  isSiniri: IS_SINIRI,
  listeSiniri: LISTE_SINIRI,
  yapilar: YAPILAR, // demirhane, saraçhane, ev: odun ve emek
  seviyeler: SEVIYELER,
  tarifler: TARIFLER,
  parcaEmek: 1,
  tezgahParcalari: TEZGAH_PARCALARI,
  birlik: BIRLIK,
  hizlar: [0, 1, 2, 3, 5], // yalnızca prototip/deneme
};

export type AkisKurali = typeof AKIS_KURALI;
