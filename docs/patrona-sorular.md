# Patron'a sorular

Direktif: KAON-0001. Eski sürüm incelemesinden sonra gözden geçirildi.

"Önerim" sütunu yalnızca öneridir. Sen yanıtlayana kadar soru açık kalır, öneri karar sayılmaz. 1. soru (işe alım için yazma izni) yanıtlandı ve çözüldü; numaralar değişmesin diye liste 2'den başlıyor. Gerekçeler ve öteki seçenekler [fark-analizi.md](fark-analizi.md) içinde; parantezdeki T kodları oradaki kararlardır.

## Önce bunlar: ilkeler sayfasını belirliyor

| # | Soru | Önerim |
| --- | --- | --- |
| 4 | Eski oyundan seni en çok gülümseten üç an ya da özellik neydi? Koddan okuyamayacağımız tek şey bu. | Yok; yanıtın ilkeler sayfasının başına yazılır |
| 5 | Dünya sonsuz mu sürsün, yoksa sezonlar hâlinde bitip yeniden mi başlasın? (T11) | Sezon (3-4 ay): geç katılana yeni başlangıç verir |
| 6 | Uyuyan oyuncu nasıl korunsun? Eski sürümde gece koruması yok; kötü haberle uyanmak "günde yarım saat" hedefiyle çelişir. (T6) | Oyuncunun seçtiği 8 saatlik koruma ve sınırlı kayıp |
| 7 | Şehir kaybı yeni oyunda olsun mu? Eski sürümde 100 göçmeni sağ kalan saldıran şehri alıyor; kazanması gerekmiyor, başkent de alınabiliyor (`version_1.0/func.php`, 1268-1280. satırlar). (T8) | Olsun; ama galibiyet şart, başkent alınamaz, hazırlığı önceden görülür |
| 8 | Üçüncü güç yalnızca yapay zekânın mı, yoksa oyuncu o tarafa geçebilsin mi? (T15) | Yalnızca yapay zekânın |
| 9 | Üçüncü gücün gelişimi en iyi oyuncuya göre ayarlanacak. Baskısı herkese eşit mi gelsin, yoksa güçlüye daha mı çok? (T15) | Güçlüye daha çok; yeni başlayan ezilmemeli |

## Eski sürümle ilgili olanlar

| # | Soru | Önerim |
| --- | --- | --- |
| 2 | Eski sürümün veritabanı dökümü duruyor mu? Depoda tablo tanımı ve birlik, bina sayıları yok. Oyuncu kayıtlarını çıkararak paylaşman yeterli. | Yoksa sayılar sıfırdan belirlenir; kurallar zaten koddan çıkarıldı |
| 3 | v3'ün başka bir kaynağı var mı? Depoda v3 adıyla yalnızca bir tanıtım sayfası bulduk (`index.html`). | Yoksa v3'ün yönü o sayfadan ve senin anlattıklarından okunur |
| 16 | v2.0'ın tam kopyası duruyor mu? Depodaki eksik: pazar işlemi, mesaj, rapor ve giriş sayfaları yok. (Y1) | Yoksa v1 ile v2'nin farkları birlikte esas alınır |
| 17 | v2'de general ve deniz ekrandan kaldırılmış. Bilerek mi, vakit yetmediği için mi? İkisini de özlüyor musun? (Y2, T18) | General dönsün, deniz sonraki sürüme kalsın |
| 18 | Eski piyango her şehre asker ve altın dağıtıyordu. Böyle sürpriz günler oyunun sevilen bir parçası mıydı? (Y3, T16) | Sürpriz kalsın; askerî güç değil, süs ve ortak etkinlik versin |

## Dünya ve kapsam

| # | Soru | Önerim |
| --- | --- | --- |
| 10 | İthaf edilen iki fraksiyon için aklında simge, yöre ya da huy var mı? Gerçek ad istemiyoruz; açık depoda da görünmeyecek. Arkadaşının ithaftan haberi ve rızası var mı? (T14) | Yöre seçimi bize kalır; ithafın kime olduğu belgelerde yazılmaz |
| 11 | Dünya tümüyle hayal ürünü mü olsun, yoksa yörelerin adı açıkça geçsin mi? | Hayalî dünya, tanınır motifler |
| 12 | v3 tanıtım sayfasındaki ana fikir (beklenmedik karanlık bir güç, düşen kutsal kale, dağılan krallıklar) bugünkü üçüncü güçle örtüşüyor. Bu çekirdek sürsün mü? | Çekirdek sürsün, adlar ve metin yeniden yazılsın |
| 19 | Eski sürümde morali yükselten yapı bir ibadethaneydi. Yeni oyunda gerçek bir inanca bağlı yapı olsun mu? (Y4) | Olmasın; moral meydan, çeşme ya da şenlik gibi yöresel bir yerden gelsin |
| 13 | İlk sürümde kaç kişi oynayacak: onlarca, yüzlerce, binlerce? Harita ve sunucu buna göre biçimlenir. (T13) | Yüzlerce |
| 14 | Yalnızca tarayıcı mı? Telefonda tarayıcıdan oynanabilmesi şart mı? | Tarayıcı; telefonda da tam oynanabilir |
| 15 | Yalnızca Türkçe mi? | İlk sürüm Türkçe |

## Bilmen gerekenler

- **Olası parola sızıntısı.** Eski depoda boş olmayan veritabanı parolası alanları var: `version_1.0/piyango.php:5`, `version_1.0/antet.php:8` ve `include/asdc4we.php` (12 ve 22. satırlardaki bağlantılardan en az biri). İçeriklerini hiçbir yere yazmadık. Depo herkese açıksa ve bu parolalar herhangi bir yerde hâlâ kullanılıyorsa değiştirilmeli.
- **Takma adlar.** Eski depoda geliştiricilerin takma adları geçiyor (`README.md:15-16`, `version_1.0/guide.php:38`, `version_1.0/piyango.php:58`). Yeni depolardaki "yalnızca KAON ve KaonStudio" kuralını eski depoya da uygulamak istersen buralar değişmeli.
- **Eski kodun ve varlıkların hakları belirsiz.** README, oyunun `devana` adlı bir çalışmaya dayandığını ve MIT lisansını söylüyor, ama lisans dosyası depoda yok. `include/flash/music/` altında adı başka bir oyunun müziğini gösteren dosyalar var. Önerim: yeni oyuna eski koddan ve varlıklardan hiçbir şey taşımamak; yalnızca fikirleri taşımak.
