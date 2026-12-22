using DevExpress.XtraEditors;
using KaloriTakip.Cekirdek.Modeller;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Kayıt ve Profil ekranlarının ortak giriş alanları.</summary>
public class ProfilAlanlari
{
    internal readonly TextEdit AdSoyad = new() { Dock = DockStyle.Fill };
    internal readonly ImageComboBoxEdit Cinsiyet = Bilesen.EnumSecici(KaloriTakip.Cekirdek.Modeller.Cinsiyet.Erkek);
    internal readonly DateEdit Dogum = Bilesen.Tarih(new DateTime(2004, 1, 1));
    internal readonly SpinEdit Boy = Bilesen.Sayi(100, 250, 170);
    internal readonly SpinEdit Kilo = Bilesen.Sayi(30, 300, 70, true);
    internal readonly ImageComboBoxEdit Hareket = Bilesen.EnumSecici(HareketSeviyesi.AzHareketli);
    internal readonly ImageComboBoxEdit Hedef = Bilesen.EnumSecici(KaloriTakip.Cekirdek.Modeller.Hedef.KiloyuKoru);

    public (string, Control)[] Satirlar =>
    [
        ("Ad soyad", AdSoyad), ("Cinsiyet", Cinsiyet), ("Doğum tarihi", Dogum), ("Boy (cm)", Boy),
        ("Kilo (kg)", Kilo), ("Hareketlilik", Hareket), ("Hedef", Hedef)
    ];

    public void Doldur(Kullanici k)
    {
        AdSoyad.Text = k.AdSoyad;
        Cinsiyet.EditValue = k.Cinsiyet;
        Dogum.DateTime = k.DogumTarihi;
        Boy.Value = (decimal)k.BoyCm;
        Kilo.Value = (decimal)k.KiloKg;
        Hareket.EditValue = k.Hareket;
        Hedef.EditValue = k.Hedef;
    }

    public void Aktar(Kullanici k)
    {
        k.AdSoyad = AdSoyad.Text;
        k.Cinsiyet = (Cinsiyet)Cinsiyet.EditValue;
        k.DogumTarihi = Dogum.DateTime;
        k.BoyCm = (double)Boy.Value;
        k.KiloKg = (double)Kilo.Value;
        k.Hareket = (HareketSeviyesi)Hareket.EditValue;
        k.Hedef = (Hedef)Hedef.EditValue;
    }
}
