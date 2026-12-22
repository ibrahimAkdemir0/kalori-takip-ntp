namespace KaloriTakip.Cekirdek.Modeller;

/// <summary>Property'lerin set bloklarında kullanılan ortak kontroller.</summary>
internal static class Dogrulama
{
    public static double Aralik(double deger, double enAz, double enCok, string alan)
    {
        if (double.IsNaN(deger) || deger < enAz || deger > enCok)
            throw new ArgumentException($"{alan} {enAz} ile {enCok} arasında olmalıdır.");
        return deger;
    }

    public static string Dolu(string? deger, string alan)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new ArgumentException($"{alan} boş bırakılamaz.");
        return deger.Trim();
    }
}
