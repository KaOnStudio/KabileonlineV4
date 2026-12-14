// İstemciye açılan yanıt tipleri (ekran bunları içe aktarır; kural hesabı yapmaz).
import { BIRLIK, DEPO_SINIRI, IS_SINIRI, LISTE_SINIRI, TARIFLER, TEZGAH_PARCALARI, YAPILAR } from "./kural/sayilar.ts";
import type { Depo, Koy, Sabah } from "./kural/kural.ts";

export const SABITLER = {
  depoSiniri: DEPO_SINIRI, isSiniri: IS_SINIRI, listeSiniri: LISTE_SINIRI,
  yapilar: YAPILAR, tarifler: TARIFLER, tezgahParcalari: TEZGAH_PARCALARI, birlik: BIRLIK,
};
export type Sabitler = typeof SABITLER;

// Dönüş özeti: bitmiş günlerin sabah hesaplarının toplamı. girmedi: iki ya da daha çok sabah.
export type Ozet = {
  girmedi: boolean;
  toplam: { once: Depo; giden: Depo; gelen: Depo; sigmayan: Depo; sonra: Depo };
  biten: string[];
  gelenKisi: number;
  gunler: Sabah[];
};

// Birlik için eksikler (boşsa birlik kurulabilir).
export type BirlikEksik = Record<string, number>;

// GET /api/koy ve değiştiren bütün uçlar (plan, birlik/kur, birlik/dagit, deneme/*) bunu döner.
export type KoyYaniti = {
  koy: Koy; tarla: number; birlikEksik: BirlikEksik; ozet: Ozet | null; sabitler: Sabitler; deneme: boolean;
};
// POST /api/yarin: tarla, gönderilen planın bugünkü tarla sayısıdır; birlikEksik yarınki köy içindir.
export type YarinYaniti = { yarin: Koy; sabah: Sabah; tarla: number; birlikEksik: BirlikEksik };
// POST /api/birlik/dene: birlik kurulursa köy nasıl olur (kaydetmez).
export type DeneYaniti = { koy: Koy; tarla: number; birlikEksik: BirlikEksik };
// Ret ve hata yanıtı. ESKI_GUN 409, öteki kural retleri 422; ileti yalnızca 500'de.
export type RetYaniti = { kod: string; sayilar: Record<string, number>; ileti?: string };
