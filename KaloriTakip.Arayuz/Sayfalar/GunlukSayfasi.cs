using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Sayfalar;

public class GunlukSayfasi : SayfaBase
{
    internal readonly DateEdit Tarih = Bilesen.Tarih(DateTime.Today);
    internal readonly LookUpEdit BesinSecici = new() { Dock = DockStyle.Fill };
    internal readonly ImageComboBoxEdit Ogun = Bilesen.EnumSecici(OgunTuru.Kahvalti);
    internal readonly SpinEdit Gram = Bilesen.Sayi(1, 5000, 100);
    internal readonly ImageComboBoxEdit EgzersizSecici = new() { Dock = DockStyle.Fill };
    internal readonly SpinEdit Dakika = Bilesen.Sayi(1, 600, 30);
    internal readonly LabelControl OgunOnizleme = Bilesen.Etiket("");
    internal readonly LabelControl EgzersizOnizleme = Bilesen.Etiket("");
    internal readonly LabelControl Toplam = Bilesen.Etiket("", 10, FontStyle.Bold);
    internal readonly GridView Gorunum;
    private readonly GridControl _tablo;

    public override string Baslik => "Günlük kayıt";

    public GunlukSayfasi(Uygulama uygulama, Kullanici kullanici) : base(uygulama, kullanici)
    {
        (_tablo, Gorunum) = Bilesen.Tablo(KayitSatiri.Sutunlar);

        Tarih.Properties.MaxValue = DateTime.Today;
        BesinSecici.Properties.ValueMember = nameof(Besin.Id);
        BesinSecici.Properties.DisplayMember = nameof(Besin.Ad);
        BesinSecici.Properties.NullText = "Besin seçin veya yazın";
        BesinSecici.Properties.SearchMode = SearchMode.AutoFilter;
        BesinSecici.Properties.TextEditStyle = TextEditStyles.Standard;
        BesinSecici.Properties.ShowFooter = false;
        BesinSecici.Properties.Columns.Add(new LookUpColumnInfo(nameof(Besin.Ad), "Besin", 160));
        BesinSecici.Properties.Columns.Add(new LookUpColumnInfo(nameof(Besin.Kalori), "kcal/100 g", 70));
        foreach (var e in Egzersiz.Liste) EgzersizSecici.Properties.Items.Add(new ImageComboBoxItem(e.Ad, e, -1));
        EgzersizSecici.SelectedIndex = 0;

        Tarih.EditValueChanged += (_, _) => TabloyuYenile();
        foreach (BaseEdit alan in new BaseEdit[] { BesinSecici, Gram, EgzersizSecici, Dakika })
            alan.EditValueChanged += (_, _) => OnizlemeYenile();

        var ogunKutusu = Kutu("Yemek ekle", Bilesen.FormDuzeni(("Öğün", Ogun), ("Besin", BesinSecici), ("Miktar (g/ml)", Gram),
            ("Kalori", OgunOnizleme), ("", Bilesen.Buton("Yemeği ekle", OgunEkle, true, Simge.Ekle))));
        var egzersizKutusu = Kutu("Egzersiz ekle", Bilesen.FormDuzeni(("Egzersiz", EgzersizSecici), ("Süre (dk)", Dakika),
            ("Yakılan", EgzersizOnizleme), ("", Bilesen.Buton("Egzersizi ekle", EgzersizEkle, true, Simge.Ekle))));

        var t = Izgara(2, Otomatik, Sabit(270), Kalan, Otomatik);
        t.ColumnStyles[0].Width = 42; t.ColumnStyles[1].Width = 58;
        t.Controls.Add(Bilesen.Baslik(Baslik), 0, 0);
        t.Controls.Add(Bilesen.FormDuzeni(("Tarih", Tarih)), 1, 0);
        t.Controls.Add(ogunKutusu, 0, 1);
        t.Controls.Add(egzersizKutusu, 0, 2);
        t.Controls.Add(_tablo, 1, 1); t.SetRowSpan(_tablo, 2);
        t.Controls.Add(Toplam, 0, 3);
        t.Controls.Add(Bilesen.ButonSatiri(Bilesen.Buton("Kaydı sil", Sil, simge: Simge.Sil)), 1, 3);
        Controls.Add(t);
    }

    private static GroupControl Kutu(string baslik, Control icerik)
    {
        var g = new GroupControl { Text = baslik, Dock = DockStyle.Fill, Margin = new Padding(4) };
        g.Controls.Add(icerik);
        return g;
    }

    public override void Yenile()
    {
        BesinSecici.Properties.DataSource = Uygulama.Besinler.TumunuGetir();
        if (SeciliBesin == null) BesinSecici.EditValue = null;
        OnizlemeYenile();
        TabloyuYenile();
    }

    private Besin? SeciliBesin => BesinSecici.EditValue is int id
        ? ((List<Besin>)BesinSecici.Properties.DataSource).FirstOrDefault(b => b.Id == id) : null;

    private OgunKaydi YeniOgun() =>
        new(SeciliBesin ?? throw new ArgumentException("Önce listeden bir besin seçin."), (double)Gram.Value, (OgunTuru)Ogun.EditValue)
        { KullaniciId = Kullanici.Id, Tarih = Tarih.DateTime.Date };

    private EgzersizKaydi YeniEgzersiz()
    {
        var e = (Egzersiz)EgzersizSecici.EditValue;
        return new EgzersizKaydi
        {
            KullaniciId = Kullanici.Id, Tarih = Tarih.DateTime.Date, EgzersizAdi = e.Ad, Met = e.Met,
            KiloKg = Kullanici.KiloKg, Dakika = (double)Dakika.Value
        };
    }

    private void OnizlemeYenile()
    {
        OgunOnizleme.Text = SeciliBesin == null ? "-" : $"{YeniOgun().KaloriEtkisi():N0} kcal";
        EgzersizOnizleme.Text = $"{-YeniEgzersiz().KaloriEtkisi():N0} kcal";
    }

    private void TabloyuYenile()
    {
        var gun = Tarih.DateTime.Date;
        _tablo.DataSource = Uygulama.Kayitlar.AraligiGetir(Kullanici.Id, gun, gun).Select(k => new KayitSatiri(k)).ToList();
        var oz = Uygulama.Takip.Gun(Kullanici, gun);
        Toplam.Text = $"Alınan {oz.Alinan:N0}  |  Yakılan {oz.Yakilan:N0}  |  Net {oz.Net:N0} kcal";
    }

    internal void OgunEkle() => KaydiEkle(YeniOgun);
    internal void EgzersizEkle() => KaydiEkle(YeniEgzersiz);

    private void KaydiEkle(Func<Kayit> olustur)
    {
        if (Mesaj.Dene(() => Uygulama.Kayitlar.Ekle(olustur()))) TabloyuYenile();
    }

    internal void Sil()
    {
        if (Gorunum.GetFocusedRow() is not KayitSatiri s) { Mesaj.Uyar("Önce tablodan bir kayıt seçin."); return; }
        if (!Mesaj.Sor($"\"{s.Aciklama}\" kaydı silinsin mi?")) return;
        Uygulama.Kayitlar.Sil(s.Id);
        TabloyuYenile();
    }
}
