using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Windows.Forms;
using KaloriTakip.Arayuz;
using KaloriTakip.Arayuz.Formlar;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Arayuz.Sayfalar;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;
using KaloriTakip.Cekirdek.YapayZeka;

namespace KaloriTakip.ArayuzTestleri;

/// <summary>Gerçek formları açar, alanları doldurur ve düğmelerin işlemlerini çalıştırır.</summary>
public class EkranTestleri
{
    private static readonly List<string> Uyarilar = [];

    private static void Calistir(Action<Uygulama> test)
    {
        Exception? hata = null;
        string yol = Path.Combine(Path.GetTempPath(), $"kaloriekran_{Guid.NewGuid():N}.db");
        var t = new Thread(() =>
        {
            try
            {
                Program.GorunumuAyarla();
                Uyarilar.Clear();
                Mesaj.Uyar = Uyarilar.Add;
                Mesaj.Sor = _ => true;
                test(new Uygulama(yol, new BellekAnahtarDeposu(), new SahteYapayZeka()));
            }
            catch (Exception h) { hata = h; }
        });
        t.SetApartmentState(ApartmentState.STA);
        t.IsBackground = true;
        t.Start();
        bool bitti = t.Join(TimeSpan.FromSeconds(45));
        if (bitti) File.Delete(yol);
        Assert.True(bitti, "Ekran testi 45 saniyede bitmedi.");
        if (hata != null) ExceptionDispatchInfo.Throw(hata);
    }

    private static void Goruntule(Form f, string ad)
    {
        Application.DoEvents();
        string? klasor = Environment.GetEnvironmentVariable("KALORI_GORUNTU");
        if (klasor == null) return;
        using var b = new Bitmap(f.Width, f.Height);
        f.DrawToBitmap(b, new Rectangle(Point.Empty, f.Size));
        b.Save(Path.Combine(klasor, ad + ".png"));
    }

    [Fact]
    public void Kayit_formu_hatalari_gosterir_ve_hesap_acar() => Calistir(u =>
    {
        using var f = new KayitForm(u);
        f.Show();
        Goruntule(f, "kayit");
        f.KullaniciAdi.Text = "ayse"; f.Profil.AdSoyad.Text = "Ayşe Işık"; f.Sifre.Text = "gizli123"; f.SifreTekrar.Text = "farkli";
        f.Kaydet();
        Assert.Equal("Şifreler aynı değil.", Assert.Single(Uyarilar));
        f.SifreTekrar.Text = "gizli123";
        f.Kaydet();
        Assert.NotNull(f.YeniKullanici);

        using var g = new GirisForm(u);
        g.Show();
        Goruntule(g, "giris");
        g.KullaniciAdi.Text = "ayse"; g.Sifre.Text = "yanlis"; g.Giris();
        Assert.Null(g.GirisYapan);
        g.Sifre.Text = "gizli123"; g.Giris();
        Assert.Equal("Ayşe Işık", g.GirisYapan!.AdSoyad);
    });

    [Fact]
    public void Besin_formu_ekler_duzenler_ve_ayni_adi_reddeder() => Calistir(u =>
    {
        using (var f = new BesinForm(u.Besinler))
        {
            f.Show(); Goruntule(f, "besin_formu");
            f.Ad.Text = "Menemen"; f.Kalori.Value = 120.5m; f.Kaydet();
        }
        var b = u.Besinler.TumunuGetir().Single(x => x.Ad == "Menemen");
        Assert.Equal(120.5, b.Kalori);
        using (var f = new BesinForm(u.Besinler, b)) { f.Show(); f.Kalori.Value = 130; f.Kaydet(); }
        Assert.Equal(130, u.Besinler.Getir(b.Id)!.Kalori);
        using (var f = new BesinForm(u.Besinler)) { f.Show(); f.Ad.Text = "MENEMEN"; f.Kaydet(); }
        Assert.Contains("zaten var", Assert.Single(Uyarilar));
    });

    private class SahteYapayZeka : IYapayZeka
    {
        public Task<string> YanitAl(string talimat, IReadOnlyList<SohbetMesaji> sohbet, CancellationToken iptal = default) =>
            sohbet[^1].Metin.Contains("hata")
                ? Task.FromException<string>(new YapayZekaHatasi("Kota doldu."))
                : Task.FromResult("Bugün hedefinizin altındasınız. Akşam için ızgara tavuk ve salata uygun olabilir.");
    }

    [Fact]
    public void Asistan_yanit_yazar_ve_hatayi_gosterir() => Calistir(u =>
    {
        using (var a = new AnahtarForm(u.Anahtarlar))
        {
            a.Show();
            a.Anahtar.Text = "kisa"; a.Kaydet();
            Assert.Contains("API anahtarı", Assert.Single(Uyarilar));
            a.Anahtar.Text = "test-anahtari-1234567890"; Goruntule(a, "anahtar"); a.Kaydet();
        }
        Assert.Equal("test-anahtari-1234567890", u.Anahtarlar.Oku());

        using var f = new AnaForm(u, u.DemoGiris());
        f.Show();
        var asistan = f.Sayfalar.OfType<AsistanSayfasi>().Single();
        f.Goster(asistan);
        Assert.True(asistan.Gonder("Kalan kalorime uygun bir öğün öner.").IsCompletedSuccessfully);
        Assert.Contains("ızgara tavuk", asistan.Ekran.Text);
        Goruntule(f, "asistan_dolu");
        asistan.Soru.Text = "hata ver";
        Assert.True(asistan.Gonder(asistan.Soru.Text).IsCompletedSuccessfully);
        Assert.Equal("Kota doldu.", Uyarilar[^1]);
        Assert.Equal("hata ver", asistan.Soru.Text); // soru kaybolmaz
        Assert.True(asistan.Soru.Enabled);
    });

