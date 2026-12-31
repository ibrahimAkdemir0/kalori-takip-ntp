using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Hesaplama;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Sayfalar;

public class ProfilSayfasi : SayfaBase
{
    internal readonly ProfilAlanlari Alanlar = new();
    internal readonly LabelControl Sonuc = Bilesen.Etiket("", 11);

    public override string Baslik => "Profil";

    public ProfilSayfasi(Uygulama uygulama, Kullanici kullanici) : base(uygulama, kullanici)
    {
        Sonuc.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        Sonuc.Margin = new Padding(24, 16, 4, 4);
        var t = Izgara(2, Otomatik, Otomatik, Otomatik, Kalan);
        t.Controls.Add(Bilesen.Baslik(Baslik), 0, 0);
        t.Controls.Add(Bilesen.FormDuzeni(Alanlar.Satirlar), 0, 1);
        t.Controls.Add(Sonuc, 1, 1);
        t.Controls.Add(Bilesen.ButonSatiri(Bilesen.Buton("Kaydet", Kaydet, true, Simge.Kaydet)), 0, 2);
        Controls.Add(t);
    }

    public override void Yenile()
    {
        Alanlar.Doldur(Kullanici);
        var bugun = DateTime.Today;
        Sonuc.Text = $"""
            Yaş: {Kullanici.Yas(bugun)}
            Vücut kitle indeksi: {MifflinStJeorHesaplayici.VucutKitleIndeksi(Kullanici.KiloKg, Kullanici.BoyCm):0.0}
            Bazal metabolizma: {Uygulama.Hesaplayici.BazalMetabolizma(Kullanici, bugun):N0} kcal
            Günlük ihtiyaç: {Uygulama.Hesaplayici.GunlukIhtiyac(Kullanici, bugun):N0} kcal
            Günlük hedef: {Uygulama.Hesaplayici.GunlukHedef(Kullanici, bugun):N0} kcal

            Değerler tahminidir, tıbbi öneri değildir.
            """;
    }

    internal void Kaydet()
    {
        // Önce kopyaya yazılır: hata çıkarsa açık oturumdaki bilgiler yarım değişmez.
        bool tamam = Mesaj.Dene(() =>
        {
            Alanlar.Aktar(Uygulama.Kullanicilar.Getir(Kullanici.Id)!);
            Alanlar.Aktar(Kullanici);
            Uygulama.Kullanicilar.Guncelle(Kullanici);
            Uygulama.Kilolar.Kaydet(Kullanici.Id, new KiloOlcumu(DateTime.Today, Kullanici.KiloKg));
        });
        if (!tamam) return;
        FindForm()!.Text = $"Kalori Takip - {Kullanici.AdSoyad}";
        Yenile();
    }
}
