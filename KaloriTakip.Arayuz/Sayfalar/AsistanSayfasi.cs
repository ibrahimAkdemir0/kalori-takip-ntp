using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Formlar;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;
using KaloriTakip.Cekirdek.YapayZeka;

namespace KaloriTakip.Arayuz.Sayfalar;

/// <summary>Kayıtlara göre soru cevaplayan yapay zeka sohbeti.</summary>
public class AsistanSayfasi : SayfaBase
{
    internal readonly TextEdit Soru = new() { Dock = DockStyle.Fill, Margin = new Padding(4, 8, 4, 4) };
    internal readonly RichTextBox Ekran = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White, Font = new Font("Segoe UI", 10.5f),
        DetectUrls = false, TabStop = false
    };
    private readonly LabelControl _durum = Bilesen.Etiket("");
    private readonly List<SimpleButton> _butonlar = [];
    private readonly List<SohbetMesaji> _sohbet = [];
    private readonly CancellationTokenSource _iptal = new();

    public override string Baslik => "Asistan";

    public AsistanSayfasi(Uygulama uygulama, Kullanici kullanici) : base(uygulama, kullanici)
    {
        Soru.Properties.NullValuePrompt = "Beslenmenizle ilgili bir soru yazın";
        Soru.Properties.MaxLength = 1000;
        Soru.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await Gonder(Soru.Text);
        };

        var hazir = Bilesen.ButonSatiri(
            SoruButonu("Günümü değerlendir", "Bugünkü beslenmemi değerlendir."),
            SoruButonu("Öğün öner", "Kalan kalorime uygun bir öğün öner."),
            SoruButonu("Haftamı özetle", "Son 7 günümü özetle ve bir öneri ver."),
            Bilesen.Buton("API anahtarı", AnahtarAc, simge: Simge.Anahtar));
        var gonder = Bilesen.Buton("Gönder", async () => await Gonder(Soru.Text), true, Simge.Gonder);
        _butonlar.Add(gonder);

        var sohbetKutusu = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), Margin = new Padding(4) };
        sohbetKutusu.Controls.Add(Ekran);

        var t = Izgara(2, Otomatik, Otomatik, Otomatik, Kalan, Otomatik, Otomatik);
        t.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 100);
        t.ColumnStyles[1] = new ColumnStyle(SizeType.AutoSize);
        Control[] genis = [Bilesen.Baslik(Baslik),
            Bilesen.Aciklama("Profil bilgileriniz ve son 7 günün verileri Google Gemini'ye gönderilir, adınız gönderilmez. Google bu verileri kullanabilir."), hazir, sohbetKutusu, _durum];
        for (int i = 0; i < genis.Length; i++) { t.Controls.Add(genis[i], 0, i); t.SetColumnSpan(genis[i], 2); }
        t.Controls.Add(Soru, 0, 5);
        t.Controls.Add(gonder, 1, 5);
        Controls.Add(t);
    }

    private SimpleButton SoruButonu(string metin, string soru)
    {
        var b = Bilesen.Buton(metin, async () => await Gonder(soru));
        b.Width = 160;
        _butonlar.Add(b);
        return b;
    }

    public override void Yenile()
    {
        if (_sohbet.Count == 0) KarsilamaYaz();
    }

    private void KarsilamaYaz()
    {
        Ekran.Clear();
        Yaz("Asistan", Uygulama.Anahtarlar.Oku() == null
            ? "Merhaba! Başlamak için \"API anahtarı\" düğmesinden kendi Gemini anahtarınızı girin."
            : "Merhaba! Kayıtlarınıza göre sorularınızı yanıtlayabilirim. Yanıtlar tahminidir, tıbbi öneri değildir.", Bilesen.Yesil);
    }

    internal async Task Gonder(string soru)
    {
        if (string.IsNullOrWhiteSpace(soru) || !Soru.Enabled) return;
        Mesgul(true);
        try
        {
            string yanit = await Uygulama.Asistan.Sor(Kullanici, _sohbet, soru, _iptal.Token);
            if (IsDisposed) return;
            Yaz("Siz", soru.Trim(), Bilesen.Mavi);
            Yaz("Asistan", yanit, Bilesen.Yesil);
            Soru.Text = "";
        }
        catch (OperationCanceledException) { return; }
        catch (Exception h) when (h is YapayZekaHatasi or ArgumentException)
        {
            if (!IsDisposed) Mesaj.Uyar(h.Message);
        }
        if (IsDisposed) return;
        Mesgul(false);
        Soru.Focus();
    }

    private void Mesgul(bool mesgul)
    {
        Soru.Enabled = !mesgul;
        foreach (var b in _butonlar) b.Enabled = !mesgul;
        _durum.Text = mesgul ? "Asistan yazıyor..." : "";
    }

    private void Yaz(string kim, string metin, Color renk)
    {
        if (Ekran.TextLength > 0) Ekran.AppendText("\n\n");
        Ekran.SelectionStart = Ekran.TextLength;
        Ekran.SelectionColor = renk;
        using var kalin = new Font(Ekran.Font, FontStyle.Bold);
        Ekran.SelectionFont = kalin;
        Ekran.AppendText(kim + "\n");
        Ekran.SelectionColor = Color.FromArgb(40, 40, 40);
        Ekran.SelectionFont = Ekran.Font;
        Ekran.AppendText(metin);
        Ekran.ScrollToCaret();
    }

    private void AnahtarAc()
    {
        using var f = new AnahtarForm(Uygulama.Anahtarlar);
        if (f.ShowDialog(FindForm()) == DialogResult.OK && _sohbet.Count == 0) KarsilamaYaz();
    }

    // Oturum kapanınca bekleyen istek iptal edilir.
    protected override void Dispose(bool disposing)
    {
        if (disposing) _iptal.Cancel();
        base.Dispose(disposing);
    }
}
