// Fastify uçları. Kural çekirdekte, kayıt kayit/ içinde; burada yalnızca istek alınır, çağrılır, yanıt verilir.
import Fastify from "fastify";
import type { FastifyInstance, FastifyReply, FastifyRequest } from "fastify";
import type { PGlite } from "@electric-sql/pglite";
import { SABITLER } from "./api.ts";
import type { DeneYaniti, KoyYaniti, Ozet, YarinYaniti } from "./api.ts";
import { bastanKur, degistir, oku } from "./kayit/kayit.ts";
import { birlikDagit, birlikEksik, birlikKur, gunDonumu, koyTarlasi, planDenetle, planKaydet, yariniGor } from "./kural/kural.ts";
import type { Depo, Koy, Ret, Sabah, Sonuc } from "./kural/kural.ts";
import { OYUNCU_KIMLIGI } from "./oyuncu.ts";
import { AKIS_KURALI } from "./akis/sayilar.ts";
import { akisUclari } from "./akis/uclar.ts";

// simdi: gerçek an (ms); testler saati dışarıdan verir.
export type Secenekler = { db: PGlite; deneme: boolean; oyuncu?: string; logger?: boolean; simdi?: () => number };

const ADRES = "127.0.0.1";
const IZINLI_HOST = new Set([ADRES, "localhost"]);
const GOVDE_SINIRI = 16 * 1024;
const MALZEME = ["odun", "demir", "deri", "yiyecek"] as const;

function ozetYap(sabahlar: Sabah[]): Ozet | null {
  const ilk = sabahlar[0];
  const son = sabahlar.at(-1);
  if (!ilk || !son) return null;
  const topla = (alan: "giden" | "gelen" | "sigmayan"): Depo => {
    const t: Depo = { odun: 0, demir: 0, deri: 0, yiyecek: 0 };
    for (const s of sabahlar) for (const m of MALZEME) t[m] += s[alan][m];
    return t;
  };
  return {
    girmedi: sabahlar.length > 1,
    toplam: { once: ilk.once, giden: topla("giden"), gelen: topla("gelen"), sigmayan: topla("sigmayan"), sonra: son.sonra },
    biten: sabahlar.flatMap((s) => s.biten),
    gelenKisi: sabahlar.reduce((t, s) => t + s.gelenKisi, 0),
    gunler: sabahlar,
  };
}

const govde = (req: FastifyRequest): Record<string, unknown> =>
  typeof req.body === "object" && req.body !== null && !Array.isArray(req.body) ? (req.body as Record<string, unknown>) : {};

const reddet = (reply: FastifyReply, r: Ret) =>
  reply.code(r.kod === "ESKI_GUN" ? 409 : 422).send({ kod: r.kod, sayilar: r.sayilar });

export async function sunucuKur({ db, deneme, oyuncu = OYUNCU_KIMLIGI, logger = false, simdi = Date.now }: Secenekler): Promise<FastifyInstance> {
  const app = Fastify({ logger, bodyLimit: GOVDE_SINIRI });
  app.removeContentTypeParser("text/plain"); // yalnızca application/json gövdesi kabul edilir

  // DNS yeniden bağlama savunması: yalnızca yerel adlar.
  app.addHook("onRequest", async (req, reply) => {
    const host = (req.headers.host ?? "").replace(/:\d+$/, "").toLowerCase();
    if (!IZINLI_HOST.has(host)) return reply.code(403).send({ kod: "YASAK", sayilar: {} });
  });
  app.setNotFoundHandler((_req, reply) => reply.code(404).send({ kod: "YOK", sayilar: {} }));
  app.setErrorHandler((err, req, reply) => {
    const durum = (err as { statusCode?: number }).statusCode;
    if (durum !== undefined && durum >= 400 && durum < 500) return reply.code(durum).send({ kod: "GECERSIZ", sayilar: {} });
    req.log.error(err);
    return reply.code(500).send({ kod: "SUNUCU_HATASI", ileti: "Beklenmeyen bir hata oldu.", sayilar: {} });
  });

  const gorunum = async (): Promise<KoyYaniti> => {
    const g = await oku(db, oyuncu);
    return { koy: g.koy, tarla: koyTarlasi(g.koy), birlikEksik: birlikEksik(g.koy), ozet: ozetYap(g.sabahlar), sabitler: SABITLER, deneme };
  };

  app.get("/api/koy", gorunum);

  const degistirUcu = (
    yol: string, islemMi: boolean,
    kural: (koy: Koy, b: Record<string, unknown>) => Sonuc<{ koy: Koy; sabah?: Sabah }>,
  ) => app.post(yol, async (req, reply) => {
    const r = await degistir(db, oyuncu, islemMi, (k) => kural(k, govde(req)));
    return r.tamam ? gorunum() : reddet(reply, r);
  });
  degistirUcu("/api/plan", true, (k, b) => planKaydet(k, b.gun, b.plan));
  degistirUcu("/api/birlik/kur", true, (k, b) => birlikKur(k, b.gun, b.secim));
  degistirUcu("/api/birlik/dagit", true, (k, b) => birlikDagit(k, b.gun));

  app.post("/api/yarin", async (req, reply): Promise<YarinYaniti | FastifyReply> => {
    const { gun, plan } = govde(req);
    const { koy } = await oku(db, oyuncu);
    const d = planDenetle(koy, gun, plan);
    if (!d.tamam) return reddet(reply, d);
    const y = yariniGor(koy, gun, plan);
    if (!y.tamam) return reddet(reply, y);
    return { yarin: y.yarin, sabah: y.sabah, tarla: d.tarla, birlikEksik: birlikEksik(y.yarin) };
  });

  app.post("/api/birlik/dene", async (req, reply): Promise<DeneYaniti | FastifyReply> => {
    const { gun, secim } = govde(req);
    const { koy } = await oku(db, oyuncu);
    const r = birlikKur(koy, gun, secim);
    if (!r.tamam) return reddet(reply, r);
    return { koy: r.koy, tarla: koyTarlasi(r.koy), birlikEksik: birlikEksik(r.koy) };
  });

  akisUclari(app, { db, simdi, kural: AKIS_KURALI, deneme }, oyuncu);

  if (deneme) {
    degistirUcu("/api/deneme/gunu-cevir", false, (k, b) => gunDonumu(k, b.gun));
    app.post("/api/deneme/bastan-kur", async (req, reply) => {
      if (govde(req).onay !== true) return reddet(reply, { tamam: false, kod: "GECERSIZ", sayilar: {} });
      await bastanKur(db, oyuncu);
      return gorunum();
    });
  }
  return app;
}

// Yalnızca 127.0.0.1 dinlenir.
export async function dinle(app: FastifyInstance, port: number): Promise<string> {
  return app.listen({ host: ADRES, port });
}
