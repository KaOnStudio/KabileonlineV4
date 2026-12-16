# Kalıcı oyun sunucusu mimarisi: akışlar (bölüm 4-7)

Direktif: KAON-0024. **Durum: öneri.** Patron onaylayana kadar bağlayıcı değildir. [sunucu-mimarisi.md](sunucu-mimarisi.md) bölüm 1-3'ün (.NET, ADR-0001, PostgreSQL gerçeğin kaynağı, RabbitMQ dar rolde, Redis yok, tek yazıcı) üzerine kurulur. Sayılar tahmindir; "doğrulanacak" işaretli ayrıntılar ölçülmedi. Oyun kuralı burada yazılmaz; kuralı belgede olmayan yerler "game-design-systems'a" diye işaretlidir.

## Özet

- **Tek ortak akış:** HTTPS komut → API → PostgreSQL gelen kutusu → işçi (tek yazıcı, saf çekirdek) → tek veritabanı işlemi (durum, yeni olaylar, giden kutusu) → aktarıcı → RabbitMQ → geçit → WebSocket → istemci yeniden okur. Yedi akış bu yolun farklarıdır (4.2 tablosu).
- **Komutun anı, kabul anıdır:** işçi komutları ve zamanı gelen olayları aynı zaman çizgisinde birleştirir. Kapalı kalan işçi açılınca geçmişi sırasıyla işler (ADR-0006).
- **Tam bir kez etki:** gelen kutusunda istek kimliği tekil; girdi "işlendi" işareti durumla aynı işlemde. RabbitMQ'nun "en az bir kez" teslimi giden kutusu ve olay kimliğiyle tekilleştirilir (ADR-0006).
- **Bildirim incedir:** "köy 42, sürüm 118 değişti" der; veri taşımaz. Ekran yeniden okur. Sayılar istemcide `miktar + oran × süre` ile akar ve her okumada sunucunun değerine oturur (ADR-0007).
- **İzleyen YZ oyuncu gibidir:** olay akışını ve salt okunur görünümü okur, yalnızca API komutuyla yazar, kapatılınca oyun değişmez (ADR-0008).

## 4. Olay akışı

### 4.1 Ortak akış

Her oyun değişikliği bu adımlardan geçer. Komutsuz akışlar (akan üretim, sıralama) 3. adımdan başlar.

1. **İstemci** komutu HTTPS ile yollar: `istek kimliği` (oyuncunun bir niyeti için bir kez üretilir, yeniden denemede aynı kalır), komut türü, gövde.
2. **API** oturumu ve gövdenin biçimini denetler (kural denetimi değil). Komutu gelen kutusuna yazar; kabul anını PostgreSQL saati verir. Aynı kimlik varsa ilk sonucu döner (5.3). İşçiyi `NOTIFY` ile uyandırır, sonucu kısa süre bekler (ADR-0005); süre aşılırsa "işleniyor" döner.
3. **İşçi (sıralayıcı)** sıradaki girdiyi seçer: gelen kutusundaki komut ya da vakti gelen olay, hangisinin anı küçükse (5.1, 5.4).
4. **Kural çekirdeği** `(durum, girdi, kural sürümü, an)` ile çağrılır. Önce ilgili köyleri o ana getirir (akan üretim), sonra kuralı uygular. Döner: yeni durum, yeni zamanlı olaylar, giden olaylar, komutun sonucu (kabul ya da gerekçeli ret).
5. **Tek veritabanı işlemi:** durum yazılır, yeni olaylar olay tablosuna girer, girdi "işlendi" ve sonucuyla işaretlenir, giden olaylar giden kutusuna yazılır. Biri olmazsa hiçbiri olmaz.
6. **Aktarıcı** giden kutusunu sırasıyla RabbitMQ'ya yayımlar, yayıncı onayı gelince satırı "gönderildi" işaretler.
7. **Geçit** olayı tüketir, olay kimliğiyle tekilleştirir, olayın ilgili oyuncularının açık bağlantılarına ince bildirimi yollar.
8. **İstemci** bildirimi alınca ilgili görünümü API'den yeniden okur. API "şimdi"yi saf çekirdekle hesaplar, hiçbir şey yazmaz (bölüm 6).

### 4.2 Türe özel farklar

