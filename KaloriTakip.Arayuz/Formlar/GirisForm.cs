using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Formlar;

public class GirisForm : XtraForm
{
    private readonly Uygulama _uygulama;
    internal readonly TextEdit KullaniciAdi = new() { Dock = DockStyle.Fill };
    internal readonly TextEdit Sifre = new() { Dock = DockStyle.Fill };

    /// <summary>Giriş başarılıysa dolu olur.</summary>
    public Kullanici? GirisYapan { get; private set; }

    public GirisForm(Uygulama uygulama)
    {
        _uygulama = uygulama;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Kalori Takip - Giriş";
        ClientSize = new Size(680, 320);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Sifre.Properties.UseSystemPasswordChar = true;

        var giris = Bilesen.Buton("Giriş yap", Giris, true);
        var kayit = Bilesen.Buton("Kayıt ol", KayitAc);
        var demo = Bilesen.Buton("Demo ile dene", DemoGiris);
        demo.ToolTip = "Örnek verili hesap. Veriler yeni bir günde yeniden oluşturulur.";
        AcceptButton = giris;

        var tanitim = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Bilesen.KoyuYesil, Padding = new Padding(20, 24, 12, 12) };
        var aciklama = Bilesen.Etiket("Öğün ve egzersizlerinizi kaydedin, günlük hedefinizi takip edin.");
        var ad = Bilesen.Etiket("Kalori Takip", 18, FontStyle.Bold);
        foreach (var e in new[] { aciklama, ad })
        {
            e.Dock = DockStyle.Top;
            e.AutoSizeMode = LabelAutoSizeMode.Vertical;
            e.Appearance.ForeColor = Color.White;
            e.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            e.Padding = new Padding(0, 0, 0, 10);
            tanitim.Controls.Add(e);
        }

        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(16) };
        for (int i = 0; i < 4; i++) duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.Controls.Add(Bilesen.Baslik("Hoş geldiniz"));
        duzen.Controls.Add(Bilesen.Aciklama("Devam etmek için giriş yapın."));
        duzen.Controls.Add(Bilesen.FormDuzeni(("Kullanıcı adı", KullaniciAdi), ("Şifre", Sifre)));
        duzen.Controls.Add(Bilesen.ButonSatiri(giris, kayit, demo));
        Controls.Add(duzen);
        Controls.Add(tanitim);
    }

    internal void Giris()
    {
        var k = _uygulama.Kimlik.GirisYap(KullaniciAdi.Text, Sifre.Text);
        if (k == null) { Mesaj.Uyar("Kullanıcı adı veya şifre hatalı."); return; }
        Tamamla(k);
    }

    internal void DemoGiris() => Tamamla(_uygulama.DemoGiris());

    private void KayitAc()
    {
        using var f = new KayitForm(_uygulama);
        if (f.ShowDialog(this) == DialogResult.OK) Tamamla(f.YeniKullanici!);
    }

    private void Tamamla(Kullanici k)
    {
        GirisYapan = k;
        DialogResult = DialogResult.OK;
        Close();
    }
}
