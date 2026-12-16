# Belge dizini

## Özet

Her belge için tek satır: yol, ne içerdiği, son güncelleyen direktif. Belgeyi yazan ya da bölen satırını günceller. Önce buraya, sonra belgenin özetine bakılır. Bölünmüş belgede asıl ad dizin olarak kalır.

## Karar ve ilke

| Belge | Ne içeriyor | Son direktif |
| --- | --- | --- |
| [oyun-yonu.md](oyun-yonu.md) | Patron'un bağlayıcı kararları, sınırlar; en yenisi KAON-0027'nin P1-P11 kararları (oyun günü, yağma, önceden emir, görsel yön, kadimler, bilim, ün, taht, dünya adı, 500 oyuncu); oyunla ilgili her iş önce bunu okur | KAON-0027 |
| [patrona-sorular.md](patrona-sorular.md) | Açık sorular, önerilerimiz ve Patron'un verdiği yanıtlar; KAON-0022, 0023, 0025 karar listesi "yanıtlandı (KAON-0027)" | KAON-0027 |
| [acik-sorular-0027.md](acik-sorular-0027.md) | Liste: Patron'a gidecek açık sorular; S1-S7 ve S-A..S-C birleşik, 9 soru (Q1-Q9), harf ya da evet/hayır ile yanıtlanır | KAON-0027 |
| [tasarim-ilkeleri.md](tasarim-ilkeleri.md) | On iki ilke, sınama soruları, çekişince öncelik sırası | KAON-0017 |
| [yol-onerisi.md](yol-onerisi.md) | İlk kilometre taşının yedi adımı, duraklar, riskler, sonrası (geliştirme, müzik) | KAON-0016 |
| [ihtiyac-ve-uzmanlik.md](ihtiyac-ve-uzmanlik.md) | İlk günün uzmanlık ihtiyaçları ve ertelenenler | KAON-0010 |

## Güncel tasarım önerileri

