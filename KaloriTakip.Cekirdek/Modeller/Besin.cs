namespace KaloriTakip.Cekirdek.Modeller;

/// <summary>Besin değerleri 100 gram (içeceklerde 100 ml) içindir.</summary>
public class Besin
{
    private string _ad = "";
    private double _kalori, _protein, _karbonhidrat, _yag;

    public int Id { get; set; }
    public string Ad { get => _ad; set => _ad = Dogrulama.Dolu(value, "Besin adı"); }
    public double Kalori { get => _kalori; set => _kalori = Dogrulama.Aralik(value, 0, 900, "Kalori"); }
    public double Protein { get => _protein; set => _protein = Dogrulama.Aralik(value, 0, 100, "Protein"); }
    public double Karbonhidrat { get => _karbonhidrat; set => _karbonhidrat = Dogrulama.Aralik(value, 0, 100, "Karbonhidrat"); }
    public double Yag { get => _yag; set => _yag = Dogrulama.Aralik(value, 0, 100, "Yağ"); }

    public override string ToString() => Ad;
}
