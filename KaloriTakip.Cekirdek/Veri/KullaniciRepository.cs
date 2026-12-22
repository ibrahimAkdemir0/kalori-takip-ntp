using KaloriTakip.Cekirdek.Modeller;
using Microsoft.Data.Sqlite;

namespace KaloriTakip.Cekirdek.Veri;

public class KullaniciRepository(Veritabani vt) : IRepository<Kullanici>
{
    private const string Sutunlar =
        "Id, KullaniciAdi, SifreOzeti, SifreTuzu, AdSoyad, Cinsiyet, DogumTarihi, BoyCm, KiloKg, Hareket, Hedef";

    public int Ekle(Kullanici k) => k.Id = vt.EkleVeIdAl("""
        INSERT INTO Kullanicilar (KullaniciAdi, SifreOzeti, SifreTuzu, AdSoyad, Cinsiyet, DogumTarihi, BoyCm, KiloKg, Hareket, Hedef)
        VALUES (@kad, @ozet, @tuz, @ad, @cin, @dog, @boy, @kilo, @har, @hed)
        """, Parametreler(k));

    public void Guncelle(Kullanici k) => vt.Calistir("""
        UPDATE Kullanicilar SET KullaniciAdi=@kad, SifreOzeti=@ozet, SifreTuzu=@tuz, AdSoyad=@ad, Cinsiyet=@cin,
            DogumTarihi=@dog, BoyCm=@boy, KiloKg=@kilo, Hareket=@har, Hedef=@hed WHERE Id=@id
        """, Parametreler(k));

    public void Sil(int id) => vt.Calistir("DELETE FROM Kullanicilar WHERE Id=@id", ("@id", id));

    public Kullanici? Getir(int id) =>
        vt.Sorgula($"SELECT {Sutunlar} FROM Kullanicilar WHERE Id=@id", Oku, ("@id", id)).FirstOrDefault();

    public Kullanici? AdIleGetir(string kullaniciAdi) =>
        vt.Sorgula($"SELECT {Sutunlar} FROM Kullanicilar WHERE KullaniciAdi=@kad", Oku, ("@kad", kullaniciAdi)).FirstOrDefault();

    public List<Kullanici> TumunuGetir() => vt.Sorgula($"SELECT {Sutunlar} FROM Kullanicilar ORDER BY KullaniciAdi", Oku);

    private static (string, object?)[] Parametreler(Kullanici k) =>
    [
        ("@id", k.Id), ("@kad", k.KullaniciAdi), ("@ozet", k.SifreOzeti), ("@tuz", k.SifreTuzu), ("@ad", k.AdSoyad),
        ("@cin", (int)k.Cinsiyet), ("@dog", TarihMetni.Yaz(k.DogumTarihi)), ("@boy", k.BoyCm), ("@kilo", k.KiloKg),
        ("@har", (int)k.Hareket), ("@hed", (int)k.Hedef)
    ];

    private static Kullanici Oku(SqliteDataReader o) => new()
    {
        Id = o.GetInt32(0), KullaniciAdi = o.GetString(1), SifreOzeti = o.GetString(2), SifreTuzu = o.GetString(3),
        AdSoyad = o.GetString(4), Cinsiyet = (Cinsiyet)o.GetInt32(5), DogumTarihi = TarihMetni.Oku(o.GetString(6)),
        BoyCm = o.GetDouble(7), KiloKg = o.GetDouble(8), Hareket = (HareketSeviyesi)o.GetInt32(9), Hedef = (Hedef)o.GetInt32(10)
    };
}
