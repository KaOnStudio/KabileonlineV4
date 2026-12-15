// Akan zaman uçları. Yalnızca istek alınır, çekirdek ve kayıt çağrılır, yanıt verilir; kural burada yok.
import type { FastifyInstance, FastifyReply, FastifyRequest } from "fastify";
import type { AkisYaniti } from "../api.ts";
import { birlikDagit, birlikEksik, birlikKur, kaynakDurumu, koyTarlasi, planKaydet, yapiEkle } from "./akis.ts";
import type { AkisRet, AkisSonuc } from "./akis.ts";
import { bastanKur, degistir, goruntule, hizYaz, irkSec } from "./kayit.ts";
import type { Ortam } from "./kayit.ts";
import { hizGecerli } from "./saat.ts";

const govde = (req: FastifyRequest): Record<string, unknown> =>
  typeof req.body === "object" && req.body !== null && !Array.isArray(req.body) ? (req.body as Record<string, unknown>) : {};
const reddet = (reply: FastifyReply, r: AkisRet) => reply.code(422).send({ kod: r.kod, sayilar: r.sayilar });
const GECERSIZ: AkisRet = { tamam: false, kod: "GECERSIZ", sayilar: {} };
const KIMLIK = /^[A-Za-z0-9_-]{1,64}$/;

export function akisUclari(app: FastifyInstance, e: Ortam, oyuncu: string): void {
  const gorunum = async (tekrar = false): Promise<AkisYaniti> => {
    const g = await goruntule(e, oyuncu);
    return {
      kurulu: g.koy !== null, koy: g.koy,
      tarla: g.koy ? koyTarlasi(g.koy) : 0,
      kaynaklar: g.koy ? kaynakDurumu(g.koy, e.kural) : null,
      birlikEksik: g.koy ? birlikEksik(g.koy, e.kural) : {},
      saat: g.saat, hiz: g.saat.hiz, oyunAni: g.oyunMs, adim: g.adim, sunucuAni: g.gercekMs,
      kural: e.kural, deneme: e.deneme, tekrar,
    };
  };
  app.get("/api/akis", () => gorunum());

  // Köyü değiştiren uç: gövdede isteğe bağlı `istek` (kimlik) ikinci kez etki doğurmaz.
  const eylem = (yol: string, kural: (b: Record<string, unknown>) => Parameters<typeof degistir>[3]) =>
    app.post(yol, async (req, reply) => {
      const b = govde(req);
      if (b.istek !== undefined && !(typeof b.istek === "string" && KIMLIK.test(b.istek))) return reddet(reply, GECERSIZ);
      const r = await degistir(e, oyuncu, b.istek as string | undefined, kural(b));
      return r.tamam ? gorunum(r.tekrar) : reddet(reply, r);
    });
  eylem("/api/akis/plan", (b) => (k) => planKaydet(k, b.plan, e.kural));
  eylem("/api/akis/yapi", (b) => (k) => yapiEkle(k, b.yapi, e.kural)); // yapı listesine ekle: depo, ambar, ev...
  eylem("/api/akis/birlik/kur", (b) => (k) => birlikKur(k, b.secim, e.kural));
  eylem("/api/akis/birlik/dagit", () => (k) => birlikDagit(k, e.kural));

  app.post("/api/akis/irk", async (req, reply) => {
    const r: AkisSonuc<object> = await irkSec(e, oyuncu, govde(req).irk);
    return r.tamam ? gorunum() : reddet(reply, r);
  });

  if (e.deneme) {
    app.post("/api/deneme/hiz", async (req, reply) => {
      const { hiz } = govde(req);
      if (!hizGecerli(hiz)) return reddet(reply, GECERSIZ);
      await hizYaz(e, hiz);
      return gorunum();
    });
    app.post("/api/deneme/akis-bastan-kur", async (req, reply) => {
      if (govde(req).onay !== true) return reddet(reply, GECERSIZ);
      await bastanKur(e, oyuncu);
      return gorunum();
    });
  }
}
