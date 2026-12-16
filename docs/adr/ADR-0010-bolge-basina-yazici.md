# ADR-0010: Büyümede bölge başına yazıcı

- Durum: **yerine geçildi: [ADR-0012](ADR-0012-olceklenen-olay-isleme.md)** (KAON-0034). ADR-0012 öneridir; Patron onaylayana kadar bağlayıcı değildir (S1). Önceki durum: öneri, ertelenmiş (KAON-0024); ölçüm gerektirmeden uygulanmaz.
- Not (KAON-0034): Bölge yerine **oyuncu bazlı bölüm** gelir ve ölçüm beklenmez; çok işçili ölçüm sonucu [server/yuk-sonuclari/2026-12-16-olcekli.md](../../server/yuk-sonuclari/2026-12-16-olcekli.md) dosyasındadır. Bölgeler arası olayın aynı PostgreSQL işleminde hedef tabloya yazılması kalır. Aşağıdaki metin tarihçedir, yeniden yazılmadı.
- Ayrıntı: [sunucu-mimarisi-isletme.md](../sunucu-mimarisi-isletme.md), bölüm 8.

## Bağlam

Tek yazıcı (ADR-0005) 10000 oyuncunun tepesinde (~500 girdi/sn, tahmin) ilk darboğazdır. Büyüme, tutarlılık modelini (bir köyün sırası tek yerde) bozmamalı.

## Karar

- Önce ölçülür, sonra girdiler toplu işlemde yazılır. Yetmezse dünya bölgelere bölünür.
- Her köy bir bölgenindir; her bölgenin kendi yazıcı kilidi ve girdi sırası vardır.
- Bölgeler arası saldırı ve kervan: gönderen bölge varış olayını hedefin olay tablosuna aynı işlemde yazar. Aynı PostgreSQL olduğu için dağıtık işlem gerekmez.
- Oyuncu ve ittifak düzeyi durum için ayrı bir genel yazıcı önerilir; kesinleşmesi bu durumun köyde mi oyuncuda mı tutulduğuna bağlıdır (game-design-systems).

## Alternatifler

- **Çok yazıcı, köy kilidiyle:** ADR-0005'te reddedildi; kilit sırası ve tekrar oynatma zorlaşır.
- **Ayrı veritabanları (parçalama):** dağıtık işlem ister; 10000 oyuncuda gereksiz.
- **Dikey büyütme yalnız:** yazıcı tek çekirdeğe bağlı kaldığı için sınırlı.

## Sonuçlar

- Bir köyün sırası yine tek yerde kalır; 5. bölümdeki model değişmez.
- Bölge sınırı oyun haritasıyla ilgilidir; harita kuralı gelince yeniden bakılır.
