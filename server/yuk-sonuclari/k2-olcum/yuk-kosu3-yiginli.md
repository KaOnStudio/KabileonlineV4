## Ana koşu (1000 bağlantı)

Komut: `dotnet run --project server/src/Kabile.Yuk -c Release -- --oyuncu 1000 --komut-hizi 100 --tepe-hizi 100 --sure 30 --ayni-an 500 --rapor-dosya server/yuk-sonuclari/k2-olcum/yuk-kosu3-yiginli.md`
Bitiş: 2026-12-16 09:45:09; ölçülen süre 114 sn (ısınma 20 sn hariç); bağlanan WebSocket 1000/1000; yerel saat ile PostgreSQL saati farkı koşu boyunca -1717..886 ms (2 sn'de bir yeniden ölçüldü; uçtan uca ölçüde anlık değerle düzeltildi; fark birkaç yüz ms oynuyorsa uçtan uca sayı o kadar güvenilmezdir).

| Ölçü | Ölçülen | Öneri eşik (Patron onaylamadı; yalnızca karşılaştırma) |
| --- | --- | --- |
| Komut gecikmesi, sürekli aşama p50/p95/p99 (ms) | 8.8 / 127.3 / 274.5 (n=2999) | p95 < 500 ms |
| Komut gecikmesi, tepe aşaması p50/p95/p99 (ms) | 8.9 / 183.2 / 346.0 (n=5999) | p95 < 500 ms |
| 202 oranı (sürekli / tepe) | 0/2999 = 0.00 % / 0/5999 = 0.00 % | yok |
| Komut kabul oranı (kural reddi hata değildir) | 2402/2999 = 80.1 % | yok |
| Okuma gecikmesi p50/p95/p99 (ms), bildirim sonrası GET /koy | 1.1 / 1.3 / 1.5 (n=13918) | yok |
| Olay gecikmesi, uçtan uca (olay anı → WebSocket varışı) p50/p95/p99 (ms) | -52.0 / 766.0 / 1415.0 (n=13918) | p95 < 2000 ms |
| Olay gecikmesi, işçi payı (`islendi_ani − an`) p50/p95/p99 (sn) | 0.009 / 0.864 / 1.570 (n=10848) | yok |
| Hata oranı | 0/24416 = 0.000 % | < %0,1 |
| Hata dökümü | 5xx 0; 10 sn zaman aşımı 0; diğer istek hatası 0; okuma hatası 0; beklenmedik WebSocket kopması 0; WebSocket bağlantı hatası 0 | yok |
| Aynı an yığınının erime süresi | gönderilen 500, gönderimlerin yayılma süresi 16 ms, kabul edilen 450; doğan olay 900, olay anlarının yayılması 3.58 sn, ilk olay anından son işlenmeye 5.88 sn (işlenmemiş kalan 0) | 500'lük yığın 10 sn içinde erir |
| Yakalamanın erime süresi | ölçülmedi (bu koşuda istenmedi) | yok |

Servis başına bellek ve CPU (`docker stats --no-stream`, 15 sn'de bir; en yüksek / ortalama):

| Servis | Bellek en yüksek (MiB) | Bellek ort. (MiB) | CPU en yüksek (%) | CPU ort. (%) | Örnek |
| --- | --- | --- | --- | --- | --- |
| kabile0034-api-1 | 76 | 66 | 57 | 33 | 8 |
| kabile0034-gecit-1 | 115 | 94 | 21 | 9 | 8 |
| kabile0034-isci-1 | 74 | 70 | 78 | 57 | 8 |
| kabile0034-postgres-1 | 105 | 101 | 69 | 57 | 8 |
| kabile0034-rabbitmq-1 | 200 | 124 | 551 | 120 | 8 |


