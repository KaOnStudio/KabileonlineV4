# ADR-0005: Tek yazıcı ve üç rollü tek ikili

- Durum: **yerine geçildi: [ADR-0012](ADR-0012-olceklenen-olay-isleme.md)** (KAON-0034). ADR-0012 öneridir; Patron onaylayana kadar bağlayıcı değildir (S1). Önceki durum: öneri (KAON-0024).
- Not (KAON-0034): "Tek yazıcı" yerine **bölüm başına tek yazıcı** gelir; işçiler bölümleri paylaşır. Rol ayrımı, API'nin bağlantı tutmadan bekleme yolu (`LISTEN sonuc`) ve bağlantı bütçesi kuralı kalır; bütçe işçi sayısıyla yeniden yapılır. Aşağıdaki metin tarihçedir, yeniden yazılmadı.
- Ayrıntı: [sunucu-mimarisi.md](../sunucu-mimarisi.md), bölüm 2.0 ve 3; akışlar ve tutarlılık [sunucu-mimarisi-akislar.md](../sunucu-mimarisi-akislar.md), bölüm 4-5.

## Bağlam

Aynı köye aynı anda varan saldırılar sırayla çözülmeli, aynı komut iki kez etki etmemeli, kural tekrar oynatılabilmeli. İşletme ekibi tek yazıcı modelini önerdi. Tahmini yük tepede saniyede ~30 komut ve ~20 olaydır.

## Karar

- Dünyanın durumunu yalnızca **oyun işçisi** değiştirir. İkinci bir kopya PostgreSQL danışma kilidini bekler; aynı anda iki yazıcı olamaz.
- **API** komutu istek kimliğiyle PostgreSQL gelen kutusuna yazar (aynı kimlik ikinci kez gelirse ilk sonuç döner) ve işçiyi `NOTIFY` ile uyandırır. Sonucu kısa bir süre bekler; süre aşılırsa "işleniyor" der. Okumaları kendisi yapar, "şimdi"yi saf çekirdekle hesaplar, yazmaz.
- İşçi komutları ve vakti gelen olayları tek sırada birleştirir; her girdi tek veritabanı işlemidir.
- api, isci ve gecit tek bir .NET ikilisinin rolleridir (ADR-0001, P7); üretimde ayrı kapsayıcı, geliştirmede tek süreç olarak çalışır.

## Alternatifler

- **Çok yazıcı, köy kilidiyle:** API her komutu kendi işleminde yazar. Yatay büyür; ama aynı köyün olay sırası kilit yarışına kalır, tekrar oynatma zorlaşır.
- **Komutlar RabbitMQ'dan:** tekillik ve olaylarla tek sıra yine PostgreSQL'de gerekir; iki kaynak birleşir.
- **Tek süreç, tek kapsayıcı:** en basit. Ama çok bağlantılı geçidin yeniden başlaması yazıcıyı da durdurur.

## Sonuçlar

- Sıra, tekillik ve tekrar oynatma tek yerde sağlanır; kilitlenme yoktur.
- Yazıcı bir çekirdeğe ve veritabanı işlem süresine bağlıdır. Aynı ana düşen 500 olay, olay başı birkaç ms ile 1-2 saniyede erir (tahmin); sonuç olayın kendi anıyla hesaplandığı için yalnız ekran gecikir.
- Yazıcı düşerse komutlar gelen kutusunda bekler, kaybolmaz. 10000 oyuncuda bölge başına yazıcıya bölünür (bölüm 8).

## Değişiklik (2026-12-16)

Patron'un isteğiyle (KAON-0024, P13) yazıldı. Seçilen çözüm bir öneridir. Ayrıntısı ve uygulama tarifi: [inceleme-KAON-0024.md](../inceleme-KAON-0024.md), bölüm 3-4.

**Ne değişti:** "Sonucu kısa bir süre bekler" kararı aynen kalıyor (en çok 2 sn, sonra 202 "işleniyor"). Değişen, beklemenin yolu:

- API komutu yazıp `NOTIFY girdi` gönderdikten sonra bağlantıyı **bırakır**. Sonucu süreç başına tek bir `LISTEN sonuc` bağlantısıyla bekler.
- İşçi, komutun "işlendi" işaretiyle aynı işlemde `NOTIFY sonuc, <sıra no>` gönderir.
- Uyanan ya da süresi dolan istek, kısa bir bağlantıyla satırı bir kez okur.
- Her rolün havuzu sınırlıdır: api 30, isci 15, gecit 5. PostgreSQL'de `max_connections = 100`.

**Neden:** Yerel yük denemesinde (2026-12-16) API, beklediği her istek için bir bağlantıyı 2 sn'ye kadar tutuyordu ve 50 ms'de bir yokluyordu. 13 ms içinde gelen 500 komutluk yığında, PostgreSQL'in 100 bağlantılık sınırı aşıldı ve üç koşuda 281-287 istek "too many clients" ile 5xx döndü (toplam hata oranı %0,575). Kısa bağlantıyla yoklama da değerlendirildi. Yığında saniyede ~10 000 sorgu üretip darboğaz olan yazıcıyla aynı CPU için yarışacağı için seçilmedi. Hemen 202 dönmek ise istemci sözleşmesini ve ekran akışını değiştirdiği için seçilmedi.

**Sonuçlar:**

- API'nin bağlantı ihtiyacı artık işçinin hızına değil, gelen istek sayısına bağlı: istek başına birkaç ms.
- Bekleme yoklama adımına bağlı değil. Sürekli yükteki ~50 ms'lik taban gecikmenin düşmesi beklenir; yeniden koşuyla ölçülecek.
- İşçi ile API arasında yeni bir bildirim kanalı (`sonuc`) var. Bildirim kaybolursa sonuç yanlış olmaz, yalnızca en çok 2 sn gecikir.
- Toplam bağlantı, havuz tavanlarının toplamıyla sınırlı ve `max_connections` altında hesaplanıyor. Yeni bir rol ya da kopya eklendiğinde bu bütçe yeniden yapılmalı.
