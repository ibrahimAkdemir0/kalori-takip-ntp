using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Veri;

namespace KaloriTakip.Arayuz.Formlar;

/// <summary>Besin ekleme ve düzenleme penceresi. Id 0 ise yeni besindir.</summary>
public class BesinForm : XtraForm
{
    private readonly IRepository<Besin> _besinler;
    private readonly int _id;
    internal readonly TextEdit Ad = new() { Dock = DockStyle.Fill };
    internal readonly SpinEdit Kalori = Bilesen.Sayi(0, 900, 100, true);
    internal readonly SpinEdit Protein = Bilesen.Sayi(0, 100, 0, true);
    internal readonly SpinEdit Karbonhidrat = Bilesen.Sayi(0, 100, 0, true);
    internal readonly SpinEdit Yag = Bilesen.Sayi(0, 100, 0, true);

    public BesinForm(IRepository<Besin> besinler, Besin? besin = null)
    {
        _besinler = besinler;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = besin == null ? "Yeni besin" : "Besini düzenle";
        ClientSize = new Size(420, 310);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        if (besin != null)
        {
            _id = besin.Id;
            Ad.Text = besin.Ad;
            Kalori.Value = (decimal)besin.Kalori;
            Protein.Value = (decimal)besin.Protein;
            Karbonhidrat.Value = (decimal)besin.Karbonhidrat;
            Yag.Value = (decimal)besin.Yag;
        }

        var kaydet = Bilesen.Buton("Kaydet", Kaydet, true);
        AcceptButton = kaydet;
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
        for (int i = 0; i < 3; i++) duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.Controls.Add(Bilesen.Etiket("Değerleri 100 g (veya 100 ml) için girin."));
        duzen.Controls.Add(Bilesen.FormDuzeni(("Besin adı", Ad), ("Kalori (kcal)", Kalori), ("Protein (g)", Protein),
            ("Karbonhidrat (g)", Karbonhidrat), ("Yağ (g)", Yag)));
        duzen.Controls.Add(Bilesen.ButonSatiri(kaydet, Bilesen.Buton("Vazgeç", Close)));
        Controls.Add(duzen);
    }

    internal void Kaydet()
    {
        bool tamam = Mesaj.Dene(() =>
        {
            var b = new Besin
            {
                Id = _id, Ad = Ad.Text, Kalori = (double)Kalori.Value, Protein = (double)Protein.Value,
                Karbonhidrat = (double)Karbonhidrat.Value, Yag = (double)Yag.Value
            };
            if (b.Protein + b.Karbonhidrat + b.Yag > 100)
                throw new ArgumentException("100 gramdaki protein, karbonhidrat ve yağ toplamı 100 gramı geçemez.");
            if (_id == 0) _besinler.Ekle(b); else _besinler.Guncelle(b);
        });
        if (!tamam) return;
        DialogResult = DialogResult.OK;
        Close();
    }
}
