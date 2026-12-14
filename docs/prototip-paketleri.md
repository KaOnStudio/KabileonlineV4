# Prototip paketleri ve npm betikleri

**Özet.** Beş çalışma, altı geliştirme paketi. Hepsi ücretsiz ve açık kaynak. Sunucu ve testler Node 24 ile derlenmeden çalışır; Vite yalnızca arayüzü derler. Yalnızca prototip için geçerlidir (KAON-0018).

**Denetim (2026-12-15, Asistan).** Geçici klasörde kuruldu, npm audit 0 açık verdi; Node 24.12 ile PGlite (PostgreSQL 17.5) açıldı, dosyaya yazıp yeniden okudu, aynı (köy, gün) çiftini reddetti; Fastify ve @fastify/static yanıt verdi; `vite --version` çalıştı. Denenmeyen: React ekranı ve TypeScript derlemesi. Kurulum hatasında `--force` ve `--legacy-peer-deps` kullanılmaz.

## Paketler

| Paket | Sürüm | Lisans | Tür | Neden |
| --- | --- | --- | --- | --- |
| `fastify` | 5.12.9 | MIT | çalışma | Sunucu; gelen isteği şemayla denetler |
| `@fastify/static` | 11.0.0 | MIT | çalışma | Derlenmiş arayüzü aynı sunucudan sunar; Fastify 5 ile denendi |
| `@electric-sql/pglite` | 0.3.16 | Apache-2.0 | çalışma | Ayrı kurulum istemeyen, süreç içinde çalışan PostgreSQL |
| `react` | 19.1.10 | MIT | çalışma | Ekranlar |
| `react-dom` | 19.1.10 | MIT | çalışma | React'i tarayıcıya bağlar; `react` ile aynı sürüm olmalı |
| `vite` | 7.3.8 | MIT | geliştirme | Arayüzü derler; Node 24 ile çalışır |
| `@vitejs/plugin-react` | 4.7.0 | MIT | geliştirme | Vite'a JSX desteği; Vite 7'yi kabul eden ilk kararlı sürüm |
| `typescript` | 5.9.3 | Apache-2.0 | geliştirme | Tür denetimi; `erasableSyntaxOnly` için en az 5.8 gerekir |
| `@types/node` | 24.3.0 | MIT | geliştirme | Node 24 türleri |
| `@types/react` | 19.1.8 | MIT | geliştirme | React türleri |
| `@types/react-dom` | 19.1.6 | MIT | geliştirme | React DOM türleri; `@types/react` 19 ister |

`npm audit fix` çalıştırılmaz; yeni açık çıkarsa CEO'ya bildirilir.

## Kurulum

Önce `game/package.json` yazılır (`"private": true`, `"type": "module"`, `"engines": { "node": ">=24" }` ve aşağıdaki betikler). Sonra şirket klasöründen:

```
npm --prefix game install --ignore-scripts --save-exact fastify@5.12.9 @fastify/static@11.0.0 @electric-sql/pglite@0.3.16 react@19.1.10 react-dom@19.1.10
npm --prefix game install --ignore-scripts --save-exact --save-dev vite@7.3.8 @vitejs/plugin-react@4.7.0 typescript@5.9.3 @types/node@24.3.0 @types/react@19.1.8 @types/react-dom@19.1.6
```

`--ignore-scripts` sorun çıkarmaz: esbuild ve rollup'ın Windows dosyaları kurulum betiğiyle değil, isteğe bağlı bağımlılık olarak iner; yine de "eksik platform paketi" hatası çıkarsa `--omit=optional` kullanılmadığına bakılır, `game/node_modules` ve `game/package-lock.json` silinip iki komut yinelenir. Kilit dosyası oluştuktan sonra temiz kurulum: `npm --prefix game ci --ignore-scripts`.

## Betikler

```json
"test": "node --test",
"typecheck": "tsc",
"build": "vite build",
"dev": "npm run build && node server/main.ts --deneme"
```

- Çağrı: `npm --prefix game run dev` (ötekiler aynı biçimde). `dev` izlemez; değişiklikten sonra durdurulup yeniden başlatılır.
- `node --test`, `*.test.ts` dosyalarını kendisi bulur. `test` adlı klasör açılmaz, içindeki yardımcı dosyalar da test sanılır. Hiç test bulunmazsa komut yine başarılı biter; teslimde test sayısına bakılır.
- Yerleşim: `server/` (kural çekirdeği dahil), `web/`, `vite.config.ts`. Vite ayarı: `root: "web"`, `build.outDir: "../dist"`, `build.emptyOutDir: true`.
- `node_modules`, `dist` ve PGlite veri klasörü commit edilmez.

## tsconfig

Tek dosya; `include`: `server`, `web`, `vite.config.ts`. `compilerOptions`:

- **Tür silme için:** `erasableSyntaxOnly`, `verbatimModuleSyntax`, `allowImportingTsExtensions`, `noEmit` (hepsi `true`); `module: "NodeNext"`, `target: "ES2024"`.
- **Genel:** `strict: true`, `skipLibCheck: true`, `jsx: "react-jsx"`, `lib: ["ES2024", "DOM", "DOM.Iterable"]`, `types: ["node"]`.
- **Koda etkisi:** `enum`, `namespace` ve kurucuda alan tanımı yok; tür içe aktarımı `import type` ile; yerel dosya uzantısıyla çağrılır (`./gun.ts`). Node `.tsx` çalıştırmaz; kural ve sunucu `.ts` kalır, `.tsx` yalnızca `web/` içindedir. Node tür denetlemez, bu yüzden `typecheck` ayrıca çalıştırılır.

## Bilerek alınmayanlar

`tsx`, `ts-node`, `vitest`, `nodemon`, `concurrently` (Node 24 ve tek komut yeter), `@fastify/cors` (tek adres), `zod` (Fastify'ın şema denetimi yeter), `pg` ve ORM (PGlite'ın parametreli sorgusu yeter), `dotenv`, `eslint`, `prettier` (prototipte gereksiz).
