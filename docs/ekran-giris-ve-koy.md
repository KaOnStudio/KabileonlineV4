# Giriş ve köy ekranı: oyuncu gözünden taslak (KAON-0036, KT1)

Durum: **öneri, Patron onaylamadı.** KT1'de arayüz tasarımcısı ve web uzmanı bu belgeden uygular. Davranış ve sözler [koy-ekrani.md](koy-ekrani.md) belgesindedir; bu belge onları tekrarlamaz, yerleşimi ve önceliği kurar. Ekrandaki sözler yer tutucudur, nihai metin `game-design-narrative` uzmanınındır. Ekran görüntüleri 1366×768 ve 390×844 alınır (Varsayım: yükseklikler QA'nın varsayılanı).

## Özet
- Giriş ekranı tek soruya cevap verir: "Bu ne, nasıl girerim?" Ad, motto, köyden bir görsel ve tek ana düğme. Oturumu geçerli oyuncu giriş ekranını görmez, doğrudan köyüne girer.
- Köyde dört katman vardır: 1. kaynak şeridi ve hız, 2. sahne, 3. bina paneli, 4. ikincil bilgiler. Doluluk yalnızca şeritte görünür; sahnede havada çubuk kalmaz.
- Sahnede yalnızca kurulmuş ya da yapımda olan bina çizilir. Her binanın tek bir etiketi vardır ve etiket binayla aynı kaptadır. Binaların gövde kutuları kesişmez.
- Bugünkü 3×3 sık ızgara bu kuralı sağlayamaz; yerleşim aralığı büyür (3. bölüm).

## 1. Giriş ekranı
**Hedef:** Oyunu tanımak ve tek dokunuşla köye yol almak. **Tetikleyen an:** Oturumu olmayan biri adresi açar. **Bittiği nokta:** Yeni oyuncu halk seçiminde, dönen oyuncu köyünde. **Süre (tahmin):** Yeni oyuncu 30-60 sn, dönen oyuncu 10-15 sn.

İlk 10 saniyede görünen, öncelik sırasıyla:
1. Oyunun adı "Kabile Online" (sayfanın tek `h1` başlığı).
2. Motto: "El emeği, göz nuru online strateji oyunu". Kısaltılmaz, her genişlikte tam görünür.
3. Köyden bir sahne: oyunun kendi render varlıklarıyla kurulmuş, güneşli, işçili tek görsel. Süstür (`alt=""`). Yeni çizim gerekirse `art-assets` işidir; yer tutucu çizim kullanılmaz.
4. Tek ana eylem: [Köyünü kur] (dolu renkli tek düğme). Altında metin bağlantısı: "Hesabın var mı? Giriş yap".

**Kayıt ve giriş yöntemi (öneri):** En sade yol kullanıcı adı ve paroladır; e-posta sunucusu gerektirmez, kişisel veri toplamaz. Parolayı unutan oyuncu için e-posta isteğe bağlı bir alan olabilir. Karar CEO ve mimarındır. Gerçek hesap KT2'dedir; KT1'de form ve durumları kurulur, gönderim prototip oturumuna bağlanır (Varsayım).

| Durum | Ne görünür | Davranış |
| --- | --- | --- |
| Yeni oyuncu (kayıt) | Kullanıcı adı, parola ([Göster] düğmeli), [Köyünü kur] | Başarılıysa ara ekran olmadan halk seçimi ([koy-ekrani.md](koy-ekrani.md) 2. bölüm) |
| Dönen oyuncu (giriş) | Aynı form, düğme [Giriş yap]; altta "Yeni misin? Köyünü kur" | Köyü varsa köy, yoksa halk seçimi. Oturum geçerliyse bu ekran hiç açılmaz |
| Yükleniyor | Düğmede "Giriliyor…", düğme `aria-disabled`, form kilitli | Çift gönderim olmaz. Sahne görseli formu beklemez: önce düz zemin, ad ve form gelir |
| Alan hatası | Alanın altında yazı: "Bu ad alınmış, başka bir ad dene." | Odak ilk hatalı alana gider, yazılanlar silinmez, yalnızca renge dayanmaz |
| Sunucu hatası | Formun üstünde `role="alert"` kutusu ve [Yeniden dene] | Yazılanlar korunur. Sitem ve geri sayım olmaz |

Kayıt ile giriş aynı formdur; yalnızca başlık, düğme yazısı ve alttaki bağlantı değişir. İki ayrı sayfa açılmaz.

**1366 px:** 12 sütunlu ızgara, yan boşluk 48 px. Sütun 1-5: kâğıt renkli kart (en çok 440 px), içinde yukarıdan aşağı ad, motto, form, alt satırda küçük "KaonStudio". Sütun 6-12: köy görseli, kartın yüksekliğini tam doldurur, kırpılmaz. Kart dikeyde ortalanır; her şey 768 px yükseklikte kaydırmadan görünür.

