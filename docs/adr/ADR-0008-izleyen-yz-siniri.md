# ADR-0008: İzleyen yapay zekânın sınırı

- Durum: **öneri** (KAON-0024). Patron onaylayana kadar bağlayıcı değildir.
- Ayrıntı: [sunucu-mimarisi-akislar.md](../sunucu-mimarisi-akislar.md), bölüm 7.

## Bağlam

Kural, dünyayı izleyen ve onda davranan bir yapay zekâ öngörüyor. işletme ekibi onun yalnızca okumasını önerdi; kural ise oyuncu gibi yazabilmesini istiyor. Tekrar oynatma bozulmamalı, oyun ona bağımlı olmamalı.

## Karar

- Ayrı rol `gozcu`, aynı ikili; ilk sürümde yok. Kapalıyken oyun aynen sürer.
- **Okur:** kendi RabbitMQ kuyruğundan işlenmiş olayları; API'den kendi oyuncu hesabının gördüğünü; genel görünüm gerekirse PostgreSQL'de salt okunur kullanıcıyla, hesap verisi içermeyen görünümleri.
- **Yazar:** yalnızca API üzerinden, oyuncu komutuyla (ve tanımlı küçük bir yönetim komutu listesiyle). İstek kimliği olaydan türetilir; hız sınırı oyuncununki gibidir.
- **Dil modeli** yalnızca metin üretir; metin komut gövdesinde saklanır, tekrar oynatma onu yeniden üretmez. Dış hizmete hesap verisi gitmez.

## Alternatifler

- **Yalnız okuyan gözcü (işletme ekibi):** güvenli; ama kuraldaki "dünyada davranan güç" yapılamaz.
- **Veritabanına doğrudan yazan YZ:** kural çekirdeğini ve tek yazıcıyı atlar; tekillik ve tekrar oynatma bozulur.
- **İşçinin içinde YZ:** yavaş ya da dış hizmete bağlı kod yazıcıyı durdurur.

## Sonuçlar

- YZ'nin her etkisi bir oyuncu komutu kadar denetlenir ve kayıtlıdır.
- Davranış kuralı game-design-systems'ın; mühendisliğin sahibi yok. Dil modeli ve aylık tavanı Patron kararıdır.
