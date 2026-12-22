using KaloriTakip.Cekirdek.Modeller;
using Microsoft.Data.Sqlite;

namespace KaloriTakip.Cekirdek.Veri;

public class BesinRepository(Veritabani vt) : IRepository<Besin>
{
    private static readonly System.Globalization.CultureInfo Turkce = new("tr-TR");

    public int Ekle(Besin b)
    {
        AyniAdKontrol(b);
        return b.Id = vt.EkleVeIdAl(
            "INSERT INTO Besinler (Ad, Kalori, Protein, Karbonhidrat, Yag) VALUES (@ad, @kal, @pro, @kar, @yag)", Parametreler(b));
    }

    public void Guncelle(Besin b)
    {
        AyniAdKontrol(b);
        vt.Calistir("UPDATE Besinler SET Ad=@ad, Kalori=@kal, Protein=@pro, Karbonhidrat=@kar, Yag=@yag WHERE Id=@id", Parametreler(b));
    }

    public void Sil(int id) => vt.Calistir("DELETE FROM Besinler WHERE Id=@id", ("@id", id));

    public Besin? Getir(int id) => vt.Sorgula("SELECT * FROM Besinler WHERE Id=@id", Oku, ("@id", id)).FirstOrDefault();

    public List<Besin> TumunuGetir() =>
        vt.Sorgula("SELECT * FROM Besinler", Oku).OrderBy(b => b.Ad, StringComparer.Create(Turkce, true)).ToList();

    // SQLite Türkçe büyük/küçük harfleri (İ-i, I-ı) eşleştiremediği için kontrol C# tarafında yapılır.
    private void AyniAdKontrol(Besin b)
    {
        if (TumunuGetir().Any(x => x.Id != b.Id && string.Compare(x.Ad, b.Ad, true, Turkce) == 0))
            throw new InvalidOperationException($"\"{b.Ad}\" adında bir besin zaten var.");
    }

    private static (string, object?)[] Parametreler(Besin b) =>
        [("@id", b.Id), ("@ad", b.Ad), ("@kal", b.Kalori), ("@pro", b.Protein), ("@kar", b.Karbonhidrat), ("@yag", b.Yag)];

    private static Besin Oku(SqliteDataReader o) => new()
    {
        Id = o.GetInt32(0), Ad = o.GetString(1), Kalori = o.GetDouble(2),
        Protein = o.GetDouble(3), Karbonhidrat = o.GetDouble(4), Yag = o.GetDouble(5)
    };
}
