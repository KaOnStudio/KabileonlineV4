# ADR-0011: Veri erişimi Npgsql + Dapper, taşıma elle yazılmış SQL

- Durum: **öneri** (KAON-0024 Aşama 2). Patron onaylayana kadar bağlayıcı değildir.
- Ayrıntı: [iskelet-tarifi.md](../iskelet-tarifi.md), bölüm 2 ve 4.

## Bağlam

Dil .NET oldu (ADR-0001). .NET'te iki yaygın yol var: EF Core ya da sürücü üstünde ince bir eşleyici. Sunucunun veritabanı işi küçük ama özeldir: tek yazıcının danışma kilidi, `LISTEN/NOTIFY`, `INSERT ... ON CONFLICT DO NOTHING`, iki tablonun `(an, sira_no)` ile birleşik sırası, her girdide tek işlemde beş yazma. Patron'un iskeletten beklentisi bu kalıpların açık ve okunur durmasıdır (P8).

## Karar

- **Npgsql + Dapper.** SQL kodda açık durur; her işlem sınırı elle yazılır. Dapper yalnızca sonucu kayda eşler.
- **Taşıma:** numaralı, gömülü SQL dosyası çifti (`NNNN_ad.sql`, `NNNN_ad.geri.sql`) ve paketsiz küçük bir taşıyıcı. Her adım geri alınabilir; üç adımlı taşıma kuralı aynen geçerlidir.
- **Köy durumu** iskelette sürümlü (`durum_sema`) tek JSONB satırıdır. Ayrık tablolara bölmek, gerektiğinde bir taşımadır.

## Alternatifler

- **EF Core:** Patron iş uygulamalarından tanıyor; CRUD ve taşıma üretimi hazır gelir. Ama burada değişiklik izleyici, neyin ne zaman yazıldığını gizler; özel SQL kalıplarının çoğu yine ham SQL ister; model ve SQL iki ayrı kaynağa döner. Oyuncu hesabı, ittifak yönetimi gibi kural dışı CRUD büyürse çekirdeğe dokunmadan o kenarda değerlendirilebilir.
- **Yalnızca Npgsql (eşleyicisiz):** bağımlılık bir eksik, ama her okumada elle sütun eşleme; kazanç küçük, gürültü büyük.
- **Hazır taşıma kütüphanesi (DbUp, FluentMigrator):** DbUp geri adımı desteklemez; FluentMigrator SQL'i C# içine taşır. İhtiyaç ~80 satırlık bir taşıyıcıdır.

## Sonuçlar

- Olumlu: Her yazma ve kilit, kodu okuyan için görünür; `psql` ile aynı SQL denenir. İki küçük, uzun ömürlü paket.
- Olumsuz: SQL ve eşleme elle yazılır; tablo değişince sorgular elle güncellenir. Önlem: sorgular depo sınıflarında toplanır, entegrasyon testleri gerçek PostgreSQL'de koşar.
- Olumsuz: JSONB durum, sütun düzeyinde kısıt ve dizin vermez. Sorgu ihtiyacı doğunca ilgili alan ayrı sütuna taşınır.
