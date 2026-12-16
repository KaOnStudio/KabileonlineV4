# Mimari ER diyagramı (KAON-0031)

## Özet

- Gerçek şema `0001_baslangic.sql` dosyasıdır: beş tablo (`koy`, `gelen_kutusu`, `olay`, `rapor`, `giden_kutusu`) ve bir sıra (`girdi_sira`). Şemada hiç yabancı anahtar yok; ilişkiler mantıksaldır.
- Köy durumu tek JSONB satırıdır (tarif bölüm 4, ADR-0011). Kaynak, bina, kuyruk ve ordu için ayrı tablo yoktur.
- Diyagram 1 yalnız kodda olanı, diyagram 2 tasarımın mantıksal modelini gösterir. Tasarımdaki ayrık varlıklar fiziksel tablo önerisi değildir.
- Alan yalnız belgede ve şemada geçiyorsa yazıldı; geri kalanı "Çelişkiler ve açık sorular" bölümündedir.
- Bu belge karar değil, öneridir; onay Patron'dadır.
- Mermaid'i bir aracla çalıştırmadım; sözdizimini satır satır elle denetledim (bölüm sonunda).

## Diyagram 1: kodda olan (gerçek şema)

Kesikli çizgi: yabancı anahtar yok, ilişki yalnız mantıksal.

```mermaid
erDiagram
    koy {
        uuid id PK
        uuid sahip "oyuncu kimligi, FK yok"
        bigint surum
        jsonb durum "tum koy durumu"
        smallint durum_sema
        text kural_surumu
    }
    gelen_kutusu {
        uuid oyuncu PK
        uuid istek_kimligi PK
        bigint sira_no UK "girdi_sira dizisi"
        text tur
        jsonb govde
        bytea govde_ozeti
        timestamptz kabul_ani
        timestamptz etki_ani
        timestamptz islendi_ani
        jsonb sonuc
        text hata
    }
    olay {
        bigint sira_no PK "girdi_sira dizisi"
        timestamptz an
        text tur
        jsonb govde
        text kural_surumu
        bigint neden_sira_no
        timestamptz islendi_ani
        text hata
    }
    rapor {
        bigint id PK
        timestamptz an
        uuid saldiran_koy
        uuid savunan_koy
        jsonb govde
    }
    giden_kutusu {
        bigint id PK
        text tur
        jsonb govde
        timestamptz yaratildi
        timestamptz gonderildi_ani
    }
    koy ||..o{ rapor : "saldiran"
    koy ||..o{ rapor : "savunan"
    gelen_kutusu |o..o{ olay : "neden"
    olay |o..o{ olay : "neden_olay"
```

## Diyagram 2: tasarımın mantıksal modeli

Yalnız belgelerde geçen alanlar yazıldı; "acik soru" yazan alan kuralda belirsizdir. Kodda tablosu olanlar: `GELEN_KUTUSU`, `ZAMANLI_OLAY` (tablo `olay`), `OUTBOX` (tablo `giden_kutusu`), `KOY`. Gerisi tabloda yoktur.

