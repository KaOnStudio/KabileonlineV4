# ADR-0006: Gelen kutusu, giden kutusu ve tekilleştirme

- Durum: **öneri** (KAON-0024). Patron onaylayana kadar bağlayıcı değildir.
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
