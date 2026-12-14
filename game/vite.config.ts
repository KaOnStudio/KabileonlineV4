import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// Kök web/; çıktı game/dist (sunucu oradan sunar).
export default defineConfig({
  root: "web",
  plugins: [react()],
  build: { outDir: "../dist", emptyOutDir: true },
});
