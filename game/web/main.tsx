// Giriş: ana görünüm akan zaman paneli (KAON-0022). Gün esaslı Koy.tsx ve Plan.tsx dosyaları duruyor, buradan bağlantıları kesildi.
import { createRoot } from "react-dom/client";
import { Uygulama } from "./Uygulama.tsx";
import "./stil.css";
import "./gorsel/halk/halk.css";
import "./gorsel/gosterge/gosterge.css";
import "./koy.css";

document.title = "Kabile Online";
createRoot(document.getElementById("kok")!).render(<Uygulama />);
