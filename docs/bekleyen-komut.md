# Bekleyen komut

Direktif: KAON-0034. **Karar** diye işaretli olan, Patron'un bu direktifteki kararıdır; geri kalan her kural **öneridir**. Bütün sayılar denemedir.

## Özet

- **Karar:** Hiçbir komut reddedilmez. Kaynağı yetmeyen komut bekler, oyuncu iptal edebilir, kaynak gelince komut kendiliğinden başlar. Yağma bunlarla aynı anda işler; kaynak kalmazsa etkilenen kuyruklar oyuncuya bildirilir. Kuyruklar: üretim (bina, birlik), saldırı, bilim, kültür. Eşitlik bozucu: önce varış zamanı, sonra emrin veriliş sırası.
- **Önerinin özü:** Kaynak, komut başlarken düşülür; beklerken ayrılmaz. Bekleyenler köy başına tek bir hak sırasıyla başlar. Yağma başlamış işe dokunmaz. Başlamış işin iptalinde harcananın yarısı geri döner.
- **Sınama** ([ilkeler](tasarim-ilkeleri.md)): 2 G (komut gece de kendiliğinden başlar; vardiyalının gündüz uykusundaki yağma B, soru 47), 3 G (kaynağın geldiği anda orada olmak gerekmez, zamanlayıcının ve botun üstünlüğü kalkar), 6 G (birlik yine ancak kaynağı düşülünce başlar), 8 G (3. maddedeki iki strateji). Kalan yok; en zayıf ilke 2. Patron'a 6 soru (BK1-BK6) sondadır.

## 1. Durumlar ve geçişler

| Durum | Anlamı | Çıkış |
| --- | --- | --- |
| `bekliyor` | Komut verildi, başlamadı. Neden alanı: `hat` (kuyruğun hattı dolu), `kaynak` (hat boş, kaynak yetmiyor) veya `onkosul` (gereken yapı ya da birlik yok) | `basladi`, `iptal` |
| `basladi` | Kaynak düşüldü, süre işliyor | `bitti`, `iptal` |
| `bitti`, `iptal` | Son durum | — |

- Kaynak, komutun istediği her şeydir: mal, yiyecek, teçhizat parçası, boş nüfus, evdeki birlik.
- Her komut `bekliyor` durumunda doğar. O anda başlayabiliyorsa aynı olayda `basladi` olur. (Karar: reddedilmez.)
- `bekliyor → basladi`: Hat boşsa ve 2. maddedeki hak sırasına göre kaynak yetiyorsa geçer; kaynak o anda düşülür. (Kendiliğinden başlamak kararın, düşülme anı önerinin parçasıdır.)
- `bekliyor → iptal` ve `basladi → iptal` geçişlerini yalnızca oyuncu yapar. Köy el değiştirmedikçe sistem hiçbir komutu iptal etmez (BK5); ihtiyacı depo kapasitesini aşan komut da bekler ve oyuncu uyarılır (5. madde). Yola çıkmış saldırının iptali geri çağırmadır ve sefer kuralına aittir (BK3).
- Köy başına en çok 10 bekleyen komut olabilir (öneri). Bu sınır planın 3-5 hamlesini (P3) taşır; uzun yokluğa yetip yetmediği prototipte ölçülür.

## 2. Aynı kaynağı bekleyenlerden hangisi önce başlar? (öneri)

