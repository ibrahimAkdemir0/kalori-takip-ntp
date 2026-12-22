namespace KaloriTakip.Cekirdek.Modeller;

/// <summary>Soyutlama örneği: öğün ve egzersiz kayıtlarının ortak atası.</summary>
public abstract class Kayit
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Today;

    public abstract string Tur { get; }
    public abstract string Aciklama { get; }
    public abstract string Miktar { get; }

    /// <summary>Çok biçimlilik: öğünde artı, egzersizde eksi değer döner.</summary>
    public abstract double KaloriEtkisi();
}
