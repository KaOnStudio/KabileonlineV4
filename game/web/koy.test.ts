// Köy sahnesi saf işlevleri (KAON-0022): halk, seviye, hedef, süre, hız.
import assert from "node:assert/strict";
import { test } from "node:test";
import { yeniAkisKoy } from "../server/akis/akis.ts";
import { AKIS_KURALI } from "../server/akis/sayilar.ts";
import { binaSvg, birlikSecimi, bitenler, evGorunum, farkMetni, gunlukHiz, kabukHalk, sonrakiHedef, yapiBedeli, yapimKalan, yuvaSeviye } from "./akisSaf.ts";

const c = AKIS_KURALI;

test("kabukHalk: seçilen halk data-halk değerini değiştirir", () => {
  assert.equal(kabukHalk(yeniAkisKoy("dugumlu", 0, c)), "dugumlu");
  assert.equal(kabukHalk(yeniAkisKoy("yamali", 0, c)), "yamali");
  assert.equal(kabukHalk(null, "yamali"), "yamali");
  assert.equal(kabukHalk(null), null);
});

test("farkMetni: kural farkı sunucunun kural nesnesinden okunur", () => {
  assert.match(farkMetni("dugumlu", c), /1,5 kat.*45 \(30 yerine\)/);
  assert.match(farkMetni("yamali", c), /5 yiyecek \(4 yerine\)/);
});

test("binaSvg ve yuvaSeviye: seviye artınca data-seviye değişir, yapım data-yapim ekler", () => {
  const koy = yeniAkisKoy("dugumlu", 0, c);
  const ham = '<svg viewBox="0 0 100 100" class="gor"><g/></svg>';
  assert.match(binaSvg(ham, yuvaSeviye(koy, "depo"), false), /data-seviye="1"/);
  assert.match(binaSvg(ham, yuvaSeviye({ ...koy, depoSeviye: 2 }, "depo"), false), /data-seviye="2"/);
  assert.equal(yuvaSeviye(koy, "demirhane"), 0);
  assert.equal(yuvaSeviye({ ...koy, demirhaneHazir: true }, "demirhane"), 1);
  assert.match(binaSvg(ham, 1, true), /data-yapim="1"/);
  assert.doesNotMatch(binaSvg(ham, 1, false), /data-yapim/);
});

test("sonrakiHedef: hedefler sırayla ilerler, sıra dışı yapılan atlanır, beşi bitince boşalır", () => {
  const k = yeniAkisKoy("dugumlu", 0, c);
  assert.equal(sonrakiHedef(k, c)?.n, 1);
  assert.equal(sonrakiHedef({ ...k, demirhaneHazir: true }, c)?.n, 2);
  assert.equal(sonrakiHedef({ ...k, sarachaneHazir: true }, c)?.n, 1);
  const uc = { ...k, demirhaneHazir: true, sarachaneHazir: true };
  assert.deepEqual(sonrakiHedef(uc, c), { n: 3, yuva: "depo" });
  const dort = { ...uc, depoSeviye: 2 };
  assert.equal(sonrakiHedef(dort, c)?.n, 4);
  const bes = { ...dort, asker: c.birlik.kisi, calisan: k.calisan - c.birlik.kisi }; // birlik kurulunca kişiler çalışandan askere geçer
  assert.deepEqual(sonrakiHedef(bes, c), { n: 5, yuva: "ev" });
  assert.equal(sonrakiHedef({ ...bes, calisan: bes.calisan + 1 }, c), null);
});

test("yapimKalan: süre gerçek saniyedir (hıza bölünür); yapıcı yok, malzeme yok, duraklatma ayrı durumlardır", () => {
  const k = yeniAkisKoy("dugumlu", 0, c);
  const kuyruk = { ...k, odun: 100 * c.G, plan: { ...k.plan, yapi: 4, yapiListe: ["depo" as const] } };
  assert.deepEqual(yapimKalan(kuyruk, c, 1), { tur: "sure", sn: 45 }); // 3 emek x 60 / 4 yapıcı
  assert.deepEqual(yapimKalan(kuyruk, c, 5), { tur: "sure", sn: 9 });
  assert.deepEqual(yapimKalan(kuyruk, c, 0), { tur: "duraklatildi" });
  assert.deepEqual(yapimKalan({ ...kuyruk, plan: { ...kuyruk.plan, yapi: 0 } }, c, 1), { tur: "yapici_yok" });
  assert.deepEqual(yapimKalan({ ...kuyruk, odun: 0 }, c, 1), { tur: "bekliyor", kaynak: "odun" });
  assert.equal(yapimKalan(k, c, 1), null);
});

test("gunlukHiz ve birlikSecimi: hız sunucu ilerletmesinden gelir; seçim önce işlerden alır", () => {
  const k = yeniAkisKoy("dugumlu", 0, c);
  const is = { ...k, plan: { ...k.plan, orman: 2, ocak: 1 } };
  assert.equal(gunlukHiz(is, c).odun, 2 * c.urun.orman);
  assert.deepEqual(birlikSecimi(is, c), { orman: 2, ocak: 1 });
  assert.deepEqual(birlikSecimi(k, c), { tarla: c.birlik.kisi });
});

test("gunlukHiz: yapı başlarken harcama sıçraması yok; depo dolmaya yakınken kırpma yok", () => {
  const k = yeniAkisKoy("dugumlu", 0, c);
  const is = { ...k, plan: { ...k.plan, orman: 2, yapi: 3, yapiListe: ["depo" as const] }, odun: 5 * c.G };
  assert.equal(gunlukHiz(is, c).odun, 2 * c.urun.orman);
  assert.equal(gunlukHiz({ ...is, odun: 1_000_000 }, c).odun, 2 * c.urun.orman);
});

test("evGorunum: ev sayısı seviyeye, nüfus figür sayısına eşlenir (yalnız görünüş)", () => {
  const k = yeniAkisKoy("dugumlu", 0, c);
  const a = evGorunum(k, c);
  assert.equal(a.seviye, 1);
  const b = evGorunum({ ...k, yer: k.yer + c.evYeri, calisan: k.calisan + 3 }, c);
  assert.equal(b.seviye, 2);
  assert.ok(b.figur > a.figur);
  assert.equal(evGorunum({ ...k, yer: k.yer + 50 * c.evYeri }, c).seviye, 3);
});

test("yapiBedeli: sunucu formülüyle aynı; en üst seviyede null", () => {
  const k = yeniAkisKoy("dugumlu", 0, c);
  assert.deepEqual(yapiBedeli(k, c, "ev"), { odun: c.yapilar.ev.odun, demir: 0, emek: c.yapilar.ev.emek });
  assert.equal(yapiBedeli({ ...k, depoSeviye: 99 }, c, "depo"), null);
});

test("bitenler: biten yapıyı bulur (yapım bitti duyurusu)", () => {
  const k = yeniAkisKoy("dugumlu", 0, c);
  assert.deepEqual(bitenler(k, { ...k, depoSeviye: 2 }), [{ yuva: "depo", seviye: 2 }]);
  assert.deepEqual(bitenler(k, k), []);
});
