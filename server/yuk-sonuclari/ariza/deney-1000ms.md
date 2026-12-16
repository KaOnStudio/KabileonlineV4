## Ana koşu (1000 bağlantı), 4 işçi

Komut: `dotnet run --project server/src/Kabile.Yuk -c Release -- --oyuncu 1000 --komut-hizi 200 --tepe-hizi 200 --sure 40 --isci 4 --okuma-yok --hedef-aralik 20 --rapor-dosya server/yuk-sonuclari/ariza/deney-1000ms.md`
Bitiş: 2026-12-16 11:05:52; ölçülen süre 170 sn (ısınma 20 sn hariç); bağlanan WebSocket 1000/1000; yerel saat ile PostgreSQL saati farkı koşu boyunca -1844..883 ms (2 sn'de bir yeniden ölçüldü; uçtan uca ölçüde anlık değerle düzeltildi; fark birkaç yüz ms oynuyorsa uçtan uca sayı o kadar güvenilmezdir).

| Ölçü | Ölçülen | Öneri eşik (Patron onaylamadı; yalnızca karşılaştırma) |
| --- | --- | --- |
| Komut gecikmesi, sürekli aşama p50/p95/p99 (ms) | 8.3 / 20.4 / 46.2 (n=7999) | p95 < 500 ms |
| Komut gecikmesi, tepe aşaması p50/p95/p99 (ms) | 10.5 / 37.0 / 75.7 (n=11997) | p95 < 500 ms |
| 202 oranı (sürekli / tepe) | 0/7999 = 0.00 % / 0/11997 = 0.00 % | yok |
| Komut kabul oranı (kural reddi hata değildir) | 7999/7999 = 100.0 % | yok |
| Okuma gecikmesi p50/p95/p99 (ms), bildirim sonrası GET /koy | ölçülmedi (n=0) | yok |
| Olay gecikmesi, uçtan uca (olay anı → WebSocket varışı) p50/p95/p99 (ms) | -72.0 / 18.0 / 894.0 (n=41335) | p95 < 2000 ms |
| Olay gecikmesi, işçi payı (`islendi_ani − an`) p50/p95/p99 (sn) | 0.010 / 0.046 / 0.773 (n=34850) | yok |
| Hata oranı | 0/21496 = 0.000 % | < %0,1 |
| Hata dökümü | 5xx 0; 10 sn zaman aşımı 0; diğer istek hatası 0; okuma hatası 0; beklenmedik WebSocket kopması 0; WebSocket bağlantı hatası 0 | yok |
| Aynı an yığınının erime süresi | gönderilen 500, gönderimlerin yayılma süresi 16 ms, kabul edilen 475; doğan olay 505, olay anlarının yayılması 3.44 sn, ilk olay anından son işlenmeye 3.44 sn (işlenmemiş kalan 0) | 500'lük yığın 10 sn içinde erir |
| Yakalamanın erime süresi | ölçülmedi (bu koşuda istenmedi) | yok |

Servis başına bellek ve CPU (`docker stats --no-stream`, 15 sn'de bir; en yüksek / ortalama):

| Servis | Bellek en yüksek (MiB) | Bellek ort. (MiB) | CPU en yüksek (%) | CPU ort. (%) | Örnek |
| --- | --- | --- | --- | --- | --- |
| kabile0034-api-1 | 65 | 55 | 82 | 26 | 12 |
| kabile0034-gecit-1 | 130 | 109 | 38 | 12 | 12 |
| kabile0034-isci-1 | 70 | 61 | 102 | 54 | 12 |
| kabile0034-isci-2 | 57 | 56 | 69 | 35 | 12 |
| kabile0034-isci-3 | 60 | 57 | 83 | 38 | 12 |
| kabile0034-isci-4 | 60 | 56 | 73 | 54 | 4 |
| kabile0034-postgres-1 | 190 | 135 | 204 | 119 | 12 |
| kabile0034-rabbitmq-1 | 201 | 134 | 528 | 164 | 12 |


