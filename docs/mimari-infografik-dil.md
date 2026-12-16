# Mimari infografiği: görsel dil notu (KAON-0031)

**Durum: öneri.** Yeni stil kararı yok. Çizgi, kâğıt, soluk metin ve zemin renkleri [stil-rehberi.md](stil-rehberi.md) ve [gorsel-dil.md](gorsel-dil.md) dosyalarından aynen alındı. Bu belgeye "öneri" yazılan her şey teknik belgeye uyarlama için eklendi, Patron onayı bekler.

## KAON-0034 güncellemesi (ADR-0012 öneri; komut yolu kararı S1 Patron'da)
Yalnız değişenler; geri kalan KAON-0031 düzeni aynen durur.
- Ana yoldaki dördüncü kutu **"N oyun işçisi"** oldu (aynı yer, aynı tür: işlem). Metni: dünya 256 bölüm, her bölümün tek yazıcısı, sahiplik PG danışma kilidiyle. "Tek yazıcı" yalnız bölüm başına anlamında geçer.
- Yeni, kutusuz şerit (y 536-560): iki taraflı olay zinciri "gönder: saldıran bölüm → varış: hedef bölüm → dönüş: saldıran bölüm" (iki kesik, açık uçlu ok: olay, bekleme yok) ve "Bekleyen komut: bekliyor → başladı / iptal" notu. Bileşen eklenmedi; yalnız ADR-0012'deki akış.
- Başlık satırları: sabit sayılar (hedef oyuncu, havuz tavanları, `max_connections`) kaldırıldı; ölçüm sayıları [server/yuk-sonuclari/2026-12-16-olcekli.md](../server/yuk-sonuclari/2026-12-16-olcekli.md) belgesine bağlandı. "ADR-0012 öneri; komut yolu kararı (S1) Patron'da" notu başlıkta. PostgreSQL kutusunda ölçülen darboğaz adıyla yazılı (WAL yazımı). Kapasite ya da süre sayısı çizilmedi.
- Ana kararlar: 0005 "Üç rol, tek ikili" (yazıcı kısmı 0012'ye geçti), 0012 satırı eklendi (öneri).
- Çizilmeyenler: işletme ekibi'nın 45 sn kapanış ve WebSocket 30 sn notları SVG'de yoktu, eklenmedi; belgelerde korunur.

## Özet
- Tek sayfa SVG, düz renk, filtre ve gradyan yok, dış kaynak yok, sistem yazı tipi.
- Okuma soldan sağa ve üstten alta; dönüş yolu alttan sağdan sola.
- Bileşen türü renkle ve biçimle birlikte verilir (gri tonda okunur). Tür adı her kutuda yazıyla da durur.
- Eşzamanlı ok: düz çizgi, dolu uç. Eşzamansız ok: kesik çizgi, açık uç.
- Tüm metin çiftleri WCAG AA metin eşiği 4,5 üstünde; çizgi ve çerçeveler 3 üstünde.
- Mimarinin içeriği (hangi ok eşzamanlı, işletme ekibi katmanı ne yapar) mimari belgeden alınır; burada uydurulmadı.

## Tuval ve okuma yönü
- `viewBox="0 0 1240 780"`, `width="100%"`, `role="img"` ve `<title>`. Zemin `#fffdf8` düz dikdörtgen. Dış kenar boşluğu 40.
- Okuma: 1 → 2 → 3 ... numaralı daireler (öneri: r 12, dolgu `#2a2118`, rakam `#fffdf8`, 14 kalın). Ana yol üst satırda soldan sağa, dönüş yolu alt satırda sağdan sola.
- Telefonda (öneri): SVG ölçeklenir ama 14 birimlik yazı küçülür; sarmalayıcı HTML'de `min-width: 900px` ve yatay kaydırma tercih edilir.

## Yerleşim ızgarası (öneri)
5 sütun, her biri 200 geniş, 40 boşluk: x = 40, 280, 520, 760, 1000. Satırlar:

| Satır | y, yükseklik | S1 | S2 | S3 | S4 | S5 |
| --- | --- | --- | --- | --- | --- | --- |
| 0 | 96, 100 | | | Zamanlı olaylar | | |
| 1 (ana yol) | 236, 120 | Oyuncu/istemci | API | Gelen kutusu | N oyun işçisi | PostgreSQL |
| 2 (dönüş) | 396, 120 | | WebSocket geçidi | boş (ok geçer) | RabbitMQ | Outbox |
| Not şeridi | 530-565 | Olay zinciri (x 40-580) | | | Bekleyen komut notu (x 680) | |
| Şerit | 580, 90 | işletme ekibi işletme katmanı: x 40 → 1200, tam genişlik | | | | |

Başlık y 40 (28 kalın). Gösterge (renk ve ok anahtarı) y 690-750, sol hizalı. Sıra, okların kesişmemesi için seçildi; mimari belge farklı bir akış söylerse sıra o belgeye uyar, kural (soldan sağa, dönüş altta) kalır.

## Renk kodları
Çizgi her türde `#2a2118`, 3 birim dış çerçeve. Metin `#2a2118`. Dolgular [gorsel-dil.md](gorsel-dil.md) paletindeki mevcut hex'lerdir; halk vurgusu (`#e3b341`, `#e8a04a`) infografikte kullanılmaz, çünkü bu renkler halk anlamı taşır.

| Tür | Dolgu | Biçim | Tür yazısı |
| --- | --- | --- | --- |
| Kalıcı durum (PostgreSQL, outbox) | `#cfe3e0` | silindir (üstte elips) | "kalıcı durum" |
| Mesajlaşma (RabbitMQ, gelen kutusu, WebSocket geçidi) | `#f1d3b0` | uçları tam yuvarlak kutu (`rx` yükseklik/2) | "mesajlaşma" |
| İşlem (API, N oyun işçisi, zamanlı olaylar, işletme ekibi işletme katmanı) | `#fffdf8` | köşeli dikdörtgen | "işlem" |
| Dış sistem (oyuncu/istemci) | `#efe4d0` | köşeli, içte ikinci çerçeve 1,5 birim `#5b4b3a`, 6 birim içeride | "dış sistem" |
| Açık soru (mimari belgede onaylanmamış her kutu) | `#fffdf8` | kesik çerçeve `stroke-dasharray` 4 4, renk `#8a1c1c` | "açık soru" ve `?` |

- Tür ataması öneridir; mimari belge bir bileşeni başka türde adlandırırsa o geçerlidir. Gelen kutusu ve outbox için sınıf belgeye göre seçilir.
- Kırmızı-yeşil çifti yok. Açık soru yalnızca renkle değil kesik çerçeve, `?` ve yazıyla da işaretlenir.
- Gri tonda dolgular birbirine yakın (parlaklık yaklaşık 0,68-0,98); ayrımı biçim ve tür yazısı taşır, renk yardımcıdır.

## Yazı tipi ve boyut
- `font-family="system-ui, 'Segoe UI', Arial, sans-serif"`. `@font-face`, dış font ve `<style>` içinde `@import` yok.
- Sıra (birim): başlık 28 kalın; bölge adı 18 kalın; tür yazısı ve ayrıntı 14; ok etiketi 14; gösterge 14. 14 altı yok. Sayılar yalnızca bu sırada, ara boyut eklenmez.
- Metin `<text>` olarak SVG'de kalır (aranabilir, seçilebilir). Not: [stil-rehberi.md](stil-rehberi.md) "metin çizimin içine gömülmez" der; o kural oyun varlıkları içindir, bu belge bir diyagramdır. Çelişki değil ama yazıya geçirildi.
- Ok etiketi, oku keserse `#fffdf8` düz dikdörtgen üstüne yazılır (dolgu, kenarlıksız).

## Ok ve çizgi stili
| Ok | Çizgi | Uç |
| --- | --- | --- |
| Eşzamanlı (çağrı bekler) | düz, 3 birim, `#2a2118` | dolu üçgen, 10 × 10 |
| Eşzamansız (kuyruk, olay, bekleme yok) | `stroke-dasharray` 8 5, 3 birim, `#2a2118` | açık "V", 2 birim çizgi |
| Aynı işlem içinde (öneri: PostgreSQL ↔ outbox) | düz, 3 birim, iki yönlü yok; çift çerçeve bitişik kutular | yok |

- Dirsekler dik açı, köşe `round`. Çizgiler kutu kenarının ortasına bağlanır. Aynı ızgara hattında iki ok üst üste binmez.
- Kesik çizgi dizisi 2 2 kullanılmaz (Yamalı motifiyle karışır).
- Her okta etiket: eylemin adı (fiil), 14 birim.

## Simge kuralı
- Kutu başına en çok bir simge, sol üstte, 24 × 24, çizgi 2 birim `#2a2118`, dolgusuz. Yalnızca daire, dikdörtgen, çizgi, üçgen, yay.
- Telifli simge, simge kütüphanesi ve üçüncü taraf logo yok. Dış sistem logosu çizilmez, ad yazılır.
- Öneri eşleştirme: istemci = ekran (dikdörtgen + alt çizgi); API = iki ters ok; gelen kutusu = tepsi (üç çizgi); oyun işçisi = tek dolu daire; PostgreSQL = silindir; zamanlı olaylar = daire içinde iki ibre; outbox = yukarı ok + tepsi; RabbitMQ = yatay iki çizgi arası üçgen; WebSocket geçidi = iki yay; işletme ekibi katmanı = üç yatay çizgi.

## Kontrast (WCAG AA)
Tablo [gorsel-dil.md](gorsel-dil.md) satırları ve elle hesap (aynı yöntem, `#e4eedf` ile 13,2 doğrulandı). Ekranda yoklanmadı. Metin eşiği 4,5, çizgi ve çerçeve 3.

| Çift | Oran | Eşik |
| --- | --- | --- |
| Metin `#2a2118` / `#fffdf8` | 15,5 (kayıtlı) | 4,5 geçti |
| Metin `#2a2118` / `#cfe3e0` | yaklaşık 11,8 | 4,5 geçti |
| Metin `#2a2118` / `#f1d3b0` | yaklaşık 11,0 | 4,5 geçti |
| Metin `#2a2118` / `#efe4d0` | yaklaşık 12,5 | 4,5 geçti |
| Soluk metin `#5b4b3a` / `#fffdf8` (yalnız zeminde, dolguda değil) | 8,2 (kayıtlı) | 4,5 geçti |
| Çizgi ve ok `#2a2118` / `#fffdf8` | 15,5 | 3 geçti |
| Çerçeve `#5b4b3a` / `#fffdf8` | 8,2 | 3 geçti |
| Açık soru çerçevesi `#8a1c1c` / `#fffdf8` | 7,4 üstü (kayıtlı değer `#efe4d0` üstünde; `#fffdf8` daha açık) | 3 geçti |
| Numara dairesi `#fffdf8` / `#2a2118` | 15,5 | 4,5 geçti |

Dolgular zeminle düşük kontrastlıdır (açık tonlar); kutuyu seçilir kılan 3 birimlik `#2a2118` çerçevedir, dolgu değil.

## Yapılmayacaklar
- Filtre (gölge, bulanıklık), gradyan, desen dolgusu, 1 birimden ince çizgi.
- Dış kaynak: harici font, resim, CDN, `<image href>`, `<script>`. Tek dosya, kendi içinde.
- Anlamı yalnızca renkle vermek; kırmızı-yeşil çifti.
- Halk vurgu renkleri, kubbe, sivri çatı, düğüm ve yama motifi; oyun varlıklarından kopya.
- Gerçek kişi adı, anahtar, adres ya da imza; yalnızca "KAON" ve "KaonStudio". Telifli simge ve logo.
- Mimari belgede olmayan bileşen, ok ya da sayı eklemek.

## Açık noktalar
1. Gelen kutusu, outbox ve işletme ekibi katmanının tür ataması mimari belgeye göre doğrulanmalı.
2. Telefonda okunurluk (yatay kaydırma önerisi) ekranda yoklanmadı.
3. Not şeridi metni (14 birim, zemin üstünde `#2a2118`, kontrast 15,5) ekranda yoklanmadı; dar ekranda zincir satırı yatay kaydırma ister.
4. Dolgu renkleri halk açık tonlarıyla aynı hex; halk anlamı taşımaz, ama Patron ayrı bir nötr palet isterse değişir.
