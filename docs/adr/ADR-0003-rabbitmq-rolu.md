# ADR-0003: RabbitMQ yalnızca işlenmiş olayları dağıtır

- Durum: **öneri** (KAON-0024). Patron onaylayana kadar bağlayıcı değildir.
- Ayrıntı: [sunucu-mimarisi.md](../sunucu-mimarisi.md), bölüm 2.2.

## Bağlam

Patron RabbitMQ istiyor (P3); kabul 2 gerekçesi olmayan bileşeni yasaklıyor. işletme ekibi ileti kuyruğunu 1000 oyuncunun yükü için gereksiz buldu. Yük açısından işletme ekibi haklıdır. Ama yazıcının işlediği olayları dinleyecek yan tüketiciler var: bildirim geçidi, ileride izleyen YZ (dil modeli çağırabilir, yavaş ve hataya açık), e-posta ya da web push.

## Karar

RabbitMQ dar bir rolle kullanılır: yazıcı işlenmiş olayları durumla aynı işlemde giden kutusuna yazar, aktarıcı bunları yayıncı onayıyla RabbitMQ'ya verir, her yan tüketicinin kendi kalıcı kuyruğu vardır. Tüketiciler olay kimliğiyle tekilleştirir. RabbitMQ zamanlı olay, oyuncu komutu ya da durum taşımaz; oyunun kritik yolunda değildir.

## Alternatifler

- **Hiç kullanmamak:** geçit `LISTEN/NOTIFY` ile uyanır, giden kutusunu imleçle okur. 1000 oyuncuda yeter; ama her yeni tüketici için imleç, yeniden deneme ve ölü ileti mantığını biz yazarız. Patron "hayır" derse bu yol seçilir.
- **Komutları da RabbitMQ'dan geçirmek:** tekillik ve olaylarla tek sıra yine PostgreSQL ister; iki kaynağı birleştirmek karmaşıklık ekler (ADR-0005).
- **Gecikmeli ileti ile zamanlayıcı:** köy başına zaman sırası ve kalıcılık güvencesi zayıftır (doğrulanacak).

## Sonuçlar

- RabbitMQ çökerse oyun sürer; yalnızca anlık bildirim durur, giden kutusu birikir, açılınca sırayla gönderilir. Verisini kaybederse giden kutusundan yeniden yayımlanır.
- Bedel: bir kalıcı servis, bellekte birkaç yüz MB (doğrulanacak), Erlang ve RabbitMQ yükseltmesi, yeni kavramlar.
- Kritik yolda olmadığı için karar geri alınabilir; çıkarılırsa yerine yukarıdaki ilk alternatif girer.
