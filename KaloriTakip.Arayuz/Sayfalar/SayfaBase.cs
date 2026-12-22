using DevExpress.XtraEditors;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Sayfalar;

/// <summary>Tüm sayfaların atası (kalıtım ve soyutlama).</summary>
public abstract class SayfaBase(Uygulama uygulama, Kullanici kullanici) : XtraUserControl
{
    protected Uygulama Uygulama { get; } = uygulama;
    protected Kullanici Kullanici { get; } = kullanici;

    public abstract string Baslik { get; }
    public abstract void Yenile();

    protected TableLayoutPanel Izgara(int sutun, params RowStyle[] satirlar)
    {
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = sutun, RowCount = satirlar.Length, Padding = new Padding(12) };
        for (int i = 0; i < sutun; i++) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / sutun));
        foreach (var s in satirlar) t.RowStyles.Add(s);
        return t;
    }

    protected static RowStyle Otomatik => new(SizeType.AutoSize);
    protected static RowStyle Kalan => new(SizeType.Percent, 100);
    protected static RowStyle Sabit(float y) => new(SizeType.Absolute, y);
}
