namespace KaloriTakip.Cekirdek.YapayZeka;

public record SohbetMesaji(bool Kullanicidan, string Metin);

/// <summary>Arayüz örneği: başka bir yapay zeka servisi eklemek için yeni bir sınıf yazmak yeterlidir.</summary>
public interface IYapayZeka
{
    Task<string> YanitAl(string talimat, IReadOnlyList<SohbetMesaji> sohbet, CancellationToken iptal = default);
}

/// <summary>API anahtarının saklandığı yer. Anahtar kaynak koda ve veritabanına yazılmaz.</summary>
public interface IAnahtarDeposu
{
    string? Oku();
    void Kaydet(string anahtar);
    void Sil();
}

/// <summary>Mesajı doğrudan kullanıcıya gösterilebilen yapay zeka hatası.</summary>
public class YapayZekaHatasi(string mesaj, Exception? neden = null) : Exception(mesaj, neden);
