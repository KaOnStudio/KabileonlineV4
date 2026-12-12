# Patron'a sorular

Direktif: KAON-0001. İlk sürüm. Eski sürüm incelemesi bitince yeni soru eklenebilir.

"Önerim" sütunu, yanıt gelmezse benimseyeceğimiz varsayımı da gösterir. İlk bölümde varsayım yapamayız.

## Yanıtı olmadan ilerleyemediklerimiz

| # | Soru | Önerim |
| --- | --- | --- |
| 1 | HR'ın `.claude/agents/` klasörüne yazmasına izin veriyor musun? Uzmanların tanımları oraya yazılıyor; izin olmadan ekip kurulamıyor. | Evet, yalnızca o klasör için |

## İncelemeyi iyileştirecek olanlar

| # | Soru | Önerim |
| --- | --- | --- |
| 2 | Eski sürümün veritabanı dökümü duruyor mu? Depoda tablo tanımı ve birim, bina sayıları yok. Oyuncu kayıtlarını çıkararak paylaşman yeterli. | Yoksa kurallar koddan çıkarılır, sayılar sıfırdan belirlenir |
| 3 | v3'ün başka bir kaynağı var mı? Depoda v3 adıyla yalnızca bir tanıtım sayfası bulduk (`index.html`). | Yoksa v3'ün yönü o sayfadan ve senin anlattıklarından okunur |
| 4 | Eski oyundan seni en çok gülümseten üç an ya da özellik neydi? Koddan okuyamayacağımız tek şey bu. | Varsayım yok; yanıtın ilkeler sayfasının başına yazılır |

## Tasarımı belirleyecek olanlar

| # | Soru | Önerim |
| --- | --- | --- |
| 5 | Dünya sonsuz mu sürsün, yoksa sezonlar hâlinde bitip yeniden mi başlasın? | Sezon (3-4 ay): geç katılana yeni başlangıç verir |
| 6 | Saldırı gerçek zamanlı mı işlesin? Uyurken şehrini kaybetmek, "günde yarım saat" hedefiyle çelişir. | Gerçek zamanlı yürüyüş, ama gece koruması ve sınırlı kayıp |
| 7 | Eski sürümde yeterli göçmenle saldıran taraf şehri ele geçirebiliyor (`version_1.0/func.php`, 1273-1280. satırlar). Şehir kaybı yeni oyunda da olsun mu? | Olsun, ama başkent kaybedilemesin |
| 8 | Üçüncü güç yalnızca yapay zekânın mı, yoksa oyuncu o tarafa geçebilsin mi? | Yalnızca yapay zekânın |
| 9 | Üçüncü gücün gelişimi en iyi oyuncuya göre ayarlanacak. Baskısı herkese eşit mi gelsin, yoksa güçlüye daha mı çok? | Güçlüye daha çok; yeni başlayan ezilmemeli |
| 10 | İthaf edilen iki fraksiyon için aklında simge, yöre ya da huy var mı? Gerçek ad istemiyoruz; açık depoda da görünmeyecek. Arkadaşının ithaftan haberi ve rızası var mı? | Yöre seçimi bize kalır; ithafın kime olduğu belgelerde yazılmaz |
| 11 | Dünya tümüyle hayal ürünü mü olsun, yoksa yörelerin adı açıkça geçsin mi? | Hayalî dünya, tanınır motifler |
| 12 | v3 tanıtım sayfasındaki ana fikir (beklenmedik karanlık bir güç, düşen kutsal kale, dağılan krallıklar) bugünkü üçüncü güçle örtüşüyor. Bu çekirdek sürsün mü? | Çekirdek sürsün, adlar ve metin yeniden yazılsın |
| 13 | İlk sürümde kaç kişi oynayacak: onlarca, yüzlerce, binlerce? Harita ve sunucu buna göre biçimlenir. | Yüzlerce |
| 14 | Yalnızca tarayıcı mı? Telefonda tarayıcıdan oynanabilmesi şart mı? | Tarayıcı; telefonda da tam oynanabilir |
| 15 | Yalnızca Türkçe mi? | İlk sürüm Türkçe |

## Bilmen gerekenler

- **Olası parola sızıntısı.** Eski depoda `version_1.0/piyango.php` dosyasının 5. satırında boş olmayan bir veritabanı parolası alanı var. İçeriğini hiçbir yere yazmadık. Depo herkese açıksa ve parola hâlâ kullanılıyorsa değiştirilmeli.
- **Eski kodun ve varlıkların hakları belirsiz.** README, oyunun `devana` adlı bir çalışmaya dayandığını ve MIT lisansını söylüyor, ama lisans dosyası depoda yok. `include/flash/music/` altında adı başka bir oyunun müziğini gösteren dosyalar var. Önerim: yeni oyuna eski koddan ve varlıklardan hiçbir şey taşımamak; yalnızca fikirleri taşımak.
- **Yazma koruması Windows'ta çalışmayabilir.** Uzmanların kadro dosyalarına yazmasını engelleyen `.claude/hooks/guard-org-writes.sh` yalnızca `/` içeren yolları tanıyor. Windows yolları `\` ile gelirse koruma devreye girmeyebilir. Betik okunarak görüldü, denenmedi. Uzmanlar işe başlamadan platform tarafında denenmesi iyi olur.
