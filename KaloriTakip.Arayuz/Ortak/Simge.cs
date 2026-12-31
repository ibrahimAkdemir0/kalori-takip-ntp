namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Windows'un simge yazı tipinden küçük resimler üretir; ayrı resim dosyası gerekmez.</summary>
public static class Simge
{
    public const string Ev = "\uE80F", Takvim = "\uE787", Liste = "\uE8FD", Grafik = "\uE9D2", Kisi = "\uE77B", Sohbet = "\uE8BD",
        Cikis = "\uF3B1", Ekle = "\uE710", Sil = "\uE74D", Duzenle = "\uE70F", Kaydet = "\uE74E", Anahtar = "\uE8D7", Gonder = "\uE724";

    public static Bitmap Ciz(string simge, Color renk, int boyut = 18)
    {
        var b = new Bitmap(boyut, boyut);
        using var g = Graphics.FromImage(b);
        using var yazi = new Font("Segoe MDL2 Assets", boyut * 0.86f, GraphicsUnit.Pixel);
        using var firca = new SolidBrush(renk);
        using var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.DrawString(simge, yazi, firca, new RectangleF(0, 0, boyut, boyut), bicim);
        return b;
    }
}
