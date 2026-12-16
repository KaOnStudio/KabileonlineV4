// Üst bilgi şeridi ve hedef satırı: yalnız sunum (KAON-0036). Durum yok; hız 0 = duraklatma.
// Kaynak simgeleri sayfada bir kez gömülü sprite'tan gelir (#k-<anahtar>); yeni simge çizilmez.
import metin from "./koy-metin.json" with { type: "json" };
import "./belirtecler.css";
import "./ortak.css";
import "./ust-bilgi.css";
import "./durum.css"; // köy yükleniyor / bağlantı yok sayfası; UstBilgi köy paketinde olduğu için bu da gelir

export interface UstBilgiKaynak {
  anahtar: string;
  ad: string;
  miktar: number;
  kapasite: number;
  gunluk: number;
}
export interface UstBilgiProps {
  kaynaklar: UstBilgiKaynak[];
  gunMetni: string;
  hiz: number;
  hizlar: number[];
  onHiz(h: number): void;
  onHesap(): void;
  hedef?: { metin: string; onGoster(): void };
}

export function UstBilgi({ kaynaklar, gunMetni, hiz, hizlar, onHiz, onHesap, hedef }: UstBilgiProps) {
  // Tek düğme, döngü: sıradaki hıza geçer.
  const sira = hizlar.indexOf(hiz);
  const sonraki = hizlar.length ? hizlar[(sira + 1) % hizlar.length] : hiz;
  const hizMetni = hiz === 0 ? metin.duraklatildi : `${hiz}x`;
  const isaret = (n: number) => (n >= 0 ? `+${n}` : `${n}`);

  return (
    <header className="ust-bilgi">
      <h1 className="sr-only">{metin.baslik}</h1>
      <div className="ust-bilgi__serit">
        <ul className="ust-bilgi__kaynaklar">
          {kaynaklar.map((k) => {
            const oran = k.kapasite > 0 ? Math.min(1, Math.max(0, k.miktar / k.kapasite)) : 0;
            return (
              <li key={k.anahtar} className="ust-bilgi__kaynak">
                <span className="ust-bilgi__satir">
                  <svg className="ust-bilgi__simge" viewBox="0 0 24 24" aria-hidden="true">
                    <use href={`#k-${k.anahtar}`} />
                  </svg>
                  <span className="sr-only">{k.ad}: </span>
                  <span className="ust-bilgi__miktar">
                    {k.miktar}/{k.kapasite}
                  </span>
                  <span className="ust-bilgi__gunluk">
                    {isaret(k.gunluk)}
                    {metin.gunluk}
                  </span>
                </span>
                <span className="ust-bilgi__cubuk" aria-hidden="true">
                  <span style={{ width: `${Math.round(oran * 100)}%` }} />
                </span>
              </li>
            );
          })}
        </ul>
        <div className="ust-bilgi__kontrol">
          <span className="ust-bilgi__gun">{gunMetni}</span>
          <button type="button" className="ust-bilgi__dugme" aria-pressed={hiz === 0} onClick={() => onHiz(sonraki)}>
            {metin.hiz}: {hizMetni}
          </button>
          <button type="button" className="ust-bilgi__dugme" onClick={onHesap}>
            {metin.hesap}
          </button>
        </div>
      </div>
      {hedef ? (
        <button type="button" className="ust-bilgi__hedef" onClick={hedef.onGoster}>
          {hedef.metin}
        </button>
      ) : null}
    </header>
  );
}
