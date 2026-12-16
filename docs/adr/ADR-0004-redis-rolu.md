# ADR-0004: Redis ilk sürümde kullanılmaz

- Durum: **değişti: [ADR-0012](ADR-0012-olceklenen-olay-isleme.md)** (KAON-0034, öneri; Patron onayı S1'de). Önceki durum: öneri (KAON-0024); Patron "ilk sürümde yok" dedi.
- Not (KAON-0034): Sonuç aynı, Redis yine yok. Değişen gerekçedir: "yazıcı kilidi" rolü bölüm sahipliğiyle PostgreSQL danışma kilidinde çözülür (Redis kilidi PG işlemiyle birlikte düşmediği için çiti zayıflatır); "sıcak durum" rolü ikinci gerçek doğurur. Okuma gerçekten pahalı çıkarsa önce bölüm sahibinin süreç belleği denenir. Aşağıdaki giriş koşulları geçerliliğini korur.
- Ayrıntı: [sunucu-mimarisi.md](../sunucu-mimarisi.md), bölüm 2.3.

## Bağlam

Patron Redis istiyor (P3) ve Aşama 2 akışında "PostgreSQL → Redis → WebSocket" adımı var. Kabul 2 gerekçesi olmayan bileşeni yasaklıyor. İşletme ekibi Redis'i 1000 oyuncu için gereksiz buldu. Akla gelen her rol sınandı: durum önbelleği, geçitler arası yayın, oturum, hız sınırı, sıralama, yazıcı kilidi.

## Karar

Redis ilk sürüme girmez. Durum ve sıralama PostgreSQL'de, yayın RabbitMQ'da, oturum PostgreSQL'de ve imzalı çerezde, hız sınırı API süreç belleğinde, yazıcı kilidi PostgreSQL danışma kilidindedir. Redis şu koşullardan biri ölçümle doğrulanınca, yalnızca kopya ya da geçici veri için girer:

- API birden çok kopyaya çıkar ve hız sınırı ya da oturum önbelleği paylaşılmalıdır,
- sıralama ya da harita okumaları PostgreSQL'i zorlar,
- geçitler arası çevrimiçi bilgisi gerekir.

## Alternatifler

- **Şimdiden okuma önbelleği olarak eklemek:** tek yazıcının sağladığı tutarlılığa ikinci bir gerçek ekler, geçersiz kılma hatası riski doğurur, bugün ölçülmüş bir kazancı yoktur.
- **Yayın katmanı olarak eklemek:** RabbitMQ'nun işini ikinci kez yapar.

## Sonuçlar

- Bir kalıcı servis az: daha az bellek, daha az yükseltme, daha az bozulma yolu.
- Aşama 2 akışındaki Redis adımı Patron'un onayına bağlı bir açık sorudur. Kabul kriteri değiştirilmedi.
- 10000 oyuncu yolunda (bölüm 8) giriş koşullarının gerçekleşmesi beklenir; o gün eklenmesi mimariyi bozmaz, çünkü hiçbir gerçek Redis'te doğmaz.
