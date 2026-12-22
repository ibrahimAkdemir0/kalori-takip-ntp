using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Formlar;

public class KayitForm : XtraForm
{
    private readonly Uygulama _uygulama;
    internal readonly TextEdit KullaniciAdi = new() { Dock = DockStyle.Fill };
    internal readonly TextEdit Sifre = new() { Dock = DockStyle.Fill };
    internal readonly TextEdit SifreTekrar = new() { Dock = DockStyle.Fill };
    internal readonly ProfilAlanlari Profil = new();

    public Kullanici? YeniKullanici { get; private set; }

    public KayitForm(Uygulama uygulama)
    {
        _uygulama = uygulama;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Yeni hesap";
        ClientSize = new Size(480, 510);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Sifre.Properties.UseSystemPasswordChar = SifreTekrar.Properties.UseSystemPasswordChar = true;

        var kaydet = Bilesen.Buton("Hesap oluştur", Kaydet, true);
        AcceptButton = kaydet;
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        duzen.Controls.Add(Bilesen.FormDuzeni(
            [("Kullanıcı adı", KullaniciAdi), ("Şifre (en az 6 karakter)", Sifre), ("Şifre tekrar", SifreTekrar), .. Profil.Satirlar]));
        duzen.Controls.Add(Bilesen.ButonSatiri(kaydet, Bilesen.Buton("Vazgeç", Close)));
        Controls.Add(duzen);
    }

    internal void Kaydet()
    {
        bool tamam = Mesaj.Dene(() =>
        {
            if (Sifre.Text != SifreTekrar.Text) throw new ArgumentException("Şifreler aynı değil.");
            if (KullaniciAdi.Text.Trim().ToLowerInvariant() == Uygulama.DemoKullaniciAdi)
                throw new ArgumentException("\"demo\" adı örnek hesaba ayrılmıştır.");
            var k = new Kullanici { KullaniciAdi = KullaniciAdi.Text };
            Profil.Aktar(k);
            YeniKullanici = _uygulama.Kimlik.KayitOl(k, Sifre.Text);
        });
        if (!tamam) return;
        DialogResult = DialogResult.OK;
        Close();
    }
}
