namespace KaloriTakip.Cekirdek.Modeller;

/// <summary>Kapsülleme örneği: alanlar private, geçersiz değerler set bloğunda engellenir.</summary>
public class Kullanici
{
    private string _kullaniciAdi = "";
    private string _adSoyad = "";
    private DateTime _dogumTarihi = new(2000, 1, 1);
    private double _boyCm = 170;
    private double _kiloKg = 70;

    public int Id { get; set; }

    public string KullaniciAdi
    {
        get => _kullaniciAdi;
        set => _kullaniciAdi = Dogrulama.Dolu(value, "Kullanıcı adı");
    }

    public string AdSoyad
    {
        get => _adSoyad;
        set => _adSoyad = Dogrulama.Dolu(value, "Ad soyad");
    }

    public DateTime DogumTarihi
    {
        get => _dogumTarihi;
        set
        {
            int yas = YasHesapla(value, DateTime.Today);
            if (yas < 18 || yas > 100)
                throw new ArgumentException("Yaş 18 ile 100 arasında olmalıdır.");
            _dogumTarihi = value.Date;
        }
    }

    public double BoyCm
    {
        get => _boyCm;
        set => _boyCm = Dogrulama.Aralik(value, 100, 250, "Boy (cm)");
    }

    public double KiloKg
    {
        get => _kiloKg;
        set => _kiloKg = Dogrulama.Aralik(value, 30, 300, "Kilo (kg)");
    }

    public Cinsiyet Cinsiyet { get; set; }
    public HareketSeviyesi Hareket { get; set; } = HareketSeviyesi.AzHareketli;
    public Hedef Hedef { get; set; } = Hedef.KiloyuKoru;

    // Şifrenin kendisi hiçbir yerde saklanmaz, yalnızca özeti tutulur.
    public string SifreOzeti { get; set; } = "";
    public string SifreTuzu { get; set; } = "";

    public int Yas(DateTime tarih) => YasHesapla(DogumTarihi, tarih);

    private static int YasHesapla(DateTime dogum, DateTime tarih)
    {
        int yas = tarih.Year - dogum.Year;
        if (dogum.Date > tarih.Date.AddYears(-yas)) yas--;
        return yas;
    }
}
