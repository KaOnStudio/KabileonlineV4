// Kuralın bütün sayıları burada (docs/emek-zinciri.md, docs/prototip-kurallari.md).

export const BASLANGIC = { calisan: 12, asker: 0, yer: 12, odun: 20, demir: 4, deri: 4, yiyecek: 10 };

export const DEPO_SINIRI = 30;
export const KISI_BASINA_YIYECEK = 1;
export const GELEN_KISI = 1;
export const EV_YERI = 3;

// Bir kişinin bir günde getirdiği.
export const URUN = { tarla: 4, orman: 3, ocak: 2, agil: 2 };

export const IS_SINIRI = { yapi: 4, demirhane: 3, sarachane: 3 };
export const LISTE_SINIRI = { yapi: 3, tezgah: 6 };

export const YAPILAR = {
  demirhane: { odun: 8, emek: 4 },
  sarachane: { odun: 4, emek: 2 },
  ev: { odun: 16, emek: 8 },
};

export const TARIFLER = {
  kilic: { demir: 2, odun: 1 },
  zirh: { demir: 2, deri: 1 },
  ayakkabi: { deri: 1 },
};

// Hangi tezgâh hangi parçayı yapar.
export const TEZGAH_PARCALARI = {
  demirhane: ["kilic", "zirh"],
  sarachane: ["ayakkabi"],
};

export const BIRLIK = { kisi: 3, kilic: 3, zirh: 3, ayakkabi: 3, yiyecek: 9 };
