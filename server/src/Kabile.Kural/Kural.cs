namespace Kabile.Kural;

/// <summary>
/// KALIP 1, olayın kendi anıyla hesap. Bir girdi işlenirken "şimdi" sunucu saati değil girdinin kendi anıdır;
/// sunucu üç saat kapalı kalsa bile her olay, olması gereken anın durumuna göre çözülür ve sonuç değişmez.
/// Çekirdek saf kalır: durum ve girdi girer, yeni durum ve olaylar çıkar.
/// </summary>
public static class Kural
{
    public static Sonuc Uygula(Dunya dunya, Girdi girdi, Icerik icerik)
    {
        var oAnki = dunya.Ilerlet(girdi.An);

        var sonuc = girdi switch
        {
            YapiEkle g => Yapim.Ekle(oAnki, g, icerik),
            YapiBitti g => Yapim.Bitir(oAnki, g, icerik),
            OrduGonder g => Sefer.Gonder(oAnki, g, icerik),
            OrduVardi g => Sefer.Var(oAnki, g, icerik),
            OrduDondu g => Sefer.Don(oAnki, g),
            BekleyeniIptal g => Bekleyen.Iptal(oAnki, g, icerik),
            BekleyenKontrol g => Bekleyen.Kontrol(oAnki, g),
            _ => throw new InvalidOperationException($"Bilinmeyen girdi türü: {girdi.GetType().Name}"),
        };

        // Her işleyiciden sonra ortak adım: değişen köylerin bekleyen komutları aynı ana göre değerlendirilir.
        return Bekleyen.SonAdim(oAnki, girdi, sonuc, icerik);
    }
}
