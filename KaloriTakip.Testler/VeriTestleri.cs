using System.Globalization;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Testler;

/// <summary>Her test kendi geçici veritabanı dosyasıyla çalışır.</summary>
public class VeriTestleri : IDisposable
{
    private readonly string _yol = Path.Combine(Path.GetTempPath(), $"kaloritest_{Guid.NewGuid():N}.db");
    private readonly Uygulama _u;
    private static readonly DateTime Bugun = DateTime.Today;

    public VeriTestleri()
    {
        CultureInfo.CurrentCulture = new CultureInfo("tr-TR"); // virgüllü ondalık ve İ/ı hataları yakalansın
        _u = new Uygulama(_yol, new BellekAnahtarDeposu());
    }

    public void Dispose() => File.Delete(_yol);

    private Kullanici Yeni(string ad = "ali") =>
        _u.Kimlik.KayitOl(new Kullanici { KullaniciAdi = ad, AdSoyad = "Ali Işık", KiloKg = 72.5 }, "gizli123");

    [Fact]
    public void Kayit_ve_giris_calisir()
    {
        Yeni("ALI");
        Assert.NotNull(_u.Kimlik.GirisYap("Ali", "gizli123"));
        Assert.Null(_u.Kimlik.GirisYap("ali", "yanlis"));
        Assert.Null(_u.Kimlik.GirisYap("yok", "gizli123"));
        Assert.Null(_u.Kimlik.GirisYap("' OR 1=1 --", "x"));
    }

    [Fact]
    public void Sifre_acik_saklanmaz()
    {
        Yeni();
        var k = _u.Kullanicilar.AdIleGetir("ali")!;
        Assert.DoesNotContain("gizli123", k.SifreOzeti);
        Assert.NotEqual(k.SifreOzeti, Yeni("veli").SifreOzeti); // aynı şifre, farklı tuz
    }

    [Fact]
    public void Ayni_kullanici_adi_ve_kisa_sifre_reddedilir()
    {
        Yeni();
        Assert.Throws<InvalidOperationException>(() => Yeni("ALİ".Replace('İ', 'I')));
        Assert.Throws<ArgumentException>(() => _u.Kimlik.KayitOl(new Kullanici { KullaniciAdi = "x", AdSoyad = "x" }, "123"));
    }

    [Fact]
    public void Profil_guncellenir()
    {
        var k = Yeni();
        k.KiloKg = 70.4; k.Hedef = Hedef.KiloAl; k.Cinsiyet = Cinsiyet.Kadin;
        _u.Kullanicilar.Guncelle(k);
        var okunan = _u.Kullanicilar.Getir(k.Id)!;
        Assert.Equal((70.4, Hedef.KiloAl, Cinsiyet.Kadin, "Ali Işık"), (okunan.KiloKg, okunan.Hedef, okunan.Cinsiyet, okunan.AdSoyad));
    }

    [Fact]
    public void Besin_ekle_guncelle_sil()
    {
        int ilk = _u.Besinler.TumunuGetir().Count;
        Assert.Equal(34, ilk);
        var b = new Besin { Ad = "İrmik helvası", Kalori = 350.5 };
        _u.Besinler.Ekle(b);
        Assert.Throws<InvalidOperationException>(() => _u.Besinler.Ekle(new Besin { Ad = "irmik HELVASI", Kalori = 1 }));
        b.Kalori = 360; _u.Besinler.Guncelle(b);
        Assert.Equal(360, _u.Besinler.Getir(b.Id)!.Kalori);
        _u.Besinler.Sil(b.Id);
        Assert.Equal(ilk, _u.Besinler.TumunuGetir().Count);
    }

    [Fact]
    public void Silinen_ornek_besin_yeniden_acilista_geri_gelmez()
    {
        _u.Besinler.Sil(_u.Besinler.TumunuGetir()[0].Id);
        Assert.Equal(33, new Uygulama(_yol, new BellekAnahtarDeposu()).Besinler.TumunuGetir().Count);
    }

