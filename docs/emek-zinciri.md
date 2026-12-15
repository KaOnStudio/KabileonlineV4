# Emek zinciri: ilk prototipin çekirdek kuralı

Direktif: KAON-0012; kural boşlukları KAON-0014, karar KAON-0017. Durum: **beş kural Patron'un kararı** (2026-12-15), gerisi öneri. **Bu belgedeki bütün sayılar denemedir**; oynandıkça değişir.

## Özet

- Bir köyün var, içinde 12 kişi. Her gün kimin ne iş yapacağını sen söylersin.
- **Karar:** Köy günde bir kez, sabah 06.00'da hesabını yapar. Buna **gün dönümü** diyoruz. Beş karar ve Patron'un sözü aşağıdadır.
- Toplanan malzeme yapıya, yapı tezgâha, tezgâh kılıca, zırha ve ayakkabıya dönüşür.
- **Karar:** Tek birlik tipi var, üç kişilik. Bir **birlik** üç takım teçhizat, dokuz yiyecek (deneme) ve üç kişi ister; biri eksikse kurulmaz. Dağıtılırsa teçhizat döner, yiyecek dönmez. Birliğe giden üç kişi çalışmaz ama sofraya oturur; asker bu yüzden değerlidir.
- Günde bir giriş yeter. Yüz kez giren, bir kez girenden fazlasını alamaz. Girmediğin gün köy son planınla çalışır, hiçbir şey eksilmez; örnekte bedeli, ikinci birliğin bir gün gecikmesidir.
- **Karar:** Malzemesi yetmediği için boşta kalan kişi, plan kaydedilirken tarlada sayılmaz; ama o gün gerçekten tarlaya gider. Hiç iş verilmemiş kişi plan kaydında da tarlada sayılır.
- **Karar:** Yapımı süren tezgâha önceden usta ve iş yazılamaz; tezgâh bitince yazılır.
- "Önce tezgâh" ilk birliği 4. günde kurar. "Önce ev" 6. günde kurar ama köyü daha kalabalık olur.
- **Karar:** İlk prototip savaş kuralı olmadan, deneme sayılarıyla yapılır. En zayıf yanı bundan doğar: birliği erken kurmanın henüz bir getirisi yok.

## Patron'un kararı

Patron'un sözü (2026-12-15), aynen: "emek zinciri de ok. zaten prototip için detaylı bir şey istemiyorum."

Bu söz KAON-0014'ün beş önerisini kabul eder. Beşi karardır; sayıları ve örnekleri deneme kalır. Beşinin dışındaki ayrıntılar (sofra biçimi, depo ve liste sınırları) öneridir. Tablodaki cümleler önerinin sözleridir.

| # | Karar | Deneme kalan |
| --- | --- | --- |
| 1 | Günde bir hesap, 06.00'da | Adım sırası, depo sınırı |
| 2 | Malzemesi olmadığı için boşta kalan kişi plan kaydedilirken tarlada sayılmaz | Yok |
| 3 | Üç kişilik tek birlik tipi; dağıtılınca teçhizat döner, yiyecek dönmez | Teçhizat ve yiyecek sayıları |
| 4 | Yapımı süren tezgâha önceden usta ve iş yazılamaz | Yapı odun ve emek sayıları |
| 5 | İlk prototip savaş kuralı olmadan, deneme sayılarıyla yapılır | Bütün sayılar |

## 1. Kural

### Başlangıç

| Kişi | Yer | Odun | Demir | Deri | Yiyecek | Teçhizat | Yapı |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 12 | 12 | 20 | 4 | 4 | 10 | yok | yok |

**Yer**, köyde barınabilecek en çok kişi sayısıdır. **Nüfus**, çalışanlar ile askerlerin toplamıdır. **Emek**, bir kişinin bir günlük işidir. Bir kişi günde tek iş yapar. Bütün sayılar tam sayıdır; yuvarlama hiç gerekmez.

### İşler

