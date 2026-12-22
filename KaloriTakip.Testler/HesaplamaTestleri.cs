using KaloriTakip.Cekirdek.Hesaplama;
using KaloriTakip.Cekirdek.Modeller;

namespace KaloriTakip.Testler;

public class HesaplamaTestleri
{
    private static readonly DateTime Tarih = new(2026, 12, 22);
    private readonly MifflinStJeorHesaplayici _h = new();

    private static Kullanici Ornek(Cinsiyet c = Cinsiyet.Erkek) => new()
    { AdSoyad = "Test", KullaniciAdi = "test", Cinsiyet = c, DogumTarihi = new DateTime(2004, 12, 22), BoyCm = 180, KiloKg = 80 };

    [Theory]
    [InlineData(Cinsiyet.Erkek, 1820)]  // 10*80 + 6,25*180 - 5*22 + 5
    [InlineData(Cinsiyet.Kadin, 1654)]  // 10*80 + 6,25*180 - 5*22 - 161
    public void Bazal_metabolizma_formulle_ayni(Cinsiyet c, double beklenen) =>
        Assert.Equal(beklenen, _h.BazalMetabolizma(Ornek(c), Tarih), 3);

    [Theory]
    [InlineData(HareketSeviyesi.Hareketsiz, 2184)]
    [InlineData(HareketSeviyesi.AzHareketli, 2502.5)]
    [InlineData(HareketSeviyesi.OrtaHareketli, 2821)]
    [InlineData(HareketSeviyesi.CokHareketli, 3139.5)]
    [InlineData(HareketSeviyesi.AsiriHareketli, 3458)]
    public void Hareket_katsayisi_uygulanir(HareketSeviyesi s, double beklenen)
    {
        var k = Ornek(); k.Hareket = s;
        Assert.Equal(beklenen, _h.GunlukIhtiyac(k, Tarih), 3);
    }

    [Theory]
    [InlineData(Hedef.KiloVer, 2321)]
    [InlineData(Hedef.KiloyuKoru, 2821)]
    [InlineData(Hedef.KiloAl, 3121)]
    public void Hedefe_gore_kalori_degisir(Hedef hedef, double beklenen)
    {
        var k = Ornek(); k.Hareket = HareketSeviyesi.OrtaHareketli; k.Hedef = hedef;
        Assert.Equal(beklenen, _h.GunlukHedef(k, Tarih));
    }

    [Theory]
    [InlineData(Cinsiyet.Erkek, 1500)]
    [InlineData(Cinsiyet.Kadin, 1200)]
    public void Hedef_alt_sinirin_altina_inmez(Cinsiyet c, double altSinir)
    {
        var k = Ornek(c); k.KiloKg = 40; k.BoyCm = 150; k.Hareket = HareketSeviyesi.Hareketsiz; k.Hedef = Hedef.KiloVer;
        Assert.Equal(altSinir, _h.GunlukHedef(k, Tarih));
    }

    [Fact]
    public void Yas_dogum_gununden_once_artmaz()
    {
        var k = Ornek();
        Assert.Equal(21, k.Yas(new DateTime(2026, 12, 21)));
        Assert.Equal(22, k.Yas(new DateTime(2026, 12, 22)));
    }

    [Fact]
    public void Cok_bicimlilik_ogun_arti_egzersiz_eksi()
    {
        Kayit ogun = new OgunKaydi(new Besin { Ad = "Muz", Kalori = 89 }, 150, OgunTuru.AraOgun);
        Kayit egzersiz = new EgzersizKaydi { EgzersizAdi = "Koşu", Met = 9.8, KiloKg = 80, Dakika = 30 };
        Assert.Equal(133.5, ogun.KaloriEtkisi(), 3);
        Assert.Equal(-392, egzersiz.KaloriEtkisi(), 3);
    }

    [Fact]
    public void Kapsulleme_gecersiz_degerleri_engeller()
    {
        var k = Ornek();
        Assert.Throws<ArgumentException>(() => k.KiloKg = -5);
        Assert.Throws<ArgumentException>(() => k.BoyCm = 0);
        Assert.Throws<ArgumentException>(() => k.AdSoyad = "  ");
        Assert.Throws<ArgumentException>(() => k.DogumTarihi = DateTime.Today.AddYears(-10));
        Assert.Throws<ArgumentException>(() => new Besin { Kalori = -1 });
        Assert.Throws<ArgumentException>(() => new OgunKaydi { Gram = 0 });
        Assert.Throws<ArgumentException>(() => new EgzersizKaydi { Dakika = double.NaN });
        Assert.Equal(80, k.KiloKg);
    }

    [Fact]
    public void Vucut_kitle_indeksi() => Assert.Equal(24.69, MifflinStJeorHesaplayici.VucutKitleIndeksi(80, 180), 2);
}
