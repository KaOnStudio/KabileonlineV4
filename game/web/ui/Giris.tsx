// Giriş ekranı: yalnız sunum (KAON-0036). Durum ve sunucu çağrısı yok; web bağlar.
// Alanlar denetimsizdir (yazılanlar tarayıcıda kalır, hatada silinmez); "Göster" yalnız DOM türünü çevirir.
import { useEffect, useRef, type FormEvent } from "react";
import metin from "./giris-metin.json" with { type: "json" };
import "./belirtecler.css";
import "./giris.css";

const genis = new URL("../gorsel/render/giris/giris-genis.webp", import.meta.url).href;
const dar = new URL("../gorsel/render/giris/giris-dar.webp", import.meta.url).href;

export type GirisKip = "kayit" | "giris";
export interface GirisAlanHatasi {
  alan: "ad" | "parola";
  mesaj: string;
}
export interface GirisProps {
  kip: GirisKip;
  yukleniyor: boolean;
  alanHatasi?: GirisAlanHatasi | null;
  sunucuHatasi?: string | null;
  onGonder: (ad: string, parola: string) => void;
  onKipDegis: () => void;
}

export function Giris({ kip, yukleniyor, alanHatasi, sunucuHatasi, onGonder, onKipDegis }: GirisProps) {
  const adRef = useRef<HTMLInputElement>(null);
  const parolaRef = useRef<HTMLInputElement>(null);
  const kayit = kip === "kayit";

  // Odak ilk hatalı alana gider.
  useEffect(() => {
    if (alanHatasi) (alanHatasi.alan === "ad" ? adRef.current : parolaRef.current)?.focus();
  }, [alanHatasi]);

  function gonder(e: FormEvent) {
    e.preventDefault();
    if (yukleniyor) return;
    onGonder(adRef.current?.value ?? "", parolaRef.current?.value ?? "");
  }

  const adHata = alanHatasi?.alan === "ad" ? alanHatasi.mesaj : null;
  const parolaHata = alanHatasi?.alan === "parola" ? alanHatasi.mesaj : null;

  return (
    <main className={`giris${yukleniyor ? " giris--yukleniyor" : ""}`}>
      <picture className="giris__resim">
        <source media="(max-width: 767px)" srcSet={dar} />
        <img src={genis} alt="" width={2732} height={1536} />
      </picture>

      <header className="giris__baslik">
        <h1>{metin.baslik}</h1>
        <p className="giris__motto">{metin.motto}</p>
      </header>

      <form className="giris__form" onSubmit={gonder} noValidate aria-busy={yukleniyor}>
        {sunucuHatasi ? (
          <div className="giris__sunucu-hata" role="alert">
            <p>
              <strong>{metin.hataOnek}</strong> {sunucuHatasi}
            </p>
            <button type="submit" className="giris__ikincil" aria-disabled={yukleniyor}>
              {metin.yenidenDene}
            </button>
          </div>
        ) : null}

        <div className="giris__alan">
          <label htmlFor="giris-ad">{metin.kullaniciAdi}</label>
          <input
            ref={adRef}
            id="giris-ad"
            name="ad"
            type="text"
            autoComplete="username"
            autoCapitalize="none"
            spellCheck={false}
            readOnly={yukleniyor}
            aria-invalid={adHata ? true : undefined}
            aria-describedby={adHata ? "giris-ad-hata" : undefined}
          />
          {adHata ? (
            <p className="giris__hata" id="giris-ad-hata">
              {adHata}
            </p>
          ) : null}
        </div>

        <div className="giris__alan">
          <label htmlFor="giris-parola">{metin.parola}</label>
          <input
            ref={parolaRef}
            id="giris-parola"
            name="parola"
            type="password"
            autoComplete={kayit ? "new-password" : "current-password"}
            readOnly={yukleniyor}
            aria-invalid={parolaHata ? true : undefined}
            aria-describedby={parolaHata ? "giris-parola-hata" : undefined}
          />
          {parolaHata ? (
            <p className="giris__hata" id="giris-parola-hata">
              {parolaHata}
            </p>
          ) : null}
          <label className="giris__goster">
            <input
              type="checkbox"
              onChange={(e) => {
                if (parolaRef.current) parolaRef.current.type = e.currentTarget.checked ? "text" : "password";
              }}
            />
            <span>{metin.parolaGoster}</span>
          </label>
        </div>

        <button
          type="submit"
          className="giris__ana"
          aria-disabled={yukleniyor}
          onClick={(e) => {
            if (yukleniyor) e.preventDefault();
          }}
        >
          {yukleniyor ? metin.yukleniyor : kayit ? metin.kayitDugme : metin.girisDugme}
        </button>

        <p className="giris__alt">
          {kayit ? metin.kayitAlt : metin.girisAlt}{" "}
          <button type="button" className="giris__baglanti" onClick={onKipDegis} aria-disabled={yukleniyor}>
            {kayit ? metin.kayitAltBaglanti : metin.girisAltBaglanti}
          </button>
        </p>
      </form>

      <p className="giris__imza">{metin.imza}</p>
    </main>
  );
}
