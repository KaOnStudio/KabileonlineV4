// Uygulama kabuğu (KAON-0036): oturum yoksa Giris, sonra Akis (halk seçimi ve köy).
import { useEffect, useRef, useState } from "react";
import { Akis } from "./Akis.tsx";
import { ekranCoz, girisDogrula, ORNEK_HATA, oturumSil, oturumVarMi, oturumYaz } from "./girisSaf.ts";
import { t } from "./metin.ts";
import { Giris, type GirisAlanHatasi, type GirisKip } from "./ui/Giris.tsx";

const oturumVar = (): boolean => { try { return oturumVarMi(localStorage); } catch { return false; } };

// KT2'de gerçek oturumla değişecek: gerçek hesap yok, gönderim prototip oturumu açar (yalnız bu tarayıcıda).
// Eşzamansız imza, KT2'deki sunucu çağrısının yerini tutar; hata fırlatırsa Giris sunucu hatasını gösterir.
async function oturumAc(ad: string): Promise<void> {
  try { oturumYaz(localStorage, ad); } catch { /* depolama kapalı: oturum yalnız bu sayfada */ }
}

export function Uygulama() {
  const ekran = ekranCoz(location.search, oturumVar());
  const durum = ekran.tur === "giris" ? ekran.durum : null;
  const [oturum, setOturum] = useState(ekran.tur === "akis");
  const [kip, setKip] = useState<GirisKip>("kayit");
  const [yukleniyor, setYukleniyor] = useState(durum === "yukleniyor");
  const [alanHatasi, setAlanHatasi] = useState<GirisAlanHatasi | null>(durum === "hata" ? ORNEK_HATA : null);
  const [sunucuHatasi, setSunucuHatasi] = useState<string | null>(durum === "sunucu-hata" ? t("giris.sunucu_hata") : null);
  const kilit = useRef(false); // çift gönderimi, yeniden çizimi beklemeden keser

  // Görüntü kipinde "yazılan ad korunmuş" görünsün diye örnek ad alana yazılır (alanlar denetimsiz, yalnız URL kipi).
  const ornekAd = durum !== null;
  useEffect(() => {
    const a = document.getElementById("giris-ad") as HTMLInputElement | null;
    if (ornekAd && a && a.value === "") a.value = "Ayşe";
  }, [ornekAd]);

  // [Hesap] için şimdilik: prototip oturumunu kapatıp girişe döner (tam sayfa yükleme; adres temizlenir).
  const hesap = () => { try { oturumSil(localStorage); } catch { /* depolama kapalı */ } location.assign(location.pathname); };
  if (ekran.tur === "koy-ornek") return <Akis ornekKoy durum={ekran.durum} onHesap={hesap} />;
  if (oturum) return <Akis onHesap={hesap} />;

  const gonder = async (ad: string, parola: string) => {
    if (kilit.current) return;
    const h = girisDogrula(ad, parola);
    setAlanHatasi(h);
    setSunucuHatasi(null);
    if (h) return;
    kilit.current = true;
    setYukleniyor(true);
    try {
      await oturumAc(ad);
      history.replaceState(null, "", location.pathname);
      setOturum(true);
    } catch {
      setSunucuHatasi(t("giris.sunucu_hata"));
      setYukleniyor(false);
    } finally {
      kilit.current = false;
    }
  };

  return (
    <Giris
      kip={kip} yukleniyor={yukleniyor} alanHatasi={alanHatasi} sunucuHatasi={sunucuHatasi}
      onGonder={(ad, parola) => void gonder(ad, parola)}
      onKipDegis={() => { setAlanHatasi(null); setSunucuHatasi(null); setKip((k) => (k === "kayit" ? "giris" : "kayit")); }}
    />
  );
}
