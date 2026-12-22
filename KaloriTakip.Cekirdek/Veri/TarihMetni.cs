using System.Globalization;

namespace KaloriTakip.Cekirdek.Veri;

/// <summary>Tarihler veritabanında her bilgisayarda aynı biçimde (yyyy-MM-dd) saklanır.</summary>
internal static class TarihMetni
{
    public static string Yaz(DateTime t) => t.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public static DateTime Oku(string s) => DateTime.ParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture);
}
