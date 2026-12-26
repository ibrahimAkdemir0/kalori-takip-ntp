// Kalori Takip kurulum ve kaldırma programı.
// Windows ile gelen .NET Framework derleyicisiyle derlenir, bu yüzden kurulacak bilgisayarda ek bir şey gerekmez.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Kalori Takip Kurulum")]
[assembly: AssemblyVersion("1.0.0.0")]

internal static class Ortak
{
    public const string Ad = "Kalori Takip";
    public const string Exe = "KaloriTakip.exe";
    public const string Liste = "kurulan-dosyalar.txt";
    public const string Kayit = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\KaloriTakip";

    public static string Masaustu { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Ad + ".lnk"); } }
    public static string BaslatMenusu { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), Ad + ".lnk"); } }
}

#if KALDIR
internal static class Kaldir
{
    [STAThread]
    private static void Main(string[] arg)
    {
        Application.EnableVisualStyles();
        bool sessiz = Array.IndexOf(arg, "/sessiz") >= 0;
        string klasor = Path.GetDirectoryName(Application.ExecutablePath);
        string liste = Path.Combine(klasor, Ortak.Liste);
        if (!File.Exists(liste)) { if (!sessiz) MessageBox.Show("Kurulum bilgisi bulunamadı.", Ortak.Ad); return; }
        if (!sessiz && MessageBox.Show("Kalori Takip kaldırılsın mı?\nKayıtlarınız (veritabanı) silinmez.", Ortak.Ad,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            // Yalnızca kurulumun kopyaladığı dosyalar silinir; klasördeki başka dosyalara dokunulmaz.
            string kok = Path.GetFullPath(klasor) + Path.DirectorySeparatorChar;
            var klasorler = new List<string>();
            foreach (string satir in File.ReadAllLines(liste))
            {
                string yol = Path.GetFullPath(Path.Combine(klasor, satir));
                if (!yol.StartsWith(kok, StringComparison.OrdinalIgnoreCase)) continue;
                File.Delete(yol);
                string alt = Path.GetDirectoryName(yol);
                if (alt.Length >= kok.Length && !klasorler.Contains(alt)) klasorler.Add(alt);
            }
            foreach (string k in klasorler)
                if (Directory.Exists(k) && Directory.GetFileSystemEntries(k).Length == 0) Directory.Delete(k);
            File.Delete(liste);
            File.Delete(Ortak.Masaustu);
            File.Delete(Ortak.BaslatMenusu);
            Registry.CurrentUser.DeleteSubKeyTree(Ortak.Kayit, false);
        }
        catch (Exception h)
        {
            if (!sessiz) MessageBox.Show("Kaldırılamadı. Program açıksa kapatıp yeniden deneyin.\n\n" + h.Message, Ortak.Ad);
            return;
        }
        if (!sessiz) MessageBox.Show("Kalori Takip kaldırıldı.", Ortak.Ad);
        // Çalışan bir exe kendini silemez: kapandıktan sonra exe ve (boşsa) klasör silinir.
        Process.Start(new ProcessStartInfo("cmd.exe", "/c ping -n 3 127.0.0.1 >nul & del \"" + Application.ExecutablePath + "\" & rd \"" + klasor + "\"")
        { CreateNoWindow = true, UseShellExecute = false, WorkingDirectory = Path.GetTempPath() });
    }
}
#else
internal class KurulumFormu : Form
{
    private readonly Panel[] _adimlar = new Panel[4];
    private readonly TextBox _klasor = new TextBox { Left = 24, Top = 110, Width = 400 };
    private readonly CheckBox _masaustu = new CheckBox { Left = 24, Top = 150, Width = 400, Checked = true, Text = "Masaüstüne kısayol oluştur" };
    private readonly CheckBox _calistir = new CheckBox { Left = 24, Top = 110, Width = 400, Checked = true, Text = "Kalori Takip'i şimdi aç" };
    private readonly ProgressBar _cubuk = new ProgressBar { Left = 24, Top = 110, Width = 490, Height = 24 };
    private readonly Label _dosya = new Label { Left = 24, Top = 144, Width = 490, Height = 40 };
    private readonly Button _geri = new Button { Text = "< Geri", Left = 222, Top = 296, Width = 95, Height = 30 };
    private readonly Button _ileri = new Button { Left = 323, Top = 296, Width = 95, Height = 30 };
    private readonly Button _iptal = new Button { Text = "İptal", Left = 424, Top = 296, Width = 95, Height = 30 };
    private int _adim;