**390 px:** Tek sütun, yan boşluk 16 px. Üstte köy görseli 180-200 px yükseklikte şerit olarak, köyün ortasından kırpılmış. Altında ad, motto, form; düğme tam genişlik, en az 48 px yükseklik. Gizlenen: geniş sahne (yerine kırpılmış şerit) ve alt satırdaki imza. Klavye açılınca görsel şeridi kayar, odaktaki alan ve düğme görünür kalır.

## 2. Köy ekranı: bilgi hiyerarşisi
**Cevapladığı soru:** Köyüm şimdi ne yapıyor, sırada ne var? Davranış [koy-ekrani.md](koy-ekrani.md) 3-6. bölümlerdedir.

| Kat | Öğe | Konum (1366 / 390) | Boyut sınıfı | Etkileşim |
| --- | --- | --- | --- | --- |
| 1 | Kaynak şeridi: her kaynakta simge, ad, "miktar/kapasite", aynı kapta doluluk çubuğu, "günde +n" | Üste yapışık tek satır / üste yapışık 2×2 | Büyük sayı, en az 16 px yazı; çubuk 4 px, sayının hemen altında | Yalnızca okunur; satır başlıklı tablo |
| 1 | Hız ve zaman: "Deneme hızı" (Duraklat, 1x…5x) | Şeridin sağ ucu / şeritte tek [Hız: 1x] düğmesi, seçenekler altta açılır | Küçük, 44 px yükseklik | `aria-pressed`; duraklatınca şeritte "Duraklatıldı" |
| 2 | Sahne | Şeridin altında, panel kapalıyken ortada (en çok 960 px) / tam genişlik | Ekranın en büyük alanı | Bina düğmeleri, yön tuşlarıyla gezilir |
| 3 | Bina paneli | Sağda 360 px sabit, sahne sola kayar / alttan, en çok yüksekliğin %60'ı | Orta | Esc ve [Kapat]; odak açan binaya döner |
| 4 | Sonraki hedef: "Sonraki hedef 2/5: … [Göster]" | Şeridin altında tek satır / aynı, uzunsa iki satır | Küçük | [Göster] paneli açar |
| 4 | Kurulabilir yapılar: "Kurulabilir: [Demirhane] [Saraçhane]" | Sahnenin altında tek satır / aynı | Küçük düğmeler, 44 px | Düğme o yapının panelini açar |
| 4 | Bildirim satırı (depo doldu, yapım bitti) | Hedef satırının yerinde 6 sn / aynı | Küçük | `aria-live="polite"`, yalnızca iki an |
| 4 | Hesap menüsü ([Çıkış]) | Şeridin en sağı / şeridin sağ üst köşesi, simgeli düğme | Küçük | Menü açar |

- Sahne, şerit ve hedef satırı 768 px yükseklikte kaydırmadan sığar. 390 px'te şerit ve hedef satırı en çok 140 px yer kaplar; sahnenin üst yarısı ilk bakışta görünür, gerisi kaydırılır.
- Panel açıkken seçili bina görünür kalır: 1366'da sahne sola kayar, 390'da sahne seçili bina panelin üstünde kalacak biçimde kaydırılır.
- Nüfus, yapı sırası ve işçi sayıları panelde kalır, şeride çıkmaz (açık soru 3).

## 3. Yerleşim kuralları
Hepsi Playwright'ta `getBoundingClientRect` ve görüntüyle ölçülebilir.

1. **Çakışma yok:** Her binanın gövde kutusu (görselin opak sınırı, render meta verisinden) komşu binanın gövde kutusuyla kesişmez; aralarında en az 4 px boşluk kalır. Bugünkü 3×3 sık izometrik ızgarada komşu sıralar yarım hücre aralıklı olduğundan bu tutmaz. Ya yerleşim aralığı büyür ya da sahne düzeni değişir; seçim UI ve web'in, ölçüt budur. Hesap uyarısı: 390 px'te dokuz bina sığsın diye bina yaklaşık 64-72 px'e iner.
2. **En küçük bina gösterimi 64 px genişliktir** (stil rehberindeki 48/64 açık sorusunun cevabı). Bina düğmesinin dokunma alanı en az 44×44 px'tir.
3. **Keskinlik:** Görsel doğal boyutunun üstünde büyütülmez: `naturalWidth ≥ gösterilen genişlik × devicePixelRatio`. Uygun boy `srcset` ile seçilir.
4. **Tek etiket bileşeni:** Her binanın bir etiketi vardır, bina düğmesiyle aynı kapta, gövdenin hemen altında, yatayda ortalı. En çok iki satır: ad ve seviye; ikinci satırda durum ("45 sn" ve ilerleme çubuğu ya da "duruyor"). Etiket kutusu başka binanın gövde kutusuyla kesişmez, sahne dışına taşmaz.
5. **Havada öğe yok:** Sahnede etiket dışında yazı, rozet ya da çubuk yoktur. Kalan süre ve çubuk etiketin içindedir; doluluk çubuğu yalnızca şerittedir.
6. **Yer tutucu yok:** Yarı saydam, kesik çizgili ya da boş dörtgen çizilmez. Kurulmamış bina sahnede yer almaz, "Kurulabilir" satırında durur. Zemin tek parça, opak bir görseldir; görsel yoksa düz opak renk.
7. **Tek görsel hattı:** Sahnede yalnızca render varlıkları kullanılır; aynı sahnede render ile SVG karışmaz. Eksik render KT1 için engeldir, `art-assets`'e gider.
8. **İşçiler:** Bir binada en çok 3 figür, binanın kendi taban alanı içinde. "×7" gibi yazılar sahneden kalkar; sayı panelde ve binanın erişilebilir adındadır.
9. **Erişilebilirlik (WCAG 2.2 AA):** Metin karşıtlığı en az 4,5:1, simge, çubuk ve odak çerçevesi en az 3:1. Durum hep yazıyla da verilir. 320-390 px'te yatay kaydırma yoktur. `prefers-reduced-motion` açıkken zıplama ve figür hareketi durur.

