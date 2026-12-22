using Microsoft.Data.Sqlite;

namespace KaloriTakip.Cekirdek.Veri;

/// <summary>SQLite bağlantısını açar, tabloları ve örnek besinleri oluşturur.</summary>
public class Veritabani
{
    private readonly string _baglantiMetni;

    public Veritabani(string dosyaYolu)
    {
        string? klasor = Path.GetDirectoryName(Path.GetFullPath(dosyaYolu));
        if (klasor != null) Directory.CreateDirectory(klasor);
        _baglantiMetni = new SqliteConnectionStringBuilder { DataSource = dosyaYolu, Pooling = false, ForeignKeys = true }.ToString();
        TablolariOlustur();
    }

    // Parametreler her zaman @ad ile gönderilir; bu, SQL enjeksiyonunu önler.
    public int Calistir(string sql, params (string Ad, object? Deger)[] parametreler)
    {
        using var baglanti = Ac();
        using var komut = Hazirla(baglanti, sql, parametreler);
        return komut.ExecuteNonQuery();
    }

    public int EkleVeIdAl(string sql, params (string Ad, object? Deger)[] parametreler)
    {
        using var baglanti = Ac();
        using var komut = Hazirla(baglanti, sql + "; SELECT last_insert_rowid();", parametreler);
        return Convert.ToInt32(komut.ExecuteScalar());
    }

    public List<T> Sorgula<T>(string sql, Func<SqliteDataReader, T> donustur, params (string Ad, object? Deger)[] parametreler)
    {
        using var baglanti = Ac();
        using var komut = Hazirla(baglanti, sql, parametreler);
        using var okuyucu = komut.ExecuteReader();
        var liste = new List<T>();
        while (okuyucu.Read()) liste.Add(donustur(okuyucu));
        return liste;
    }

    private SqliteConnection Ac()
    {
        var baglanti = new SqliteConnection(_baglantiMetni);
        baglanti.Open();
        return baglanti;
    }

    private static SqliteCommand Hazirla(SqliteConnection baglanti, string sql, (string Ad, object? Deger)[] parametreler)
    {
        var komut = baglanti.CreateCommand();
        komut.CommandText = sql;
        foreach (var (ad, deger) in parametreler) komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
        return komut;
    }

    private void TablolariOlustur()
    {
        Calistir("""
            CREATE TABLE IF NOT EXISTS Kullanicilar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciAdi TEXT NOT NULL UNIQUE,
                SifreOzeti TEXT NOT NULL, SifreTuzu TEXT NOT NULL,
                AdSoyad TEXT NOT NULL, Cinsiyet INTEGER NOT NULL, DogumTarihi TEXT NOT NULL,
                BoyCm REAL NOT NULL, KiloKg REAL NOT NULL, Hareket INTEGER NOT NULL, Hedef INTEGER NOT NULL);
            CREATE TABLE IF NOT EXISTS Besinler (
                Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT NOT NULL UNIQUE,
                Kalori REAL NOT NULL, Protein REAL NOT NULL, Karbonhidrat REAL NOT NULL, Yag REAL NOT NULL);
            CREATE TABLE IF NOT EXISTS Kayitlar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciId INTEGER NOT NULL REFERENCES Kullanicilar(Id) ON DELETE CASCADE,
                Tarih TEXT NOT NULL, KayitTuru TEXT NOT NULL, Ad TEXT NOT NULL,
                Ogun INTEGER, Gram REAL, Kalori100 REAL, Protein100 REAL, Karbonhidrat100 REAL, Yag100 REAL,
                Met REAL, KiloKg REAL, Dakika REAL);
            CREATE INDEX IF NOT EXISTS IX_Kayitlar ON Kayitlar (KullaniciId, Tarih);
            CREATE TABLE IF NOT EXISTS KiloOlcumleri (
                KullaniciId INTEGER NOT NULL REFERENCES Kullanicilar(Id) ON DELETE CASCADE,
                Tarih TEXT NOT NULL, KiloKg REAL NOT NULL, PRIMARY KEY (KullaniciId, Tarih));
            """);
        // user_version, örnek besinlerin yalnızca ilk açılışta eklenmesini sağlar.
        if (Sorgula("PRAGMA user_version", o => o.GetInt32(0))[0] == 0)
        {
            Calistir("BEGIN; INSERT OR IGNORE INTO Besinler (Ad, Kalori, Protein, Karbonhidrat, Yag) VALUES " + OrnekBesinler.Degerler
                     + "; PRAGMA user_version = 1; COMMIT;");
        }
    }
}
