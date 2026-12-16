# ADR-0001: Sunucu dili .NET (C#)

- Durum: **kabul edildi (Patron, 2026-12-16)**, KAON-0024 Aşama 1, seçenek C (ledger P7-P9).
- Ayrıntı: [sunucu-mimarisi.md](../sunucu-mimarisi.md), bölüm 1 (karşılaştırma); [iskelet-tarifi.md](../iskelet-tarifi.md) (uygulama).

## Bağlam

Patron arka uçta Node/TypeScript yerine Rust, Go ya da .NET istedi (P2). Sunucu yıllarca yaşayacak ve tek kişi tarafından bakılacak. Sunucu tek yazıcı döngüsü, giden kutusu aktarıcısı ve çok bağlantılı bir bildirim geçidi barındırır; PostgreSQL ve RabbitMQ ile konuşur. Mimar Go'yu önermiş, ".NET'e geçmeyi değiştirecek tek şey Patron'un günlük C# yazması" demişti. Patron C#'ı iş uygulamalarında çok yazıyor, oyun tarafında hiç denemedi (P8).

## Karar

Kalıcı oyun sunucusu **.NET (C#)** ile, LTS sürümü üzerinde yazılır (bugün .NET 10). Mimarinin geri kalanı değişmez: tek yazıcı, saf kural çekirdeği, PostgreSQL gerçeğin kaynağı, RabbitMQ dar rolde, Redis ilk sürümde yok (P7, P10). İstemci TypeScript ve React olarak kalır. Mevcut TypeScript prototipi oyun hissi ve kural denemesi için yaşar, kalıcı sunucuya dönüşmez. Orleans, Akka.NET, MassTransit gibi büyük çatılar gerekçesiz kullanılmaz (P9).

## Alternatifler

- **Go (mimarın önerisiydi):** Go 1 uyumluluk sözü, az bağımlılık, tek statik ikili, düşük bellek; goroutine ve kanal tek yazıcı ile çok bağlantılı geçit için doğaldır. Zayıf yanı: toplam tip yok, eksik olay dalı derleyicide yakalanmaz; harita gezme sırası rastgeledir. Seçilmedi, çünkü fark küçüktü ve Patron'un C# ustalığı Go'nun kazancından değerlidir.
- **Rust:** kural çekirdeği için en güçlü tip sistemi ve WASM ile istemciye paylaşım sunar. Ama async karmaşıklığı, dik öğrenme eğrisi ve RabbitMQ kütüphanesinin bakım riski tek kişi için fazladır.

## Sonuçlar

- Olumlu: Patron akşam yorgunken kendi dilinde hata ayıklar. Test, hata ayıklama ve gözlemlenebilirlik araçları olgun; `BackgroundService`, `Channel<T>`, `TimeProvider`, yerleşik WebSocket ve `System.Text.Json` ek paket istemez.
- Olumsuz: Toplam tip dilde yok. Olay türleri mühürlü `record` alt türleridir; `switch` ifadesinin eksik dalı bir yansıma testiyle yakalanır.
- Olumsuz: `Dictionary` gezme sırası güvence değildir. Kural çekirdeğinde sıralı koleksiyon kullanılır, bir test bunu korur.
- Olumsuz: İki yılda bir LTS, üç yıllık destek. Her LTS'ye (ör. .NET 12) destek bitmeden geçilir; bu bir bakım takvimi kalemidir.
- Olumsuz: Bazı yaygın paketler ücretli lisansa geçti (MassTransit, MediatR, FluentAssertions; doğrulanacak). Önlem: az paket, her paket iskelet tarifinde gerekçesiyle.
- Olumsuz: Türkçe kültürde `"I".ToLower()` tuzağı. Önlem: `InvariantGlobalization` ve sıralı (ordinal) dize karşılaştırması.
- Olumsuz: İstemci sunucunun kural fonksiyonunu doğrudan çağıramaz. Gösterim formülü TypeScript'te ayrıca yazılır, iki taraf ortak test vektörü dosyasıyla sınanır. Sonucu yalnızca sunucu belirler.
- Veri erişimi ayrı kayıttadır: [ADR-0011](ADR-0011-veri-erisimi.md).
