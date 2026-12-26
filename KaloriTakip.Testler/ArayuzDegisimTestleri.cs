using KaloriTakip.Cekirdek.Hesaplama;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;
using KaloriTakip.Cekirdek.Veri;

namespace KaloriTakip.Testler;

/// <summary>Kayıt yeri değişse de TakipServisi'nin değişmeden çalıştığını gösterir.</summary>
public class ArayuzDegisimTestleri
{
    /// <summary>Veritabanı yerine kayıtları bellekteki listede tutar.</summary>
    private class BellekKayitRepository : IKayitRepository
    {
        private readonly List<Kayit> _liste = [];

        public int Ekle(Kayit k) { _liste.Add(k); return k.Id = _liste.Count; }
        public void Guncelle(Kayit k) { Sil(k.Id); _liste.Add(k); }
        public void Sil(int id) => _liste.RemoveAll(k => k.Id == id);
        public Kayit? Getir(int id) => _liste.Find(k => k.Id == id);
        public List<Kayit> TumunuGetir() => [.. _liste];
        public List<Kayit> AraligiGetir(int kullaniciId, DateTime ilk, DateTime son) =>
            _liste.FindAll(k => k.KullaniciId == kullaniciId && k.Tarih >= ilk && k.Tarih <= son);
    }

    [Fact]
    public void Takip_servisi_veritabani_olmadan_da_calisir()
    {
        var kayitlar = new BellekKayitRepository();
        var takip = new TakipServisi(kayitlar, new MifflinStJeorHesaplayici());
        var k = new Kullanici { Id = 1, KullaniciAdi = "ali", AdSoyad = "Ali Işık" };
        kayitlar.Ekle(new OgunKaydi(new Besin { Ad = "Pilav", Kalori = 150 }, 200, OgunTuru.OgleYemegi) { KullaniciId = 1 });
        kayitlar.Ekle(new EgzersizKaydi { EgzersizAdi = "Koşu", Met = 10, KiloKg = 72, Dakika = 30, KullaniciId = 1 });

        var oz = takip.Gun(k, DateTime.Today);
        Assert.Equal((300d, 360d), (oz.Alinan, oz.Yakilan));
    }
}
