import { cpSync } from "node:fs";
import { resolve } from "node:path";
import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Kök web/; çıktı game/dist (sunucu oradan sunar).
// Sanat karşılaştırma sayfası ve render dosyaları derlemeye girmez; dist/gorsel altına olduğu gibi kopyalanır.
const sanatKopyala = () => ({
  name: "sanat-kopyala",
  closeBundle() {
    for (const alt of ["ornek", "render"]) cpSync(resolve("web/gorsel", alt), resolve("dist/gorsel", alt), { recursive: true });
  },
});

export default defineConfig({
  root: "web",
  plugins: [react(), sanatKopyala()],
  build: { outDir: "../dist", emptyOutDir: true },
});