```mermaid
erDiagram
    OYUNCU {
        uuid id PK "tablo yok"
    }
    KOY {
        uuid id PK
        uuid sahip FK "koy.sahip"
    }
    KAYNAK {
        uuid koy_id FK
        text tur "acik soru"
        numeric oran "akis hizi"
    }
    BINA {
        uuid koy_id FK
        text tur "acik soru"
        int seviye
    }
    KUYRUK {
        uuid koy_id FK
        text tur "acik soru"
    }
    ZAMANLI_OLAY {
        bigint sira_no PK "tablo olay"
        timestamptz an
        bigint neden_sira_no
    }
    ORDU {
        uuid koy_id FK
    }
    BOLUK {
        uuid id PK
        uuid koy_id FK "ev koyu"
        uuid ordu_id FK "yoldaysa dolu"
        int moral "0-100, evde gunde artar"
        int onur "0-100, baslangic 50"
        int deneyim "bolukte birikir"
    }
    YAY_GOVDESI {
        uuid koy_id FK
        text tur "bulunur, seviye tavani"
        int seviye "arastirilir"
        int adet "ornek 2 sayimindan"
    }
    IP {
        uuid koy_id FK
        text tur "bulunur, seviye tavani"
        int seviye "arastirilir"
        int adet
    }
    OK_BASI {
        uuid koy_id FK
        text tur "bulunur, seviye tavani"
        int seviye "arastirilir"
        int adet "torba, bir savasluk"
    }
    YAY {
        uuid govde_id FK
        uuid ip_id FK
    }
    ITTIFAK {
        uuid id PK
    }
    CAG {
        uuid id PK
        text ad "guc, bilim, kultur"
        text olcut
    }
    SIRALAMA {
        uuid cag_id FK
        uuid oyuncu_id FK "bireysel liste"
        uuid ittifak_id FK "kabile listesi"
        int puan
    }
    GELEN_KUTUSU {
        uuid oyuncu PK
        uuid istek_kimligi PK
        bigint sira_no UK
    }
    OUTBOX {
        bigint id PK "tablo giden_kutusu"
        text tur
    }
    OYUNCU ||--o{ KOY : "sahip"
    OYUNCU |o--o{ GELEN_KUTUSU : "komut"
    OYUNCU }o--o| ITTIFAK : "uye"
    KOY ||--o{ KAYNAK : "uretir"
    KOY ||--o{ BINA : "icerir"
    KOY ||--o{ KUYRUK : "isler"
    KOY ||--o{ ORDU : "kurar"
    KOY ||--o{ BOLUK : "barindirir"
    ORDU |o--o{ BOLUK : "yola cikarir"
    KOY ||--o{ YAY_GOVDESI : "stok"
    KOY ||--o{ IP : "stok"
    KOY ||--o{ OK_BASI : "stok"
    KUYRUK |o--o{ ZAMANLI_OLAY : "bitis"
    GELEN_KUTUSU |o--o{ ZAMANLI_OLAY : "neden"
    YAY }o--|| YAY_GOVDESI : "govde"
    YAY }o--|| IP : "ip"
    ORDU |o--o{ YAY : "tasir"
    ORDU |o--o{ OK_BASI : "torba"
    CAG ||--o{ SIRALAMA : "listeler"
    OYUNCU |o--o{ SIRALAMA : "puan"
    ITTIFAK |o--o{ SIRALAMA : "puan"
```

Kardinalite gerekçesi (öneri):

- Oyuncu - köy `1:N`: "çok köy" `un-ve-cag.md` başlığındadır; şemada `koy.sahip` yalnız uuid'dir.
- Köy - kaynak/bina/kuyruk/ordu `1:N`: tasarımdan; fiziksel karşılığı köy JSONB'sidir.
- Yay = bir gövde + bir ip (`bilim-ve-ekipman.md`: "yay, gövde ile ip birleşince doğar"); sökülen parça yeniden kullanılır, yani parça bir yaya bağlıdır ama yay kalıcı varlık olmayabilir (açık soru 5).
- Ok başı torbası ordunun savaşa taşıdığıdır; savaşta biter.
- Oyuncu - ittifak `N:0..1`: tek ittifak varsayımı belgede yazılı değil (açık soru 8).
- Sıralama satırı ya oyuncuya ya ittifaka bağlıdır (bireysel ve kabile listesi); çağ başına ayrı sayılır ("yalnız o çağda kazanılan").

## Kodda var / tasarımda var, kodda yok

