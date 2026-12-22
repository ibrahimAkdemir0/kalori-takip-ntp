namespace KaloriTakip.Cekirdek.Veri;

/// <summary>Arayüz ve generic örneği: tüm tabloların ortak işlemleri.</summary>
public interface IRepository<T>
{
    int Ekle(T nesne);
    void Guncelle(T nesne);
    void Sil(int id);
    T? Getir(int id);
    List<T> TumunuGetir();
}
