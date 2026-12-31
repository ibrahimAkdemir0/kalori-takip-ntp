using System.Net;
using System.Text.Json;
using KaloriTakip.Cekirdek.Modeller;
using KaloriTakip.Cekirdek.Servisler;
using KaloriTakip.Cekirdek.YapayZeka;

namespace KaloriTakip.Testler;

public class YapayZekaTestleri
{
    /// <summary>İnternete çıkmadan hazır yanıt döner ve gönderilen isteği saklar.</summary>
    private class SahteSunucu(HttpStatusCode kod, string govde) : HttpMessageHandler
    {
        public string Istek = "", Anahtar = "", Adres = "";
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken iptal)
        {
            Istek = await r.Content!.ReadAsStringAsync(iptal);
            Anahtar = r.Headers.GetValues("x-goog-api-key").Single();
            Adres = r.RequestUri!.ToString();
            return new HttpResponseMessage(kod) { Content = new StringContent(govde) };
        }
    }

    private class KayitciYapayZeka : IYapayZeka
    {
        public string Talimat = "";
        public int MesajSayisi;
        public bool HataVer;
        public Task<string> YanitAl(string talimat, IReadOnlyList<SohbetMesaji> sohbet, CancellationToken iptal = default)
        {
            Talimat = talimat;
            MesajSayisi = sohbet.Count;
            return HataVer ? Task.FromException<string>(new YapayZekaHatasi("hata")) : Task.FromResult("tamam");
        }
    }

    private static GeminiYapayZeka Gemini(SahteSunucu s)
    {
        var depo = new BellekAnahtarDeposu();
        depo.Kaydet("gizli-anahtar");
        return new GeminiYapayZeka(depo, new HttpClient(s));
    }

    private static readonly SohbetMesaji[] Soru = [new(true, "Selam"), new(false, "Merhaba"), new(true, "Ne yiyeyim?")];

    [Fact]
    public async Task Gemini_istegi_dogru_kurulur_ve_dusunce_parcasi_atlanir()
    {
        var s = new SahteSunucu(HttpStatusCode.OK,
            """{"candidates":[{"content":{"role":"model","parts":[{"text":"düşünce","thought":true},{"text":"Çorba "},{"text":"için."}]}}]}""");
        Assert.Equal("Çorba için.", await Gemini(s).YanitAl("talimat", Soru));
        Assert.Equal("gizli-anahtar", s.Anahtar);
        Assert.DoesNotContain("gizli-anahtar", s.Adres + s.Istek);
        var kok = JsonDocument.Parse(s.Istek).RootElement;
        Assert.Equal("talimat", kok.GetProperty("systemInstruction").GetProperty("parts")[0].GetProperty("text").GetString());
        Assert.Equal(["user", "model", "user"], kok.GetProperty("contents").EnumerateArray().Select(c => c.GetProperty("role").GetString()!));
    }

    [Theory]
    [InlineData(400, """{"error":{"details":[{"reason":"API_KEY_INVALID"}]}}""", "geçersiz")]
    [InlineData(429, "{}", "kotası")]
    [InlineData(503, "{}", "şu anda")]
    [InlineData(200, """{"promptFeedback":{"blockReason":"SAFETY"}}""", "yanıt vermedi")]
    [InlineData(200, "bozuk", "beklenmeyen")]
    public async Task Gemini_hatalari_turkce_mesaja_cevrilir(int kod, string govde, string beklenen)
    {
        var h = await Assert.ThrowsAsync<YapayZekaHatasi>(() => Gemini(new SahteSunucu((HttpStatusCode)kod, govde)).YanitAl("t", Soru));
        Assert.Contains(beklenen, h.Message);
    }

    [Fact]
    public async Task Anahtar_yoksa_istek_gonderilmez()
    {
        var s = new SahteSunucu(HttpStatusCode.OK, "{}");
        await Assert.ThrowsAsync<YapayZekaHatasi>(() => new GeminiYapayZeka(new BellekAnahtarDeposu(), new HttpClient(s)).YanitAl("t", Soru));
        Assert.Equal("", s.Istek);
    }

    [Fact]
    public async Task Asistan_kayitlari_gonderir_ama_adi_gondermez()
    {
        string yol = Path.Combine(Path.GetTempPath(), $"kaloriasistan_{Guid.NewGuid():N}.db");
        try
        {
            var yz = new KayitciYapayZeka();
            var u = new Uygulama(yol, new BellekAnahtarDeposu(), yz);
            Kullanici k = u.DemoGiris();
            var sohbet = new List<SohbetMesaji>();
            Assert.Equal("tamam", await u.Asistan.Sor(k, sohbet, " Nasıl gidiyorum? "));
            Assert.Contains("Pirinç pilavı", yz.Talimat);
            Assert.Contains("hedef 1985", yz.Talimat);
            Assert.DoesNotContain(k.AdSoyad, yz.Talimat);
            Assert.Equal(2, sohbet.Count);

            yz.HataVer = true;
            await Assert.ThrowsAsync<YapayZekaHatasi>(() => u.Asistan.Sor(k, sohbet, "Peki şimdi?"));
            Assert.Equal((2, 3), (sohbet.Count, yz.MesajSayisi)); // cevapsız soru sohbete eklenmez
            await Assert.ThrowsAsync<ArgumentException>(() => u.Asistan.Sor(k, sohbet, "  "));
        }
        finally { File.Delete(yol); }
    }
}

/// <summary>Anahtarı dosya yerine bellekte tutar.</summary>
internal class BellekAnahtarDeposu : IAnahtarDeposu
{
    private string? _anahtar;
    public string? Oku() => _anahtar;
    public void Kaydet(string anahtar) => _anahtar = anahtar;
    public void Sil() => _anahtar = null;
}
