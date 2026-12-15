// Akan köyün kalıcı kaydı. Kural akis.ts'te; burada her istek tek işlemde saati ve köyü kilitler, köyü şimdiye ilerletir,
// kuralı çağırır, yazar. Saat (gerçek an) dışarıdan gelir.
import type { PGlite, Transaction } from "@electric-sql/pglite";
import { ilerlet, yeniAkisKoy } from "./akis.ts";
import type { AkisKoy, AkisSonuc, Irk } from "./akis.ts";
import { adimOf, hizDegistir, oyunAni, yeniSaat } from "./saat.ts";
import type { Saat } from "./saat.ts";
import type { AkisKurali } from "./sayilar.ts";

export type Ortam = { db: PGlite; simdi: () => number; kural: AkisKurali; deneme: boolean };
export type Goruntu = { saat: Saat; gercekMs: number; oyunMs: number; adim: number; koy: AkisKoy | null };

const ARA_KAYIT = 600; // bu kadar adımdan uzun süredir yazılmayan köy okunurken kaydedilir (okuma ucuz kalsın)
const GECERSIZ = { tamam: false, kod: "GECERSIZ", sayilar: {} } as const;

async function saatiBul(tx: Transaction, e: Ortam, simdi: number): Promise<Saat> {
  let r = await tx.query<{ durum: Saat }>("SELECT durum FROM oyun_saati WHERE id = 1 FOR UPDATE");
  if (!r.rows[0]) {
    await tx.query("INSERT INTO oyun_saati (id, durum) VALUES (1, $1::jsonb) ON CONFLICT (id) DO NOTHING", [JSON.stringify(yeniSaat(simdi))]);
    r = await tx.query<{ durum: Saat }>("SELECT durum FROM oyun_saati WHERE id = 1 FOR UPDATE");
  }
  let saat = r.rows[0]?.durum;
  if (!saat) throw new Error("oyun saati bulunamadı");
  if (!e.deneme && saat.hiz !== 1) { // canlıda çarpan her zaman 1
    saat = hizDegistir(saat, simdi, 1);
    await tx.query("UPDATE oyun_saati SET durum = $1::jsonb WHERE id = 1", [JSON.stringify(saat)]);
  }
  return saat;
}

async function yukle(tx: Transaction, e: Ortam, oyuncu: string) {
  const simdi = e.simdi();
  const saat = await saatiBul(tx, e, simdi);
  const oyunMs = oyunAni(saat, simdi);
  const adim = adimOf(oyunMs);
  const r = await tx.query<{ id: number; durum: AkisKoy }>("SELECT id, durum FROM akis_koy WHERE oyuncu = $1 FOR UPDATE", [oyuncu]);
  const satir = r.rows[0];
  return { saat, gercekMs: simdi, oyunMs, adim, satir, koy: satir ? ilerlet(satir.durum, adim, e.kural) : null };
}

const yaz = (tx: Transaction, id: number, koy: AkisKoy) =>
  tx.query("UPDATE akis_koy SET durum = $2::jsonb WHERE id = $1", [id, JSON.stringify(koy)]);

// Okuma: köy şimdiye ilerletilmiş döner; kayıt yalnızca uzun aradan sonra yenilenir.
export function goruntule(e: Ortam, oyuncu: string): Promise<Goruntu> {
  return e.db.transaction(async (tx) => {
    const y = await yukle(tx, e, oyuncu);
    if (y.satir && y.koy && y.adim - y.satir.durum.adim > ARA_KAYIT) await yaz(tx, y.satir.id, y.koy);
    return { saat: y.saat, gercekMs: y.gercekMs, oyunMs: y.oyunMs, adim: y.adim, koy: y.koy };
  });
}

// Oyun başında ırk seçimi: köy şimdiki adımda kurulur. Köy varsa ya da ırk bilinmiyorsa GECERSIZ.
export function irkSec(e: Ortam, oyuncu: string, irk: unknown): Promise<AkisSonuc<object>> {
  return e.db.transaction(async (tx) => {
    const y = await yukle(tx, e, oyuncu);
    if (y.satir || typeof irk !== "string" || !Object.hasOwn(e.kural.irklar, irk)) return GECERSIZ;
    await tx.query("INSERT INTO akis_koy (oyuncu, durum) VALUES ($1, $2::jsonb)",
      [oyuncu, JSON.stringify(yeniAkisKoy(irk as Irk, y.adim, e.kural))]);
    return { tamam: true as const };
  });
}

// Köyü değiştiren eylem. Aynı kimlikli istek ikinci kez uygulanmaz ({ tekrar: true }); köy yoksa GECERSIZ.
export function degistir(
  e: Ortam, oyuncu: string, istek: string | undefined, kural: (koy: AkisKoy) => AkisSonuc<{ koy: AkisKoy }>,
): Promise<AkisSonuc<{ tekrar: boolean }>> {
  return e.db.transaction(async (tx) => {
    const y = await yukle(tx, e, oyuncu);
    if (!y.satir || !y.koy) return GECERSIZ;
    if (istek !== undefined) {
      const var_ = await tx.query("SELECT 1 FROM akis_istek WHERE koy_id = $1 AND kimlik = $2", [y.satir.id, istek]);
      if (var_.rows.length > 0) return { tamam: true as const, tekrar: true };
    }
    const r = kural(y.koy);
    if (!r.tamam) return r;
    await yaz(tx, y.satir.id, r.koy);
    if (istek !== undefined) await tx.query("INSERT INTO akis_istek (koy_id, kimlik) VALUES ($1, $2)", [y.satir.id, istek]);
    return { tamam: true as const, tekrar: false };
  });
}

// Hız değişince geçen süre eski hızla kalır (çapa taşınır). Yalnızca deneme modunda çağrılır.
export function hizYaz(e: Ortam, hiz: number): Promise<void> {
  return e.db.transaction(async (tx) => {
    const simdi = e.simdi();
    const saat = hizDegistir(await saatiBul(tx, e, simdi), simdi, hiz);
    await tx.query("UPDATE oyun_saati SET durum = $1::jsonb WHERE id = 1", [JSON.stringify(saat)]);
  });
}

export async function bastanKur(e: Ortam, oyuncu: string): Promise<void> {
  await e.db.query("DELETE FROM akis_koy WHERE oyuncu = $1", [oyuncu]);
}
