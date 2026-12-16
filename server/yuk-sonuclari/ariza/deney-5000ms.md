## Ana koşu (1000 bağlantı), 4 işçi

Komut: `dotnet run --project server/src/Kabile.Yuk -c Release -- --oyuncu 1000 --komut-hizi 200 --tepe-hizi 200 --sure 40 --isci 4 --okuma-yok --hedef-aralik 20 --rapor-dosya server/yuk-sonuclari/ariza/deney-5000ms.md`
Bitiş: 2026-12-16 11:09:42; ölçülen süre 174 sn (ısınma 20 sn hariç); bağlanan WebSocket 1000/1000; yerel saat ile PostgreSQL saati farkı koşu boyunca -1864..1002 ms (2 sn'de bir yeniden ölçüldü; uçtan uca ölçüde anlık değerle düzeltildi; fark birkaç yüz ms oynuyorsa uçtan uca sayı o kadar güvenilmezdir).

| Ölçü | Ölçülen | Öneri eşik (Patron onaylamadı; yalnızca karşılaştırma) |
| --- | --- | --- |
| Komut gecikmesi, sürekli aşama p50/p95/p99 (ms) | 8.3 / 19.2 / 31.8 (n=7999) | p95 < 500 ms |
| Komut gecikmesi, tepe aşaması p50/p95/p99 (ms) | 10.4 / 38.0 / 236.0 (n=11997) | p95 < 500 ms |
| 202 oranı (sürekli / tepe) | 39/7999 = 0.49 % / 0/11997 = 0.00 % | yok |
| Komut kabul oranı (kural reddi hata değildir) | 7960/7999 = 99.5 % | yok |
| Okuma gecikmesi p50/p95/p99 (ms), bildirim sonrası GET /koy | ölçülmedi (n=0) | yok |
| Olay gecikmesi, uçtan uca (olay anı → WebSocket varışı) p50/p95/p99 (ms) | -72.0 / 97.0 / 1094.0 (n=40903) | p95 < 2000 ms |
| Olay gecikmesi, işçi payı (`islendi_ani − an`) p50/p95/p99 (sn) | 0.011 / 0.071 / 1.073 (n=34425) | yok |
| Hata oranı | 0/21496 = 0.000 % | < %0,1 |
| Hata dökümü | 5xx 0; 10 sn zaman aşımı 0; diğer istek hatası 0; okuma hatası 0; beklenmedik WebSocket kopması 0; WebSocket bağlantı hatası 0 | yok |
| Aynı an yığınının erime süresi | gönderilen 500, gönderimlerin yayılma süresi 15 ms, kabul edilen 475; doğan olay 505, olay anlarının yayılması 3.54 sn, ilk olay anından son işlenmeye 3.54 sn (işlenmemiş kalan 0) | 500'lük yığın 10 sn içinde erir |
| Yakalamanın erime süresi | ölçülmedi (bu koşuda istenmedi) | yok |

Servis başına bellek ve CPU (`docker stats --no-stream`, 15 sn'de bir; en yüksek / ortalama):

| Servis | Bellek en yüksek (MiB) | Bellek ort. (MiB) | CPU en yüksek (%) | CPU ort. (%) | Örnek |
| --- | --- | --- | --- | --- | --- |
| kabile0034-api-1 | 67 | 56 | 73 | 29 | 12 |
| kabile0034-gecit-1 | 137 | 111 | 35 | 12 | 12 |
| kabile0034-isci-1 | 62 | 56 | 96 | 55 | 12 |
| kabile0034-isci-2 | 57 | 55 | 67 | 37 | 12 |
| kabile0034-isci-3 | 62 | 55 | 68 | 36 | 12 |
| kabile0034-isci-4 | 53 | 52 | 59 | 45 | 4 |
| kabile0034-postgres-1 | 190 | 136 | 197 | 117 | 12 |
| kabile0034-rabbitmq-1 | 197 | 126 | 503 | 125 | 12 |


