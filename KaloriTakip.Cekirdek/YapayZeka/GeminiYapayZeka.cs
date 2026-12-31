using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace KaloriTakip.Cekirdek.YapayZeka;

/// <summary>Google Gemini API'sine bağlanır.</summary>
public class GeminiYapayZeka(IAnahtarDeposu anahtarlar, HttpClient http) : IYapayZeka
{
    // "latest" adı her zaman güncel Flash modelini gösterir.
    private const string Adres = "https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent";

    public async Task<string> YanitAl(string talimat, IReadOnlyList<SohbetMesaji> sohbet, CancellationToken iptal = default)
    {
        string anahtar = anahtarlar.Oku() ?? throw new YapayZekaHatasi("Önce \"API anahtarı\" düğmesinden Gemini anahtarınızı girin.");
        using var istek = new HttpRequestMessage(HttpMethod.Post, Adres);
        istek.Headers.TryAddWithoutValidation("x-goog-api-key", anahtar);
        istek.Content = JsonContent.Create(new
        {
            systemInstruction = new { parts = new[] { new { text = talimat } } },
            contents = sohbet.Select(m => new { role = m.Kullanicidan ? "user" : "model", parts = new[] { new { text = m.Metin } } })
        });

        try
        {
            using var yanit = await http.SendAsync(istek, iptal).ConfigureAwait(false);
            string govde = await yanit.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);
            if (!yanit.IsSuccessStatusCode) throw new YapayZekaHatasi(HataMetni(yanit.StatusCode, govde));
            return MetniAl(govde);
        }
        catch (HttpRequestException h) { throw new YapayZekaHatasi("Yapay zekaya ulaşılamadı. İnternet bağlantınızı kontrol edin.", h); }
        catch (JsonException h) { throw new YapayZekaHatasi("Yapay zekadan beklenmeyen bir yanıt geldi.", h); }
        catch (OperationCanceledException h) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaHatasi("Yapay zeka zamanında yanıt vermedi. Tekrar deneyin.", h);
        }
    }

    private static string HataMetni(HttpStatusCode kod, string govde) => kod switch
    {
        _ when govde.Contains("API_KEY_INVALID") => "API anahtarı geçersiz. \"API anahtarı\" düğmesinden düzeltin.",
        HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => "Bu API anahtarının Gemini kullanma izni yok.",
        HttpStatusCode.TooManyRequests => "Gemini kullanım kotası doldu. Biraz sonra tekrar deneyin.",
        >= HttpStatusCode.InternalServerError => "Gemini şu anda yanıt veremiyor. Biraz sonra tekrar deneyin.",
        _ => $"Gemini isteği kabul etmedi (hata {(int)kod})."
    };

    private static string MetniAl(string govde)
    {
        using var belge = JsonDocument.Parse(govde);
        if (belge.RootElement.TryGetProperty("candidates", out var adaylar) && adaylar.GetArrayLength() > 0
            && adaylar[0].TryGetProperty("content", out var icerik) && icerik.TryGetProperty("parts", out var parcalar))
        {
            // "thought" parçaları modelin ara düşünceleridir, kullanıcıya gösterilmez.
            string metin = string.Concat(parcalar.EnumerateArray()
                .Where(p => p.TryGetProperty("text", out _) && !(p.TryGetProperty("thought", out var d) && d.ValueKind == JsonValueKind.True))
                .Select(p => p.GetProperty("text").GetString())).Trim();
            if (metin.Length > 0) return metin;
        }
        throw new YapayZekaHatasi("Yapay zeka bu soruya yanıt vermedi. Soruyu farklı yazmayı deneyin.");
    }
}
