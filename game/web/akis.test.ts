import assert from "node:assert/strict";
import { test } from "node:test";
import { ilerlet, yeniAkisKoy } from "../server/akis/akis.ts";
import { hizDegistir, yeniSaat } from "../server/akis/saat.ts";
import { AKIS_KURALI } from "../server/akis/sayilar.ts";
import type { AkisYaniti } from "../server/api.ts";
import { tahminEt } from "./akisSaf.ts";

function yanit(saat = yeniSaat(0, 1)): AkisYaniti & { koy: NonNullable<AkisYaniti["koy"]> } {
  const koy = yeniAkisKoy("dugumlu", 0, AKIS_KURALI);
  koy.plan.orman = 1; koy.plan.ocak = 1;
  return {
    kurulu: true, koy, tarla: 0, kaynaklar: null, birlikEksik: {}, saat, hiz: saat.hiz,
    oyunAni: 0, adim: 0, sunucuAni: 0, kural: AKIS_KURALI, deneme: true, tekrar: false,
  };
}

test("tahminEt: hız değişince sayı, parça parça ilerletmeyle aynı kalır", () => {
  // Gerçek 0-10 sn 1x, sonra 2x: 15. sn'de oyun anı 20 sn. Sunucu saati istemciden 500 ms ileride (fark hesaba girer).
  const saat = hizDegistir(yeniSaat(0, 1), 10_000, 2);
  const y = { ...yanit(saat), sunucuAni: 500 };
  const t = tahminEt(y, 14_500, 0);
  assert.equal(t.koy.adim, 20);
  const ikiParca = ilerlet(ilerlet(y.koy, 10, AKIS_KURALI), 20, AKIS_KURALI);
  assert.deepEqual(t.koy, ikiParca);
  assert.ok(t.koy.odun > y.koy.odun, "orman işi odun üretmeli");
});

test("tahminEt: duraklatınca sayı donar; geri saat adımı geriye götürmez", () => {
  const saat = hizDegistir(yeniSaat(0, 1), 5_000, 0);
  const y = yanit(saat);
  assert.equal(tahminEt(y, 5_000, 0).koy.adim, 5);
  assert.deepEqual(tahminEt(y, 99_000, 0).koy, tahminEt(y, 5_000, 0).koy);
  assert.equal(tahminEt(y, 1_000, 0).koy.adim, 5, "çapadan önceki an çapayı geçmez");
});
