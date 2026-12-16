// Vite'in `?raw` içe aktarması: SVG dosyaları sayfaya satır içi gömülür.
// Vite'in import.meta.glob işlevi (yalnızca render.ts kullanır).
interface ImportMeta {
  glob(desen: string, secenek?: Record<string, unknown>): Record<string, unknown>;
}
declare module "*?raw" {
  const metin: string;
  export default metin;
}
