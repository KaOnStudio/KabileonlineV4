// Vite'in `?raw` içe aktarması: SVG dosyaları sayfaya satır içi gömülür.
declare module "*?raw" {
  const metin: string;
  export default metin;
}
