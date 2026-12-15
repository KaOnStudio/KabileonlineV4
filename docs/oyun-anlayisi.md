# Bu oyunu böyle anlıyoruz

Direktif: KAON-0023; KAON-0027 ile güncellendi. Durum: **öneri.** Patron 10 soruyu yanıtladı (KAON-0027); belgenin tamamı henüz onaylanmadı (P10). Bütün sayılar varsayımdır.

## Özet

- Kabile Online, anlık 500 aktif oyuncunun (P11) tek dünyada, "Dünya" adlı dünyada (P9) yaşadığı, zamanın hiç durmadığı bir tarayıcı strateji oyunudur. Oyun günü 24 saattir, gece de üretim akar; iki kısa giriş yapan, sürekli girenin ilerlemesinin en az %85'ine ulaşır (P1).
- Aynı anda birçok iş sürer: yapı ve teçhizat işleri, yoldaki ordular ve kervanlar, bilim ve kültür işleri. Oyuncu 3-5 hamle sonrasını planlar; düz kuyruk ve sürekli emir verdiren monotonluk yoktur (P3).
- Savaşta köyün savunması ön plandadır; yağma gündüz vardır, gece yoktur, pahalıdır ve onursuz sayılır (P2). Oyuncu köy dışına ticaret ve dünya olaylarıyla çekilir; ün buralardan gelir (P7). Taht yavaş yavaş gelir, her çağın en iyileri sıralanır (P8).
- Bilim ana dal ve köye özgü kıvılcımlardan oluşur; yay ipi, ok başı ve gövde gibi alt kalemler ayrı bulunur ve üretilir; ekipmanın seviyesi ve dağıtımı aynı sayıdaki ordunun sonucunu değiştirir (P6). Kadimler dünyayı izleyen yapay zekâdır; ilk sürümde kural tabanlıdır, sonra yerel dil modeline evrilir (P5).
- Görsel yön izometrik 2.5B'dir; çıta Travian ve Forge of Empires'tır (P4). Bu belge görsel üretimi anlatmaz: [gorsel-yon.md](gorsel-yon.md) ve sanat ekibinin planı.
- Eski belgelerle çelişkiler [oyun-anlayisi-celiskiler.md](oyun-anlayisi-celiskiler.md) dosyasındadır: KAON-0027 ile 18 çelişki, KAON-0023'ten 13. Patron'a **3 yeni açık soru** (S-A, S-B, S-C) var.

## Kısaltmalar

- **P1-P11:** Patron'un KAON-0027 kararları. Sözleri: [oyun-yonu.md](oyun-yonu.md#yeni-kararlar-kaon-0027-2026-12-16).
- **Tf1-Tf6:** Patron'un ilk tarifinin altı maddesi ([dinamikler](oyun-anlayisi-dinamikler.md#2-dinamikler)). KAON-0023'te bunlara P1-P6 deniyordu; yeni P numaralarıyla karışmasın diye değiştirildi.
- **S-A, S-B, S-C:** bu belgedeki yeni açık sorular (aşağıda).

## Belgenin yolları

| Konu | Belge |
| --- | --- |
| Oyuncunun ilk 10 dakikası, ilk haftası, bir ayı; kural uzmanına notlar | [oyun-anlayisi-yolculuk.md](oyun-anlayisi-yolculuk.md) |
| On dinamik (akan üretim, sıralar, savaş, ticaret, ittifak, taht, kadimler), birbirini etkilemesi, en az giren oyuncunun haftası | [oyun-anlayisi-dinamikler.md](oyun-anlayisi-dinamikler.md) |
| Eski belgelerle çelişkiler (KAON-0027: 18, KAON-0023: 13) | [oyun-anlayisi-celiskiler.md](oyun-anlayisi-celiskiler.md) |
| Eksik uzmanlıklar ve üç dalgalı kurma planı | [oyun-anlayisi-kadro.md](oyun-anlayisi-kadro.md) |
| Teknik gereği: akan üretim, olay sırası, yük, VPS | [oyun-anlayisi-teknik.md](oyun-anlayisi-teknik.md) |
| Ayrıntılı tasarım (başka kalem yazıyor; içeriği burada yok): oynanış, yağma ve önceden emir, bilim ve ekipman, ün ve çağ | [oynanis-taslagi.md](oynanis-taslagi.md), [yagma-ve-onceden-emir.md](yagma-ve-onceden-emir.md), [bilim-ve-ekipman.md](bilim-ve-ekipman.md), [un-ve-cag.md](un-ve-cag.md) |