    [Fact]
    public void Anahtar_dosyada_acik_yazilmaz()
    {
        string yol = Path.Combine(Path.GetTempPath(), $"kalorianahtar_{Guid.NewGuid():N}");
        var depo = new WindowsAnahtarDeposu(yol);
        Assert.Null(depo.Oku());
        depo.Kaydet("test-anahtari-1234567890");
        Assert.Equal("test-anahtari-1234567890", depo.Oku());
        Assert.DoesNotContain("test-anahtari", File.ReadAllText(yol));
        depo.Sil();
        Assert.Null(depo.Oku());
    }

    [Fact]
    public void Ana_pencere_tum_akis() => Calistir(u =>
    {
        var k = u.DemoGiris();
        using var f = new AnaForm(u, k);
        f.Show();
        foreach (var s in f.Sayfalar) { f.Goster(s); Goruntule(f, "sayfa_" + s.GetType().Name); }

        var gunluk = f.Sayfalar.OfType<GunlukSayfasi>().Single();
        f.Goster(gunluk);
        int ilk = gunluk.Gorunum.RowCount;
        gunluk.OgunEkle();
        Assert.Contains("besin seçin", Assert.Single(Uyarilar));
        var besin = u.Besinler.TumunuGetir().Single(b => b.Ad == "Baklava");
        gunluk.BesinSecici.EditValue = besin.Id;
        gunluk.Gram.Value = 150;
        Assert.Equal("645 kcal", gunluk.OgunOnizleme.Text);
        var once = u.Takip.Gun(k, DateTime.Today);
        gunluk.OgunEkle();
        gunluk.Dakika.Value = 60;
        gunluk.EgzersizEkle();
        var sonra = u.Takip.Gun(k, DateTime.Today);
        Assert.Equal(ilk + 2, gunluk.Gorunum.RowCount);
        Assert.Equal(645, sonra.Alinan - once.Alinan, 3);
        Assert.Equal(280, sonra.Yakilan - once.Yakilan, 3); // 3,5 MET x 80 kg x 1 saat
        Goruntule(f, "gunluk_dolu");

        gunluk.Gorunum.FocusedRowHandle = gunluk.Gorunum.RowCount - 1;
        gunluk.Sil();
        Assert.Equal(ilk + 1, gunluk.Gorunum.RowCount);
        gunluk.Tarih.DateTime = DateTime.Today.AddDays(-1);
        Assert.Equal(u.Kayitlar.AraligiGetir(k.Id, DateTime.Today.AddDays(-1), DateTime.Today.AddDays(-1)).Count, gunluk.Gorunum.RowCount);

        var ana = f.Sayfalar.OfType<AnaSayfa>().Single();
        f.Goster(ana);
        Assert.Equal($"{u.Takip.Gun(k, DateTime.Today).Alinan:N0}", ana.AlinanKarti.Deger);

        var rapor = f.Sayfalar.OfType<RaporSayfasi>().Single();
        f.Goster(rapor);
        Assert.Equal(7, rapor.Alinan.Points.Count);
        rapor.Sure.EditValue = 30;
        Assert.Equal(30, rapor.Alinan.Points.Count);
        Assert.Equal(14, rapor.Kilo.Points.Count);
        Goruntule(f, "rapor_30");
        string pdf = Path.Combine(Environment.GetEnvironmentVariable("KALORI_GORUNTU") ?? Path.GetTempPath(), $"rapor_{Guid.NewGuid():N}.pdf");
        Assert.True(rapor.PdfYaz(pdf));
        Assert.StartsWith("%PDF", File.ReadAllText(pdf));
        using (File.OpenRead(pdf)) Assert.False(rapor.PdfYaz(pdf)); // dosya açıkken program kapanmaz, uyarı verir
        Assert.Contains("PDF kaydedilemedi", Uyarilar[^1]);
        if (Environment.GetEnvironmentVariable("KALORI_GORUNTU") == null) File.Delete(pdf);

        var profil = f.Sayfalar.OfType<ProfilSayfasi>().Single();
        f.Goster(profil);
        double eskiHedef = u.Hesaplayici.GunlukHedef(k, DateTime.Today);
        profil.Alanlar.Kilo.Value = 78.5m;
        profil.Alanlar.Hedef.EditValue = Hedef.KiloAl;
        profil.Kaydet();
        Assert.Equal(78.5, u.Kullanicilar.Getir(k.Id)!.KiloKg);
        Assert.True(u.Hesaplayici.GunlukHedef(k, DateTime.Today) > eskiHedef);
        profil.Alanlar.AdSoyad.Text = "";
        profil.Kaydet();
        Assert.Contains("Ad soyad", Uyarilar[^1]);
        Assert.Equal("Demo Kullanıcı", k.AdSoyad);

        var besinler = f.Sayfalar.OfType<BesinSayfasi>().Single();
        f.Goster(besinler);
        besinler.Gorunum.ApplyFindFilter("baklava");
        Application.DoEvents();
        Assert.Equal(1, besinler.Gorunum.RowCount);
        besinler.Gorunum.FocusedRowHandle = 0;
        besinler.Sil();
        Assert.DoesNotContain(u.Besinler.TumunuGetir(), b => b.Ad == "Baklava");
    });
}