| İş | Bir kişi bir günde | En çok kaç kişi |
| --- | --- | --- |
| Tarla | 4 yiyecek | sınırsız |
| Orman | 3 odun | sınırsız |
| Ocak | 2 demir | sınırsız |
| Ağıl | 2 deri | sınırsız |
| Yapı işi | 1 emek | 4 |
| Demirhane | 1 kılıç ya da 1 zırh | 3 |
| Saraçhane | 1 çift ayakkabı | 3 |

Tarla, orman, ocak ve ağıl baştan vardır, yapılmaz.

### Yapılar

| Yapı | Odun | Emek | Ne sağlar? | Kaç tane? |
| --- | --- | --- | --- | --- |
| Demirhane | 8 | 4 | Kılıç ve zırh | 1 |
| Saraçhane | 4 | 2 | Ayakkabı | 1 |
| Ev | 16 | 8 | 3 kişilik yer | sınırsız |

### Teçhizat ve birlik

| Parça | Malzeme | Emek |
| --- | --- | --- |
| Kılıç | 2 demir, 1 odun | 1 |
| Zırh | 2 demir, 1 deri | 1 |
| Ayakkabı (çift) | 1 deri | 1 |

**Bir birlik = 3 çalışan + 3 kılıç + 3 zırh + 3 çift ayakkabı + 9 yiyecek.** Tek birlik tipi budur.

### Oyuncu ne yapar?

1. **Birlik kurar.** Hepsi hazırsa birlik hemen kurulur. Teçhizat ve yiyecek stoktan düşer, seçtiğin üç çalışan asker olur. Biri bile eksikse kurulmaz; kurulum kuyruğa alınmaz.
2. **İş dağıtır.** Her çalışana bir iş verir. Plan, sen değiştirene kadar her gün aynen sürer. Gün dönümüne kadar istediğin kadar değiştirebilirsin; yalnızca son hâli sayılır.
3. **Liste yazar.** Yapı listesinde en çok 3 yapı, her tezgâhın listesinde en çok 6 parça durur. Malzeme listeye yazınca değil, iş başlarken düşer; başlamamış iş bedelsiz silinir. Başlamış yapı silinmez, bitene kadar ilk sırada kalır. **Karar:** Yapımı süren tezgâha önceden usta ve iş yazılamaz; plan yazılırken tezgâhın bitmiş olması gerekir.
4. **Birlik dağıtabilir.** Üç kişi çalışan olur ve iş verilmemiş sayılır (aşağıdaki boşta kalma kuralı). **Karar:** Teçhizat geri döner, yiyecek dönmez (deneme: 9 yiyecek).
5. **Yarını görür.** Oyun, planın şu anki hâliyle yarın sabahki stok ve nüfusu önceden gösterir. Kuralda şans yoktur, sonuç aynen çıkar.

**Sofra kuralı:** Tarlada sayılan kişinin (bkz. aşağıdaki kural) 4 katı, nüfustan az olamaz. Az ise plan kaydedilmez, birlik de kurulmaz. Asker de günde 1 yiyecek yer ve yer tutar. Köy böylece aç kalmaz, stoktaki yiyecek yemekle azalmaz. Stok sıfırlansa bile sofra o günün hasadıyla kurulur; yalnızca yeni birlik bekler.

**Boşta kalma kuralı (karar):** Gün dönümünde yapacak işi olmayan herkes tarlaya gider. Bu; yeni gelen, dağıtılan birliğin kişisi, listesi biten usta, malzemesi yetmeyen usta ya da yapıcı ve gereğinden fazla yapıcı için aynıdır. Plan kaydedilirken ise ikisi ayrılır:

- **Sayılır:** Hiç iş verilmemiş kişi (ve tarlaya yazılan).
- **Sayılmaz:** Bir işe yazılmış ama o işi o gün yapamayacak kişi; örnek, tezgâha yazılıp malzemesi yetmeyen usta. Yine de o gün gerçekten tarlaya gider ve hasada girer.

Sayılan kişi hep gerçekten tarlaya gidenlerin içindedir; yalnızca fazlası sayılmaz. Bu yüzden plan girmediğin günlerde de köyü aç bırakmaz: yeni gelen iş verilmemiş olduğundan tarlaya gider (+4 yiyecek), nüfus en çok 1 artar. Kayıtta bakılan, 5. maddedeki yarın sabah hesabıdır.

