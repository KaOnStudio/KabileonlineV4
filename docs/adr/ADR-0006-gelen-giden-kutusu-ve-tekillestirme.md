# ADR-0006: Gelen kutusu, giden kutusu ve tekilleştirme

- Durum: **değişti: [ADR-0012](ADR-0012-olceklenen-olay-isleme.md)** (KAON-0034, öneri; Patron onayı S1'de). Önceki durum: öneri (KAON-0024).
- Not (KAON-0034): Tekillik, tek işlemde etki, giden kutusu ve geç olay kuralı aynen kalır. Değişen: sıra anahtarına `kok_sira_no` eklenir, yani `(an, kok_sira_no, sira_no)`; gelen kutusu ve olay satırları `bolum` taşır ve sıra bölüm içinde tamdır.
- Ayrıntı: [sunucu-mimarisi-akislar.md](../sunucu-mimarisi-akislar.md), bölüm 4.1 ve 5.

## Bağlam

Aynı komut iki kez gelebilir (çift tıklama, yeniden deneme). RabbitMQ iletiyi "en az bir kez" teslim eder. İşçi kapalıyken gelen komutlar ve zamanı gelen olaylar, kendi anlarının sırasıyla çözülmelidir.

## Karar

- **Gelen kutusu (PostgreSQL):** `(oyuncu, istek kimliği)` tekil. İkinci gelen ilk sonucu alır; aynı kimlik farklı gövdeyle reddedilir.
- **Komutun anı API'nin kabul anıdır** (PostgreSQL saati). İşçi komutları ve vakti gelen olayları `(an, sıra no)` ile tek sırada birleştirir. Geç kaydedilen komutun etki anı `max(kabul anı, son işlenen an)` olarak saklanır.
- **Tam bir kez etki:** girdinin "işlendi" işareti, durum, yeni olaylar ve giden olaylar tek veritabanı işlemindedir.
- **Giden kutusu (outbox):** aktarıcı satırı yayıncı onayıyla RabbitMQ'ya verir; ileti kimliği satır kimliğidir. Tüketiciler bu kimlikle tekilleştirir; etkisi olan tüketici kimliği etkisiyle aynı işlemde yazar, YZ'nin komut istek kimliği olay kimliğinden türetilir.

## Alternatifler

- **Komutun anı = işçinin işlediği an:** basit, ama işçi kapalıyken savunanın erken komutu, sonraki saldırıdan sonra çözülür. Adil zaman bozulur.
- **Doğrudan RabbitMQ'ya yayımlama (giden kutusu yok):** durum yazıldı, ileti gitmedi (ya da tersi) olabilir.
- **Tüketicide tekilleştirme yok, "tam bir kez" teslime güvenmek:** RabbitMQ bunu sağlamaz.

## Sonuçlar

- Çift etki yalnızca tek bir kurala bağlıdır: her yazma, nedeni olan girdiyle aynı işlemde.
- Gelen ve giden kutusu büyür; günler sonra özetlenip silinir (süre doğrulanacak).
- Tekrar oynatma etki anını saklanan satırdan okur, aynı sonucu verir.
