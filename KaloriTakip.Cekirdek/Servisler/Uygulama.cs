using KaloriTakip.Cekirdek.Hesaplama;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Veri;
using KaloriTakip.Cekirdek.YapayZeka;

namespace KaloriTakip.Cekirdek.Servisler;

/// <summary>Ekranların kullandığı tüm nesneleri bir arada tutar.</summary>
public class Uygulama
{
    public const string DemoKullaniciAdi = "demo";
    public const string DemoSifre = "demo1234";

    public IRepository<Besin> Besinler { get; }
    public IKullaniciRepository Kullanicilar { get; }
    public IKayitRepository Kayitlar { get; }
    public IKiloRepository Kilolar { get; }
    public KimlikServisi Kimlik { get; }
    public TakipServisi Takip { get; }
    public AsistanServisi Asistan { get; }
    public IAnahtarDeposu Anahtarlar { get; }
    public IKaloriHesaplayici Hesaplayici { get; } = new MifflinStJeorHesaplayici();

    // Somut sınıflar yalnızca burada seçilir; servisler ve ekranlar arayüzleri kullanır.
    public Uygulama(string veritabaniYolu, IAnahtarDeposu anahtarlar, IYapayZeka? yapayZeka = null)
    {
        var vt = new Veritabani(veritabaniYolu);
        Besinler = new BesinRepository(vt);
        Kullanicilar = new KullaniciRepository(vt);
        Kayitlar = new KayitRepository(vt);
        Kilolar = new KiloRepository(vt);
        Kimlik = new KimlikServisi(Kullanicilar, Kilolar);
        Takip = new TakipServisi(Kayitlar, Hesaplayici);
        Anahtarlar = anahtarlar;
        yapayZeka ??= new GeminiYapayZeka(anahtarlar, new HttpClient { Timeout = TimeSpan.FromSeconds(60) });
        Asistan = new AsistanServisi(yapayZeka, Takip, Kayitlar);
    }

    /// <summary>
    /// Sunum için örnek hesabı açar. Bugüne ait kayıt yoksa hesabı son 14 günün örnek verisiyle yeniden kurar.
    /// </summary>
    public Kullanici DemoGiris()
    {
        var bugun = DateTime.Today;
        var eski = Kullanicilar.AdIleGetir(DemoKullaniciAdi);
        if (eski != null && Kayitlar.AraligiGetir(eski.Id, bugun, bugun).Count > 0) return eski;
        if (eski != null) Kullanicilar.Sil(eski.Id);

        var demo = Kimlik.KayitOl(new Kullanici
        {
            KullaniciAdi = DemoKullaniciAdi, AdSoyad = "Demo Kullanıcı", Cinsiyet = Cinsiyet.Erkek, DogumTarihi = bugun.AddYears(-22),
            BoyCm = 178, KiloKg = 80, Hareket = HareketSeviyesi.AzHareketli, Hedef = Hedef.KiloVer
        }, DemoSifre);

        for (int geri = 13; geri >= 0; geri--)
        {
            var gun = bugun.AddDays(-geri);
            OgunEkle(demo, gun, "Yumurta", 155, 12.6, 1.1, 10.6, 110 + geri % 3 * 10, OgunTuru.Kahvalti);
            OgunEkle(demo, gun, "Tam buğday ekmeği", 247, 13, 41, 3.4, 90 + geri % 4 * 15, OgunTuru.Kahvalti);
            OgunEkle(demo, gun, "Tavuk göğsü (ızgara)", 165, 31, 0, 3.6, 180 + geri % 5 * 15, OgunTuru.OgleYemegi);
            OgunEkle(demo, gun, "Pirinç pilavı", 150, 2.6, 28, 2.8, 200 + geri % 3 * 40, OgunTuru.OgleYemegi);
            OgunEkle(demo, gun, "Muz", 89, 1.1, 22.8, 0.3, 120, OgunTuru.AraOgun);
            if (geri > 0) OgunEkle(demo, gun, "Köfte (ızgara)", 240, 19, 6, 15.5, 160 + geri % 4 * 30, OgunTuru.AksamYemegi);
            if (geri % 2 == 0)
                Kayitlar.Ekle(new EgzersizKaydi { KullaniciId = demo.Id, Tarih = gun, EgzersizAdi = "Yürüyüş", Met = 3.5, KiloKg = 80, Dakika = 45 });
            Kilolar.Kaydet(demo.Id, new KiloOlcumu(gun, Math.Round(80 + geri * 0.12 + (geri % 3 - 1) * 0.1 + (geri == 0 ? 0.1 : 0), 1)));
        }
        return demo;
    }

    private void OgunEkle(Kullanici k, DateTime gun, string ad, double kal, double pro, double kar, double yag, double gram, OgunTuru ogun) =>
        Kayitlar.Ekle(new OgunKaydi(new Besin { Ad = ad, Kalori = kal, Protein = pro, Karbonhidrat = kar, Yag = yag }, gram, ogun)
        { KullaniciId = k.Id, Tarih = gun });
}