### Gün dönümü

**Karar:** Günde bir hesap, her sabah 06.00'da (Türkiye saati). Adımların sırası ve sınırlar deneme; sıra hep şudur:

1. **Yapı.** Yalnızca listedeki ilk yapı üzerinde çalışılır. Başlarken odununun tamamı düşer; odun yetmezse başlamaz ve yapıcılar tarlaya gider. Emek birikir, yarım kalan ertesi gün sürer. Gerekenden fazla yapıcı tarlaya gider. Biten tezgâh o sabah çalışmaz: ustası ve işi, bitmeden yazılamamıştı.
2. **Demirhane, sonra saraçhane.** Her usta listedeki sıradaki parçayı yapar. Sıradakinin malzemesi yetmiyorsa liste atlamaz, bekler ve usta o gün tarlaya gider. Biten parça rafa konur; rafın sınırı yoktur.
3. **Toplama.** Bütün ürünler eklenir. Yani bugün toplanan yarın işlenir.
4. **Sofra.** Nüfus kadar yiyecek düşer. Sonra odun, demir, deri ve yiyeceğin her biri **30** ile sınırlanır; fazlası toplanmamış sayılır.
5. **Nüfus.** Boş yer varsa 1 kişi gelir; aynı sabah biten evin yeri sayılır. Gelen, o günden sonra yer ve çalışır.

Sabah hesabından sonra yeni gün başlar. Köyün 1. günü, kurulduğu andan ilk gün dönümüne kadardır. Prototip, denemeyi hızlandırmak için günü elle çevirebilir; kural değişmez.

## 2. Önce tezgâh: yedi gün

Tablolarda K kılıç, Z zırh, A ayakkabı çiftidir. "Nüfus" sütunu nüfus/yer diye okunur.

### 1. gün

**Karar:** Teçhizat yolu bir an önce açılsın. **Plan (12):** tarla 3, yapı 4 (Demirhane), orman 2, ocak 2, ağıl 1.

| Adım | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Başlangıç | 20 | 4 | 4 | 10 | 0-0-0 | 12 | 0 | 12/12 |
| Yapı: Demirhane, -8 odun, 4/4 emek, bitti | 12 | 4 | 4 | 10 | 0-0-0 | 12 | 0 | 12/12 |
| Tezgâh: henüz yok | 12 | 4 | 4 | 10 | 0-0-0 | 12 | 0 | 12/12 |
| Toplama: +6 odun, +4 demir, +2 deri, +12 yiyecek | 18 | 8 | 6 | 22 | 0-0-0 | 12 | 0 | 12/12 |
| Sofra: -12 yiyecek | 18 | 8 | 6 | 10 | 0-0-0 | 12 | 0 | 12/12 |
| Nüfus: yer dolu | 18 | 8 | 6 | 10 | 0-0-0 | 12 | 0 | 12/12 |

### 2. gün (kısa)

**Plan (12):** tarla 3, yapı 2 (Saraçhane), demirhane 3 (kılıç), orman 2, ocak 2.

- Odun 18 - 4 - 3 + 6 = 17. Demir 8 - 6 + 4 = 6. Deri 6. Yiyecek 10 + 12 - 12 = 10.

### 3. gün

**Karar:** Birliğin son parçaları yapılırken ev de başlasın. **Plan (12):** tarla 3, yapı 3 (Ev), demirhane 3 (zırh), saraçhane 3.

| Adım | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sabah | 17 | 6 | 6 | 10 | 3-0-0 | 12 | 0 | 12/12 |
| Yapı: Ev, -16 odun, 3/8 emek | 1 | 6 | 6 | 10 | 3-0-0 | 12 | 0 | 12/12 |
| Demirhane: 3 zırh, -6 demir, -3 deri | 1 | 0 | 3 | 10 | 3-3-0 | 12 | 0 | 12/12 |
| Saraçhane: 3 ayakkabı, -3 deri | 1 | 0 | 0 | 10 | 3-3-3 | 12 | 0 | 12/12 |
| Toplama: +12 yiyecek | 1 | 0 | 0 | 22 | 3-3-3 | 12 | 0 | 12/12 |
| Sofra: -12 yiyecek | 1 | 0 | 0 | 10 | 3-3-3 | 12 | 0 | 12/12 |
| Nüfus: yer dolu | 1 | 0 | 0 | 10 | 3-3-3 | 12 | 0 | 12/12 |

