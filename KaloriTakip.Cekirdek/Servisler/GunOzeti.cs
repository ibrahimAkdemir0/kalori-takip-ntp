namespace KaloriTakip.Cekirdek.Servisler;

public record GunOzeti(DateTime Tarih, double Hedef, double Alinan, double Yakilan, double Protein, double Karbonhidrat, double Yag)
{
    public double Net => Alinan - Yakilan;
    public double Kalan => Hedef - Net;
}
