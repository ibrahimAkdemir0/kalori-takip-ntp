namespace KaloriTakip.Cekirdek.Modeller;

/// <summary>Enum değerlerinin ekranda görünen Türkçe karşılıkları.</summary>
public static class Metinler
{
    public static string Yaz(Enum deger) => deger switch
    {
        Cinsiyet.Kadin => "Kadın",
        HareketSeviyesi.AzHareketli => "Az hareketli (haftada 1-3 gün spor)",
        HareketSeviyesi.OrtaHareketli => "Orta hareketli (haftada 3-5 gün spor)",
        HareketSeviyesi.CokHareketli => "Çok hareketli (haftada 6-7 gün spor)",
        HareketSeviyesi.AsiriHareketli => "Aşırı hareketli (ağır fiziksel iş)",
        Hedef.KiloVer => "Kilo vermek",
        Hedef.KiloyuKoru => "Kilomu korumak",
        Hedef.KiloAl => "Kilo almak",
        OgunTuru.Kahvalti => "Kahvaltı",
        OgunTuru.OgleYemegi => "Öğle yemeği",
        OgunTuru.AksamYemegi => "Akşam yemeği",
        OgunTuru.AraOgun => "Ara öğün",
        _ => deger.ToString()
    };
}
