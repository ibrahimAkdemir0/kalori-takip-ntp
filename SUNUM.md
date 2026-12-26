# Kalori Takip Otomasyonu

C# (.NET 10), Windows Forms, DevExpress (deneme sürümü) ve SQLite ile yapılmıştır.

## Ne yapar?

Kullanıcının boy, kilo, yaş, cinsiyet ve hareketliliğinden günlük kalori hedefini hesaplar.
Yenen yemekler ve yapılan egzersizler kaydedilir; kalan kalori, besin öğeleri ve kilo değişimi gösterilir.

## Çalıştırma

1. `KaloriTakip.sln` dosyasını Visual Studio ile açın.
2. Başlangıç projesi `KaloriTakip.Arayuz` olmalıdır. F5'e basın.
3. "Demo ile dene" düğmesi 14 günlük örnek veriyle açar.

Veritabanı `%LOCALAPPDATA%\KaloriTakip\kalori.db` dosyasıdır, ilk açılışta kendiliğinden oluşur.

## Rapor ve kurulum

- Proje raporu: [`Rapor/KaloriTakip-Rapor.pdf`](Rapor/KaloriTakip-Rapor.pdf) (Word hali aynı klasörde)
- Kurulum dosyası: [KaloriTakip-Setup.exe](https://github.com/ibrahimAkdemir0/kalori-takip-ntp/releases/latest)
- Kurulum dosyasını yeniden üretmek için: `powershell -ExecutionPolicy Bypass -File Kurulum\setup-olustur.ps1`

## Projeler

| Proje | Görevi |
|---|---|
| `KaloriTakip.Arayuz` | Formlar ve sayfalar |
| `KaloriTakip.Cekirdek` | Sınıflar, hesaplama, veritabanı |
| `KaloriTakip.Testler` | Hesaplama ve veritabanı testleri |
| `KaloriTakip.ArayuzTestleri` | Ekran testleri |

## NTP konuları

| Konu | Nerede? | Nasıl? |
|---|---|---|
| Kapsülleme | `Kullanici.cs` | `_kiloKg` private; `KiloKg` 30-300 dışını kabul etmez |
| Soyutlama | `Kayit.cs` | `abstract class`, doğrudan nesnesi oluşturulamaz |
| Kalıtım | `OgunKaydi.cs`, `EgzersizKaydi.cs` | İkisi de `Kayit` sınıfından türer |
| Çok biçimlilik | `KaloriEtkisi()` | Öğünde artı, egzersizde eksi değer döner |
| Arayüz | `IKaloriHesaplayici.cs`, `IRepository.cs` | Servisler ve formlar arayüzleri kullanır; somut sınıflar yalnızca `Uygulama.cs` içinde seçilir |
| Generic | `IRepository<T>` | Aynı arayüz besin, kullanıcı ve kayıt için kullanılır |

```mermaid
classDiagram
    class Kayit { <<abstract>> +Tarih +KaloriEtkisi()* }
    class IRepository~T~ { <<interface>> +Ekle() +Guncelle() +Sil() +Getir() }
    class IKullaniciRepository { <<interface>> +AdIleGetir() }
    class IKayitRepository { <<interface>> +AraligiGetir() }
    class IKiloRepository { <<interface>> +Kaydet() +Getir() }
    class IKaloriHesaplayici { <<interface>> +GunlukHedef() }
    class SayfaBase { <<abstract>> +Yenile()* }
    Kayit <|-- OgunKaydi
    Kayit <|-- EgzersizKaydi
    IRepository <|.. BesinRepository
    IRepository <|-- IKullaniciRepository
    IKullaniciRepository <|.. KullaniciRepository
    IRepository <|-- IKayitRepository
    IKayitRepository <|.. KayitRepository
    IKiloRepository <|.. KiloRepository
    IKaloriHesaplayici <|.. MifflinStJeorHesaplayici
    SayfaBase <|-- AnaSayfa
    SayfaBase <|-- GunlukSayfasi
    SayfaBase <|-- BesinSayfasi
    SayfaBase <|-- RaporSayfasi
    SayfaBase <|-- ProfilSayfasi
    TakipServisi --> IKaloriHesaplayici
    TakipServisi --> IKayitRepository
    KimlikServisi --> IKullaniciRepository
    KimlikServisi --> IKiloRepository
```

## Hesaplama

- Bazal metabolizma (Mifflin-St Jeor): `10 x kilo + 6,25 x boy - 5 x yaş`, erkekte `+5`, kadında `-161`
- Günlük ihtiyaç: bazal metabolizma x hareket katsayısı (1,2 - 1,9)
- Hedef: kilo vermek için 500 eksik, almak için 300 fazla. Alt sınır erkekte 1500, kadında 1200 kcal
- Egzersiz: `MET x kilo x saat`

Değerler tahminidir, tıbbi öneri değildir.

## Sunum akışı (yaklaşık 5 dakika)

1. "Demo ile dene" ile girin, ana sayfadaki kartları gösterin.
2. Günlük kayıt: yemek ve egzersiz ekleyin, toplamın değişimini gösterin.
3. Besinler: yeni besin ekleyin, arama yapın.
4. Rapor: 7 ve 30 günlük grafikleri açın, "PDF kaydet" ile çıktı alın.
5. Profil: hedefi değiştirin, günlük kalorinin değiştiğini gösterin.
6. Kodda `Kayit`, `OgunKaydi` ve `EgzersizKaydi` sınıflarını açıp kalıtımı anlatın.

## Olası sorular

- **Neden `Kayit` abstract?** Tek başına "kayıt" yoktur; ya öğündür ya egzersiz. Alt sınıflar `KaloriEtkisi()` yazmak zorundadır.
- **Arayüz ile abstract sınıfın farkı?** Abstract sınıf ortak alan ve kod taşır (`Id`, `Tarih`). Arayüz burada yalnızca yapılacak işleri tanımlar.
- **Çok biçimlilik nerede çalışıyor?** `TakipServisi.Ozetle` içinde listedeki her kayda türü sorulmadan `KaloriEtkisi()` çağrılır.
- **Şifre nasıl saklanıyor?** Şifre değil, rastgele tuzla üretilen PBKDF2 özeti saklanır.
- **SQL enjeksiyonu?** Kullanıcı girdisi sorguya eklenmez, `@parametre` ile gönderilir.
- **Besin silinirse geçmiş bozulur mu?** Hayır, değerler öğün kaydına kopyalanır.
