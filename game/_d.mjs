import fs from "node:fs";
const d0 = new URL("./web/gorsel/render/", import.meta.url);
const m = JSON.parse(fs.readFileSync(new URL("manifest.json", d0), "utf8"));
function dim(f) {
  const b = fs.readFileSync(new URL(f, d0));
  const t = b.toString("latin1", 12, 16);
  if (t === "VP8X") return [b.readUIntLE(24, 3) + 1, b.readUIntLE(27, 3) + 1];
  if (t === "VP8L") { const v = b.readUInt32LE(21); return [(v & 0x3fff) + 1, ((v >> 14) & 0x3fff) + 1]; }
  return [b.readUInt16LE(26) & 0x3fff, b.readUInt16LE(28) & 0x3fff];
}
const fs2 = fs.readdirSync(d0).filter((f) => /^(agil-duglumu-s1|ev-yamali-s3|depo-yamali-s2|isci|zemin|tarla-yamali-s1)/.test(f) && f.endsWith(".webp"));
for (const f of fs2) console.log(f, dim(f).join("x"));
console.log(Object.keys(m).filter((k) => !/s[123]$/.test(k)).join(","));
for (const k of Object.keys(m)) if (/^(isci|zemin|ev-yamali|depo-yamali|tarla-yamali)/.test(k)) console.log(k, JSON.stringify([m[k].boyut_1x, m[k].boyut_3x, m[k].taban_px]));