| Akış | Komut (2. adım) | Zamanlı olay (3. adım) | Değişen durum (5. adım) | Kime bildirim (7. adım) | Kuralı belgede olmayan |
| --- | --- | --- | --- | --- | --- |
| **Akan üretim** | Yok; oranı değiştiren her girdinin yan etkisidir | Oran sınırları: gün batımı, gün doğumu, eksi oranda stoğun sıfıra düştüğü an | Kaynak başına `miktar, oran, tavan, son hesap anı`; yalnızca oran değişince yazılır | Yalnızca eşik olayında (ör. stok bitti) köy sahibine | Hangi eşiğin bildirim olduğu: game-design-player-experience'a |
| **Üretim kuyruğu** (yapı, birlik) | "Kuyruğa ekle", "iptal" | "Bitti" (bitiş anında) | Ekte bedel düşülür, kuyruk satırı yazılır; bitişte seviye, oran ya da tavan değişir | Köy sahibi | İptalde geri ödeme: game-design-systems'a |
| **Saldırı** | "Ordu gönder", "geri çağır" | "Vardı" (hedef köy), "döndü" (kaynak köy) | Gönderimde ordu köyden düşer; varışta savaş çözülür, rapor yazılır; dönüşte ordu ve ganimet eklenir | Saldıran; savunan; ittifak üyeleri | Savunanın saldırıyı ne zaman gördüğü, eşit anda varışların eşitlik kuralı: game-design-systems'a |
| **Bilim** | "Araştır" | "Bitti" | Oyuncu ya da köy düzeyinde açılan bilgi; bağlı oranlar | Oyuncu | Bilimin köyde mi oyuncuda mı tutulduğu: game-design-systems'a (bölüm 8'deki bölgelemeyi etkiler) |
| **Kültür** | "Başlat" (kültür adımı) | "Bitti" | Kültür düzeyi ve açtığı haklar | Oyuncu | Kültürün kapsamı ve etkisi: game-design-systems'a |
| **Ticaret** | "Kervan gönder"; pazar varsa "teklif ver", "teklifi kabul et" | "Vardı" (hedef), "döndü" (kaynak) | Gönderimde kaynak düşer; varışta hedefe eklenir (tavanla). Teklif kabulü iki oyuncuyu tek işlemde değiştirir | Gönderen ve alan | Pazar teklifi var mı, eşleşme kuralı: game-design-systems'a |
| **İttifaklar** | "Kur", "davet et", "katıl", "ayrıl", "rol ver", ittifak iletisi | Kural belgesinde yok; varsa (ör. ayrılma bekleme süresi) aynı "bitti" deseni | Üyelik ve rol satırları; ileti kaydı | Bütün üyeler | Üyelik sınırı, roller, ittifak içi yardım: game-design-systems'a |
| **Kral sıralaması** | Yok | "Sıralamayı hesapla", periyodik | Sıralama anlık görüntüsü (türetilmiş tablo) | Kimseye; açılan ekran okur | Ölçüt ve oyuna etkisi (unvan, ödül): game-design-systems'a |

**Notlar:**

- **Saldırı ve ticaret iki köyü değiştirir.** Tek yazıcı olduğu için iki köy aynı işlemde yazılır, kilit sırası sorunu yoktur. Varış anında hedef köy önce o ana getirilir; ganimet ve kervan o anki stoğa göre hesaplanır.
- **Rapor kalıcıdır:** savaş ve kervan raporu PostgreSQL'de bir satırdır. Bildirim kaybolsa da rapor ekranı onu gösterir.
- **Sıralama hesabı yazıcıyı tıkamaz.** İşçi "hesapla" olayını alır; ağır okuma ayrı bir arka plan görevinde tutarlı bir anlık okuma işlemiyle yapılır, sonuç yalnızca sıralama tablosuna yazılır. Kural çekirdeği bu tabloyu okumaz. Sıralamanın oyun etkisi varsa (unvan gibi) o etki ayrı bir olay olarak yine tek yazıcıdan geçer.
- **İttifak iletisi** oyun durumunu değiştirmez ama kayıtlıdır; aynı yoldan geçer ki sıra ve tekillik tek yerde kalsın. İleti hacmi büyürse sohbet ayrı bir yola alınır (bölüm 8). Moderasyonun sahibi yok (oyun-anlayisi-teknik.md, 3).

### 4.3 Örnek: aynı yolun saldırı için izi

