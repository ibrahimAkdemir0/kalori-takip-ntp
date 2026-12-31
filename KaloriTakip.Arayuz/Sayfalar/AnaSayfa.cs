using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Sayfalar;

public class AnaSayfa : SayfaBase
{
    internal readonly Kart HedefKarti = new("Günlük hedef (kcal)", Bilesen.Mavi);
    internal readonly Kart AlinanKarti = new("Alınan (kcal)", Bilesen.Turuncu);
    internal readonly Kart YakilanKarti = new("Yakılan (kcal)", Bilesen.Yesil);
    internal readonly Kart KalanKarti = new("Kalan (kcal)", Bilesen.Yesil);
    private readonly LabelControl _selam = Bilesen.Baslik("");
    private readonly LabelControl _durum = Bilesen.Etiket("");
    private readonly ProgressBarControl _ilerleme = new() { Dock = DockStyle.Fill, Margin = new Padding(4) };
    private readonly GridControl _tablo;
    private readonly ChartControl _grafik = new() { Dock = DockStyle.Fill, Margin = new Padding(4) };
    private readonly Series _makrolar = new("Besin öğeleri", ViewType.Doughnut);

    /// <summary>"Kayıt ekle" düğmesine basılınca ana form günlük kayıt sayfasını açar.</summary>
    public event Action? KayitEkleIstendi;

    public override string Baslik => "Ana sayfa";

    public AnaSayfa(Uygulama uygulama, Kullanici kullanici) : base(uygulama, kullanici)
    {
        _tablo = Bilesen.Tablo(KayitSatiri.Sutunlar).Tablo;
        _makrolar.Label.TextPattern = "{A}: {V:0} g";
        _makrolar.LegendTextPattern = "{A}";
        _grafik.Series.Add(_makrolar);
        _grafik.Titles.Add(new ChartTitle { Text = "Bugünkü besin öğeleri", DXFont = new DevExpress.Drawing.DXFont("Segoe UI", 11) });
        _grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
        _grafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
        _grafik.Legend.Direction = LegendDirection.LeftToRight;

        var t = Izgara(4, Otomatik, Sabit(100), Otomatik, Sabit(34), Kalan);
        t.Controls.Add(_selam, 0, 0); t.SetColumnSpan(_selam, 3);
        var ekle = Bilesen.Buton("Kayıt ekle", () => KayitEkleIstendi?.Invoke(), true, Simge.Ekle);
        ekle.Anchor = AnchorStyles.Right;
        t.Controls.Add(ekle, 3, 0);
        t.Controls.Add(HedefKarti, 0, 1);
        t.Controls.Add(AlinanKarti, 1, 1);
        t.Controls.Add(YakilanKarti, 2, 1);
        t.Controls.Add(KalanKarti, 3, 1);
        t.Controls.Add(_durum, 0, 2); t.SetColumnSpan(_durum, 4);
        t.Controls.Add(_ilerleme, 0, 3); t.SetColumnSpan(_ilerleme, 4);
        t.Controls.Add(_tablo, 0, 4); t.SetColumnSpan(_tablo, 2);
        t.Controls.Add(_grafik, 2, 4); t.SetColumnSpan(_grafik, 2);
        Controls.Add(t);
    }

    public override void Yenile()
    {
        var oz = Uygulama.Takip.Gun(Kullanici, DateTime.Today);
        _selam.Text = $"Merhaba {Kullanici.AdSoyad}, bugün {DateTime.Today:d MMMM dddd}";
        HedefKarti.Deger = $"{oz.Hedef:N0}";
        AlinanKarti.Deger = $"{oz.Alinan:N0}";
        YakilanKarti.Deger = $"{oz.Yakilan:N0}";
        KalanKarti.Baslik = oz.Kalan >= 0 ? "Kalan (kcal)" : "Hedefin üstünde (kcal)";
        KalanKarti.Deger = $"{Math.Abs(oz.Kalan):N0}";
        KalanKarti.Renk = oz.Kalan >= 0 ? Bilesen.Yesil : Bilesen.Kirmizi;

        double yuzde = Math.Max(0, oz.Net / oz.Hedef * 100);
        _ilerleme.EditValue = (int)Math.Min(100, yuzde);
        _durum.Text = $"Hedefin %{yuzde:0} kadarı doldu (alınan - yakılan).";

        _tablo.DataSource = Uygulama.Kayitlar.AraligiGetir(Kullanici.Id, DateTime.Today, DateTime.Today)
            .Select(k => new KayitSatiri(k)).ToList();

        _makrolar.Points.Clear();
        if (oz.Protein + oz.Karbonhidrat + oz.Yag > 0)
        {
            _makrolar.Points.Add(new SeriesPoint("Protein", oz.Protein));
            _makrolar.Points.Add(new SeriesPoint("Karbonhidrat", oz.Karbonhidrat));
            _makrolar.Points.Add(new SeriesPoint("Yağ", oz.Yag));
        }
    }
}
