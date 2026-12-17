using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Konuşma geçmişini tutar ve OpenAI uyumlu sohbet uç noktasına istek gönderir.
/// Model önceki mesajları kendisi hatırlamaz; bağlam, her istekte tüm geçmiş gönderilerek korunur.
/// </summary>
public sealed class ChatServisi : IChatServisi, IDisposable
{
    private readonly List<Mesaj> _gecmis = new();
    private readonly HttpClient _http;
    private readonly Uri _adres;

    public ChatServisi(Ayarlar ayarlar)
    {
        _adres = ayarlar.BaseUrl;
        Model = ayarlar.Model;

        _http = new HttpClient { Timeout = ayarlar.ZamanAsimi };
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ayarlar.ApiAnahtari);
    }

    // AsReadOnly: dışarıdan List'e çevrilip değiştirilemesin.
    public IReadOnlyList<Mesaj> Gecmis => _gecmis.AsReadOnly();

    public BotRolu Rol { get; set; } = BotRolu.GenelAsistan;

    public string Model { get; set; }

    public async Task<Mesaj> MesajGonderAsync(string metin, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Boş mesaj gönderilemez.", nameof(metin));

        var kullaniciMesaji = new Mesaj(MesajRolu.Kullanici, metin.Trim());
        _gecmis.Add(kullaniciMesaji);

        try
        {
            string yanitJson = await IstekGonderAsync(GovdeOlustur(), iptal);
            var yanit = new Mesaj(MesajRolu.Asistan, YanitiCoz(yanitJson));
            _gecmis.Add(yanit);
            return yanit;
        }
        catch
        {
            // Yanıtsız kalan mesaj geçmişte durursa sonraki isteklerin bağlamını bozar; geri alınır.
            _gecmis.Remove(kullaniciMesaji);
            throw;
        }
    }

    public void GecmisiTemizle() => _gecmis.Clear();

    public void Dispose() => _http.Dispose();

    /// <summary>Sistem talimatı + tüm geçmişten oluşan JSON gövdeyi hazırlar.</summary>
    private string GovdeOlustur()
    {
        var mesajlar = new List<Mesaj> { new(MesajRolu.Sistem, Rol.SistemTalimati) };
        mesajlar.AddRange(_gecmis);

        var govde = new
        {
            model = Model,
            messages = mesajlar.Select(m => new { role = ApiRolu(m.Rol), content = m.Icerik })
        };
        return JsonSerializer.Serialize(govde);
    }

    private async Task<string> IstekGonderAsync(string govde, CancellationToken iptal)
    {
        using var icerik = new StringContent(govde, Encoding.UTF8, "application/json");
        using HttpResponseMessage yanit = await _http.PostAsync(_adres, icerik, iptal);
        yanit.EnsureSuccessStatusCode();
        return await yanit.Content.ReadAsStringAsync(iptal);
    }

    /// <summary>Yanıttaki choices[0].message.content alanını okur.</summary>
    private static string YanitiCoz(string json)
    {
        using JsonDocument belge = JsonDocument.Parse(json);
        return belge.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString()!;
    }

    // Bizim rol adlarımızın API'deki karşılıkları.
    private static string ApiRolu(MesajRolu rol) => rol switch
    {
        MesajRolu.Sistem => "system",
        MesajRolu.Kullanici => "user",
        MesajRolu.Asistan => "assistant",
        _ => throw new ArgumentOutOfRangeException(nameof(rol))
    };
}