```mermaid
sequenceDiagram
  participant S as Saldıranın tarayıcısı
  participant A as API
  participant P as PostgreSQL
  participant I as İşçi
  participant R as RabbitMQ
  participant G as Geçit
  participant D as Savunanın tarayıcısı
  S->>A: POST komut (istek kimliği, ordu gönder)
  A->>P: gelen kutusu (tekil kimlik, kabul anı)
  A-->>I: NOTIFY
  I->>P: tek işlem: ordu düş, "vardı" olayı, giden kutusu
  A-->>S: kabul, varış anı
  I->>R: "yola çıktı" (onaylı)
  R->>G: olay
  G-->>D: ince bildirim (görünürlük kuralına bağlı)
  Note over I,P: varış anı gelince
  I->>P: tek işlem: savaş, rapor, "döndü" olayı, giden kutusu
  I->>R: "savaş oldu"
  G-->>S: bildirim
  G-->>D: bildirim
  S->>A: rapor ve köyü yeniden oku
```

## 5. Tutarlılık modeli

### 5.1 Tek zaman çizgisi

- **Girdi anı:** zamanlı olayın anı kendi satırındadır. Komutun anı API'nin kabul anıdır (PostgreSQL saati; tek saat).
- **Sıra:** işçi girdileri `(an, sıra no)` ile işler. Sıra no işçinin verdiği artan sayıdır: olay yaratıldığında ya da komut alındığında atanır. Böylece eşit anda önce yaratılan önce çözülür.
- **Geç kaydedilen komut:** bir komutun kaydı, işçi o anı geçtikten sonra görünür olabilir (işlem kayıt gecikmesi, milisaniyeler). İşçi bu komutun etki anını `max(kabul anı, son işlenen girdinin anı)` olarak yazar. Zaman geriye akmaz; kaydırma milisaniye mertebesindedir ve etki anı satırda saklandığı için tekrar oynatma aynı sonucu verir.
- **Saat geri giderse:** işçi anı `max(saat, son an)` ile monoton tutar.

### 5.2 Aynı köye aynı anda varan saldırılar

- Her varış ayrı bir girdidir, ayrı işlemle çözülür. İkinci savaş birincinin bıraktığı köye karşı çözülür; ordular toplanmaz.
- Sıra: varış anı, sonra sıra no (gönderim sırası). Eşitliğin oyun anlamı (aynı saniyede varan iki ordudan hangisi önce) kuralın işidir: **game-design-systems'a**. Mimari, kural ne derse onu deterministik uygular; kural sayısız bir eşitlik bozucu (ör. gönderim sırası) verirse yeter.
- Tek yazıcı olduğu için köy kilidi ve kilit sırası gerekmez. Bölge yazıcılarına geçince bölgeler arası durum bölüm 8'de.
- Savunanın varıştan önceki komutu (ör. "orduyu geri çek") kabul anı varıştan küçükse önce işlenir. İşçi o sırada gecikmeli olsa da sonuç değişmez.

### 5.3 İki kez gelen komut

- Gelen kutusunda `(oyuncu, istek kimliği)` tekildir. API `INSERT ... ON CONFLICT DO NOTHING` sonrası satırı okur: işlendiyse saklı sonucu, işlenmediyse "işleniyor" döner. Çift tıklama ve ağ yeniden denemesi ikinci etki doğurmaz.
- Aynı kimlik farklı gövdeyle gelirse API gövde özetini karşılaştırır ve reddeder (istemci hatası).
- Sonuç, gelen kutusu satırında birkaç gün saklanır (süre doğrulanacak, ör. 7 gün); sonra satır özetlenip silinir. İstemci kimliği dakikalar içinde yeniden kullanır, günler sonra değil.
- **İkinci savunma kuraldadır:** "köy başına aynı anda tek depo büyütmesi" gibi kurallar çekirdekte denetlenir; tek yazıcı olduğundan yarış yoktur. Veritabanı tekillik kısıtı yalnızca emniyet kemeridir.

### 5.4 RabbitMQ "en az bir kez" ve çift işlem

Çift işlem iki yerde doğabilir, ikisi ayrı kapatılır:

| Nerede | Neden çift olur | Önlem |
| --- | --- | --- |
| Gelen kutusu → işçi | Yok: RabbitMQ bu yolda değildir | Girdi "işlendi" işareti durumla aynı işlemde; işçi işlemin ortasında düşerse işlem geri alınır, girdi yeniden işlenir, etki bir kez kalır |
| İşçi → giden kutusu | Yok | Giden olay durumla aynı işlemde yazılır: durum değişti ama olay yazılmadı (ya da tersi) olamaz |
| Aktarıcı → RabbitMQ | Yayımlandı, onay geldi, "gönderildi" yazılmadan aktarıcı düştü | Satır yeniden yayımlanır; **iletinin kimliği giden kutusu satırının kimliğidir**, iki gönderimde aynıdır |
| RabbitMQ → tüketici | Tüketici işledi, onay (ack) gitmeden düştü | Tüketici olay kimliğiyle tekilleştirir (aşağıda) |

