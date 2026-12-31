using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Arayuz.Sayfalar;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Formlar;

/// <summary>Sol menü ve seçilen sayfayı gösteren ana pencere.</summary>
public class AnaForm : XtraForm
{
    private readonly PanelControl _icerik = new() { Dock = DockStyle.Fill };
    private readonly AccordionControl _menu = new() { Dock = DockStyle.Left, Width = 210 };
    private readonly Dictionary<SayfaBase, AccordionControlElement> _menuOgeleri = [];
    internal readonly List<SayfaBase> Sayfalar;

    /// <summary>Kullanıcı "Çıkış yap" derse giriş ekranına dönülür.</summary>
    public bool OturumKapatildi { get; private set; }

    public AnaForm(Uygulama uygulama, Kullanici kullanici)
    {
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = $"Kalori Takip - {kullanici.AdSoyad}";
        ClientSize = new Size(1120, 700);
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterScreen;

        Sayfalar =
        [
            new AnaSayfa(uygulama, kullanici), new GunlukSayfasi(uygulama, kullanici), new BesinSayfasi(uygulama, kullanici),
            new RaporSayfasi(uygulama, kullanici), new AsistanSayfasi(uygulama, kullanici), new ProfilSayfasi(uygulama, kullanici)
        ];
        string[] simgeler = [Simge.Ev, Simge.Takvim, Simge.Liste, Simge.Grafik, Simge.Sohbet, Simge.Kisi];
        ((AnaSayfa)Sayfalar[0]).KayitEkleIstendi += () => Goster(Sayfalar[1]);

        _menu.ViewType = AccordionControlViewType.HamburgerMenu;
        _menu.OptionsMinimizing.AllowMinimizeMode = DevExpress.Utils.DefaultBoolean.False;
        _menu.AllowItemSelection = true;
        foreach (var (sayfa, simge) in Sayfalar.Zip(simgeler))
        {
            sayfa.Dock = DockStyle.Fill;
            sayfa.Visible = false;
            _icerik.Controls.Add(sayfa);
            _menuOgeleri[sayfa] = MenuEkle(sayfa.Baslik, simge, () => Goster(sayfa));
        }
        MenuEkle("Çıkış yap", Simge.Cikis, () => { OturumKapatildi = true; Close(); });

        Controls.Add(_icerik);
        Controls.Add(_menu);
        Controls.Add(UstSerit());
        Goster(Sayfalar[0]);
    }

    private static Control UstSerit()
    {
        var serit = new TableLayoutPanel { Dock = DockStyle.Top, Height = 48, BackColor = Bilesen.KoyuYesil, Padding = new Padding(12, 0, 12, 0) };
        serit.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var ad = Bilesen.Etiket("Kalori Takip", 14, FontStyle.Bold);
        ad.Appearance.ForeColor = Color.White;
        serit.Controls.Add(ad);
        return serit;
    }

    private AccordionControlElement MenuEkle(string metin, string simge, Action tiklaninca)
    {
        var e = new AccordionControlElement(ElementStyle.Item) { Text = metin, Height = 42 };
        e.ImageOptions.Image = Simge.Ciz(simge, Bilesen.Yesil);
        e.Click += (_, _) => tiklaninca();
        _menu.Elements.Add(e);
        return e;
    }

    // Çok biçimlilik: her sayfa Yenile() metodunu kendine göre uygular.
    internal void Goster(SayfaBase secilen)
    {
        secilen.Yenile();
        foreach (var s in Sayfalar) s.Visible = s == secilen;
        _menu.SelectedElement = _menuOgeleri[secilen];
    }
}
