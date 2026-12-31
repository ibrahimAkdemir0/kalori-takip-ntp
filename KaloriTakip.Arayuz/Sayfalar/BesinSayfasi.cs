using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KaloriTakip.Arayuz.Formlar;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Sayfalar;

public class BesinSayfasi : SayfaBase
{
    internal readonly GridView Gorunum;
    private readonly GridControl _tablo;

    public override string Baslik => "Besinler";

    public BesinSayfasi(Uygulama uygulama, Kullanici kullanici) : base(uygulama, kullanici)
    {
        (_tablo, Gorunum) = Bilesen.Tablo(("Ad", "Besin (100 g/ml)", null), ("Kalori", "Kalori (kcal)", "0.#"),
            ("Protein", "Protein (g)", "0.#"), ("Karbonhidrat", "Karbonhidrat (g)", "0.#"), ("Yag", "Yağ (g)", "0.#"));
        Gorunum.Columns["Ad"].Width = 200;
        Gorunum.OptionsFind.AlwaysVisible = true;
        Gorunum.OptionsFind.FindNullPrompt = "Besin ara...";
        Gorunum.OptionsFind.ShowFindButton = false;
        Gorunum.OptionsFind.ShowClearButton = false;
        Gorunum.OptionsFind.ShowCloseButton = false;
        Gorunum.OptionsFind.FindFilterColumns = "Ad";
        Gorunum.DoubleClick += (_, _) => Duzenle();

        var t = Izgara(1, Otomatik, Otomatik, Kalan);
        t.Controls.Add(Bilesen.Baslik(Baslik));
        t.Controls.Add(Bilesen.ButonSatiri(Bilesen.Buton("Yeni besin", Ekle, true, Simge.Ekle), Bilesen.Buton("Düzenle", Duzenle, simge: Simge.Duzenle), Bilesen.Buton("Sil", Sil, simge: Simge.Sil)));
        t.Controls.Add(_tablo);
        Controls.Add(t);
    }

    public override void Yenile() => _tablo.DataSource = Uygulama.Besinler.TumunuGetir();

    private void Ekle() => FormAc(null);

    private void Duzenle()
    {
        if (Secili() is { } b) FormAc(b);
    }

    private void FormAc(Besin? besin)
    {
        using var f = new BesinForm(Uygulama.Besinler, besin);
        if (f.ShowDialog(FindForm()) == DialogResult.OK) Yenile();
    }

    internal void Sil()
    {
        if (Secili() is not { } b || !Mesaj.Sor($"\"{b.Ad}\" silinsin mi? Geçmiş kayıtlarınız etkilenmez.")) return;
        Uygulama.Besinler.Sil(b.Id);
        Yenile();
    }

    private Besin? Secili()
    {
        if (Gorunum.GetFocusedRow() is Besin b) return b;
        Mesaj.Uyar("Önce tablodan bir besin seçin.");
        return null;
    }
}
