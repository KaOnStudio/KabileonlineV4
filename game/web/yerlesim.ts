// Köy sahnesi yerleşimi (KAON-0036, docs/kalite/KAON-0036-tur1.md karar 1, 2 ve 5): saf işlev, piksel cinsinden.
// Binalar sahnenin ortasında tuğla düzeninde bir küme kurar: geniş sahnede 5+4 iki sıra, dar sahnede 3+3+3 üç sıra (ortadaki sıra yarım adım kayık).
// Her bina kutusu aynı boydadır (genişlik x BINA_EN_BOY); görsel kutunun altına oturur. Gövde kutuları birbirine en az BOSLUK kadar uzaktır.
// Yuva i, i. konumu tutar (sıra KoySahne.tsx'te KUME_SIRASI): ilk yedi yuva kümenin ortasını ve önünü, son ikisi dış kenarı tutar.
export const KENAR = 4;
export const BOSLUK = 4; // en az 4 px
export const BINA_GENIS = 192; // 1366 gibi geniş sahnede gösterim genişliği
export const BINA_DAR = 112; // 390 gibi dar sahnede gösterim genişliği
export const BINA_ENAZ = 64;
export const BINA_EN_BOY = 1.25; // manifestteki en uzun bina 192 genişlikte 238 px (oran 1,24)
export const ETIKET_YUK = 52; // hap (24 px) ve durum satırı (ölçülen toplam ~52 px) için ayrılan alan

export type Kutu = { x: number; y: number; gen: number; yuk: number };
export type Yerlesim = { gen: number; yuk: number; bina: number; govde: Kutu[]; etiket: Kutu[]; kap: Kutu[] };

type Konum = readonly [satir: number, sutun: number];
// Merkezden dışa doğru doldurma sırası; son iki konum kümenin dış kenarındaki arka köşelerdir.
const KONUM_IKI_SIRA: readonly Konum[] = [[0, 2], [1, 1], [1, 2], [0, 1], [0, 3], [1, 0], [1, 3], [0, 0], [0, 4]];
const KONUM_UC_SIRA: readonly Konum[] = [[1, 1], [2, 1], [2, 0], [2, 2], [1, 0], [1, 2], [0, 1], [0, 0], [0, 2]];

export function yerlesim(sahneGen: number, slot = 9): Yerlesim {
  const ikiSira = sahneGen >= 5 * BINA_DAR + 4 * BOSLUK + 2 * KENAR;
  const istenen = sahneGen >= 5 * BINA_GENIS + 4 * BOSLUK + 2 * KENAR ? BINA_GENIS : BINA_DAR;
  const sigan = Math.floor((sahneGen - 2 * KENAR - 2 * BOSLUK) / 3);
  const bina = ikiSira ? istenen : Math.min(istenen, Math.max(BINA_ENAZ, sigan));
  const govdeYuk = Math.round(bina * BINA_EN_BOY);
  const kapYuk = govdeYuk + ETIKET_YUK;
  const konumlar = ikiSira ? KONUM_IKI_SIRA : KONUM_UC_SIRA;
  const satirSayisi = ikiSira ? 2 : 3;
  const adim = bina + BOSLUK;
  // Kayık sıra: iki sırada ikinci sıra, üç sırada ortadaki sıra yarım adım kayar (dar sahnede kalan boşluğa sığacak kadar).
  const genislik = ikiSira ? 5 * bina + 4 * BOSLUK : 3 * bina + 2 * BOSLUK;
  const kayma = ikiSira ? Math.floor(adim / 2) : Math.max(0, Math.min(Math.floor(adim / 2), sahneGen - 2 * KENAR - genislik));
  const kumeGen = ikiSira ? genislik : genislik + kayma;
  const x0 = Math.floor((sahneGen - kumeGen) / 2);
  const govde: Kutu[] = [], etiket: Kutu[] = [], kap: Kutu[] = [];
  for (let i = 0; i < slot; i++) {
    const [sat, sut] = konumlar[i] as Konum;
    const x = x0 + sut * adim + (sat === 1 ? kayma : 0);
    const y = KENAR + sat * (kapYuk + BOSLUK);
    govde.push({ x, y, gen: bina, yuk: govdeYuk });
    etiket.push({ x, y: y + govdeYuk, gen: bina, yuk: ETIKET_YUK });
    kap.push({ x, y, gen: bina, yuk: kapYuk });
  }
  return { gen: sahneGen, yuk: 2 * KENAR + satirSayisi * kapYuk + (satirSayisi - 1) * BOSLUK, bina, govde, etiket, kap };
}

export const kesisir = (a: Kutu, b: Kutu, bosluk = 0): boolean =>
  a.x < b.x + b.gen + bosluk && b.x < a.x + a.gen + bosluk && a.y < b.y + b.yuk + bosluk && b.y < a.y + a.yuk + bosluk;
