using KaloriTakip.Cekirdek.Modeller;
using Microsoft.Data.Sqlite;

namespace KaloriTakip.Cekirdek.Veri;

/// <summary>Öğün ve egzersizleri tek listede (List&lt;Kayit&gt;) yönetir.</summary>
public class KayitRepository(Veritabani vt) : IRepository<Kayit>
{
    private const string Secim = """
        SELECT Id, KullaniciId, Tarih, KayitTuru, Ad, Ogun, Gram, Kalori100, Protein100, Karbonhidrat100, Yag100, Met, KiloKg, Dakika
        FROM Kayitlar
        """;

    public int Ekle(Kayit k) => k.Id = vt.EkleVeIdAl("""
        INSERT INTO Kayitlar (KullaniciId, Tarih, KayitTuru, Ad, Ogun, Gram, Kalori100, Protein100, Karbonhidrat100, Yag100, Met, KiloKg, Dakika)
        VALUES (@kul, @tarih, @tur, @ad, @ogun, @gram, @kal, @pro, @kar, @yag, @met, @kilo, @dk)
        """, Parametreler(k));

    public void Guncelle(Kayit k) => vt.Calistir("""
        UPDATE Kayitlar SET KullaniciId=@kul, Tarih=@tarih, KayitTuru=@tur, Ad=@ad, Ogun=@ogun, Gram=@gram, Kalori100=@kal,
            Protein100=@pro, Karbonhidrat100=@kar, Yag100=@yag, Met=@met, KiloKg=@kilo, Dakika=@dk WHERE Id=@id
        """, Parametreler(k));

    public void Sil(int id) => vt.Calistir("DELETE FROM Kayitlar WHERE Id=@id", ("@id", id));

    public Kayit? Getir(int id) => vt.Sorgula(Secim + " WHERE Id=@id", Oku, ("@id", id)).FirstOrDefault();

    public List<Kayit> TumunuGetir() => vt.Sorgula(Secim + " ORDER BY Tarih, Id", Oku);

    public List<Kayit> AraligiGetir(int kullaniciId, DateTime ilk, DateTime son) =>
        vt.Sorgula(Secim + " WHERE KullaniciId=@kul AND Tarih BETWEEN @ilk AND @son ORDER BY Tarih, Id", Oku,
            ("@kul", kullaniciId), ("@ilk", TarihMetni.Yaz(ilk)), ("@son", TarihMetni.Yaz(son)));

    private static (string, object?)[] Parametreler(Kayit k)
    {
        var o = k as OgunKaydi;
        var e = k as EgzersizKaydi;
        return
        [
            ("@id", k.Id), ("@kul", k.KullaniciId), ("@tarih", TarihMetni.Yaz(k.Tarih)),
            ("@tur", o != null ? "Ogun" : "Egzersiz"), ("@ad", k.Aciklama),
            ("@ogun", o == null ? null : (int)o.Ogun), ("@gram", o?.Gram), ("@kal", o?.Kalori100), ("@pro", o?.Protein100),
            ("@kar", o?.Karbonhidrat100), ("@yag", o?.Yag100), ("@met", e?.Met), ("@kilo", e?.KiloKg), ("@dk", e?.Dakika)
        ];
    }

    private static Kayit Oku(SqliteDataReader o)
    {
        Kayit k = o.GetString(3) == "Ogun"
            ? new OgunKaydi
            {
                BesinAdi = o.GetString(4), Ogun = (OgunTuru)o.GetInt32(5), Gram = o.GetDouble(6), Kalori100 = o.GetDouble(7),
                Protein100 = o.GetDouble(8), Karbonhidrat100 = o.GetDouble(9), Yag100 = o.GetDouble(10)
            }
            : new EgzersizKaydi { EgzersizAdi = o.GetString(4), Met = o.GetDouble(11), KiloKg = o.GetDouble(12), Dakika = o.GetDouble(13) };
        k.Id = o.GetInt32(0);
        k.KullaniciId = o.GetInt32(1);
        k.Tarih = TarihMetni.Oku(o.GetString(2));
        return k;
    }
}
