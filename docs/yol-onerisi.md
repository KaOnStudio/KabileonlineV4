# İlk kilometre taşına yol önerisi

## Özet

- İlk kilometre taşı (yalnızca belge) yedi adımdır; her adım öncekinin kararına dayanır. 1. adım bitti. 2. adımda ilkeler onaylandı (KAON-0015); gece kuralı ile kurgu yönü Patron'da.
- Patron'a iki durak gösterilir: 2. adımdan (ilkeler) ve 4. adımdan (oyun kuralları) sonra.
- En riskli üç konu: üçüncü gücün büyümesi, savaşta çok etken, kapsam.

## Adımlar

Direktif: KAON-0001, KAON-0003 ile güncellendi. Öneridir; tarih verilmedi, sıra verildi. Her adım bir öncekinin kararına dayanır.

| Sıra | Belge | Sahibi | Dayandığı | Bitti sayılması için |
| --- | --- | --- | --- | --- |
| 1 (bitti) | [Eski sürüm inceleme raporu](eski-surum-inceleme.md) ve [yeniden verilecek tasarım kararları](fark-analizi.md) | `game-design-systems` | Eski depo, Patron'un anlatımı | Her tespit dosyasıyla birlikte; tahminler işaretli |
| 2 (kısmen onaylandı) | [Tasarım ilkeleri](tasarim-ilkeleri.md) (onaylandı); [gece kuralı](gece-kurali.md), [gerilimler](gerilimler.md), [üç kurgu yönü](kurgu-yonleri.md) (Patron'da) | `game-design-systems` | 1, Patron'un yanıtları | Her yeni mekanik bu sayfayla sınanabilir |
| 3 | Dünya ve üç fraksiyon | `game-design-narrative` | 2 | Her fraksiyonun kimliği, sesi ve motifi belli; gerçek kişiye işaret yok |
| 4 | Oyun kuralları: ekonomi, harita, savaş, üçüncü güç, ittifak | `game-design-systems` | 2, 3 | En az iki farklı strateji ayakta kalıyor; örnek savaş elle hesaplanabiliyor |
| 5 | Oynanış akışları ve ekran listesi | `game-design-player-experience` | 4 | Olağan bir gün 30-60 dakikaya sığıyor |
| 6 | Karakterler ve senaryolar | `game-design-narrative` | 3, 4, 5 | Her senaryo var olan bir kuralı ve akışı kullanıyor |
| 7 | Tutarlılık okuması ve Patron'a sunum | `ceo` | 1-6 | Belgeler birbiriyle çelişmiyor; tek özet var |

## Patron'a gösterilecek iki durak

1. **2. adımdan sonra:** ilkeler yanlışsa en ucuz düzeltme burada yapılır.
2. **4. adımdan sonra:** savaş ve üçüncü güç oyunun kimliğidir; akış ve senaryo bunların üstüne kurulur.

## En riskli üç konu

- **Üçüncü gücün en iyi oyuncuya göre büyümesi.** Yanlış kurulursa bir oyuncunun başarısı geride kalan herkesi cezalandırır. 4. adımda örneklerle sınanmalı.
- **Savaşta çok etken.** Yükselti, hava, konum, teçhizat ve duruş hep birlikte okunmaz hâle gelebilir. Oyuncu kaybettiğinde nedenini anlamalı.
- **Kapsam.** Bu bir hobi projesi. Her belge "ilk sürümde var" ve "sonra" diye ikiye ayrılır.

## İş takibi

Öneri: GitHub Projects. Ücretsizdir ve ürün depolarıyla aynı yerdedir; ikinci bir araç aynı bilgiyi iki yerde tutmak olur. Şirket içi iş kaydı `ledger/` altında kalır, panoda yalnızca belgeler ve ürün işleri görünür.

## Sonrası

- **Geliştirme:** Teknoloji önerisi ve geliştirme ekibi, Patron'un kararıyla (2026-12-15) prototip için öne alındı (KAON-0016). Sınır bellidir: orta halli tek bir VPS, abartısız bir mimari.
- **Müzik:** Müzik KAON'un sorumluluğundadır. Uzmanı ilk müzik işi gelince alınır; prototipte müzik yoktur.
