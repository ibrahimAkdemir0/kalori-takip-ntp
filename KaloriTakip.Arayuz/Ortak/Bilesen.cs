using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using KaloriTakip.Cekirdek.Modeller;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Ekranlarda tekrar eden bileşenleri aynı görünümle üretir.</summary>
public static class Bilesen
{
    public static readonly Color Yesil = Color.FromArgb(46, 125, 50);
    public static readonly Color Turuncu = Color.FromArgb(216, 100, 0);
    public static readonly Color Mavi = Color.FromArgb(21, 101, 192);
    public static readonly Color Kirmizi = Color.FromArgb(198, 40, 40);

    public static readonly Color KoyuYesil = Color.FromArgb(27, 94, 32);
    public static readonly Color Gri = Color.FromArgb(100, 100, 100);

    /// <summary>Rengin zeminde kullanılan açık tonu.</summary>
    public static Color AcikTon(Color r) => Color.FromArgb(255 - (255 - r.R) / 9, 255 - (255 - r.G) / 9, 255 - (255 - r.B) / 9);

    /// <summary>Başlığın altındaki gri açıklama satırı.</summary>
    public static LabelControl Aciklama(string metin)
    {
        var e = Etiket(metin);
        e.Appearance.ForeColor = Gri;
        return e;
    }

    public static LabelControl Baslik(string metin) => Etiket(metin, 16, FontStyle.Bold);

    public static LabelControl Etiket(string metin, float boyut = 10, FontStyle stil = FontStyle.Regular)
    {
        var e = new LabelControl { Text = metin, Anchor = AnchorStyles.Left, Margin = new Padding(4) };
        e.Appearance.Font = new Font("Segoe UI", boyut, stil);
        e.Appearance.Options.UseFont = true;
        return e;
    }

    public static SimpleButton Buton(string metin, Action tiklaninca, bool birincil = false, string? simge = null)
    {
        var b = new SimpleButton { Text = metin, Size = new Size(130, 34), Margin = new Padding(4) };
        if (birincil) b.Appearance.BackColor = Yesil;
        if (simge != null)
        {
            b.ImageOptions.Image = Simge.Ciz(simge, birincil ? Color.White : Gri, 16);
            b.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
            b.ImageOptions.ImageToTextIndent = 6;
        }
        b.Click += (_, _) => tiklaninca();
        return b;
    }

    public static SpinEdit Sayi(double enAz, double enCok, double deger, bool ondalik = false)
    {
        var s = new SpinEdit { Dock = DockStyle.Fill };
        s.Properties.MinValue = (decimal)enAz;
        s.Properties.MaxValue = (decimal)enCok;
        s.Properties.IsFloatValue = ondalik;
        s.Properties.MaskSettings.Set("mask", ondalik ? "n1" : "n0");
        s.Value = (decimal)deger;
        return s;
    }

    public static DateEdit Tarih(DateTime deger)
    {
        var d = new DateEdit { Dock = DockStyle.Fill, DateTime = deger };
        d.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        return d;
    }

    public static ImageComboBoxEdit EnumSecici<T>(T secili) where T : struct, Enum
    {
        var c = new ImageComboBoxEdit { Dock = DockStyle.Fill };
        foreach (T d in Enum.GetValues<T>()) c.Properties.Items.Add(new ImageComboBoxItem(Metinler.Yaz(d), d, -1));
        c.EditValue = secili;
        return c;
    }

    /// <summary>Etiket + giriş alanı satırlarından oluşan form düzeni.</summary>
    public static TableLayoutPanel FormDuzeni(params (string Etiket, Control Alan)[] satirlar)
    {
        var t = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var (etiket, alan) in satirlar)
        {
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            alan.Margin = new Padding(4, 5, 4, 5);
            t.Controls.Add(Etiket(etiket));
            t.Controls.Add(alan);
        }
        return t;
    }

    public static FlowLayoutPanel ButonSatiri(params Control[] butonlar)
    {
        var f = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = Padding.Empty };
        f.Controls.AddRange(butonlar);
        return f;
    }

    public static (GridControl Tablo, GridView Gorunum) Tablo(params (string Alan, string Baslik, string? Bicim)[] sutunlar)
    {
        var tablo = new GridControl { Dock = DockStyle.Fill, Margin = new Padding(4) };
        var g = new GridView(tablo);
        tablo.MainView = g;
        g.OptionsBehavior.Editable = false;
        g.OptionsBehavior.AutoPopulateColumns = false;
        g.OptionsView.ShowGroupPanel = false;
        g.OptionsView.ShowIndicator = false;
        g.OptionsMenu.EnableColumnMenu = false;
        g.OptionsCustomization.AllowFilter = false;
        g.OptionsSelection.EnableAppearanceFocusedCell = false;
        g.RowHeight = 30;
        g.OptionsView.EnableAppearanceEvenRow = true;
        g.Appearance.EvenRow.BackColor = Color.FromArgb(247, 250, 247);
        g.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        foreach (var (alan, baslik, bicim) in sutunlar)
        {
            var s = new GridColumn { FieldName = alan, Caption = baslik, Visible = true };
            if (bicim != null)
            {
                s.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                s.DisplayFormat.FormatString = bicim;
            }
            g.Columns.Add(s);
        }
        if (g.Columns["Aciklama"] is { } aciklama) { g.Columns["Tur"].Width = 105; aciklama.Width = 150; }
        return (tablo, g);
    }
}