| Varlık | Kodda | Nerede / not |
| --- | --- | --- |
| Köy | var | `koy`; içerik `durum` JSONB; `durum_sema` yalnız tohumda 1 yazılır, hiçbir kod okumaz, biçim sürümü için okuma yolu yok (`Veri/Tohum.cs:22,45`; [F11](inceleme-KAON-0031-kod.md)) |
| Oyuncu | yok | tablo yok; `koy.sahip`, `gelen_kutusu.oyuncu` yalnız uuid |
| Kaynak | yok (ayrı tablo) | köy JSONB'sinde: ad → `{Miktar, OranSaatte, Tavan, SonHesap}` (`Kabile.Kural/AkanUretim.cs:8`) |
| Bina | yok (ayrı tablo) | köy JSONB'sinde: ad → seviye (`Yapim.cs:61-65`) |
| Kuyruk | yok (ayrı tablo) | köy JSONB'sinde, tek yapım kuyruğu `{Yapi, BitisAni}` (`Yapim.cs:13,33`); "dolu kuyruk" reddi var (tarif bölüm 3) |
| Zamanlı olay | var | `olay` (`an`, `islendi_ani` boşsa bekleyen) |
| Ordu | yok (ayrı tablo) | evdeki birlik köy JSONB'sinde (`Birlikler`, tür → sayı; `Durum.cs:8-15`); yoldaki ordu hiçbir köyde değil, bekleyen `olay.govde` içinde (`ordu-vardi`, `ordu-dondu`; `Sefer.cs:20-25,66,96`). Ordu kimliği yok; sonuç `rapor`a yazılır ([F10](inceleme-KAON-0031-kod.md)) |
| Yay gövdesi, ip, ok başı, yay | yok | hiçbir tablo ve belirtilmiş JSON alanı yok |
| İttifak | yok | |
| Sıralama ve çağ | yok | "dünya" düzeyi varlık da yok (açık soru 7) |
| Gelen kutusu | var | `gelen_kutusu` |
| Outbox | var | `giden_kutusu` |
| Rapor (istenen listede yok) | var | `rapor`; savaş sonucu |

Özet sayım: istenen 12 varlık grubundan 4'ü tabloda var (köy, zamanlı olay, gelen kutusu, outbox); 8'i yok (oyuncu, kaynak, bina, kuyruk, ordu, ekipman parçaları, ittifak, sıralama ve çağ). Tabloda olmayanların bir kısmı köy JSONB'sinin içinde olabilir; durum modelini bu iş için okumadım.

## Çelişkiler ve açık sorular

### Çelişkiler (şema, tarif, ADR ve tasarım arasında): 7

1. `sema_surumu` tablosu tarif bölüm 4 metninde var, `0001_baslangic.sql` içinde yok. Taşıyıcı onu kendisi yaratıyorsa sorun değil; `Tasiyici` kodunu okumadım.
2. Tarif "Oyuncu tablosu yok" der. İttifak, sıralama ve ekipman bilgisi oyuncu düzeyindedir; bunlar eklenirse oyuncu varlığı gerekir.
3. Tasarım "çok köy" ister; durum köy başına tek JSONB satırıdır. Oyuncu çapında bilgi (ün, bilinen ekipman türleri, çağ puanı) köy durumunda yaşayamaz; nerede duracağı belirsiz.
4. Bu belgedeki ayrık varlıklar (kaynak, bina, kuyruk, ordu) ADR-0011'in tek JSONB kararıyla fiziksel olarak çelişir. Ayrık görünüm yalnız mantıksaldır; bölmek "ileride bir taşıma"dır. ADR metnini okumadım, tarifin aktarımına dayandım.
5. `olay.neden_sira_no` NOT NULL. Komuttan doğan olayda sorun yok. Olaydan doğan olayda sütun olayın kendi `sira_no`'sudur (`ordu-vardi` → `ordu-dondu`; `Depolar.cs:119`, `Kural.cs:16-21`, `Sefer.cs:66`): sütun hem `gelen_kutusu.sira_no` hem `olay.sira_no`'yu gösterir, şemada hangisi olduğu yazmıyor; diyagram 1'de ikisi de çizili. Kodda nedensiz sistem olayı yok (5 girdi türü); gün dönümü ve çağ geçişi eklenirse sorusu açık ([F9](inceleme-KAON-0031-kod.md)).
6. `koy.kural_surumu` hiç güncellenmez (`UPDATE koy SET durum, surum`, `Depolar.cs:104`), tohum sürümünde donar; `olay.kural_surumu` güncel; API köy sürümünü istemciye verir (`OkumaUclari.cs:81`). Kod hatası mı, belgelenmemiş anlam mı: **açık**, kural sahibi ve mimar ([F12](inceleme-KAON-0031-kod.md)).
7. (Önemsiz) Tarifteki indeksler adsız, SQL'de adlı (`gelen_kutusu_islenmemis`, `olay_islenmemis`, `giden_kutusu_gonderilmemis`).

### Açık sorular (Patron veya ilgili uzman karar verir)

