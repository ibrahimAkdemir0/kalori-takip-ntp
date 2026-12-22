using KaloriTakip.Cekirdek.Modeller;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Bir kaydın tabloda görünen hali.</summary>
public class KayitSatiri(Kayit kayit)
{
    public int Id => kayit.Id;
    public string Tur => kayit.Tur;
    public string Aciklama => kayit.Aciklama;
    public string Miktar => kayit.Miktar;
    public double Kalori => kayit.KaloriEtkisi();

    public static readonly (string, string, string?)[] Sutunlar =
        [("Tur", "Tür", null), ("Aciklama", "Açıklama", null), ("Miktar", "Miktar", null), ("Kalori", "Kalori", "+#,0;-#,0;0")];
}
