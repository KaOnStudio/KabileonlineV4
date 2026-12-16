# ADR-0009: Gözlemlenebilirlik ve yayın topolojisi

- Durum: **öneri** (KAON-0024). Patron onaylayana kadar bağlayıcı değildir.
- Ayrıntı: [sunucu-mimarisi-isletme.md](../sunucu-mimarisi-isletme.md), bölüm 9.

## Bağlam

Patron her ayrıntıya erişmek istiyor; işletme işletme ekibi'nın. Proje tek orta VPS'te başlıyor, 10000 oyuncuya büyüyebilmeli.

## Karar

- **Log:** `slog` ile JSON, standart çıktıya; kişisel veri ve belirteç yazılmaz.
- **Metrik:** her rolde Prometheus `/metrics`. Ana alarm "vakti 60 sn'den fazla geçmiş işlenmemiş girdi"dir; giden kutusu yaşı ve yazıcı kilidi sahibi de ölçülür.
- **İz:** OpenTelemetry; iz bağlamı gelen ve giden kutusu satırlarında taşınır. İsteğe bağlı.
- **Oyunun "neden"i** PostgreSQL'deki girdi satırlarıdır, log değildir.
- **Topoloji:** A) tek VPS, docker compose; B) PostgreSQL ayrı makinede; C) çok uygulama makinesi ve okuma kopyası. Tek imaj, rol argümanla. Yayın sırası: taşıma, işçi, api ve geçit.

## Alternatifler

- **Yalnız log:** başlamak kolay; ama birikme ve gecikme log'dan okunmaz.
- **Baştan Kubernetes ya da çok makine:** tek kişiye ağır işletim, bugün karşılığı yok.
- **Her rol ayrı imaj:** sürüm uyumsuzluğu riski, ek kazanç yok.

## Sonuçlar

- İstek listesi işletme ekibi'ya sayılarla gider (isletme.md, 9.4); toplama aracı onun seçimidir.
- Evreler arası geçiş kodu değiştirmez; yalnız yerleşim değişir.
