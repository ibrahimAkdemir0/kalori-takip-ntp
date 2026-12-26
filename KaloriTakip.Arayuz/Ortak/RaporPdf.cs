using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>Rapor sayfasındaki özeti, günlük tabloyu ve grafikleri PDF dosyasına yazar.</summary>
public static class RaporPdf
{
    private const int Genislik = 660;
    private static readonly string[] Basliklar = ["Tarih", "Hedef", "Alınan", "Yakılan", "Net", "Kalan"];

    public static void Kaydet(string yol, Kullanici kullanici, List<GunOzeti> gunler, string ozet, params ChartControl[] grafikler)
    {
        using var sistem = new PrintingSystem();
        using var belge = new CompositeLink(sistem) { PaperKind = DXPaperKind.A4 };
        belge.Margins = new System.Drawing.Printing.Margins(70, 70, 60, 60);

        var ust = new Link();
        ust.CreateDetailArea += (_, e) => BaslikCiz(e.Graph, kullanici, gunler, ozet);
        belge.Links.Add(ust);

        foreach (var grafik in grafikler)
        {
            grafik.OptionsPrint.SizeMode = DevExpress.XtraCharts.Printing.PrintSizeMode.Zoom;
            belge.Links.Add(new PrintableComponentLink { Component = grafik });
        }

        var tablo = new Link();
        tablo.CreateDetailArea += (_, e) => TabloCiz(e.Graph, gunler.Where(g => g.Alinan > 0 || g.Yakilan > 0).ToList());
        belge.Links.Add(tablo);

        belge.CreateDocument();
        belge.ExportToPdf(yol);
    }

    private static void BaslikCiz(BrickGraphics g, Kullanici k, List<GunOzeti> gunler, string ozet)
    {
        Yaz(g, "Kalori Takip Raporu", 0, 0, Genislik, 34, 18, FontStyle.Bold, DXStringAlignment.Near);
        Yaz(g, $"{k.AdSoyad}   |   {gunler[0].Tarih:d MMMM yyyy} - {gunler[^1].Tarih:d MMMM yyyy}", 0, 38, Genislik, 22, 10);
        Yaz(g, ozet, 0, 60, Genislik, 22, 10);
        Yaz(g, "Değerler tahminidir, tıbbi öneri değildir.", 0, 82, Genislik, 30, 9, FontStyle.Italic);
    }

    private static void TabloCiz(BrickGraphics g, List<GunOzeti> gunler)
    {
        const int satir = 22;
        Yaz(g, "Kayıt girilen günler (kcal)", 0, 10, Genislik, 28, 12, FontStyle.Bold);
        SatirCiz(g, 40, Basliklar, FontStyle.Bold, Color.FromArgb(232, 245, 233));
        for (int i = 0; i < gunler.Count; i++)
        {
            var o = gunler[i];
            SatirCiz(g, 40 + (i + 1) * satir,
                [$"{o.Tarih:d MMM yyyy}", $"{o.Hedef:N0}", $"{o.Alinan:N0}", $"{o.Yakilan:N0}", $"{o.Net:N0}", $"{o.Kalan:N0}"],
                FontStyle.Regular, Color.White);
        }

        static void SatirCiz(BrickGraphics g, int y, string[] hucreler, FontStyle stil, Color zemin)
        {
            int en = Genislik / hucreler.Length;
            for (int s = 0; s < hucreler.Length; s++)
                Yaz(g, hucreler[s], s * en, y, en, satir, 9, stil, s == 0 ? DXStringAlignment.Near : DXStringAlignment.Far, BorderSide.All, zemin);
        }
    }

    private static void Yaz(BrickGraphics g, string metin, int x, int y, int en, int boy, float punto, FontStyle stil = FontStyle.Regular,
        DXStringAlignment hiza = DXStringAlignment.Near, BorderSide kenar = BorderSide.None, Color? zemin = null)
    {
        g.Font = new Font("Segoe UI", punto, stil);
        g.BackColor = zemin ?? Color.Transparent;
        g.BorderColor = Color.Silver;
        g.StringFormat = new BrickStringFormat(hiza, DXStringAlignment.Center);
        g.DrawString(metin, Color.Black, new RectangleF(x, y, en, boy), kenar);
    }
}
