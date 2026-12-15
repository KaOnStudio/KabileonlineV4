# Oyun anlayışı: teknik ek

Direktif: KAON-0023. **Durum: öneri.** Patron onaylamadan bağlayıcı değildir. Sayılar tahmindir, ölçülmedi.

## Özet

- Tarif tek bir orta VPS'e sığar (öneri: 4 çekirdek, 8 GB bellek, 80 GB disk). Darboğaz işlemci değil, doğru sıralama ve veri büyümesidir.
- En büyük değişiklik: "günde bir kez dönen köy" yerine **zamanlı olay kuyruğu** ve **son hesap anı + oran** ile hesaplanan üretim. Saf kural çekirdeği, tek uygulama ve tek PostgreSQL yerinde kalır.
- Yeni gereken tek altyapı parçası: açık tarayıcıya sunucudan bildirim (SSE). Ayrı kuyruk sunucusu, önbellek ve ikinci makine yine gerekmez.
- Kadroda karşılanmayan alanlar: görsel üretim ve görsel arayüz dili, ses ve müzik, topluluk ve oyuncu desteği, denge benzetimi aracı, yük testi senaryosu, oynanış testi, oyun verisi analizi, izleyen YZ'nin mühendisliği, hukuk ve gizlilik metni.

## 1. Tarifin teknik anlamı

**Akan üretim saklanarak değil hesaplanarak tutulur.** Her köyde her kaynak için üç sayı yazılır: son hesap anındaki miktar, o andaki saatlik oran, depo tavanı. Bugünkü miktar = miktar + oran × geçen süre, tavanla kesilir. Kimse saniyede bir köy güncellemez. Oran yalnızca bir şey değişince (işçi yeri, biten yapı, gece başlangıcı) yeniden yazılır; o anda önce eski oranla "şu ana getir", sonra yeni oran yazılır. Eksi oran (ör. yiyecek tüketimi) için stoğun sıfıra düşeceği an hesaplanıp olay olarak kuyruğa konur. Gece ve gündüz oranı farklıysa gün batımı ve doğumu da birer sınır olayıdır; saatleri tarihe göre içerik verisinden gelir.

**Her süreç bir zamanlı olaydır.** Yapı bitti, birlik yetişti, bilim ya da kültür adımı tamamlandı, kervan vardı, ordu vardı, ordu döndü: hepsi tek bir olay tablosunda `(zaman, sıra no, tür, hedef, yük, kural sürümü)` satırıdır. İşleyici olayları zamana, eşitlikte sıra numarasına göre tek tek işler; her olay kendi veritabanı işlemidir. Sonucu saatin şimdiki değeri değil olayın kendi zamanı belirler, bu yüzden geç işlenen olay da doğru sonucu verir: çevrimdışı oyuncu, kapalı kalan sunucu, sabah yığılması adaleti bozmaz. Oyuncu bir köyü okurken ya da değiştirirken o köyün vakti geçmiş olayları önce işlenir.

**Eşzamanlı saldırılar sıralıdır, toplanmaz.** Aynı köye aynı saniyede üç ordu varırsa varış anı, sonra gönderim sırası (sıra no) belirler; her savaş bir öncekinin bıraktığı köye karşı çözülür. Eşitlik kuralı yazılı ve deterministiktir; savaş kuralı bunu bilmelidir (sahibi `game-design-systems`). Kilit hep aynı sırayla (köy kimliği küçükten büyüğe) alınır, kilitlenme olmaz. Aynı isteğin iki kez gelmesi, istemcinin ürettiği istek kimliğinin tekilliğiyle ikinci etkiyi doğurmaz.

**Kaba yük (varsayım: 1000 günlük aktif, akşam tepesinde 300 eşzamanlı).**