### 4., 5. ve 6. gün (kısa)

4. gün girer girmez ilk birlik kurulur:

| Birlik | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- |
| Önce | 10 | 3-3-3 | 12 | 0 | 12/12 |
| Sonra | 1 | 0-0-0 | 9 | 3 | 12/12 |

Aşağıdaki "kapanış", gün dönümünden sonraki durumdur; ertesi günün sabahıdır.

| Gün | Plan | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 4 | tarla 3, yapı 4 (Ev 7/8), ocak 2 | 1 | 4 | 0 | 1 | 0-0-0 | 9 | 3 | 12/12 |
| 5 | tarla 3, yapı 1 (Ev bitti), orman 1, ocak 1, ağıl 3 | 4 | 6 | 6 | 1 | 0-0-0 | 10 | 3 | 13/15 |
| 6 | tarla 4, demirhane 3 (kılıç), ocak 3 | 1 | 6 | 6 | 4 | 3-0-0 | 11 | 3 | 14/15 |

6. günün hesabı: odun 4 - 3 = 1; demir 6 - 6 + 6 = 6; yiyecek 1 + 16 - 13 = 4.

### 7. gün

**Karar:** Yarın ikinci birlik kurulsun; eksik azık için tarlaya fazladan bir kişi. **Plan (11):** tarla 5, demirhane 3 (zırh), saraçhane 3.

| Adım | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sabah | 1 | 6 | 6 | 4 | 3-0-0 | 11 | 3 | 14/15 |
| Yapı: liste boş | 1 | 6 | 6 | 4 | 3-0-0 | 11 | 3 | 14/15 |
| Demirhane: 3 zırh, -6 demir, -3 deri | 1 | 0 | 3 | 4 | 3-3-0 | 11 | 3 | 14/15 |
| Saraçhane: 3 ayakkabı, -3 deri | 1 | 0 | 0 | 4 | 3-3-3 | 11 | 3 | 14/15 |
| Toplama: +20 yiyecek | 1 | 0 | 0 | 24 | 3-3-3 | 11 | 3 | 14/15 |
| Sofra: -14 yiyecek | 1 | 0 | 0 | 10 | 3-3-3 | 11 | 3 | 14/15 |
| Nüfus: 1 kişi geldi | 1 | 0 | 0 | 10 | 3-3-3 | 12 | 3 | 15/15 |

8. gün sabahı ikinci birlik kurulabilir.

## 3. Önce ev: yedi gün

### 1. gün

**Karar:** Önce köy kalabalıklaşsın. **Plan (12):** tarla 3, yapı 4 (Ev), orman 3, ocak 2.

| Adım | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Başlangıç | 20 | 4 | 4 | 10 | 0-0-0 | 12 | 0 | 12/12 |
| Yapı: Ev, -16 odun, 4/8 emek | 4 | 4 | 4 | 10 | 0-0-0 | 12 | 0 | 12/12 |
| Tezgâh: henüz yok | 4 | 4 | 4 | 10 | 0-0-0 | 12 | 0 | 12/12 |
| Toplama: +9 odun, +4 demir, +12 yiyecek | 13 | 8 | 4 | 22 | 0-0-0 | 12 | 0 | 12/12 |
| Sofra: -12 yiyecek | 13 | 8 | 4 | 10 | 0-0-0 | 12 | 0 | 12/12 |
| Nüfus: yer dolu | 13 | 8 | 4 | 10 | 0-0-0 | 12 | 0 | 12/12 |

### 2. gün (kısa)

**Plan (12):** tarla 3, yapı 4 (Ev 8/8, bitti), orman 1, ocak 2, ağıl 2.

- Odun 13 + 3 = 16. Demir 8 + 4 = 12. Deri 4 + 4 = 8. Yiyecek 10. Bir kişi geldi: 13/15.

### 3. gün