## Patron'un yanıtları (KAON-0027)

On bir kararın tam sözleri [oyun-yonu.md](oyun-yonu.md) dosyasındadır; burada her sorunun hangi karara denk geldiği ve önerimizden farkı yazılıdır. "Fark" sütunu yalnızca Patron önerimizden ayrıldığında ya da öneriyi genişlettiğinde doldurulur.

| Soru (KAON-0023 numarası) | Yanıt | Karar | Önerimizden fark |
| --- | --- | --- | --- |
| 1. Günde bir hesap 06.00'da, akan üretimle yer değiştirsin mi? | Gün 24 saattir, gece de üretim akar | P1 | Yok. Soru, "gece de üretim akar" sözüyle yanıtlanmış sayıldı (Tahmin: Patron 06.00 hesabını ayrıca anmadı) |
| 2. Kaç giriş yeter? | İki kısa giriş yapan, sürekli girenin ilerlemesinin en az %85'ine ulaşır | P1 | Yok; öneri artık karardır |
| 3. Kral sıralaması destek sıralaması mı? | Taht yavaş yavaş gelir; oyun büyüdükçe kabileler büyür, krallıklar doğar; her çağın en iyileri sıralanır, ölçüt çağa göre değişir: önce güç, sonra bilim, kültür vb. | P8 | **Farklı.** Destek sıralaması önerisi yanıtlanmadı; yerine çağ sıralaması geldi. İkisinin ilişkisi açık (S-A, S-B) |
| 4. İzleyen YZ ne olsun? | Kadimler | P5 | Yok. "Sesi anlatıcı, hile gözcüsü yönetim aracı" kısmı Patron'a sorulmadı, öneri kaldı |
| 5. Bilim: ağaç mı, kıvılcım mı? | Ana dal ve köye özgü kıvılcımlar onaylı, ama detaylı: alt kalemler de bilimle bulunur ve üretilir | P6 | **Genişledi.** Alt kalem, seviye ve dağıtım eklendi; bizim "etki küçük kalsın" cümlemiz P6 ile gerilimli |
| 6. Çok köy; yeni köy hakkını ün mü açsın? | Evet. Ün daha çok ticaretten ve küresel olaylardan kazanılır. Savunma ön plandadır, köye saldırı zor; oyuncular dışarı çıkmalı | P7 | **Farklı.** Biz ünü kültürden (şenlik) getirmiştik; Patron ticaret ve küresel olaydan istedi |
| 7. Tek dünyada mı yaşasınlar? | Tek dünya, adı "Dünya" | P9 | Ad Patron'un. "Yeni gelen yaşıtlarının bölgesine düşer" kısmı yanıtlanmadı, öneri kaldı |
| 8. Yağma olsun mu? | Gündüz evet, gece hayır; köyün savunması olmalı; gündüz yağma kadimleri etkilemez; yağma kolay olmamalı (savaşçı eşyaları pahalı); ölen askerin eşyaları karşı tarafa ganimet kalır; yağma onursuz hamledir (moral, deneyim, onur kaybı) | P2 | **Farklı.** Gece hayır (bizde bedelle mümkün kalıyordu); "sık yağmalayan kadimlerin gözüne girer" düştü; moral ve onur kaybı yeni. "Yalnızca depo fazlasından alır" öneri olarak kaldı |
| 9. 1000 oyuncu günde mi, aynı anda mı? | Anlık 500 aktif oyuncu | P11 | **Farklı.** Biz 1000 günlük, akşam 300 eşzamanlı demiştik |
| 10. Dil modeli ücretli hizmet olabilir mi? | İlk sürüm kural tabanlı; oyun oturduktan sonra yerel dil modeline evrilir, mimari buna kapı bırakır | P5 | **Farklı.** Biz dış hizmet ve aylık tavan dedik; Patron yerel model dedi. Tavan sorusu düştü (Tahmin: yerel modelde ücretli hizmet yok) |