| Belge | Ne içeriyor | Son direktif |
| --- | --- | --- |
| [oyun-anlayisi.md](oyun-anlayisi.md) | Öneri: oyunu nasıl anladığımızın özeti ve yol haritası; Patron'un 10 yanıtı (P1-P11) ve önerimizden farkları; 3 yeni açık soru (S-A, S-B, S-C). Patron'un belgenin tamamına onayı yok (P10) | KAON-0027 |
| [oyun-anlayisi-yolculuk.md](oyun-anlayisi-yolculuk.md) | Öneri: oyuncunun ilk 10 dakikası, ilk haftası, bir ayı; kural uzmanına notlar; kararlara göre düzeltildi | KAON-0027 |
| [oyun-anlayisi-dinamikler.md](oyun-anlayisi-dinamikler.md) | Öneri: on dinamik (akan üretim, sıralar, savaş ve yağma, ticaret, ittifak, taht, kadimler), birbirini etkilemesi, en az giren oyuncunun haftası | KAON-0027 |
| [oyun-anlayisi-celiskiler.md](oyun-anlayisi-celiskiler.md) | Liste: KAON-0027 kararlarıyla çelişen 18 eski karar ya da öneri (dosya, satır, yeni karar, yapılacak); KAON-0023'ün 13 çelişkisinin güncel durumu | KAON-0027 |
| [oyun-anlayisi-kadro.md](oyun-anlayisi-kadro.md) | Plan: eksik uzmanlıklar, üç dalgalı kurma planı; onay bekliyor | KAON-0027 |
| [oynanis-taslagi.md](oynanis-taslagi.md) | Öneri; Patron onayı bekliyor: P2, P3, P6, P7, P8 kararlarının oynanış taslağı ve birbirini etkilemesi (ayrı kalemde yazılıyor) | KAON-0027 |
| [yagma-ve-onceden-emir.md](yagma-ve-onceden-emir.md) | Öneri; Patron onayı bekliyor: yağma ve önceden emir kuralları (ayrı kalemde yazılıyor) | KAON-0027 |
| [bilim-ve-ekipman.md](bilim-ve-ekipman.md) | Öneri; Patron onayı bekliyor: bilim, alt kalemler, ekipman zinciri (yay örneği), seviye ve dağıtım (ayrı kalemde yazılıyor) | KAON-0027 |
| [un-ve-cag.md](un-ve-cag.md) | Öneri; Patron onayı bekliyor: ün kaynakları, çağ ve sıralama, taht (ayrı kalemde yazılıyor) | KAON-0027 |
| [oyun-anlayisi-teknik.md](oyun-anlayisi-teknik.md) | Öneri: tarifin teknik gereği (akan üretim, zamanlı olay sırası, 1000 oyuncu yükü, VPS), mevcut planla 11 çelişki, kadroyla eşleşmeyen iş alanları | KAON-0023 |
| [kurgu.md](kurgu.md) | Birleşik kurgu (3+2): döngü, iki halk, kadimler, üç sahne, yüzüncü gün, prototipten sonraki değişiklikler; yön karar, ayrıntılar öneri | KAON-0017 |
| [gece-korumasi.md](gece-korumasi.md) | Gündüz uyuyan ve yurt dışındaki oyuncu için uyku saati önerisi; onay bekliyor | KAON-0017 |
| [kurgu-yonleri.md](kurgu-yonleri.md) | Seçimin kaydı: 3+2 seçildi, Dünür Kapısı seçilmedi | KAON-0017 |
| [emek-zinciri.md](emek-zinciri.md) | İlk prototipin çekirdek kuralı; beş kural Patron'un kararı, sayılar deneme | KAON-0018 |
| [koy-akisi.md](koy-akisi.md) | Öneri: prototipin iki ekranı, 1., 3. ve 7. günün akışı, bir gün girmeyenin dönüşü, taslaklar, hata durumları, kural boşlukları | KAON-0017 |
| [sunucu-mimarisi.md](sunucu-mimarisi.md) | Kalıcı sunucu, bölüm 1-3 (Aşama 1 onaylı, 2026-12-16): Go, Rust ve .NET karşılaştırması (mimar Go önerdi, Patron .NET'i seçti), PostgreSQL, RabbitMQ ve Redis rolleri, işletme ekibi'yla katılınan ve ayrılan yerler, C4 bağlam, kapsayıcı ve bileşen diyagramları | KAON-0024 |
| [iskelet-tarifi.md](iskelet-tarifi.md) | Yürüyen iskeletin .NET tarifi: proje yapısı, sabit sürümlü paketler, tablo şeması ve taşıma, tek yazıcı döngüsü, yer tutucu içerik, birim ve entegrasyon testleri, 500 eşzamanlı yük denemesi, uzmanın tam komut listesi, sıralı kalemler | KAON-0024 |
| [sunucu-mimarisi-akislar.md](sunucu-mimarisi-akislar.md) | Öneri: kalıcı sunucu, bölüm 4-7: yedi akışın ortak yolu ve farkları, tutarlılık modeli (aynı anda varan saldırı, çift komut, giden kutusu, kapalı sunucu), WebSocket ve istemcide akan sayı, izleyen YZ'nin sınırı | KAON-0024 |
| [sunucu-mimarisi-isletme.md](sunucu-mimarisi-isletme.md) | Öneri: kalıcı sunucu, bölüm 8-9: 1000'den 10000 oyuncuya büyüme ve darboğaz, log, metrik ve iz, yayın topolojisi, işletme ekibi'ya sayılı istek listesi | KAON-0024 |
| [mimari.md](mimari.md) | Mimari doküman setinin giriş kapısı: özet, okuma rehberi (Patron, geliştirici, tasarımcı, işletme ekibi), çelişkiler. Parçaları: [mimari-hld.md](mimari-hld.md) (C4, sınırlar, topoloji), [mimari-kararlar.md](mimari-kararlar.md) (11 ADR tek tabloda, kaynak Patron kararı), [mimari-lld.md](mimari-lld.md) (.NET çözüm, sınıflar, hata/yeniden deneme), [mimari-akislar.md](mimari-akislar.md), [mimari-er.md](mimari-er.md), [mimari-sequence.md](mimari-sequence.md), [mimari-işletme ekibi.md](mimari-işletme ekibi.md), [mimari-infografik.svg](mimari-infografik.svg) | KAON-0031 |
| [adr/](adr/) | Karar kayıtları: ADR-0001 sunucu dili .NET (kabul edildi), öneri olarak 0002 PostgreSQL, 0003 RabbitMQ, 0004 Redis (ilk sürümde yok), 0005 tek yazıcı ve roller, 0006 gelen ve giden kutusu, 0007 gerçek zaman ve akan sayı, 0008 izleyen YZ sınırı, 0009 gözlemlenebilirlik ve yayın, 0010 bölge başına yazıcı (ertelenmiş), 0011 veri erişimi Npgsql + Dapper | KAON-0024 |
| [teknoloji-karari.md](teknoloji-karari.md) | Onaylı sunucu dili .NET (ADR-0001), istemci TypeScript/React; eski üç seçenek tarihçe; canlı oyunu emek yitirmeden değiştirme kuralları geçerli | KAON-0016, KAON-0024 |
| [gorsel-dil.md](gorsel-dil.md) | Görsel dil: iki halkın biçim ve motif farkı, palet, kontrast tablosu, seviye kuralı, bilinen sınırlar; dosyalar `game/web/gorsel/` | KAON-0022 |
| [akan-zaman-mimari.md](akan-zaman-mimari.md) | Öneri: köy ekranı için SVG/CSS ya da çizim kütüphanesi, sunucuda tembel hesap ve olay kuyruğu, hız çarpanı, istemci tahmini | KAON-0022 |
| [gorsel-yon-teknik.md](gorsel-yon-teknik.md) | Öneri: 2B, izometrik 2.5B ve 3B'nin istemci katmanına, telefona, harita ölçeğine ve indirmeye etkisi; PixiJS ve Three.js'e geçiş eşikleri | KAON-0025 |
| [gorsel-yon.md](gorsel-yon.md) | Öneri: 2B / izometrik 2.5B / 3B karşılaştırması ve tek tavsiye (vektör izometrik), tür örnekleri, altı üretim yöntemi tablosu, önerilen hat (parça setinden SVG), araçla seçenek; Patron onayı bekliyor | KAON-0025 |
| [stil-rehberi.md](stil-rehberi.md) | Öneri: 2:1 dimetrik ızgara, palet ilkesi, ışık ve ton kuralı, halk ayrımı, arayüzle uyum, yapılmayacaklar, Demirhane örnek teslim tarifi, gorsel-dil ile çelişkiler | KAON-0025 |
| [mimari-infografik-dil.md](mimari-infografik-dil.md) | Öneri: mimari infografiği için tuval, ızgara, tür renkleri, yazı, ok stili, simge, WCAG AA değerleri, yapılmayacaklar | KAON-0031 |
| [varlik-kayit.md](varlik-kayit.md) | Varlık kaynak ve lisans kaydı: kurallar, şablon, `game/web/gorsel/` dosyaları (özgün, KAON), Blender render dosyaları (6 satır, 43 dosya), Blender araç kaydı, kütüphane lisans notları | KAON-0027 |
| [uretim-plani.md](uretim-plani.md) | Öneri: Travian ve FoE çıtası altı ölçüt, SVG paftanın puanı, hat karşılaştırması (tavsiye Blender + Python), araç ve uzman girdisi; bölüm 8: ilk Blender render turunun puanı (6 ölçütün 6'sı en az 2) ve 6 maddelik düzeltme listesi | KAON-0027 |
| [gelistirme-plani.md](gelistirme-plani.md) | Öneri: işletme ekibi sınırı, kod öncesi kararlar, prototipin kalemleri, sahipleri ve maliyeti | KAON-0016 |
| [prototip-paketleri.md](prototip-paketleri.md) | Prototipin npm paketleri, sürümleri, kurulum komutları, betikleri ve tsconfig ayarları | KAON-0018 |
| [koy-ekrani.md](koy-ekrani.md) | Öneri: halk seçimi ve görünür köy ekranının metinle taslağı; kaynak şeridi, SVG sahne, bina paneli, sonraki hedef, iki bildirim anı, erişilebilirlik | KAON-0022 |
| [akan-zaman.md](akan-zaman.md) | Sürekli üretim: adım ve pay, hız çarpanı, Depo ve Ambar, iki halkın farkı, test örnekleri, çelişen eski kararlar ve AZ1-AZ3 soruları; sayılar deneme | KAON-0022 |
| [prototip-kurallari.md](prototip-kurallari.md) | Emek zincirinin kodlama eki: ret kodları, gün dönümü adımları, test için liste içerikleri ve sınır örnekleri | KAON-0018 |
| [../game/README.md](../game/README.md) | Çalışan prototip: kurma, açma, kapatma, baştan başlama, bilinen eksikler | KAON-0018 |
| [yasayan-anadolu.md](yasayan-anadolu.md) | Göçen ve yerleşen kavram önerisinin dizini; onaylanmadı, reddedilmedi, üç yönden biri | KAON-0015 |
| [yasayan-anadolu-dunya-ve-halklar.md](yasayan-anadolu-dunya-ve-halklar.md) | Özet, dünya, iki halk önerisi (Denkliler, Saçaklılar), oyuncunun farklı düşünmesi | KAON-0015 |
| [yasayan-anadolu-gelisen-kabile.md](yasayan-anadolu-gelisen-kabile.md) | Bilim, sanat ve kültürün gelişmesi, bir köyün üç günü, küçük ayrıntılar | KAON-0010 |
| [yasayan-anadolu-kadimler-ve-karar.md](yasayan-anadolu-kadimler-ve-karar.md) | Ad meselesi, kadimler, kral yarışı, sınama, karar listesi | KAON-0015 |
| [gece-kurali.md](gece-kurali.md) | Varış kuralı, gece saldırısının bedeli, hırsızlık, gece pazarı; onay bekliyor | KAON-0017 |
| [gerilimler.md](gerilimler.md) | Dokuz gerilimin dizini | KAON-0010 |
| [gerilimler-savas-ve-kayip.md](gerilimler-savas-ve-kayip.md) | N1-N6, G1 geç katılan, G2 savaş ve kısa oturum, G3 son şehir ve harabe | KAON-0010 |
| [gerilimler-irk-ve-kral.md](gerilimler-irk-ve-kral.md) | G4 ırk cezası, G5 kral yarışı, G6 kral ve üçüncü güç, G7 az savaş | KAON-0010 |
| [gerilimler-iki-halk.md](gerilimler-iki-halk.md) | G8 göçen ile yerleşenin dengesi, göç, mevsim, kuşatma; yalnızca bu ikili seçilirse geçerli | KAON-0015 |
| [gerilimler-gelisen-kabile.md](gerilimler-gelisen-kabile.md) | G9 gelişen kabilede geç katılan | KAON-0010 |
| [gerilimler-sonuc.md](gerilimler-sonuc.md) | Yanıtların tutarlılığı, Patron'a S1-S12, ilkelere öneriler (onaylandı, uygulandı) | KAON-0015 |

## Araştırma ve inceleme

| Belge | Ne içeriyor | Son direktif |
| --- | --- | --- |
| [piyasa-arastirmasi.md](piyasa-arastirmasi.md) | Piyasa raporunun dizini ve ana sonucu | KAON-0010 |
| [piyasa-bulgulari.md](piyasa-bulgulari.md) | On oyunun karşılaştırması, altı konu, 2010'dan bugüne | KAON-0010 |
| [piyasa-konumumuz.md](piyasa-konumumuz.md) | Fikrimizin yeri, öneriler, ilkelere etkisi (E kodları), bilinmeyenler | KAON-0010 |
| [piyasa-kaynaklari.md](piyasa-kaynaklari.md) | Kaynak kodları, türleri, tarihleri, adresleri | KAON-0010 |
| [arastirmanin-etkisi.md](arastirmanin-etkisi.md) | Piyasa bulgularından doğan üç öneri (E1-E3) | KAON-0010 |
| [halk-kulturu-arastirmasi.md](halk-kulturu-arastirmasi.md) | Doğrulanan ve kaynağı bulunamayan âdetler, "Yörük" adı | KAON-0010 |
| [eski-surum-inceleme.md](eski-surum-inceleme.md) | Eski oyunun kural raporunun dizini | KAON-0010 |
| [eski-surum-dongu-ve-ekonomi.md](eski-surum-dongu-ve-ekonomi.md) | Sürümler, döngü, ekonomi, binalar, birlikler, harita | KAON-0010 |
| [eski-surum-savas-ve-etkilesim.md](eski-surum-savas-ve-etkilesim.md) | Savaş çözümü, etkileşim, korunacaklar ve eskiyenler | KAON-0010 |
| [fark-analizi.md](fark-analizi.md) | Eski sürüm ile hedef arasındaki farklar, T1-T18 kararları | KAON-0010 |
| [inceleme-KAON-0031-kural.md](inceleme-KAON-0031-kural.md), [inceleme-KAON-0031-oyuncu.md](inceleme-KAON-0031-oyuncu.md), [inceleme-KAON-0031-kod.md](inceleme-KAON-0031-kod.md) | Mimari setin kural, oyuncu ve kod incelemeleri; bulgular mimari belgelere işlendi | KAON-0031 |

## Yerini yenisi alanlar (kayıt için)

| Belge | Ne içeriyor | Son direktif |
| --- | --- | --- |
| [kavram-revizyonu.md](kavram-revizyonu.md) | İki taslağın dizini; yerini yaşayan Anadolu aldı | KAON-0010 |
| [kavram-revizyonu-ortak-zemin.md](kavram-revizyonu-ortak-zemin.md) | Özet, iki taslak yan yana, ortak zemin | KAON-0010 |
| [kavram-revizyonu-taslak-a.md](kavram-revizyonu-taslak-a.md) | Taslak A: Kuytu | KAON-0010 |
| [kavram-revizyonu-taslak-b.md](kavram-revizyonu-taslak-b.md) | Taslak B: Yarım Kalan İşler | KAON-0010 |
| [kavram-revizyonu-sinama-ve-karar.md](kavram-revizyonu-sinama-ve-karar.md) | İki taslağın sınaması, tavsiye, yazılmamış kurallar, karar listesi | KAON-0010 |
| [kavram-taslaklari.md](kavram-taslaklari.md) | İlk üç taslak; hiçbiri seçilmedi | KAON-0010 |
| [uyuyan-oyuncu-onerisi.md](uyuyan-oyuncu-onerisi.md) | Kişisel gece sükûneti önerisi; yerini gece kuralı aldı | KAON-0010 |