1. Kaynak, bina, kuyruk ve ordu için köy JSONB'sinin alan listesi nedir? Bu belgede tür alanları bu yüzden "acik soru".
2. Kuyruk tek mi (yapı) yoksa türe göre çok mu (yapı, araştırma, üretim, ordu)? Kuyruk öğesi bitişi `olay`a yazılıyor mu (öneri: evet)?
3. `olay` ve `gelen_kutusu` tablolarında köy sütunu yok; köye göre sorgu `govde` JSON'una bağlı. Köy için sütun gerekir mi?
4. Şemada yabancı anahtar yok (`rapor.saldiran_koy` köye bağlı değil). Bu bilinçli mi? Öneri: bütünlüğü kural çekirdeği sağlar, yabancı anahtar eklenmez; ama bilinçli karar olarak yazılmalı.
5. Ekipman parçaları ne kadar kapsamlı: bulunan tür köy, oyuncu ya da kabile düzeyinde mi ("kıvılcım köye özgü", "ana dal herkese açık")? Stok (tür, seviye, adet) biçiminde mi, parça başına satır mı? Yay saklanan varlık mı, kurulumda türetilen bir eşleme mi? Yay seviyesi (gövde ile ipin küçüğü) türetilir, saklanmaz; öneri bu yöndedir.
6. İttifak ile kabile aynı varlık mı? `oynanis-taslagi.md` ittifakı en çok 30 üyeyle, kabileyi 15, 30, 45 olarak yazıyor; tasarım uzmanının netleştirmesi gerekir.
7. Çağ dünya düzeyindedir (iki halk, toplu eşik, taht) ama hiçbir belge ve şema "dünya" varlığını tanımlamıyor. Sıralama puanı saklanır mı, olay kaydından yeniden hesaplanır mı? Kural saf ve tekrar oynatılabilir olduğundan öneri: olaydan türetmek.
8. Oyuncu tek ittifakta mı? Belgede yazılı değil; kardinalite `0..1` varsayıldı.
9. `giden_kutusu` hangi olayla ilişkili? Şemada bağ yok (`tur`, `govde` serbest).
10. Ordu birimi ve birlik sayıları (asker türleri) bu girdilerde tanımlı değil; ordu varlığı yalnız köy bağıyla yazıldı.
11. Bölük (moral, onur, deneyim bölük başınadır, `yagma-ve-onceden-emir.md:37-45`) diyagrama eklendi; ilişkisi öneridir. Seçenekler: (A) bölük ev köyüne bağlı kalıcı varlık, yoldayken `ordu_id` dolu (çizilen); (B) bölük yalnız ordunun içinde, evdeki moral artışı için ayrı kayıt gerekir; (C) bölük köy JSONB'si içinde, ayrık varlık yok. Evde günlük moral artışı (A) ile doğal, tabloya (B) ve (C) ile sütun gerekmez; bölük sayısı ve oluşumu yazılı değil. Mimar önerir, Patron onaylar.

Denetim bulguları (düzelt): [kural denetimi](inceleme-KAON-0031-kural.md#bulgu-tablosu), bulgu 16-18 ve 20; bu belgede işlenmedi, kalem LLD ve uzman cevabıyla kapanır.

## Mermaid sözdizimi denetimi (elle, satır satır)

- Varlık ve alan adları yalnız ASCII ve boşluksuz; tipler tek sözcük (`uuid`, `bigint`, `timestamptz`, `jsonb`, `text`, `smallint`, `bytea`, `int`, `numeric`).
- Alan satırı `tip ad [PK|FK|UK] ["açıklama"]` biçimindedir; açıklamalar ASCII ve iç içe tırnaksızdır.
- İlişki etiketleri tırnaklıdır; kardinalite imleri geçerli çiftlerdir (`||..o{`, `|o..o{`, `||--o{`, `|o--o{`, `}o--o|`, `}o--||`); soldaki imler `|| |o }o`, sağdaki `|| o| o{` biçimindedir.
- İki diyagramın bütün blokları kapalı. Bir Mermaid aracıyla ya da GitHub önizlemesiyle çalıştırmadım; önizlemede bir hata görülürse düzeltilir.
