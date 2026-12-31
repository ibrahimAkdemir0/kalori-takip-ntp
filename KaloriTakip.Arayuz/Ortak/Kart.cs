using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Ana sayfadaki renkli bilgi kartı.</summary>
public class Kart : Panel
{
    private readonly LabelControl _baslik;
    private readonly LabelControl _deger;
    private Color _renk;

    public Kart(string baslik, Color renk)
    {
        Dock = DockStyle.Fill;
        Margin = new Padding(4);
        DoubleBuffered = true;
        ResizeRedraw = true;
        var duzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(12, 8, 8, 8), BackColor = Color.Transparent
        };
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        _baslik = Bilesen.Etiket(baslik);
        _deger = Bilesen.Etiket("0", 22, FontStyle.Bold);
        duzen.Controls.Add(_baslik);
        duzen.Controls.Add(_deger);
        Controls.Add(duzen);
        Renk = renk;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Baslik { get => _baslik.Text; set => _baslik.Text = value; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Deger { get => _deger.Text; set => _deger.Text = value; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Renk { get => _renk; set { _renk = value; _deger.Appearance.ForeColor = value; Invalidate(); } }

    // Köşeleri yuvarlak, kartın renginin açık tonuyla dolu zemin.
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        const int cap = 16;
        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        using var firca = new SolidBrush(Bilesen.AcikTon(_renk));
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.FillPath(firca, yol);
    }
}
