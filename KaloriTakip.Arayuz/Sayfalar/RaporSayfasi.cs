using System.IO;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Sayfalar;

public class RaporSayfasi : SayfaBase
{
    internal readonly RadioGroup Sure = new() { Width = 220, Height = 34, Margin = new Padding(4) };
    internal readonly LabelControl Ozet = Bilesen.Etiket("");
    internal readonly Series Alinan = new("Alınan", ViewType.Bar);
    internal readonly Series Yakilan = new("Yakılan", ViewType.Bar);
    internal readonly Series HedefSerisi = new("Hedef", ViewType.Line);
    internal readonly Series Kilo = new("Kilo (kg)", ViewType.Line);
    private readonly ChartControl _kaloriGrafigi, _kiloGrafigi;
    private List<GunOzeti> _gunler = [];

    public override string Baslik => "Rapor";

    public RaporSayfasi(Uygulama uygulama, Kullanici kullanici) : base(uygulama, kullanici)
    {
        Sure.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem(7, "7 gün"));
        Sure.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem(30, "30 gün"));
        Sure.EditValue = 7;
        Sure.EditValueChanged += (_, _) => Yenile();

        Alinan.View.Color = Bilesen.Turuncu;
        Yakilan.View.Color = Bilesen.Yesil;
        HedefSerisi.View.Color = Bilesen.Mavi;
        Kilo.View.Color = Bilesen.Mavi;

        _kaloriGrafigi = Grafik("Günlük kalori (kcal)", true, Alinan, Yakilan, HedefSerisi);
        _kiloGrafigi = Grafik("Kilo değişimi (kg)", false, Kilo);

        var t = Izgara(1, Otomatik, Otomatik, Otomatik, new RowStyle(SizeType.Percent, 55), new RowStyle(SizeType.Percent, 45));
        t.Controls.Add(Bilesen.Baslik(Baslik));
        t.Controls.Add(Bilesen.ButonSatiri(Sure, Bilesen.Buton("PDF kaydet", PdfKaydet, true, Simge.Kaydet)));
        t.Controls.Add(Ozet);
        t.Controls.Add(_kaloriGrafigi);
        t.Controls.Add(_kiloGrafigi);
        Controls.Add(t);
    }

    private static ChartControl Grafik(string baslik, bool sifirdanBasla, params Series[] seriler)
    {
        var g = new ChartControl { Dock = DockStyle.Fill, Margin = new Padding(4) };
        foreach (var s in seriler) s.ArgumentScaleType = ScaleType.DateTime;
        g.Series.AddRange(seriler);
        g.Titles.Add(new ChartTitle { Text = baslik, DXFont = new DevExpress.Drawing.DXFont("Segoe UI", 11) });
        g.Legend.Visibility = seriler.Length > 1 ? DevExpress.Utils.DefaultBoolean.True : DevExpress.Utils.DefaultBoolean.False;
        var d = (XYDiagram)g.Diagram;
        d.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
        d.AxisX.Label.TextPattern = "{A:d MMM}";
        d.AxisY.WholeRange.AlwaysShowZeroLevel = sifirdanBasla;
        return g;
    }

    public override void Yenile()
    {
        var son = DateTime.Today;
        var ilk = son.AddDays(1 - (int)Sure.EditValue);
        var gunler = _gunler = Uygulama.Takip.Aralik(Kullanici, ilk, son);

        foreach (var s in new[] { Alinan, Yakilan, HedefSerisi, Kilo }) s.Points.Clear();
        foreach (var g in gunler)
        {
            Alinan.Points.Add(new SeriesPoint(g.Tarih, g.Alinan));
            Yakilan.Points.Add(new SeriesPoint(g.Tarih, g.Yakilan));
            HedefSerisi.Points.Add(new SeriesPoint(g.Tarih, g.Hedef));
        }
        foreach (var o in Uygulama.Kilolar.Getir(Kullanici.Id, ilk, son)) Kilo.Points.Add(new SeriesPoint(o.Tarih, o.KiloKg));

        // Kayıt girilmeyen günler ortalamayı düşürmesin diye hesaba katılmaz.
        var dolu = gunler.Where(g => g.Alinan > 0).ToList();
        Ozet.Text = dolu.Count == 0
            ? "Bu aralıkta yemek kaydı yok."
            : $"Kayıt girilen gün: {dolu.Count}   |   Ortalama alınan: {dolu.Average(g => g.Alinan):N0} kcal   |   " +
              $"Hedefi aşmayan gün: {dolu.Count(g => g.Kalan >= 0)}";
    }

    private void PdfKaydet()
    {
        using var d = new SaveFileDialog { Filter = "PDF dosyası|*.pdf", FileName = $"Kalori Raporu {DateTime.Today:yyyy-MM-dd}.pdf" };
        if (d.ShowDialog(FindForm()) == DialogResult.OK && PdfYaz(d.FileName))
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(d.FileName) { UseShellExecute = true });
    }

    internal bool PdfYaz(string yol)
    {
        try
        {
            RaporPdf.Kaydet(yol, Kullanici, _gunler, Ozet.Text, _kaloriGrafigi, _kiloGrafigi);
            return true;
        }
        catch (Exception h) when (h is IOException or UnauthorizedAccessException)
        {
            Mesaj.Uyar("PDF kaydedilemedi. Dosya başka bir programda açık olabilir.\n" + h.Message);
            return false;
        }
    }
}