**Karar:** Artık tezgâh. Nüfus 13 olduğu için tarlada 4 kişi gerekir. **Plan (13):** tarla 4, yapı 4 (Demirhane), orman 1, ocak 3, ağıl 1.

| Adım | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sabah | 16 | 12 | 8 | 10 | 0-0-0 | 13 | 0 | 13/15 |
| Yapı: Demirhane, -8 odun, 4/4 emek, bitti | 8 | 12 | 8 | 10 | 0-0-0 | 13 | 0 | 13/15 |
| Tezgâh: henüz çalışmıyor | 8 | 12 | 8 | 10 | 0-0-0 | 13 | 0 | 13/15 |
| Toplama: +3 odun, +6 demir, +2 deri, +16 yiyecek | 11 | 18 | 10 | 26 | 0-0-0 | 13 | 0 | 13/15 |
| Sofra: -13 yiyecek | 11 | 18 | 10 | 13 | 0-0-0 | 13 | 0 | 13/15 |
| Nüfus: 1 kişi geldi | 11 | 18 | 10 | 13 | 0-0-0 | 14 | 0 | 14/15 |

### 4., 5. ve 6. gün (kısa)

| Gün | Plan | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 4 | tarla 4, yapı 2 (Saraçhane bitti), demirhane 3 (kılıç), orman 2, ocak 2, ağıl 1 | 10 | 16 | 12 | 15 | 3-0-0 | 15 | 0 | 15/15 |
| 5 | tarla 4, demirhane 3 (zırh), saraçhane 3, orman 4, ocak 1 | 22 | 12 | 6 | 16 | 3-3-3 | 15 | 0 | 15/15 |
| 6 | **ilk birlik kurulur**; tarla 4, yapı 4 (2. Ev 4/8), demirhane 3 (kılıç), saraçhane 1 | 3 | 6 | 5 | 8 | 3-0-1 | 12 | 3 | 15/15 |

6. günün hesabı: birlik kurulunca yiyecek 16 - 9 = 7, çalışan 15 - 3 = 12. Sonra odun 22 - 16 - 3 = 3; demir 12 - 6 = 6; deri 6 - 1 = 5; yiyecek 7 + 16 - 15 = 8.

### 7. gün

**Karar:** İkinci ev bitsin, ikinci birlik bir gün beklesin. **Plan (12):** tarla 4, yapı 4 (2. Ev), demirhane 3 (zırh), saraçhane 1.

| Adım | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sabah | 3 | 6 | 5 | 8 | 3-0-1 | 12 | 3 | 15/15 |
| Yapı: 2. Ev, 8/8 emek, bitti | 3 | 6 | 5 | 8 | 3-0-1 | 12 | 3 | 15/18 |
| Demirhane: 3 zırh, -6 demir, -3 deri | 3 | 0 | 2 | 8 | 3-3-1 | 12 | 3 | 15/18 |
| Saraçhane: 1 ayakkabı, -1 deri | 3 | 0 | 1 | 8 | 3-3-2 | 12 | 3 | 15/18 |
| Toplama: +16 yiyecek | 3 | 0 | 1 | 24 | 3-3-2 | 12 | 3 | 15/18 |
| Sofra: -15 yiyecek | 3 | 0 | 1 | 9 | 3-3-2 | 12 | 3 | 15/18 |
| Nüfus: 1 kişi geldi | 3 | 0 | 1 | 9 | 3-3-2 | 13 | 3 | 16/18 |

İkinci birliğe tek çift ayakkabı eksik. O da 8. gün yapılır, birlik 9. gün sabahı kurulur.

## 4. İki sıranın farkı

| 8. günün sabahı | Önce tezgâh | Önce ev |
| --- | --- | --- |
| İlk birlik | **4. gün** | 6. gün |
| İkinci birlik | **8. gün** | 9. gün |
| Nüfus/yer | 15/15 | **16/18** |
| Birlik kurulmadan önceki çalışan | 12 | **13** |
| Ne kazandı? | İki gün erken birlik | Bir kişi fazla, üç kişilik ek yer |
| Ne ödedi? | Köy doldu. Odunu 1; yeni ev en erken 10. günün dönümünde biter, 11. sabah 16 kişi olur | İlk birlik iki gün, ikincisi bir gün geç |

