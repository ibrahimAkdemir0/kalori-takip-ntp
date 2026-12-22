using KaloriTakip.Cekirdek.Modeller;

namespace KaloriTakip.Cekirdek.Hesaplama;

/// <summary>Arayüz örneği: başka bir formül eklemek için yeni bir sınıf yazmak yeterlidir.</summary>
public interface IKaloriHesaplayici
{
    double BazalMetabolizma(Kullanici kullanici, DateTime tarih);
    double GunlukIhtiyac(Kullanici kullanici, DateTime tarih);
    double GunlukHedef(Kullanici kullanici, DateTime tarih);
}