- Köyün dört kuyruğundaki bekleyen komutlar tek bir **hak sırasında** durur. Varsayılan sıra, emirlerin veriliş sırasıdır; oyuncu sırayı elle değiştirebilir.
- Değerlendirme: Hattı boş olan bekleyenler hak sırasıyla dolaşılır; başta `kalan = depo` alınır. Bir komutun bütün kalemleri `kalan` içinde varsa komut başlar ve kalemler hem depodan hem `kalan`dan düşülür. Yetmiyorsa komut başlamaz ama istediği kalemleri `kalan`dan düşer (`kalan` en az 0 olur). Böylece arkadaki komutlar o kalemi alamaz, başka kalemleri alabilir.
- Değerlendirme, depoyu ya da hattı değiştiren her olaydan hemen sonra yapılır: kaynak gelişi, iş bitişi, yağma, iptal, sıra değişikliği. Sunucu en erken başlama anını yalnızca köyün üretimine göre hesaplar ve oyuncuya **tahmini başlama** olarak gösterir; yoldaki kervan bu hesaba girmez. Bu anın olay olarak kurulması mimari kaleminin işidir.
- Aynı anda varan olaylar Patron'un eşitlik bozucusuyla sıralanır. Bir olay, ardından yapılan değerlendirme bitmeden sonraki olay işlenmez.
- Gerekçe: Önce verilen komutun hakkı korunursa oyuncu sonucu önceden okur ve 3-5 hamle planlayabilir. Rakip seçenek "sığan başlar"dır: küçük işleri hızlandırır ama büyük işi hiç başlatmayabilir ve sırayı okunmaz yapar. Küçük işi öne almak isteyen oyuncu sırayı kendisi değiştirebilir.

## 3. Kaynak ayırma ve yağma (öneri)

- Komut beklerken kaynak **ayrılmaz**, kısmen de ayrılmaz. Hak sırası yalnızca komutlar arasında geçerlidir. Yağma, hırsızlık ve kundaklama depoyu, bekleyen komut yokmuş gibi görür. Gerekçe: Ayrılan kaynak yağmaya kapalı olsaydı, büyük bir komut vermek bedava bir kalkan olurdu.
- Yağma başlamış işe dokunmaz, çünkü düşülen kaynak artık depoda değil, işin içindedir. Yağmanın ne kadar aldığını [yağma kuralı](yagma-ve-onceden-emir.md) belirler.
- İki strateji ayakta kalır. **Erken başlatan** küçük işleri hemen başlatır; deposu boş kalır, yağmaya az açıktır ama büyük yapıyı geç kurar. **Biriktiren** büyük iş için deposunu doldurur; gündüz yağma riskini taşır, karşılığında büyük yapıyı erken kurar. Bekçi ve çukur biriktireni korur.
- Plan adımları (P3) da bu kurala uyar. Planın kendi koşulları ve "değilse" yolu [önceden emir](yagma-ve-onceden-emir.md) belgesindedir.

## 4. İptalin iadesi (öneri)

- `bekliyor` durumundaki komut iptal edilirse kayıp olmaz, çünkü henüz hiçbir şey düşülmemiştir. Komutun hak sırasındaki yeri kalkar ve arkadaki komutlar hemen değerlendirilir.
- `basladi` durumundaki iş iptal edilirse harcanan malın %50'si döner; kullanılmamış teçhizat parçası (yay, ok başı) ve nüfus tam döner. Depoya sığmayan kısım kaybolur. İade, iptal anında depoya girer ve yağmaya açıktır.
- Kötüye kullanım yolu: Oyuncu malı başlamış bir işe gömer, yağmadan sonra iptal edip geri almaya çalışır. Örnek: Depoda açıkta 800 odun var, yağma 250 odun alacak. Oyuncu 600 odunluk bir iş başlatır; yağma kalan 200 odunu alır, iptalle 300 odun döner. Oyuncunun elinde 300 odun kalır; hile yapmasaydı 550 odun kalacaktı. Hile kaybettirir.

## 5. Bildirim (öneri; kanalı ve zamanlaması akış uzmanınındır)

| Olay | Kime | İçerik |
| --- | --- | --- |
| Bir kayıp olayı (yağma, gece hırsızlığı, kundaklama) bekleyen komutların tahmini başlamasını ileri atar ya da ortadan kaldırır. Kaynağın kalmadığı durumda bildirmek **karardır**, her gecikmede bildirmek öneridir (BK4). | Köyün sahibi | Olay başına tek ileti: olay ve raporu; etkilenen her komut için kuyruk, komut, eski ve yeni tahmini başlama ("yok" olabilir), eksik kalem ve miktarı |
| Yeni verilen komutun tahmini başlaması yok (ihtiyaç depoyu aşıyor, önkoşul yok ya da üretim eksiye düşmüş) | Komutu veren | Neden ve komutun başlaması için ne yapılması gerektiği; komut bekler |
| Komut kendiliğinden başladı | Köyün sahibi | Anında değil, oyuncunun giriş özetinde |

