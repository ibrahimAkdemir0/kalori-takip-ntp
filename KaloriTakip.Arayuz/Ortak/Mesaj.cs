using DevExpress.XtraEditors;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Mesaj kutuları. Testlerde kutu açılmasın diye davranış değiştirilebilir.</summary>
public static class Mesaj
{
    public static Action<string> Uyar { get; set; } =
        m => XtraMessageBox.Show(m, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static Func<string, bool> Sor { get; set; } =
        m => XtraMessageBox.Show(m, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>İşlemi dener; sınıfların fırlattığı doğrulama hatalarını kullanıcıya gösterir.</summary>
    public static bool Dene(Action islem)
    {
        try { islem(); return true; }
        catch (Exception h) when (h is ArgumentException or InvalidOperationException)
        {
            Uyar(h.Message);
            return false;
        }
    }
}