    [Fact]
    public void Gun_ozeti_dogru_toplanir_ve_kullanicilar_karismaz()
    {
        var k = Yeni(); var diger = Yeni("veli");
        var pilav = new Besin { Ad = "Pilav", Kalori = 150, Protein = 2.5, Karbonhidrat = 28, Yag = 3 };
        _u.Kayitlar.Ekle(new OgunKaydi(pilav, 200, OgunTuru.OgleYemegi) { KullaniciId = k.Id, Tarih = Bugun });
        _u.Kayitlar.Ekle(new OgunKaydi(pilav, 100, OgunTuru.OgleYemegi) { KullaniciId = k.Id, Tarih = Bugun.AddDays(-1) });
        _u.Kayitlar.Ekle(new OgunKaydi(pilav, 999, OgunTuru.OgleYemegi) { KullaniciId = diger.Id, Tarih = Bugun });
        _u.Kayitlar.Ekle(new EgzersizKaydi { EgzersizAdi = "Koşu", Met = 10, KiloKg = 72, Dakika = 30, KullaniciId = k.Id, Tarih = Bugun });

        var oz = _u.Takip.Gun(k, Bugun);
        Assert.Equal(300, oz.Alinan, 3);
        Assert.Equal(360, oz.Yakilan, 3);
        Assert.Equal(5, oz.Protein, 3);
        Assert.Equal(oz.Hedef + 60, oz.Kalan, 3);
        Assert.Equal("0", $"{_u.Takip.Gun(k, Bugun.AddDays(-1)).Yakilan:N0}"); // egzersiz yoksa "-0" yazmaz
        Assert.Equal([0d, 150d, 300d], _u.Takip.Aralik(k, Bugun.AddDays(-2), Bugun).Select(g => g.Alinan));
    }

    [Fact]
    public void Kayit_turu_okununca_korunur_ve_besin_silinince_gecmis_bozulmaz()
    {
        var k = Yeni(); var besin = _u.Besinler.TumunuGetir()[0];
        int id = _u.Kayitlar.Ekle(new OgunKaydi(besin, 150, OgunTuru.Kahvalti) { KullaniciId = k.Id, Tarih = Bugun });
        int id2 = _u.Kayitlar.Ekle(new EgzersizKaydi { EgzersizAdi = "Yoga", KullaniciId = k.Id, Tarih = Bugun });
        _u.Besinler.Sil(besin.Id);
        Assert.Equal(besin.Kalori * 1.5, Assert.IsType<OgunKaydi>(_u.Kayitlar.Getir(id)).KaloriEtkisi(), 3);
        Assert.IsType<EgzersizKaydi>(_u.Kayitlar.Getir(id2));
        _u.Kayitlar.Sil(id);
        Assert.Null(_u.Kayitlar.Getir(id));
    }

    [Fact]
    public void Kullanici_silinince_kayitlari_da_silinir()
    {
        var k = Yeni();
        _u.Kayitlar.Ekle(new EgzersizKaydi { EgzersizAdi = "Yoga", KullaniciId = k.Id, Tarih = Bugun });
        _u.Kullanicilar.Sil(k.Id);
        Assert.Empty(_u.Kayitlar.TumunuGetir());
    }

    [Fact]
    public void Ayni_gunun_kilosu_guncellenir()
    {
        var k = Yeni();
        _u.Kilolar.Kaydet(k.Id, new KiloOlcumu(Bugun, 71.3));
        Assert.Equal(71.3, Assert.Single(_u.Kilolar.Getir(k.Id, Bugun, Bugun)).KiloKg);
    }

    [Fact]
    public void Demo_hesabi_14_gun_dolu_ve_tekrar_giriste_veri_ciftlenmez()
    {
        var d = _u.DemoGiris();
        int adet = _u.Kayitlar.TumunuGetir().Count;
        Assert.All(_u.Takip.Aralik(d, Bugun.AddDays(-13), Bugun), g => Assert.True(g.Alinan > 0));
        Assert.Equal(80, _u.Kilolar.Getir(d.Id, Bugun, Bugun)[0].KiloKg);
        Assert.Equal(d.Id, _u.DemoGiris().Id);
        Assert.Equal(adet, _u.Kayitlar.TumunuGetir().Count);
    }
}