Gecikmeyen komut bildirilmez. Gece girmeyen oyuncu iletiyi ilk girişinde görür.

## 6. Sınır örnekleri (sayılar deneme)

- **A. Önce büyük komut verildi.** Depoda 300 odun var, üretim saatte 100 odun. 10.00'da önce K1 (ambar, 600 odun), hemen ardından K2 (10 yay gövdesi, 200 odun) verilir; hatlar boş. K1'e odun yetmez, `kalan` 300'den 0'a düşer; K2 `kalan`da odun bulamaz ve bekler. K1 13.00'te başlar (300 + 3 × 100), K2 ise 15.00'te. Oyuncu K2'yi öne alırsa K2 10.00'da başlar, depoda 100 odun kalır ve K1 15.00'te başlar. "Sığan başlar" kuralında ikinci sonuç, oyuncuya sorulmadan çıkardı.
- **B. Yağma bekleyen komutu geciktirir.** 14.00'te depoda 500 odun var, üretim saatte 100 odun. K1 (ambar, 800 odun) bekliyor, tahmini başlaması 17.00. 15.00'te depo 600 odundayken yağma 250 odun alır ve depoda 350 odun kalır. Eksik 450 odun olur, yeni tahmini başlama 19.30. Bildirim: "Ambar: 17.00 → 19.30, eksik 450 odun" ve yağma raporu. O sırada eğitimdeki 10 okçu başlamış iştir; malzemesine dokunulmaz.
- **C. Kervan ile yağma aynı saniyede varır.** Depoda 100 odun var, üretim saatte 100 odun. K1 500 odun bekliyor, tahmini başlaması 16.00. 12.00.00'da 400 odun taşıyan bir kervan ve 300 odun alacak bir yağma varır. Kervan emri 08.10'da, yağma emri 09.30'da verilmişse kervan önce işlenir: depo 500 odun olur, K1 hemen başlar, depo boşalır ve yağma boş depo bulur. Emirlerin sırası tersse yağma önce işlenir ve 100 odunu alır; bildirim "16.00 → 17.00" der. Ardından kervan 400 odun getirir ve K1 13.00'te başlar.

## Patron'a sorular

- **BK1.** Bekleyen komutlardan hangisi önce başlasın: hak sırasındaki ilk komut (oyuncu sırayı değiştirebilir) mi, kaynağı yeten ilk komut mu? Önerimiz: hak sırası.
- **BK2.** Yağma başlamış işe hiç dokunmasın mı? Önerimiz: dokunmasın, yalnızca depodan alsın.
- **BK3.** Başlamış iş iptal edilirse harcananın yarısı mı dönsün? Yola çıkmış saldırının iptali geri çağırma mı sayılsın? Önerimiz: yarısı dönsün; saldırıda geri çağırma.
- **BK4.** "Kaynak kalmazsa bildir" yalnızca komutun tahmini başlaması tümden ortadan kalktığında mı geçerli, yoksa her gecikmede mi? Önerimiz: her gecikmede, olay başına tek ileti.
- **BK5.** Köy el değiştirir ya da yıkılırsa bekleyen komutlara ne olsun? "Reddedilen komut olmayacak" kararı, sistemin komutu iptal etmesini de yasaklıyor mu? Önerimiz: bekleyen komutlar iptal olsun, başlamış işler köyle birlikte yeni sahibine geçsin.
- **BK6.** Köy başına 10 bekleyen komut sınırı uygun mu? Önerimiz: evet; sınır, sunucu yükünü belli tutar.
