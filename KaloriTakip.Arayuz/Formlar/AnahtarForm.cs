using System.Diagnostics;
using DevExpress.XtraEditors;
using KaloriTakip.Arayuz.Ortak;
using KaloriTakip.Cekirdek.YapayZeka;

namespace KaloriTakip.Arayuz.Formlar;

/// <summary>Gemini API anahtarını kaydeder veya siler.</summary>
public class AnahtarForm : XtraForm
{
    private readonly IAnahtarDeposu _depo;
    internal readonly TextEdit Anahtar = new() { Dock = DockStyle.Fill };

    public AnahtarForm(IAnahtarDeposu depo)
    {
        _depo = depo;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Gemini API anahtarı";
        ClientSize = new Size(520, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Anahtar.Properties.UseSystemPasswordChar = true;
        Anahtar.Properties.NullValuePrompt = depo.Oku() == null ? "Anahtarı yapıştırın" : "Kayıtlı anahtar var, değiştirmek için yapıştırın";

        var kaydet = Bilesen.Buton("Kaydet", Kaydet, true);
        AcceptButton = kaydet;
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(16) };
        duzen.Controls.Add(Bilesen.Etiket("Anahtarı Google AI Studio'dan alın. Bu bilgisayarda şifrelenerek saklanır."));
        duzen.Controls.Add(Bilesen.FormDuzeni(("Anahtar", Anahtar)));
        duzen.Controls.Add(Bilesen.ButonSatiri(kaydet, Bilesen.Buton("Anahtar al", SayfayiAc), Bilesen.Buton("Anahtarı sil", Sil)));
        Controls.Add(duzen);
    }

    internal void Kaydet()
    {
        string a = Anahtar.Text.Trim();
        if (a.Length < 20 || a.Any(c => char.IsWhiteSpace(c) || c > 126)) { Mesaj.Uyar("Geçerli bir API anahtarı yapıştırın."); return; }
        _depo.Kaydet(a);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void Sil()
    {
        if (!Mesaj.Sor("Kayıtlı anahtar silinsin mi?")) return;
        _depo.Sil();
        DialogResult = DialogResult.OK;
        Close();
    }

    private static void SayfayiAc() =>
        Process.Start(new ProcessStartInfo("https://aistudio.google.com/apikey") { UseShellExecute = true });
}
