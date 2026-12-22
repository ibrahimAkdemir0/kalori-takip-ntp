using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Sayfalar;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Formlar;

/// <summary>Sol menü ve seçilen sayfayı gösteren ana pencere.</summary>
public class AnaForm : XtraForm
{
    private readonly PanelControl _icerik = new() { Dock = DockStyle.Fill };
    private readonly AccordionControl _menu = new() { Dock = DockStyle.Left, Width = 200 };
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
            new RaporSayfasi(uygulama, kullanici), new ProfilSayfasi(uygulama, kullanici)
        ];

        _menu.ViewType = AccordionControlViewType.HamburgerMenu;
        _menu.OptionsMinimizing.AllowMinimizeMode = DevExpress.Utils.DefaultBoolean.False;
        _menu.AllowItemSelection = true;
        foreach (var sayfa in Sayfalar)
        {
            sayfa.Dock = DockStyle.Fill;
            sayfa.Visible = false;
            _icerik.Controls.Add(sayfa);
            MenuEkle(sayfa.Baslik, () => Goster(sayfa));
        }
        MenuEkle("Çıkış yap", () => { OturumKapatildi = true; Close(); });

        Controls.Add(_icerik);
        Controls.Add(_menu);
        Goster(Sayfalar[0]);
        _menu.SelectedElement = _menu.Elements[0];
    }

    private void MenuEkle(string metin, Action tiklaninca)
    {
        var e = new AccordionControlElement(ElementStyle.Item) { Text = metin };
        e.Click += (_, _) => tiklaninca();
        _menu.Elements.Add(e);
    }

    // Çok biçimlilik: her sayfa Yenile() metodunu kendine göre uygular.
    internal void Goster(SayfaBase secilen)
    {
        secilen.Yenile();
        foreach (var s in Sayfalar) s.Visible = s == secilen;
    }
}
