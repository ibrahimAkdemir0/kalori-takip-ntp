using System.Security.Cryptography;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Veri;

namespace KaloriTakip.Cekirdek.Servisler;

/// <summary>Kayıt ve giriş. Şifreler PBKDF2 ile özetlenerek saklanır.</summary>
public class KimlikServisi(IKullaniciRepository kullanicilar, IKiloRepository kilolar)
{
    private const int Tekrar = 100_000;

    public Kullanici KayitOl(Kullanici k, string sifre)
    {
        if (sifre.Length < 6) throw new ArgumentException("Şifre en az 6 karakter olmalıdır.");
        k.KullaniciAdi = k.KullaniciAdi.ToLowerInvariant();
        if (kullanicilar.AdIleGetir(k.KullaniciAdi) != null)
            throw new InvalidOperationException("Bu kullanıcı adı zaten alınmış.");

        byte[] tuz = RandomNumberGenerator.GetBytes(16);
        k.SifreTuzu = Convert.ToBase64String(tuz);
        k.SifreOzeti = Convert.ToBase64String(Ozetle(sifre, tuz));
        kullanicilar.Ekle(k);
        kilolar.Kaydet(k.Id, new KiloOlcumu(DateTime.Today, k.KiloKg));
        return k;
    }

    /// <summary>Bilgiler yanlışsa null döner.</summary>
    public Kullanici? GirisYap(string kullaniciAdi, string sifre)
    {
        var k = kullanicilar.AdIleGetir(kullaniciAdi.Trim().ToLowerInvariant());
        if (k == null) return null;
        byte[] ozet = Ozetle(sifre, Convert.FromBase64String(k.SifreTuzu));
        return CryptographicOperations.FixedTimeEquals(ozet, Convert.FromBase64String(k.SifreOzeti)) ? k : null;
    }

    private static byte[] Ozetle(string sifre, byte[] tuz) =>
        Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, Tekrar, HashAlgorithmName.SHA256, 32);
}