"Önce ev" köyü, birer kişi artarak 10. günün sabahında 18 kişiye varır. Öteki o sabah hâlâ 15 kişidir. Fark yine de kendini katlamaz: nüfus, köy ne kadar büyük olursa olsun günde en çok 1 artar; tezgâhta da en çok 3 usta çalışır.

**Kötü çalışan bir sıra: hiç ev yapmadan iki birlik.** İkinci birlik 7. güne yetişir, yani yalnızca bir gün kazanır. Karşılığında köy 6 çalışanla kalır.

| Gün | Plan (tarla / yapı / tezgâh / toplama) | Kapanış: odun-demir-deri-yiyecek | K-Z-A |
| --- | --- | --- | --- |
| 1 | 3 / 4 Demirhane / - / ocak 3, ağıl 2 | 12-10-8-10 | 0-0-0 |
| 2 | 3 / 2 Saraçhane / 3 kılıç / orman 1, ocak 3 | 8-10-8-10 | 3-0-0 |
| 3 | 3 / - / 3 zırh, 3 ayakkabı / ocak 2, ağıl 1 | 8-8-4-10 | 3-3-3 |
| 4 | **birlik**; 4 / - / 3 kılıç / ocak 2 | 5-6-4-5 | 3-0-0 |
| 5 | 4 / - / 3 zırh, 1 ayakkabı / ağıl 1 | 5-0-2-9 | 3-3-1 |
| 6 | 3 / - / 2 ayakkabı / orman 4 | 17-0-0-9 | 3-3-3 |
| 7 | **birlik**; 3 / 3 Ev (3/8) / - / - | 1-0-0-0 | 0-0-0 |

## 5. Bir gün girmezsen

"Önce tezgâh" köyünün sahibi 6. gün hiç girmedi. Köy, 5. günün planını sürdürdü: tarla 3, orman 1, ocak 1, ağıl 3. Yapıcının işi bitmişti, yeni gelenin de işi yoktu; ikisi tarlaya gitti. Tarlada 5 kişi oldu.

| 6. gün | Odun | Demir | Deri | Yiyecek | K-Z-A | Çalışan | Asker | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Sabah | 4 | 6 | 6 | 1 | 0-0-0 | 10 | 3 | 13/15 |
| Kapanış, girmeyen | 7 | 8 | 12 | 8 | 0-0-0 | 11 | 3 | 14/15 |
| Kapanış, giren | 1 | 6 | 6 | 4 | 3-0-0 | 11 | 3 | 14/15 |

- **Biriken:** 3 odun, 2 demir, 6 deri, 20 - 13 = 7 yiyecek ve 1 kişi.
- **Duran:** Demirhane; çünkü usta verilmemişti.
- **Eksilen:** Hiçbir şey. Malzeme yalnızca senin listendeki işe dönüşerek azalır. Depo 30'da dolarsa fazlası birikmez, ama eldeki durur.

Dönünce toparlar:

| Gün | Plan | Odun | Demir | Deri | Yiyecek | K-Z-A | Nüfus |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 7 | tarla 4, demirhane 3 (kılıç), ocak 4 | 4 | 10 | 12 | 10 | 3-0-0 | 15/15 |
| 8 | tarla 4, demirhane 3 (zırh), saraçhane 3, orman 2 | 10 | 4 | 6 | 11 | 3-3-3 | 15/15 |

**Geri kaldığı miktar:** İkinci birlik 8. gün yerine 9. gün kurulur: bir gün. Nüfusta kaybı yoktur. Topladığı fazla malzeme elinde kalır, yani bir günün bir kısmını geri alır. Yine de gecikme gerçektir; giren oyuncu karar verdiği için öndedir.

Başka günlerde sonuç değişebilir. Tezgâhında ustası, listesinde işi ve malzemesi olan köy teçhizat üretmeyi de sürdürür. Altı parçalık liste, üç ustaya iki gün yeter: girdiğin gün ve girmediğin ertesi gün. Karar 4'ün bedeli şudur: tezgâh bittiğinde ustası yazılı olamaz; bittiği günün ertesinde girmeyen oyuncunun tezgâhı o gün boş kalır.