| Kalem | Tahmin | Orta VPS için |
| --- | --- | --- |
| İstek | eşzamanlı oyuncu başına 10 saniyede 1 → tepe 30/sn | tek Node sürecinin rahat payı |
| Zamanlı olay | oyuncu başına günde ~100 → 100 bin/gün, ortalama 1,2/sn, gün doğumu tepesi 20/sn | olay başı 5-20 ms; tepede bir çekirdeğin %40'ı |
| Açık bildirim bağlantısı | 300 | birkaç MB bellek |
| Durum verisi | oyuncu başına ~50 KB → 50 MB | önemsiz |
| Olay ve rapor kaydı | ~30 MB/gün → yılda ~10 GB | 90 günden eskisi özetlenir, ham hali arşive; canlı veritabanı 5 GB altında |
| Kral sıralaması | saatte bir anlık görüntü | saniyeden kısa |

Sonsuz harita yalnızca yerleşilmiş ya da değişmiş karoları saklar; boş karo dünya tohumundan hesaplanır. Bu tahmin 1000 eşzamanlı oyuncuyla da aynı mimaride kalır, yalnız VPS bir boy büyür. Yük testi doğrulamadan VPS boyu kesinleşmez.

**Gerçek zamanlı bildirim gerekir ama küçük.** Saldırı geliyor, kervan vardı, ittifak mesajı gibi olayları açık sekmeye anında iletmek için tek yönlü sunucu olayları (SSE) yeter; çift yönlü bağlantı gerekmez. Bağlantı koparsa ekran yeniden okur, durum kaybolmaz. Tarayıcı kapalıyken bildirim (web push) ayrı bir karardır, ekran ve akış tasarımına aittir.

**İzleyen YZ, ne olursa olsun, oyuncu gibi davranır.** Durumu doğrudan değiştiremez; olay kaydını okur, oyuncunun kullandığı komutlarla yazar, her yazdığı kayıtlıdır. Kural tabanlıysa (kadimler gibi dünyada yaşayan güç) VPS'e sığar. Dil modeliyse dış hizmettir: sonucu belirlemez, yalnızca metin üretir, ürettiği metin saklanır ki tekrar oynatma aynı sonucu versin; bedeli aylık ücret ve gecikmedir. Hile gözcüsüyse gece toplu çalışan bir analizdir, oyunu yavaşlatmaz.

## 2. Mevcut öneriler bu tarife ne kadar uyuyor

Uyan: uçtan uca TypeScript, tek uygulama, tek PostgreSQL, saf kural çekirdeği, sunucunun sonucu belirlemesi, üç ayrı sürüm, üç adımlı taşıma, istek kimliğiyle tekillik, çok oyunculuğa açık kapının dört maddesi. Değişmesi gerekenler:

1. **Kural fonksiyonunun imzası** (`teknoloji-karari.md`, "Kural saf bir fonksiyondur"): "köy, plan, kural sürümü, gün" yerine "durum, olay, kural sürümü, an". Öneri: çekirdek saf kalır, girdisi değişir.
2. **Gün dönümü veridir, zamanlayıcı her dakika sorar:** olay kuyruğuna dönüşür, saniye çözünürlüğünde. Öneri: gün dönümü, olay türlerinden biri olarak kalabilir; tasarım günlük hesabı kaldırırsa tür silinir.
3. **"Yük küçüktür, 1000 köy 10 saniye":** bölüm 1'deki tablo yerine geçsin.
4. **"Bilerek eklemediklerimiz: sürekli açık bağlantı":** SSE eklenir. Ayrı kuyruk ve önbellek sunucusu yine eklenmez; olay tablosu kuyruğun kendisidir.
5. **"Oyun saniyelik gerçek zamana dönerse yeniden bakarız":** bakıldı. Zamanlı olay oyunu bir aksiyon oyunu değildir; dil ve yığın önerisi değişmez. Açık dil sorusu (karar A) yerinde durur.
6. **Kural değişikliği duyurulmuş gün dönümünde başlar:** duyurulmuş bir anda başlar. Öneri: o an bir oran sınırıdır; yolda olan ordu ve süren inşaat, başladığı kural sürümünün süre ve bedeliyle biter.
7. **05.45-06.15 yayın yasağı ve izlemedeki "06.10'da sabahı hesaplanmamış köy":** yasak kalkar (yeniden başlayınca geciken olaylar kendi zamanlarıyla işlenir); akşam tepesinde yayın yapılmaz. İzleme ölçütü "vakti 60 saniyeden fazla geçmiş işlenmemiş olay sayısı" olur.
8. **VPS isteği** (`gelistirme-plani.md`, 2 çekirdek, 4 GB, 40 GB): 4 çekirdek, 8 GB, 80 GB olarak güncellenir; yedek isteği (en çok 5 dakika kayıp) aynen kalır.
9. **Plan kalemleri 3, 6 ve 7** ("gün dönümünün beş adımı", "üç gün kapalı sunucu üç sabahı işler", "yarını gör"): kabul ölçütleri olay diliyle yeniden yazılır, ör. "kapalı kalan sunucu açılınca bütün geciken olayları zaman sırasıyla bir kez işler", "yarını gör" yerine "şu an ve sıradaki olaylar". Öneri: emek zinciri kuralı sürekli zamana çevrilmeden bu kalemler yeniden açılmaz.
10. **Prototipin kendisi:** README'ye göre gün yalnızca düğmeyle döner, durum `game/.data` klasöründe durur, tek oyunculudur. Süren akan zaman işi durdurulmaz; öneri, ilk teslimde "son hesap anı + oran" ve olay tablosu biçimine uyduğunun bir mimari incelemeyle denetlenmesidir. Çok oyunculu dünyadan önce kayıt PostgreSQL'e taşınır.
11. **"Hesap, harita, ittifak şimdi eklenmez":** prototip için doğru kalır. Öneri: tarif onaylanınca ikinci bir geliştirme planı bunları kilometre taşlarına böler (hesap ve oturum, harita, ordu ve savaş, ticaret, ittifak ve sıralama, YZ).

## 3. Bu ölçekte gereken iş alanları

| Alan | Karşılayan |
| --- | --- |
| Kural, ekonomi, savaş, ticaret, ittifak, kadimlerin davranış kuralı | `game-design-systems` (iş yükü tek uzmana ağır) |
| Kurgu, metin, ara senaryolar | `game-design-narrative` |
| Oyuncu yolculuğu, ekran ve bildirim akışı | `game-design-player-experience` |
| Mimari, veri modeli, inceleme | `game-development-architect` |
| Sunucu kodu, olay kuyruğu, API, oturum | `game-development-engine` |
| Tarayıcı kodu, harita ekranı, uçtan uca test | `game-development-web` |
| Denge benzetimi (binlerce oyuncu gününü koşturan araç) | kimse; analiz `game-design-systems`, aracın kodu tanımsız |
| Yük testi | senaryosunu kimse yazmıyor; ortamı işletme ekibi'nın |
| Görsel üretim ve görsel arayüz dili (simge, harita karosu, illüstrasyon) | kimse |
| Ses ve müzik | kimse |
| Topluluk, duyuru, oyuncu desteği, sohbet ve ad moderasyonu | kimse |
| Oynanış testi (insan gözüyle deneme turları) | kimse |
| Oyun verisi analizi (denge ve terk ölçümü) | kimse |
| İzleyen YZ'nin mühendisliği (ajan ya da dil modeli entegrasyonu) | kimse; davranış kuralı `game-design-systems` |
| Hukuk ve gizlilik metni (kullanım koşulları, kişisel veri) | kimse |
| Sunucu, dağıtım, izleme, yedek, güvenlik denetimi | işletme ekibi |

## 4. Patron'a teknik sorular

1. **"1000 aktif oyuncu" günde mi, aynı anda mı?** Hesap ve VPS boyu buna bağlıdır. Önerim: 1000 günlük aktif, akşam 300 eşzamanlı hedefi; mimari 1000 eşzamanlıda değişmez, yalnızca VPS büyür.
2. **İzleyen YZ ücretli bir dil modeli hizmeti kullanabilir mi, kullanırsa aylık tavan ne?** Önerim: ilk sürüm kural tabanlı ve VPS içinde; dil modeli gelirse yalnızca metin üretir, sonucu belirlemez, aylık tavanı Patron koyar.