## 4. Bugünkü köy ekranından kaldırılan ve taşınanlar
`game/web/KoySahne.tsx` üzerinden:

| Bugün | Ne olur |
| --- | --- |
| `doluluk-rozet` (Depo ve Ambar üstünde simge ve çubuk) | Kaldırılır; doluluk şeritte |
| `rozet` "kurulabilir" ve `bos` sınıfı (kurulmamış yuvada düşüş çizimi) | Kaldırılır; yapı "Kurulabilir" satırına taşınır |
| `binaSvg` düşüş çizimi (render yoksa SVG) | Kaldırılır (kural 7) |
| Yuva başına `karo` zemin parçaları | Tek parça zemin görseli |
| Ayrı `yapim-cubuk` ve süre `rozet`i | Etiketin ikinci satırında birleşir |
| `rozet dolu` | Etiketin ikinci satırında "duruyor" |
| `yuva-yazi` | Etiket bileşeninin ilk satırı |
| `isciler`: en çok 5 figür ve `isci-sayi` "×n" | En çok 3 figür, "×n" kalkar |
| Bina kutusunun render boyutundan (`r.gen`, `r.yuk`) hücreyi aşabilmesi | Kutu kural 1 ve 2'ye göre sınırlanır |
| `ziplama` | Kalır; azaltılmış harekette kapalı |
| Ev panelindeki [Birlik kur] | KT1'de yerinde kalır; yeri KT3'te açık |

## 5. Kabul denetim listesi
Her madde dört görüntüde (2 ekran × 2 genişlik) evet/hayır ile bakılır; durum görüntüleri ayrıca alınır.

1. Girişte ad, motto ve tek dolu renkli düğme kaydırmadan görünüyor mu?
2. Girişte motto kesilmeden, tam okunuyor mu?
3. Giriş hata görüntüsünde hata alanın altında yazıyla duruyor ve yazılan ad korunmuş mu?
4. Köyde her kaynağın miktarı, kapasitesi ve günlük hızı kaydırmadan okunuyor mu?
5. Hiçbir bina başka bir binanın üstüne binmiyor mu?
6. Bina görsellerinin hiçbiri bulanık değil mi (kural 3 ölçümü geçti mi)?
7. Her etiket kendi binasının hemen altında mı; binasından ayrık duran etiket, rozet ya da çubuk yok mu?
8. Sahnede yarı saydam, kesik çizgili ya da boş dörtgen yok mu?
9. Doluluk çubuğu yalnızca şeritte mi?
10. Panel açıkken seçili bina görünür kalıyor mu?
11. 390 px'te tüm düğmeler ve binalar en az 44×44 px mi, yatay kaydırma yok mu?
12. Hiçbir yazı taşmıyor, kesilmiyor ya da başka öğenin altında kalmıyor mu?
13. Klavye odağı bir binadayken odak çerçevesi açıkça görünüyor mu?
14. Gri tonlu görüntüde "dolu", "duruyor" ve kalan süre yazıyla okunuyor mu?
15. "Yükleniyor" ve "Bağlantı yok" görüntülerinde eski sayılar yeniymiş gibi görünmüyor mu?

## Açık sorular
1. Kayıt yöntemi: kullanıcı adı ve parola önerisi; e-posta isteğe bağlı mı olsun? (CEO ve mimar)
2. Oyun saati ve gece: şeritte gösterilecek mi? Gece kuralının ekranda nasıl görüneceği kural belgesinde açık.
3. Nüfus şeride çıkmalı mı? Bugün panelde; KT3'te ilk on dakikanın akışına göre karar verilir.
4. Giriş ekranı görseli mevcut renderlardan kurulabiliyor mu, yoksa yeni sahne mi gerekiyor? (`art-assets`)
