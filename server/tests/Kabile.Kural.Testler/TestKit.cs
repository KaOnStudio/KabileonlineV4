using System.Collections.Immutable;
using System.Text.Json;

namespace Kabile.Kural.Testler;

/// <summary>Testlerin ortak malzemesi: içerik dosyası, köy kurma ve saatsiz bir "sunucu" benzetimi.</summary>
public static class TestKit
{
    public static readonly Guid Oyuncu1 = Guid.Parse("00000000-0000-0000-0000-000000000001");
    public static readonly Guid Oyuncu2 = Guid.Parse("00000000-0000-0000-0000-000000000002");
    public static readonly Guid Oyuncu3 = Guid.Parse("00000000-0000-0000-0000-000000000003");
    public static readonly Guid KoyA = Guid.Parse("00000000-0000-0000-0001-000000000001");
    public static readonly Guid KoyB = Guid.Parse("00000000-0000-0000-0001-000000000002");
    public static readonly Guid KoyC = Guid.Parse("00000000-0000-0000-0001-000000000003");

    public static string IcerikMetni() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "icerik", "iskelet-yer-tutucu.json"));

    public static Icerik IcerikYukle() => Icerik.JsondanOku(IcerikMetni());

    /// <summary>Üç köy, hepsi an 0'da kurulu: A (oyuncu 1), B (oyuncu 2), C (oyuncu 3).</summary>
    public static Dunya UcKoy(Icerik icerik) => Dunya.Kimden(
        KoyDurumu.Yeni(KoyA, Oyuncu1, icerik, new An(0)),
        KoyDurumu.Yeni(KoyB, Oyuncu2, icerik, new An(0)),
        KoyDurumu.Yeni(KoyC, Oyuncu3, icerik, new An(0)));

    /// <summary>Bayt bayt karşılaştırma için tek biçimli metin.</summary>
    public static string Metin(object nesne) => JsonSerializer.Serialize(nesne);
}

/// <summary>
/// Sunucunun işçi döngüsünün saatsiz karşılığı: vakti gelen en küçük (an, sıra) girdiyi alır, etki anıyla
/// kurala verir, çıkan olayları bekleyenlere ekler. "Şimdi" yalnızca hangi girdilerin hazır olduğunu söyler.
/// </summary>
public sealed class Calistirici(Icerik icerik, Dunya dunya)
{
    private readonly List<Girdi> _bekleyen = [];
    private long _sira = 1000;
    private An _sonAn = new(0);

    public Dunya Dunya { get; private set; } = dunya;
    public List<Rapor> Raporlar { get; } = [];
    public List<KomutSonucu> Sonuclar { get; } = [];
    public List<GidenOlay> Giden { get; } = [];
    public List<An> IslenenAnlar { get; } = [];

    public void Ekle(Girdi girdi) => _bekleyen.Add(girdi);

    public void HazirOlanlariIsle(An simdi)
    {
        while (ZamanCizgisi.Sirala(_bekleyen.Where(b => b.An <= simdi)).FirstOrDefault() is { } siradaki)
        {
            _bekleyen.Remove(siradaki);
            var an = ZamanCizgisi.EtkiAni(siradaki.An, _sonAn);
            var sonuc = Kural.Uygula(Dunya, siradaki with { An = an }, icerik);
            Dunya = Dunya.Uygula(sonuc);
            Raporlar.AddRange(sonuc.YeniRaporlar);
            Sonuclar.Add(sonuc.KomutSonucu);
            Giden.AddRange(sonuc.GidenOlaylar);
            IslenenAnlar.Add(an);
            foreach (var olay in sonuc.YeniOlaylar)
            {
                _bekleyen.Add(olay with { SiraNo = ++_sira });
            }

            _sonAn = an;
        }
    }
}
