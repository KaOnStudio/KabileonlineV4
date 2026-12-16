# ADR-0002: PostgreSQL gerçeğin tek kaynağıdır

- Durum: **öneri** (KAON-0024). Patron onaylayana kadar bağlayıcı değildir.
- Ayrıntı: [sunucu-mimarisi.md](../sunucu-mimarisi.md), bölüm 2.1.

## Bağlam

Dünya sonsuzdur, sezon yoktur; oyuncunun emeği hiç yitmemelidir. Kural, olayların kendi anlarının sırasıyla çözülmesini ve aynı komutun iki kez etki etmemesini ister. Her ayrıntıya erişim (P3) için her değişikliğin nedeni sorgulanabilir olmalıdır.

## Karar

Bütün oyun durumu, komut gelen kutusu (istek kimliği tekil), zamanlı olay tablosu `(an, sıra no, tür, hedef, yük, kural sürümü)`, giden kutusu, raporlar ve sıralama anlık görüntüleri tek bir PostgreSQL veritabanındadır. Zamanlayıcının kuyruğu bu olay tablosudur. Kural veritabanı tetikleyicisine gömülmez; veritabanında yalnızca bütünlük kısıtları durur. Her şema değişikliği üç adımlı taşımayla gelir ([teknoloji-karari.md](../teknoloji-karari.md)).

## Alternatifler

- **Olay deposu ile ayrı okuma modeli (tam event sourcing):** tekrar oynatma güçlü ama tek kişi için iki model ve projeksiyon bakımı ağırdır. Burada durum tabloları asıl, komut ve olay satırları onların kayıtlı nedenidir.
- **Zamanlı olayları RabbitMQ'da ya da Redis'te tutmak:** köy başına zaman sırası ve kalıcılık zayıflar; ADR-0003 ve ADR-0004.

## Sonuçlar

- PostgreSQL çökerse oyun durur ama işlenmiş hiçbir şey kaybolmaz. Açılınca vakti geçmiş olaylar kendi anlarıyla işlenir.
- Disk kaybında işletme ekibi'nın yedeğinden ve WAL arşivinden bir ana dönülür. İstek: en çok 5 dakika kayıp.
- Tek veritabanı, tek yazıcının (ADR-0005) yazma hızıyla birlikte büyümenin ilk sınırıdır (bölüm 8).
