using System.Globalization;
using System.IO;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KaloriTakip.Arayuz.Formlar;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        GorunumuAyarla();
        Application.ThreadException += (_, e) => Mesaj.Uyar("Beklenmeyen bir hata oluştu:\n" + e.Exception.Message);

        string klasor = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var uygulama = new Uygulama(Path.Combine(klasor, "KaloriTakip", "kalori.db"),
            new WindowsAnahtarDeposu(Path.Combine(klasor, "KaloriTakip", "gemini.anahtar")));

        // "Çıkış yap" denirse yeniden giriş ekranı açılır.
        while (true)
        {
            using var giris = new GirisForm(uygulama);
            if (giris.ShowDialog() != DialogResult.OK) return;
            using var ana = new AnaForm(uygulama, giris.GirisYapan!);
            Application.Run(ana);
            if (!ana.OturumKapatildi) return;
        }
    }

    internal static void GorunumuAyarla()
    {
        var turkce = new CultureInfo("tr-TR");
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = turkce;
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = turkce;
        Localizer.Active = new TurkceMetinler();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
    }
}