Uzun ara için kural **yazmadık**. Tatil ve hastalık [26. sorudur](patrona-sorular.md#yanıtlarından-doğan-sorular), yanıt bekliyor.

## 6. Günde kaç dakika?

"Önce tezgâh" günleri esas alındı. Süreler tahmindir; prototipte ölçülmelidir.

| Adım | 1. gün | 3. gün | 7. gün |
| --- | --- | --- | --- |
| Sabah hesabını oku | 2 dk | 2 dk | 2 dk |
| Birlik kurmaya bak | - | 1 dk | 1 dk |
| Hedef seç, eksik malzemeyi hesapla | 8 dk | 8 dk | 8 dk |
| İş dağıt (en çok 7 iş, işine 1 dk) | 5 iş, 5 dk | 4 iş, 4 dk | 3 iş, 3 dk |
| Yapı ve tezgâh listelerini yaz | 1 liste, 1 dk | 3 liste, 3 dk | 2 liste, 2 dk |
| Yarını gözden geçir | 2 dk | 2 dk | 2 dk |
| **Toplam** | **18 dk** | **20 dk** | **18 dk** |

İlk gün kuralı öğrenmek 10-20 dakika daha alabilir; yine bir saatin içindedir. Bu zincir yarım saati doldurmaz. Kalan süre oyunun öteki yanlarına aittir, burada yapay iş eklemedik.

**Sık giren neden öne geçmez?** Üretim yalnızca gün dönümünde yapılır ve planın son hâline bakar. Aynı kararı bir girişte veren de yüz girişte veren de aynı stoku alır. Girişin saati de önemsizdir.

| Oyuncu | Ne olur? |
| --- | --- |
| Gece girmeyen, akşam yarım saati olan | Hiç kaybı yok |
| Gündüz uyuyan vardiyalı | Hiç kaybı yok; gün dönümünde uyanık olması gerekmez |
| İki günde bir giren | Geri kalır. Liste iki günü taşır, ama yeni karar bir gün bekler |
| Yalnızca hafta sonu giren | **Güvence tutmuyor.** Dolu liste iki günde biter, depo birkaç günde dolar. Bir şey yitirmez ama belirgin biçimde geri kalır |

## 7. Kuralı kırma denemesi

| Deneme | Sonuç |
| --- | --- |
| Tarlayı boşaltıp herkesi ocağa göndermek | Sofra kuralı planı kaydetmez |
| Teçhizatsız, azıksız ya da kişisiz birlik | Kurulmaz. 8 yiyecek, 2 çift ayakkabı ya da tarlayı aç bırakacak seçim yetmez |
| Çok asker kurup köyü kilitlemek | Olabilir: 12 kişilik köyde 9 asker, 3 çiftçi kalır, kimse ev yapamaz. Çıkışı birliği dağıtmaktır; teçhizat geri gelir |
| Birliği gündüz kurup dönümden önce dağıtmak | Kazanç yok; her kurma 9 yiyecek götürür, teçhizat dışında hiçbir şey dönmez |
| Malzemesiz ustayı tarlada saydırmak | Sayılmaz, plan kaydedilmez. Hiç iş vermemek sayılır ve gerçekten tarlaya gider |
| Teçhizatı rafta tutup birliği hiç kurmamak | **Açık.** Üç kişi çalışmayı sürdürür. Savaş kuralı gelene kadar bu, köyü en hızlı büyüten yoldur |
| Listeye yazıp silerek malzeme saklamak | Kazanç yok; malzeme iş başlayınca düşer. Depo sınırını aşmanın tek yolu onu teçhizata çevirmektir, o da emek ister |
| İkinci hesaptan beslemek | Bu sürümde köyler arasında hiçbir aktarım yok |

## 8. İlkelerle sınama

Sorular [tasarim-ilkeleri.md](tasarim-ilkeleri.md#ilkeler) belgesindedir.

| İlke | Sonuç | Neden ve kalan zayıflık |
| --- | --- | --- |
| 2. Günde yarım saat ile bir saat yeter | **Geçti**, her gün giren için | Tek giriş, sürekli girenle aynı sonucu verir. Uzun ara için **bilgi yetmiyor** (26. soru). Hafta sonu oyuncusu geri kalır; yeni biten tezgâhı da bir gün boş bekler (karar 4) |
| 3. Öne emek geçirir; para ya da araç geçirmez | **Geçti**, bir açıkla | Para, hızlandırma, aktarım ve sık giriş kazancı yok. Ama kuralda şans olmadığı için bir hesap aracı en iyi sırayı bulabilir. Önlem: oyun "bu planla yarın sabah" sonucunu herkese kendisi göstersin. Bu açığı daraltır, kapatmaz |
| 6. Asker değerlidir | **Geçti** | Bir birlik 9 emeklik teçhizat, 12 demir, 6 deri, 3 odun, 9 yiyecek ve 3 kişi ister. Birlik durdukça bu kişiler çalışmaz, yer tutar; yerlerine yenisi için ev gerekir. Zayıflık: dağıtılan birlik aynı teçhizatla yeniden kurulabilir; yeni emek yalnızca 9 yiyecektir |

**En zayıf yer:** Birliğin değeri şimdilik yalnızca maliyetidir. Ne işe yaradığı savaş kuralıyla belli olur; ilk prototip savaş kuralı olmadan yapılacağı için (karar 5) bu bilerek böyledir. O yüzden bu prototip "birlik hazırlamak keyifli mi?" sorusunu sınar, "birlik kurmaya değer mi?" sorusunu sınamaz.

**İkinci zayıflık:** Sabah gelene kadar ekranda hiçbir şey değişmez. Adildir ama ilk gün durgun gelebilir. Prototipte ilk bakılacak şey budur.

## 9. İlk sürüm ve sonrası

| Öge | İlk sürüm | Sonra |
| --- | --- | --- |
| Malzeme | Odun, demir, deri, yiyecek | Taş, altın |
| Yapı | Demirhane, Saraçhane, Ev | Seviyeler, ikinci tezgâh, depoyu büyütmek |
| Teçhizat | Kılıç, zırh, ayakkabı | At, kalkan, ok ve yay; onarım, kalite |
| Birlik | Üç kişilik tek tip; kurma ve dağıtma | Başka tipler, talim, gelişim dalları |
| Nüfus | Günde en çok 1 kişi, ev sınırı | Ustalık, çırak, moral, vergi |
| Yiyecek | Sofra kuralı, azık | Kıtlık, kışlık, mevsim |
| Zaman | Günde bir hesap, kısa listeler | Uzun ara kuralı (26. soru yanıtlanınca) |
| Yardım | Yarının sonucunu önceden göstermek | Hazır plan önerileri |

## 10. Varsayımlar ve yazılmayanlar

Beş karar ("Patron'un kararı" bölümü) bu tabloda yoktur. Aşağıdakiler Patron'un kararı değildir; prototip ilerleyebilsin diye seçildi.

| Varsayım | Neden | İlgili soru |
| --- | --- | --- |
| Bütün sayılar sıfırdan seçildi | Eski denge sayıları elimizde yok | 2 |
| Taş ve altın yok, deri var | Ayakkabı ve zırh için deri gerekir; ötekiler zinciri kurmaya gerekmez | - |
| Asker köyde çalışmaz, yer tutar, yemek yer | Nüfus gerçekten verilmiş olsun | - |
| Dağıtılan üç kişi iş verilmemiş sayılır | Boşta kalma kuralının sonucu; Patron ayrıca kararlamadı | - |
| Listesi biten usta ve fazla yapıcı kayıtta sayılmaz | Kararın ayrımı (hiç iş verilmemiş / işe yazılmış) aynı yöne uzar | - |
| Köyde açlık yoktur | Girmeyen oyuncu kayba uğramasın | 26 ile ilgili, onu yanıtlamaz |

**Bilerek yazılmayanlar:** iki halkın farkı, ticaret (27), moral yapısı (19), savaş (karar 5), harita, uzun ara (26). Köy tarafsızdır; "ev" ve "tarla" bir halkı seçmez. Yapı adları geçicidir.