KAON-0022 ve KAON-0025'in karar listesinden gelen iki karar bu on sorunun dışındadır:

| Madde | Yanıt | Karar | Önerimizden fark |
| --- | --- | --- | --- |
| Önceden emir (KAON-0022, AZ3) | Evet; amaç strateji kurdurmak; oyun 3-5 hamle sonrasının planlanmasını destekler; prototipten sonraya bırakılmaz, tasarımın merkezindedir | P3 | **Farklı.** Biz "evet ama prototipten sonra" demiştik |
| Görsel yön (KAON-0025) | İzometrik 2.5B onaylandı; mevcut örnekler çok zayıf; çıta Travian ve Forge of Empires | P4 | Yön tavsiyemiz kabul; **üretim hattı çıtaya göre yeniden değerlendirilir** (vektör parça seti kalitede yetmeyebilir) |

Oyun günü ve gece (AZ1, AZ2) soruları P1 ile, oyun anlayışı belgesinin onayı P10 ile, eşzamanlı hedef P11 ile yanıtlandı. P10: Patron bu belgeyi henüz okumadı; belge bu kararlarla güncellendi, onay ayrıca istenecek.

## Bu güncellemede neyi değiştirdik

- Üretim sırası "en çok iki iş bekler" düz kuyruk varsayımı kalktı (P3).
- Ünün kaynağı kültür yerine ağırlıkla ticaret ve dünya olayları oldu; şenlik küçük pay verir (P7).
- Yağmanın kuralları Patron'un sözüyle yazıldı; "sık yağmalayan kadimlerin gözüne girer" önerisi çıkarıldı (P2).
- İlk haftada ve ayda kral sıralaması kalktı; yerine çağ sıralaması geldi, taht sonradan gelir (P8).
- 1000 oyuncu yerine anlık 500 aktif oyuncu (P11); kadro tablosunda "görsel üretim kurulmuyor" satırı sanat ekibine bağlandı (P4).
- Kadimlerin yapay zekâsı: ilk sürüm kural tabanlı, mimari yerel dil modeline kapı bırakır (P5).

## Patron'a açık sorular

Önerimiz her sorunun yanındadır; "evet" demen öneriyi kabul eder.

| # | Soru | Önerimiz |
| --- | --- | --- |
| S-A | Çağ sıralamasının birincisi kral mı olur, yoksa kralı hâlâ halkın desteği mi belirler (KAON-0006)? | Kral desteğiyle seçilsin; çağ sıralaması yalnızca onur ve aday eşiği versin. Sıralama tek başına taht vermesin |
| S-B | Çağ nedir (takvim süresi mi, dünyanın ilerleme eşiği mi) ve sıralamada oyuncu mu kabile mi yer alır? | Çağ, dünyanın ilerleme eşiğiyle değişsin; ilk çağda oyuncu, kabileler büyüyünce kabile sıralansın. [un-ve-cag.md](un-ve-cag.md) yazılınca ayrıntı gelir |
| S-C | Yağma gece yapılamıyor (P2). Yağma dışı saldırı (fetih, kuşatma) gece hâlâ KAON-0006'daki bedelle (yolda kayıp, kadim cezası) yapılabilir mi? | Yapılabilsin; bedel aynen kalsın. Yalnızca yağma gece kapalı olsun |

Daha önce sorulup yanıt bekleyen ve buraya dokunan sorular: 22 (ırklar arası ittifak), 26 (uzun ara), 27 (ticaret sınırı), 30 (taht ne verir), 47 (uyku saati); [patrona-sorular](patrona-sorular.md#karar-bekleyenler). Taht sorusu (30) P8 ile birlikte okunmalıdır.

Bu belgenin Patron'a gidecek önemli notu: P10'a göre belgenin tamamı henüz onaylanmadı. Onaylanana kadar kadro kurulmaz ([oyun-anlayisi-kadro.md](oyun-anlayisi-kadro.md)).
