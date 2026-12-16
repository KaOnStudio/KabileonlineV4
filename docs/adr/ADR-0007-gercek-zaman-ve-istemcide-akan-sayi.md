# ADR-0007: Gerçek zaman: ince bildirim ve istemcide akan sayı

- Durum: **öneri** (KAON-0024). Patron onaylayana kadar bağlayıcı değildir.
- Ayrıntı: [sunucu-mimarisi-akislar.md](../sunucu-mimarisi-akislar.md), bölüm 6.

## Bağlam

Açık sekmeye saldırı, kervan, bitiş gibi olaylar anında gitmeli; sayılar saniyede bir akmalı. Sonucu yalnızca sunucu belirler. Go kodu tarayıcıda çalışmaz.

## Karar

- **Kanal WebSocket**, pratikte sunucudan istemciye tek yön. Komutlar HTTP'de kalır.
- **Bildirim incedir:** olay kimliği, tür, köy, köy sürümü, olay anı, metin anahtarı. İstemci görünümü API'den yeniden okur; yeni olmayan sürümü yok sayar.
- **Geçit durumsuzdur:** kopan istemci yeniden bağlanınca API'den okur; geçit kaçırılanı yeniden oynatmaz.
- **Akan sayı:** API `miktar, oran, tavan, son hesap anı`, geçerlilik sonu ve sunucu saatini döner. İstemci `min(tavan, miktar + oran × süre)` ile gösterir, olay uygulamaz; geçerlilik sonunda yeniden okur. TypeScript hesabı sunucunun ürettiği ortak test vektörüyle sınanır.

## Alternatifler

- **SSE:** tek yön için yeter, yeniden bağlanması hazır. Fark küçük; Patron'un Aşama 2 akışı ve ileride sohbet için WebSocket önerildi.
- **Bildirim tam veri taşır:** bir okuma kazanılır; ama sayının ve yetkinin iki kaynağı olur.
- **Saniyede bir sunucudan sayı itmek:** 300 bağlantıda gereksiz yük, istemci yine saat tahmini yapar.
- **İstemci kuyruğu da uygular:** sunucuyla ayrışma riski; kuralın ikinci kopyası olur.

## Sonuçlar

- Doğru sayı tek yerden (API okuması) gelir; bildirim kaybı yalnız gecikmedir.
- Gösterim formülü iki dilde yazılır; test vektörü olmadan ayrışır.
- Okuma sayısı bildirim başına bir; 1000 oyuncuda küçük (tahmin).
