using KaloriTakip.Cekirdek.Modeller;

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

/// <summary>Ortak işlemlere ek olarak kullanıcı adına göre arama.</summary>
public interface IKullaniciRepository : IRepository<Kullanici>
{
    Kullanici? AdIleGetir(string kullaniciAdi);
}

/// <summary>Ortak işlemlere ek olarak bir kullanıcının tarih aralığındaki kayıtları.</summary>
public interface IKayitRepository : IRepository<Kayit>
{
    List<Kayit> AraligiGetir(int kullaniciId, DateTime ilk, DateTime son);
}

/// <summary>Kilo ölçümleri Id ile değil gün ile tutulduğu için IRepository'den türemez.</summary>
public interface IKiloRepository
{
    void Kaydet(int kullaniciId, KiloOlcumu olcum);
    List<KiloOlcumu> Getir(int kullaniciId, DateTime ilk, DateTime son);
}