    private KurulumFormu()
    {
        Text = "Kalori Takip Kurulumu";
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 9.5f);
        ClientSize = new Size(540, 340);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        _klasor.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "KaloriTakip");
        var gozat = new Button { Text = "Gözat...", Left = 430, Top = 108, Width = 84, Height = 28 };
        gozat.Click += delegate
        {
            using (var d = new FolderBrowserDialog())
                if (d.ShowDialog(this) == DialogResult.OK) _klasor.Text = Path.Combine(d.SelectedPath, "KaloriTakip");
        };

        Adim(0, "Kalori Takip kurulumuna hoş geldiniz", "Bu sihirbaz Kalori Takip programını bilgisayarınıza kurar.\n\nYönetici izni gerekmez. Devam etmek için İleri'ye basın.");
        Adim(1, "Kurulum klasörü", "Programın kurulacağı klasörü seçin.", _klasor, gozat, _masaustu);
        Adim(2, "Kuruluyor", "Dosyalar kopyalanıyor, lütfen bekleyin.", _cubuk, _dosya);
        Adim(3, "Kurulum tamamlandı", "Kalori Takip bilgisayarınıza kuruldu.", _calistir);

        _geri.Click += delegate { Goster(_adim - 1); };
        _ileri.Click += delegate { Ilerle(); };
        _iptal.Click += delegate { Close(); };
        Controls.AddRange(new Control[] { _geri, _ileri, _iptal });
        AcceptButton = _ileri;
        FormClosing += delegate(object s, FormClosingEventArgs e) { if (_adim == 2) e.Cancel = true; };
        Goster(0);
    }

    private void Adim(int no, string baslik, string metin, params Control[] alanlar)
    {
        var p = new Panel { Left = 0, Top = 0, Width = 540, Height = 280 };
        p.Controls.Add(new Label { Text = baslik, Left = 22, Top = 20, Width = 500, Height = 34, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.FromArgb(46, 125, 50) });
        p.Controls.Add(new Label { Text = metin, Left = 24, Top = 62, Width = 490, Height = alanlar.Length == 0 ? 120 : 40 });
        p.Controls.AddRange(alanlar);
        _adimlar[no] = p;
        Controls.Add(p);
    }

    private void Goster(int no)
    {
        _adim = no;
        for (int i = 0; i < _adimlar.Length; i++) _adimlar[i].Visible = i == no;
        _geri.Visible = no == 1;
        _ileri.Text = no == 1 ? "Kur" : no == 3 ? "Bitir" : "İleri >";
        _ileri.Enabled = _iptal.Enabled = no != 2;
        _iptal.Visible = no != 3;
    }

    private void Ilerle()
    {
        if (_adim == 0) Goster(1);
        else if (_adim == 1) Baslat();
        else if (_adim == 3)
        {
            if (_calistir.Checked) Process.Start(Path.Combine(_klasor.Text, Ortak.Exe));
            Close();
        }
    }

    private void Baslat()
    {
        string klasor;
        try { klasor = Path.GetFullPath(_klasor.Text.Trim()); }
        catch (Exception) { MessageBox.Show(this, "Geçerli bir klasör yazın.", Text); return; }
        _klasor.Text = klasor;
        bool kisayol = _masaustu.Checked;
        Goster(2);
        var t = new Thread(delegate()
        {
            Exception hata = null;
            try { Kur(klasor, kisayol); } catch (Exception h) { hata = h; }
            BeginInvoke((Action)delegate
            {
                if (hata == null) { Goster(3); return; }
                Goster(1);
                MessageBox.Show(this, "Kurulum tamamlanamadı. Program açıksa kapatıp yeniden deneyin.\n\n" + hata.Message, Text);
            });
        });
        t.SetApartmentState(ApartmentState.STA);
        t.IsBackground = true;
        t.Start();
    }

    private void Kur(string klasor, bool masaustuKisayolu)
    {
        Directory.CreateDirectory(klasor);
        string kok = klasor.TrimEnd('\\') + "\\";
        var liste = new List<string>();
        using (var kaynak = Assembly.GetExecutingAssembly().GetManifestResourceStream("program.zip"))
        using (var zip = new ZipArchive(kaynak, ZipArchiveMode.Read))
        {
            int sira = 0;
            foreach (var dosya in zip.Entries)
            {
                sira++;
                if (dosya.Name == "") continue;
                string hedef = Path.GetFullPath(Path.Combine(klasor, dosya.FullName));
                if (!hedef.StartsWith(kok, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Geçersiz dosya yolu.");
                Directory.CreateDirectory(Path.GetDirectoryName(hedef));
                dosya.ExtractToFile(hedef, true);
                liste.Add(hedef.Substring(kok.Length));
                int yuzde = sira * 100 / zip.Entries.Count;
                string ad = dosya.Name;
                BeginInvoke((Action)delegate { _cubuk.Value = yuzde; _dosya.Text = ad; });
            }
        }
        File.WriteAllLines(Path.Combine(klasor, Ortak.Liste), liste.ToArray());

        string kaldir = Path.Combine(klasor, "Kaldir.exe");
        using (var k = Assembly.GetExecutingAssembly().GetManifestResourceStream("kaldir.exe"))
        using (var h = File.Create(kaldir)) k.CopyTo(h);

        string exe = Path.Combine(klasor, Ortak.Exe);
        Kisayol(Ortak.BaslatMenusu, exe);
        if (masaustuKisayolu) Kisayol(Ortak.Masaustu, exe);

        // Windows'un "Yüklü uygulamalar" listesinde görünmesi için.
        using (var a = Registry.CurrentUser.CreateSubKey(Ortak.Kayit))
        {
            a.SetValue("DisplayName", Ortak.Ad);
            a.SetValue("DisplayVersion", "1.0.0");
            a.SetValue("DisplayIcon", exe);
            a.SetValue("InstallLocation", klasor);
            a.SetValue("UninstallString", "\"" + kaldir + "\"");
            a.SetValue("NoModify", 1);
            a.SetValue("NoRepair", 1);
        }
    }

    private static void Kisayol(string yol, string hedef)
    {
        dynamic kabuk = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic k = kabuk.CreateShortcut(yol);
        k.TargetPath = hedef;
        k.WorkingDirectory = Path.GetDirectoryName(hedef);
        k.Save();
    }

#if GORUNTU
    // Rapor resimleri ve otomatik deneme: adımları sırayla çalıştırır, her adımın görüntüsünü kaydeder.
    private void Dene(string resim, string hedef)
    {
        Action<string> cek = delegate(string ad)
        {
            Application.DoEvents();
            using (var b = new Bitmap(Width, Height)) { DrawToBitmap(b, new Rectangle(Point.Empty, Size)); b.Save(Path.Combine(resim, ad + ".png")); }
        };
        cek("kur1"); Ilerle();
        _klasor.Text = @"C:\Users\kullanici\AppData\Local\Programs\KaloriTakip"; cek("kur2");
        _klasor.Text = hedef; Ilerle();
        bool alindi = false;
        while (_adim == 2) { Application.DoEvents(); Thread.Sleep(5); if (!alindi && _cubuk.Value > 60) { cek("kur3"); alindi = true; } }
        cek("kur4");
        Environment.ExitCode = _adim == 3 ? 0 : 1;
        Close();
    }
#endif

    [STAThread]
    private static void Main(string[] arg)
    {
        Application.EnableVisualStyles();
        var f = new KurulumFormu();
#if GORUNTU
        f.Shown += delegate { f.BeginInvoke((Action)delegate { f.Dene(arg[0], arg[1]); }); };
#endif
        Application.Run(f);
    }
}
#endif
