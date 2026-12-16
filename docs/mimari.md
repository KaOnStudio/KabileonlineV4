# Kabile Online mimarisi: giriş kapısı

Direktif: KAON-0031. Mimari doküman setinin dizinidir; içerik yinelenmez, bağlantı verir. **Durum:** onaylı karar ve öneri ayrımı [mimari-kararlar.md](mimari-kararlar.md) tablosundadır.

## Özet

- Sunucu .NET (C#), istemci TypeScript ve React; Patron onayı KAON-0024'te (ADR-0001).
- PostgreSQL gerçeğin tek kaynağıdır: durum, gelen/giden kutusu, zamanlı olay tablosu.
- Dünyayı oyun işçileri değiştirir; dünya 256 bölüme ayrılır ve her bölümün her an tek yazıcısı vardır (ADR-0012, öneri; S1 Patron'da). API komutu gelen kutusuna yazar, sonuç için bağlantı tutmaz.
- RabbitMQ dar rolde (işlenmiş olayların dağıtımı, kritik yol dışı); Redis ilk sürümde yok.
- Tek .NET ikilisi, üç rol (api, isci, gecit; ileride gozcu); tek VPS'te docker compose.
- Kural saf ve tekrar oynatılabilir; zaman dışarıdan verilir; aynı komut iki kez etki etmez.
- İşletim (VPS, yedek, izleme) işletme ekibi'nındır; KAON imaj, taşıma ve metrik listesini verir.
- Büyüme: işçi eklenerek (ADR-0012; ADR-0010'un bölge fikrinin yerini aldı). Ölçüm: [yuk-sonuclari/2026-12-16-olcekli.md](../server/yuk-sonuclari/2026-12-16-olcekli.md). Tek yazıcı seçeneğinin neden bırakıldığı: [ADR-0012, Seçenek C neden bırakıldı](adr/ADR-0012-olceklenen-olay-isleme.md#seçenek-c-neden-bırakıldı).
- Bekleyen komut ve iki bölümlü saldırı zinciri: [mimari-akislar.md](mimari-akislar.md) bölüm 6, [mimari-sequence.md](mimari-sequence.md) bölüm 6; kural ayrıntısı [bekleyen-komut.md](bekleyen-komut.md).
- Dosyalar aşağıda; çelişkiler ve açık sorular her dosyanın sonundadır.

## Setin dosyaları

| Dosya | İçerik |
| --- | --- |
| [mimari-hld.md](mimari-hld.md) | Üst seviye tasarım: C4 bağlam, kapsayıcı, bileşen, sorumluluk sınırları, dış bağımlılıklar, yayın topolojisi |
| [mimari-lld.md](mimari-lld.md) | Alçak seviye tasarım (başka kalem) |
| [mimari-kararlar.md](mimari-kararlar.md) | 12 ADR tek tabloda: karar, gerekçe, alternatif, durum, kaynak Patron kararı |
| [mimari-akislar.md](mimari-akislar.md) | Akışlar (başka kalem) |
| [mimari-er.md](mimari-er.md) | Veri modeli, ER diyagramı (başka kalem) |
| [mimari-sequence.md](mimari-sequence.md) | Sıra diyagramları (başka kalem) |
| [mimari-işletme ekibi.md](mimari-işletme ekibi.md) | işletme ekibi için platform notları ve istekler (başka kalem) |
| [mimari-infografik.svg](mimari-infografik.svg) | Tek sayfa görsel özet (başka kalem) |

Dayanak belgeler (eski, bayat ifadeler içerebilir): [sunucu-mimarisi.md](sunucu-mimarisi.md), [sunucu-mimarisi-akislar.md](sunucu-mimarisi-akislar.md), [sunucu-mimarisi-isletme.md](sunucu-mimarisi-isletme.md), [adr/](adr/), [iskelet-tarifi.md](iskelet-tarifi.md), [teknoloji-karari.md](teknoloji-karari.md). Ölçekleme: [ADR-0012](adr/ADR-0012-olceklenen-olay-isleme.md) ve uygulama tarifi [olcekli-isleme-tarifi.md](olcekli-isleme-tarifi.md).

## Okuma rehberi

| Okur | Sırayla oku | Neden bu sıra |
| --- | --- | --- |
| Patron | 1. Bu özet. 2. [mimari-kararlar.md](mimari-kararlar.md) (durum sütunu ve "Çelişkiler ve açık sorular"). 3. [mimari-infografik.svg](mimari-infografik.svg). 4. [mimari-akislar.md](mimari-akislar.md) | Neyin kabul, neyin öneri olduğu ve bekleyen sorular önce; ayrıntı gerekirse sonra |
| Yeni geliştirici | 1. [mimari-hld.md](mimari-hld.md). 2. [mimari-lld.md](mimari-lld.md). 3. [mimari-er.md](mimari-er.md). 4. [mimari-sequence.md](mimari-sequence.md). 5. [iskelet-tarifi.md](iskelet-tarifi.md). 6. İlgili ADR | Önce şekil, sonra içeri, sonra veri ve akış, en sonda koda dönüş |
| Oyun tasarımcısı | 1. [oyun-yonu.md](oyun-yonu.md). 2. [sunucu-mimarisi.md](sunucu-mimarisi.md) bölüm 0 (kuraldan çıkan gereksinimler). 3. [mimari-akislar.md](mimari-akislar.md). 4. [mimari-sequence.md](mimari-sequence.md) | Kuralın mimariyi nasıl şekillendirdiği ve zaman, sıra, tekillik güvenceleri; mimari kuralı kısmaz |
| işletme ekibi platform mimarı | 1. [mimari-hld.md](mimari-hld.md) bölüm 5-6 (bağımlılık, topoloji). 2. [mimari-işletme ekibi.md](mimari-işletme ekibi.md). 3. [sunucu-mimarisi-isletme.md](sunucu-mimarisi-isletme.md) bölüm 9.4 (sayılı istek listesi). 4. [ADR-0012](adr/ADR-0012-olceklenen-olay-isleme.md) (işçi ekleme, kapanış, bağlantı bütçesi; eski bütçe [ADR-0005](adr/ADR-0005-tek-yazici-ve-roller.md)) ve [ADR-0009](adr/ADR-0009-gozlemlenebilirlik-ve-yayin-topolojisi.md) | Önce ne çalışacağı, sonra ondan ne istendiği |

## Çelişkiler

Bu setteki dosyaların kendi bölümlerine bağlantılar. HLD ve kararlar dosyalarında 11 ayrı madde var; hepsi bildirimdir, çözülmüş sayılmaz.

- [mimari-hld.md](mimari-hld.md#çelişkiler-ve-açık-sorular): bayat Go ifadeleri, API bekleme bağlantısı eski belgede yok, yük tanımı ve eski açık sorular, yedek kapsamı.
- [mimari-kararlar.md](mimari-kararlar.md#çelişkiler-ve-açık-sorular): ADR durumları (RabbitMQ ve Redis kabul edildi, dosyalar "öneri"), P numaraları iki listede, gün dönümü ile akan zaman modeli çatışması, ADR-0010 kaynağı.
- [mimari-lld.md](mimari-lld.md), [mimari-akislar.md](mimari-akislar.md), [mimari-er.md](mimari-er.md), [mimari-sequence.md](mimari-sequence.md), [mimari-işletme ekibi.md](mimari-işletme ekibi.md): her dosyanın kendi "Çelişkiler ve açık sorular" bölümü (başka kalemler yazıyor; bu satır onlar tamamlanınca doğrulanmalı).
