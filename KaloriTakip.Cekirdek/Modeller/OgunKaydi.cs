namespace KaloriTakip.Cekirdek.Modeller;

/// <summary>
/// Kalıtım örneği. Besin değerleri kayda kopyalanır; besin sonradan
/// değiştirilse veya silinse bile geçmiş günler bozulmaz.
/// </summary>
public class OgunKaydi : Kayit
{
    private double _gram = 100;

    public OgunTuru Ogun { get; set; }
    public string BesinAdi { get; set; } = "";
    public double Kalori100 { get; set; }
    public double Protein100 { get; set; }
    public double Karbonhidrat100 { get; set; }
    public double Yag100 { get; set; }
    public double Gram { get => _gram; set => _gram = Dogrulama.Aralik(value, 1, 5000, "Miktar (g)"); }

    public OgunKaydi() { }

    public OgunKaydi(Besin besin, double gram, OgunTuru ogun)
    {
        BesinAdi = besin.Ad;
        Kalori100 = besin.Kalori;
        Protein100 = besin.Protein;
        Karbonhidrat100 = besin.Karbonhidrat;
        Yag100 = besin.Yag;
        Gram = gram;
        Ogun = ogun;
    }

    public double Protein => Protein100 * Gram / 100;
    public double Karbonhidrat => Karbonhidrat100 * Gram / 100;
    public double Yag => Yag100 * Gram / 100;

    public override string Tur => Metinler.Yaz(Ogun);
    public override string Aciklama => BesinAdi;
    public override string Miktar => $"{Gram:0.#} g";
    public override double KaloriEtkisi() => Kalori100 * Gram / 100;
}
