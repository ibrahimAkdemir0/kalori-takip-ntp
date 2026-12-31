using System.IO;
using System.Security.Cryptography;
using System.Text;
using KaloriTakip.Cekirdek.YapayZeka;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Anahtarı Windows hesabına bağlı şifreyle dosyada saklar; başka bir hesap dosyayı açamaz.</summary>
public class WindowsAnahtarDeposu(string yol) : IAnahtarDeposu
{
    public string? Oku()
    {
        try
        {
            if (!File.Exists(yol)) return null;
            return Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(yol), null, DataProtectionScope.CurrentUser));
        }
        catch (Exception h) when (h is CryptographicException or IOException or UnauthorizedAccessException) { return null; }
    }

    public void Kaydet(string anahtar)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(yol)!);
        File.WriteAllBytes(yol, ProtectedData.Protect(Encoding.UTF8.GetBytes(anahtar), null, DataProtectionScope.CurrentUser));
    }

    public void Sil() => File.Delete(yol);
}
