namespace KaloriTakip.Cekirdek.Modeller;

/// <summary>Hazır egzersiz listesi. MET değerleri yaklaşıktır.</summary>
public record Egzersiz(string Ad, double Met)
{
    public static IReadOnlyList<Egzersiz> Liste { get; } =
    [
        new("Yürüyüş", 3.5), new("Koşu", 9.8), new("Bisiklet", 7.5), new("Yüzme", 6.0),
        new("Ağırlık antrenmanı", 5.0), new("Futbol", 7.0), new("Basketbol", 6.5),
        new("Yoga", 2.5), new("İp atlama", 11.0), new("Dans", 5.0)
    ];

    public override string ToString() => Ad;
}
