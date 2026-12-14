# Tasarım ilkeleri

## Özet

- Belge, her yeni mekanik, anlatı ve akış kararını sınayan on ilkeyi tutar. Her ilkenin bir sınama sorusu vardır: "evet" geçti, "hayır" kaldı.
- İlkelerin dayanağı Patron'un KAON-0001 kararları ve numaralı yanıtlarıdır. Dayanağı Patron'dan gelmeyen tek kural, ilkeler çekişince gelen sıradır.
- Çekişme sırası ("önce 1-3, sonra 4-6, en sonda 7-10") ekibin önerisidir; Patron onaylamadı.
- Beş çekişme (uyku ile şehir düşmesi, emek ile sıfırdan başlama, emek ile ırk ilişkisi, kısa süre ile düzenli ödül, güçlüye baskı ile iyi oyuncuya ödül) Patron'un yanıtını bekler; bunlara bağlı mekanik "bilgi yetmiyor" der.
- Savaşa, geç katılana ve ırk ilişkisine uygulanışı [gerilimler.md](gerilimler.md) dizininde.

## Giriş

Patron'u en çok gülümseten üç şey, kendi sözleriyle:

1. Slogan: "El emeği göz nuru online strateji oyunu".
2. "Arkadaşla kurgularken aklımızdan geçenler."
3. "Oyunumu oynayan kullanıcıları gördükçe gelen o mutluluk."

## Nasıl kullanılır?

Her yeni mekanik, anlatı ve akış kararına aşağıdaki sorular sorulur; konuya değmeyen soru atlanır. "Evet" geçti, "hayır" kaldı demektir. Kalan mekanik değiştirilir; ilke, mekaniği geçirmek için değiştirilmez.

## İlkeler

Dayanak sütununda "yanıt", Patron'un [numaralı yanıtıdır](patrona-sorular.md#yanıtlananlar); "0001", KAON-0001'de belirlediği ilkelerdir (`CLAUDE.md`, "Oyun").

| # | İlke | Sınama sorusu | Dayanak |
| --- | --- | --- | --- |
| 1 | Amaç gülümsetmektir, para kazanmak değil. | Gelir ve giriş sayısı hiç ölçülmeseydi de bunu ekler miydik? | 0001, yanıt 4 |
| 2 | Günde yarım saat ile bir saat yeter. | Bu kadar süre ayıran oyuncu bundan geri kalmadan yararlanabilir mi? | 0001 |
| 3 | Öne emek geçirir; para ya da araç geçirmez. | Oyuncuyu başkasının önüne geçiren kazanç, kendi oyun içi emeğinden mi geliyor? | 0001, yanıt 4 |
| 4 | Oyun kimse için bitmez. | Yıllar sonra da, son şehrini kaybeden için de oyun sürüyor mu? | yanıt 5, 7 |
| 5 | Şehir düşebilir, ama çok zor. | Şehir yalnızca uğraştırıcı bir kuşatmayla mı düşürülebiliyor? | yanıt 7 |
| 6 | Asker değerlidir. | Her yeni birlik için teçhizat ve yiyecek hazırlanıyor, nüfus veriliyor mu? | yanıt 7 |
| 7 | Savaş olabildiğince gerçeğe yakındır; sayı tek başına kazandırmaz. | Sonucu gerçek savaştaki nedenler mi (hazırlık, konum, hava, duruş, ikmal) belirliyor? | 0001, yanıt 7 |
| 8 | Birden çok strateji geçerlidir. | Bunu seçmeyen oyuncunun da başarıya giden bir yolu kalıyor mu? | 0001 |
| 9 | Üçüncü güç yapay zekânındır; mantıklı davranır, en çok güçlüyü zorlar, bazen ödüllendirir. | Davranışının mantıklı bir nedeni var mı ve baskısı, varsa, güçlüye daha mı ağır? | 0001, yanıt 8, 9 |
| 10 | Irklar arası ilişki herkesi ilgilendirir. | İlişkinin durumu ırktaki bütün oyuncuları etkiliyor mu? | yanıt 8 |

Bu ilkelerin savaşa, geç katılana ve ırk ilişkisine nasıl uygulandığı: [gerilimler.md](gerilimler.md).

## İlkeler çekişirse

**Öneri:** Üst sıradaki önce gelir. Bu sırayı Patron vermedi, biz öneriyoruz: önce oyunun amacı ve adilliği (1-3), sonra oyuncunun kalıcılığı ve kaybı (4-6), en sonda savaşın ve dünyanın işleyişi (7-10).

Örnek: gerçekçi bir savaş kuralı günlük süreye sığmıyorsa kural sadeleşir. Patron'un "mümkün olduğunca" sözü de buna yer bırakır.

Şu çekişmeleri sıra çözmez; [Patron'un yanıtını](patrona-sorular.md#karar-bekleyenler) bekler:

| Çekişme | Soru |
| --- | --- |
| Oyuncunun uykusu ve uzun arası (2) ile şehrin düşebilmesi (5) | 6, 26 |
| Emeğin karşılığı (3) ile sıfırdan başlamak (4) | 21 |
| Emeğin karşılığı (3) ile ırk ilişkisinin herkesi etkilemesi (10) | 23 |
| Kısa günlük süre (2) ile düzenli oynayana ödül (9) | 24 |
| Güçlüye baskı ile iyi oyuncuya ödül (ikisi de 9) | 25 |

Sonucu bu yanıtlara ya da başka bir açık soruya bağlı olan mekaniğe "geçti" denmez, "bilgi yetmiyor" denir.
