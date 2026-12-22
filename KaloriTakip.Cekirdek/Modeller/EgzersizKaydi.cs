namespace KaloriTakip.Cekirdek.Modeller;

/// <summary>Kalıtım örneği. Yakılan kalori = MET x kilo x saat.</summary>
public class EgzersizKaydi : Kayit
{
    private double _dakika = 30;
    private double _met = 3.5;
    private double _kiloKg = 70;

    public string EgzersizAdi { get; set; } = "";
    public double Met { get => _met; set => _met = Dogrulama.Aralik(value, 1, 25, "MET"); }
    public double KiloKg { get => _kiloKg; set => _kiloKg = Dogrulama.Aralik(value, 30, 300, "Kilo (kg)"); }
    public double Dakika { get => _dakika; set => _dakika = Dogrulama.Aralik(value, 1, 600, "Süre (dk)"); }

    public override string Tur => "Egzersiz";
    public override string Aciklama => EgzersizAdi;
    public override string Miktar => $"{Dakika:0} dk";
    public override double KaloriEtkisi() => -(Met * KiloKg * Dakika / 60);
}
