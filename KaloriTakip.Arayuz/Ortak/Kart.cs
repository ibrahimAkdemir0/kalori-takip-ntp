using System.ComponentModel;
using DevExpress.XtraEditors;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Ana sayfadaki renkli bilgi kartı.</summary>
public class Kart : PanelControl
{
    private readonly LabelControl _baslik;
    private readonly LabelControl _deger;

    public Kart(string baslik, Color renk)
    {
        Dock = DockStyle.Fill;
        Margin = new Padding(4);
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(12, 8, 8, 8) };
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        _baslik = Bilesen.Etiket(baslik);
        _deger = Bilesen.Etiket("0", 20, FontStyle.Bold);
        _deger.Appearance.ForeColor = renk;
        duzen.Controls.Add(_baslik);
        duzen.Controls.Add(_deger);
        Controls.Add(duzen);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Baslik { get => _baslik.Text; set => _baslik.Text = value; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Deger { get => _deger.Text; set => _deger.Text = value; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Renk { set => _deger.Appearance.ForeColor = value; }
}
