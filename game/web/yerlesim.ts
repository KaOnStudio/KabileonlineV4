// Köy sahnesi yerleşimi (KAON-0036, docs/ekran-giris-ve-koy.md 3. bölüm): saf işlev, piksel cinsinden.
// Dokuz yuva sabit 3x3 hücreye oturur; hücreler birbirinden BOSLUK kadar ayrıdır, gövde kutuları kesişemez.
// Gövde kutusu şimdilik görselin tüm kutusudur (manifestte opak sınır yok); bu, gerçek gövdeden büyüktür, yani güvenli yandır.
export const SUTUN = 3;
export const KENAR = 8;
export const BOSLUK = 8; // en az 4 px (kural 1)
export const BINA_ENAZ = 64; // kural 2
export const BINA_ENCOK = 112; // @1x doğal genişliği 128 px; bunun üstü büyütme olur (kural 3)
export const HUCRE_ENCOK = 160;
export const BINA_EN_BOY = 1.25; // 128x160 render kutusu
export const ETIKET_YUK = 44; // iki satır + ilerleme çubuğu

export type Kutu = { x: number; y: number; gen: number; yuk: number };
export type Yerlesim = { gen: number; yuk: number; bina: number; govde: Kutu[]; etiket: Kutu[]; kap: Kutu[] };

export function yerlesim(sahneGen: number, slot = 9): Yerlesim {
  const hesap = Math.floor((sahneGen - 2 * KENAR - (SUTUN - 1) * BOSLUK) / SUTUN);
  const bina = Math.min(BINA_ENCOK, Math.max(BINA_ENAZ, hesap));
  const hucre = Math.min(HUCRE_ENCOK, Math.max(bina, hesap));
  const govdeYuk = Math.round(bina * BINA_EN_BOY);
  const kapYuk = govdeYuk + ETIKET_YUK;
  const ilkX = Math.floor((sahneGen - (SUTUN * hucre + (SUTUN - 1) * BOSLUK)) / 2);
  const satir = Math.ceil(slot / SUTUN);
  const govde: Kutu[] = [], etiket: Kutu[] = [], kap: Kutu[] = [];
  for (let i = 0; i < slot; i++) {
    const x = ilkX + (i % SUTUN) * (hucre + BOSLUK);
    const y = KENAR + Math.floor(i / SUTUN) * (kapYuk + BOSLUK);
    govde.push({ x: x + Math.floor((hucre - bina) / 2), y, gen: bina, yuk: govdeYuk });
    etiket.push({ x, y: y + govdeYuk, gen: hucre, yuk: ETIKET_YUK });
    kap.push({ x, y, gen: hucre, yuk: kapYuk });
  }
  return { gen: sahneGen, yuk: 2 * KENAR + satir * kapYuk + (satir - 1) * BOSLUK, bina, govde, etiket, kap };
}

export const kesisir = (a: Kutu, b: Kutu, bosluk = 0): boolean =>
  a.x < b.x + b.gen + bosluk && b.x < a.x + a.gen + bosluk && a.y < b.y + b.yuk + bosluk && b.y < a.y + a.yuk + bosluk;
