using KaloriTakip.Cekirdek.Modeller;

namespace KaloriTakip.Cekirdek.Hesaplama;

/// <summary>Mifflin-St Jeor formülü. Sonuçlar tahminidir, tıbbi öneri değildir.</summary>
public class MifflinStJeorHesaplayici : IKaloriHesaplayici
{
    public double BazalMetabolizma(Kullanici k, DateTime tarih)
    {
        double temel = 10 * k.KiloKg + 6.25 * k.BoyCm - 5 * k.Yas(tarih);
        return k.Cinsiyet == Cinsiyet.Erkek ? temel + 5 : temel - 161;
    }

    public double GunlukIhtiyac(Kullanici k, DateTime tarih) => BazalMetabolizma(k, tarih) * Katsayi(k.Hareket);

    public double GunlukHedef(Kullanici k, DateTime tarih)
    {
        double ihtiyac = GunlukIhtiyac(k, tarih);
        double hedef = k.Hedef switch
        {
            Hedef.KiloVer => ihtiyac - 500,
            Hedef.KiloAl => ihtiyac + 300,
            _ => ihtiyac
        };
        // Hedef çok düşük bir değere inmesin diye alt sınır uygulanır.
        double altSinir = k.Cinsiyet == Cinsiyet.Erkek ? 1500 : 1200;
        return Math.Round(Math.Max(hedef, altSinir));
    }

    public static double VucutKitleIndeksi(double kiloKg, double boyCm) => kiloKg / Math.Pow(boyCm / 100, 2);

    private static double Katsayi(HareketSeviyesi seviye) => seviye switch
    {
        HareketSeviyesi.Hareketsiz => 1.2,
        HareketSeviyesi.AzHareketli => 1.375,
        HareketSeviyesi.OrtaHareketli => 1.55,
        HareketSeviyesi.CokHareketli => 1.725,
        HareketSeviyesi.AsiriHareketli => 1.9,
        _ => throw new ArgumentOutOfRangeException(nameof(seviye))
    };
}
