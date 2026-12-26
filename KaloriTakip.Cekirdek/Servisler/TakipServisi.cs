using KaloriTakip.Cekirdek.Hesaplama;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Veri;

namespace KaloriTakip.Cekirdek.Servisler;

/// <summary>Günlük özetleri ve rapor verilerini hazırlar.</summary>
public class TakipServisi(IKayitRepository kayitlar, IKaloriHesaplayici hesaplayici)
{
    public GunOzeti Gun(Kullanici k, DateTime tarih) => Aralik(k, tarih, tarih)[0];

    /// <summary>Kayıt olmayan günler de sıfır değerlerle listede yer alır. Hedef, güncel profile göre hesaplanır.</summary>
    public List<GunOzeti> Aralik(Kullanici k, DateTime ilk, DateTime son)
    {
        var gunler = kayitlar.AraligiGetir(k.Id, ilk, son).ToLookup(x => x.Tarih.Date);
        var sonuc = new List<GunOzeti>();
        for (var gun = ilk.Date; gun <= son.Date; gun = gun.AddDays(1))
            sonuc.Add(Ozetle(k, gun, gunler[gun].ToList()));
        return sonuc;
    }

    private GunOzeti Ozetle(Kullanici k, DateTime gun, List<Kayit> liste)
    {
        // Çok biçimlilik: listedeki nesnenin türünü sormadan KaloriEtkisi() çağrılır.
        double alinan = liste.Select(x => x.KaloriEtkisi()).Where(x => x > 0).Sum();
        double yakilan = 0 - liste.Select(x => x.KaloriEtkisi()).Where(x => x < 0).Sum();
        var ogunler = liste.OfType<OgunKaydi>().ToList();
        return new GunOzeti(gun, hesaplayici.GunlukHedef(k, gun), alinan, yakilan,
            ogunler.Sum(o => o.Protein), ogunler.Sum(o => o.Karbonhidrat), ogunler.Sum(o => o.Yag));
    }
}
