using KaloriTakip.Cekirdek.YapayZeka;

namespace KaloriTakip.ArayuzTestleri;

/// <summary>Anahtarı dosya yerine bellekte tutar.</summary>
internal class BellekAnahtarDeposu : IAnahtarDeposu
{
    private string? _anahtar;
    public string? Oku() => _anahtar;
    public void Kaydet(string anahtar) => _anahtar = anahtar;
    public void Sil() => _anahtar = null;
}
