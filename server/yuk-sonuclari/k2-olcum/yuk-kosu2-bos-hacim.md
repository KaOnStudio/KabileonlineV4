## Ana koşu (1000 bağlantı)

Komut: `dotnet run --project server/src/Kabile.Yuk -c Release -- --oyuncu 1000 --komut-hizi 100 --tepe-hizi 100 --sure 60 --ayni-an 0 --rapor-dosya server/yuk-sonuclari/k2-olcum/yuk-kosu2-bos-hacim.md`
Bitiş: 2026-12-16 09:42:04; ölçülen süre 128 sn (ısınma 20 sn hariç); bağlanan WebSocket 1000/1000; yerel saat ile PostgreSQL saati farkı koşu boyunca -1734..759 ms (2 sn'de bir yeniden ölçüldü; uçtan uca ölçüde anlık değerle düzeltildi; fark birkaç yüz ms oynuyorsa uçtan uca sayı o kadar güvenilmezdir).

| Ölçü | Ölçülen | Öneri eşik (Patron onaylamadı; yalnızca karşılaştırma) |
| --- | --- | --- |
| Komut gecikmesi, sürekli aşama p50/p95/p99 (ms) | 8.2 / 71.6 / 288.3 (n=5999) | p95 < 500 ms |
| Komut gecikmesi, tepe aşaması p50/p95/p99 (ms) | 8.2 / 18.5 / 229.8 (n=5999) | p95 < 500 ms |
| 202 oranı (sürekli / tepe) | 0/5999 = 0.00 % / 0/5999 = 0.00 % | yok |
| Komut kabul oranı (kural reddi hata değildir) | 4853/5999 = 80.9 % | yok |
| Okuma gecikmesi p50/p95/p99 (ms), bildirim sonrası GET /koy | 1.1 / 1.3 / 1.4 (n=13717) | yok |
| Olay gecikmesi, uçtan uca (olay anı → WebSocket varışı) p50/p95/p99 (ms) | -64.0 / 160.0 / 309.0 (n=13717) | p95 < 2000 ms |
| Olay gecikmesi, işçi payı (`islendi_ani − an`) p50/p95/p99 (sn) | 0.008 / 0.216 / 0.366 (n=10113) | yok |
| Hata oranı | 0/26715 = 0.000 % | < %0,1 |
| Hata dökümü | 5xx 0; 10 sn zaman aşımı 0; diğer istek hatası 0; okuma hatası 0; beklenmedik WebSocket kopması 0; WebSocket bağlantı hatası 0 | yok |
| Aynı an yığınının erime süresi | ölçülmedi (bu koşuda istenmedi) | 500'lük yığın 10 sn içinde erir |
| Yakalamanın erime süresi | ölçülmedi (bu koşuda istenmedi) | yok |

Servis başına bellek ve CPU (`docker stats --no-stream`, 15 sn'de bir; en yüksek / ortalama):

| Servis | Bellek en yüksek (MiB) | Bellek ort. (MiB) | CPU en yüksek (%) | CPU ort. (%) | Örnek |
| --- | --- | --- | --- | --- | --- |
| kabile0034-api-1 | 58 | 55 | 44 | 31 | 9 |
| kabile0034-gecit-1 | 96 | 80 | 20 | 8 | 9 |
| kabile0034-isci-1 | 65 | 58 | 76 | 61 | 9 |
| kabile0034-postgres-1 | 98 | 86 | 72 | 62 | 9 |
| kabile0034-rabbitmq-1 | 169 | 121 | 606 | 119 | 9 |