- **Geçit:** bildirim zararsız ve tekrarlanabilirdir. İstemci bildirimdeki köy sürümünü bildiği sürümle karşılaştırır; eşit ya da eskiyse yok sayar. Geçit ayrıca bellekte son birkaç bin olay kimliğini tutar.
- **İzleyen YZ ve ileride e-posta gibi etkisi olan tüketiciler:** işlenen olay kimliğini kendi tablosuna, etkisiyle aynı işlemde yazar. YZ'nin olaydan doğan komutunun istek kimliği olay kimliğinden türetilir; ikinci teslim aynı kimlikle gelen kutusuna çarpar ve etkisiz kalır.
- **Sıra:** tek aktarıcı sırayla yayımlar. Yeniden teslimde sıra bozulabilir; tüketiciler sırayı köy sürümüne göre değerlendirir, iletinin geliş sırasına güvenmez.
- **Kayıp:** RabbitMQ veriyi kaybederse aktarıcı giden kutusundan belli bir kimlikten yeniden yayımlar (sunucu-mimarisi.md, 2.2). Gönderilmiş satırlar birkaç gün sonra silinir (süre doğrulanacak).

### 5.5 Sunucu kapalıyken zamanı gelen olaylar

- **İşçi kapalı, API açık:** komutlar kabul edilir, kabul anlarıyla gelen kutusunda bekler; API "işleniyor" der. Oyuncunun emeği yitmez.
- **Her şey kapalı:** olay tablosu PostgreSQL'dedir, hiçbir şey kaybolmaz. Açılınca işçi yazıcı kilidini alır ve vakti geçmiş olayları ve bekleyen komutları tek zaman çizgisinde (5.1) sırayla, her birini kendi anıyla işler. Üç saat kapalı kalan sunucu, üç saati olduğu gibi oynar; sonuç kesintisiz çalışmış gibidir.
- **Kural sürümü:** her olay yaratıldığı kural sürümüyle çözülür. Kesinti sırasında duyurulmuş bir kural değişikliği anı geçtiyse o an da sıradaki bir oran sınırıdır.
- **Yakalama sırasında ekran:** geç işlenen olayların bildirimleri "geç" işaretiyle gider (olay anı ile işleme anı farkı eşiği aşarsa; eşik doğrulanacak, ör. 60 sn). İstemci bunları tek tek göstermez, bir kez yeniden okur. Raporlar zaten kalıcıdır.
- **Yakalama süresi (tahmin):** girdi başı birkaç ms ile bir saatlik birikim (1000 oyuncuda ~5000 girdi) yarım dakika mertebesinde erir. Ölçüt: "vakti 60 saniyeden fazla geçmiş işlenmemiş girdi sayısı" (işletme belgesi, 9.1).
- **PostgreSQL kapalı:** API kabul edemez, 503 döner; istemci aynı istek kimliğiyle yeniden dener.

## 6. Gerçek zaman

### 6.1 Bildirim ekrana nasıl gider

- **Kanal: WebSocket**, pratikte tek yönlü (sunucudan istemciye). Komutlar HTTP'de kalır; böylece tekillik, yetki ve hız sınırı tek yerdedir. SSE de yeterdi; WebSocket'i Patron'un Aşama 2 akışı ve ileride çift yönlü ihtiyaç (sohbet) için öneriyorum. Fark küçüktür (ADR-0007).
- **Bağlantı:** istemci oturum çereziyle geçide bağlanır; geçit oyuncu kimliğini oturumdan alır, abonelik listesini (kendi köyleri, ittifakı) bağlanırken API'nin okuduğu kaynaktan çıkarır. Kalp atışı ~30 sn (doğrulanacak).
- **İçerik ince:** `olay kimliği, tür, köy, köy sürümü, olay anı, metin anahtarı`. Sayı ya da durum taşımaz. Doğru sayı tek yerden, API okumasından gelir; yetki denetimi de orada kalır.
- **Kopunca:** istemci üstel bekleyişle yeniden bağlanır, sonra görünümü ve okunmamış bildirim listesini API'den bir kez okur. Geçit kaçırılan olayları yeniden oynatmaz; kalıcı kayıt (rapor, bildirim listesi) PostgreSQL'dedir. Bu, geçidi durumsuz tutar.
- **Sekme kapalıyken** (web push, e-posta): ekran ve akış kararıdır, game-design-player-experience'a. Gelirse RabbitMQ'nun bir tüketicisi daha olur; mimari değişmez.

