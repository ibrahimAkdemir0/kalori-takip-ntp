using KaloriTakip.Cekirdek.Modeller;

namespace KaloriTakip.Cekirdek.Veri;

public class KiloRepository(Veritabani vt) : IKiloRepository
{
    /// <summary>Aynı güne ikinci kez girilen kilo öncekinin yerine geçer.</summary>
    public void Kaydet(int kullaniciId, KiloOlcumu olcum) => vt.Calistir(
        "INSERT OR REPLACE INTO KiloOlcumleri (KullaniciId, Tarih, KiloKg) VALUES (@kul, @tarih, @kilo)",
        ("@kul", kullaniciId), ("@tarih", TarihMetni.Yaz(olcum.Tarih)), ("@kilo", olcum.KiloKg));

    public List<KiloOlcumu> Getir(int kullaniciId, DateTime ilk, DateTime son) => vt.Sorgula(
        "SELECT Tarih, KiloKg FROM KiloOlcumleri WHERE KullaniciId=@kul AND Tarih BETWEEN @ilk AND @son ORDER BY Tarih",
        o => new KiloOlcumu(TarihMetni.Oku(o.GetString(0)), o.GetDouble(1)),
        ("@kul", kullaniciId), ("@ilk", TarihMetni.Yaz(ilk)), ("@son", TarihMetni.Yaz(son)));
}