### 6.2 Sayılar istemcide nasıl akar

1. API her köy okumasında şunu döner: kaynak başına `miktar, oran, tavan, son hesap anı`; kuyruk bitiş anları; **geçerlilik sonu** (bu oranların değiştiği ilk an: en yakın kuyruk bitişi, gün batımı ya da doğumu, stoğun sıfıra düşmesi); sunucu saati; köy sürümü; kural sürümü.
2. İstemci saat farkını istek gidiş-dönüşünün ortasıyla tahmin eder ve her okumada günceller.
3. Saniyede bir, sunucu saatine göre `min(tavan, miktar + oran × süre)` gösterir. Sayılar binde bir birimde tam sayıdır; yuvarlama kuralı tektir.
4. Bu hesap TypeScript'te ayrıca yazılır (sunucu kodu istemcide çalışmaz, ADR-0001). Sunucu testleri ortak bir test vektörü dosyası (JSON) üretir, iki uygulama aynı dosyayla sınanır.
5. **İstemci hiçbir olayı uygulamaz.** Geçerlilik sonuna gelince sayıyı orada dondurur ("bitiyor") ve yeniden okur.

### 6.3 Sunucuyla eşitleme

- **Yeniden okuma tetikleri:** bildirim (köy sürümü yeniyse), geçerlilik sonu, sekmenin yeniden görünmesi, yeniden bağlanma, komut yanıtı (yanıt yeni görünümü taşır) ve sapma birikmesin diye dakikada bir.
- **Sapma:** her okumada istemcinin değeri sunucununkiyle değiştirilir. Fark yalnızca saat tahmini kadardır (yuvarlama aynı, oranlar aynı); görsel yumuşatma gerekmez. Fark büyükse (ör. bir oran değişmiş) zaten yeni sürüm gelmiştir.
- **Yetki:** "yeterli kaynak var mı?" düğmesi istemcide yalnızca ipucudur; kararı işçi verir, ret gerekçesiyle döner.

## 7. İzleyen yapay zekâ

### 7.1 Mimaride yeri

- Ayrı bir rol: `gozcu`. Aynı Go ikilisi, ayrı kapsayıcı. **İlk sürümde yok**; kapsayıcı diyagramında kesik çizgidir. Kapatıldığında oyun aynen sürer.
- Girişi RabbitMQ'daki kendi kuyruğudur (yavaşlığı yazıcıyı etkilemez, ADR-0003). Çıkışı API'dir.
- Davranış kuralı game-design-systems'ın, mühendisliği sahipsizdir (oyun-anlayisi-teknik.md, 3). Dil modeli kullanımı ve aylık tavanı Patron sorusudur (aynı belge, 4.2).

### 7.2 Neyi okuyabilir

| Okuma | Nasıl | Sınır |
| --- | --- | --- |
| İşlenmiş olay akışı | Kendi RabbitMQ kuyruğu | Yalnız işlenmiş olaylar; komutlar ve gelecekteki olaylar yok |
| Dünyada yaşayan güç olarak gördüğü | API, kendi oyuncu hesabıyla | Bir oyuncunun gördüğünden fazlasını görmez |
| Gözcü ya da anlatıcı olarak genel durum | PostgreSQL'de salt okunur veritabanı kullanıcısı, yalnızca belirli görünümler | Oturum, parola özeti, e-posta gibi hesap verisi görünümde yok. Büyüyünce okuma kopyasına taşınır |

### 7.3 Neyi yapabilir

- **Yapabilir:** kendi hesabıyla oyuncu komutu göndermek (API, istek kimliği olaydan türetilir); yönetici rolüyle yalnızca açıkça tanımlı bir yönetim komutu listesini (ör. "dünyaya olay duyur") göndermek; metin üretmek.
- **Yapamaz:** durumu doğrudan yazmak (veritabanı kullanıcısı salt okunur); kural çekirdeğini atlamak; başka oyuncu adına komut göndermek; komut hız sınırını aşmak.
- **Dil modeli:** dış hizmettir, yalnız metin üretir, sonucu belirlemez. Ürettiği metin komutun gövdesine girer ve gelen kutusunda saklanır; tekrar oynatma metni yeniden üretmez, saklananı kullanır. Dış hizmete giden bağlamda oyuncunun hesap verisi bulunmaz.
- **Hile gözcüsü olursa:** gece toplu çalışan salt okunur bir analizdir; bulgusu bir yönetici raporudur, otomatik ceza değildir (ceza kuralı game-design-systems'ın, kararı yöneticinin).
