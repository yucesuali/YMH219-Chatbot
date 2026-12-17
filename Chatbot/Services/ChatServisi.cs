using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Chatbot.Exceptions;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Konuşma geçmişini tutar ve OpenAI uyumlu sohbet uç noktasına istek gönderir.
/// Model önceki mesajları kendisi hatırlamaz; bağlam, her istekte tüm geçmiş gönderilerek korunur.
/// </summary>
public sealed class ChatServisi : IChatServisi, IDisposable
{
    private static readonly TimeSpan TekrarBeklemesi = TimeSpan.FromSeconds(2);

    private readonly List<Mesaj> _gecmis = new();
    private readonly HttpClient _http;
    private readonly Uri _adres;

    public ChatServisi(Ayarlar ayarlar)
    {
        _adres = ayarlar.BaseUrl;
        Model = ayarlar.Model;
        Modeller = ayarlar.Modeller;

        _http = new HttpClient { Timeout = ayarlar.ZamanAsimi };
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ayarlar.ApiAnahtari);
    }

    // AsReadOnly: dışarıdan List'e çevrilip değiştirilemesin.
    public IReadOnlyList<Mesaj> Gecmis => _gecmis.AsReadOnly();

    public BotRolu Rol { get; set; } = BotRolu.GenelAsistan;

    public string Model { get; set; }

    public IReadOnlyList<string> Modeller { get; }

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

    public void GecmisiYukle(IEnumerable<Mesaj> mesajlar)
    {
        // ToArray: mesajlar kendi geçmişimizden geliyorsa Clear ile kaybolmasın.
        Mesaj[] yeniGecmis = mesajlar.ToArray();
        _gecmis.Clear();
        _gecmis.AddRange(yeniGecmis);
    }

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

    /// <summary>İsteği gönderir, yanıt metnini döndürür; tüm hataları ChatServisiException'a çevirir.</summary>
    private async Task<string> IstekGonderAsync(string govde, CancellationToken iptal)
    {
        try
        {
            using HttpResponseMessage yanit = await TekrarliPostAsync(govde, iptal);
            string yanitMetni = await yanit.Content.ReadAsStringAsync(iptal);

            if (!yanit.IsSuccessStatusCode)
                throw HttpHatasi(yanit.StatusCode, yanitMetni);

            return yanitMetni;
        }
        catch (HttpRequestException ex)
        {
            throw new ChatServisiException(HataTuru.Ag,
                "Sunucuya ulaşılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            // Kullanıcı iptal etmediyse bekleme süresi dolmuştur; gerçek iptal olduğu gibi yukarı iletilir.
            throw new ChatServisiException(HataTuru.ZamanAsimi,
                $"Sunucu {_http.Timeout.TotalSeconds:0} saniye içinde yanıt vermedi. Lütfen tekrar deneyin.", ex);
        }
    }

    /// <summary>503 genellikle geçici yoğunluktur; kısa bir bekleme sonrası yalnızca bir kez daha denenir.</summary>
    private async Task<HttpResponseMessage> TekrarliPostAsync(string govde, CancellationToken iptal)
    {
        HttpResponseMessage yanit = await PostAsync(govde, iptal);
        if (yanit.StatusCode != HttpStatusCode.ServiceUnavailable)
            return yanit;

        yanit.Dispose();
        await Task.Delay(TekrarBeklemesi, iptal);
        return await PostAsync(govde, iptal);
    }

    private async Task<HttpResponseMessage> PostAsync(string govde, CancellationToken iptal)
    {
        using var icerik = new StringContent(govde, Encoding.UTF8, "application/json");
        return await _http.PostAsync(_adres, icerik, iptal);
    }

    /// <summary>Başarısız HTTP durum kodunu kullanıcının anlayacağı hataya çevirir.</summary>
    private static ChatServisiException HttpHatasi(HttpStatusCode kod, string yanitMetni)
    {
        // Gemini geçersiz anahtarda 401 yerine 400 döndürüyor; bu durum yanıt metninden anlaşılır.
        bool anahtarGecersiz = kod == HttpStatusCode.BadRequest
            && yanitMetni.Contains("API key", StringComparison.OrdinalIgnoreCase);

        if (anahtarGecersiz || kod is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            return new ChatServisiException(HataTuru.YetkiYok,
                "API anahtarı geçersiz ya da yetkisi yok. appsettings.json dosyasındaki anahtarı düzeltip projeyi yeniden derleyin.");

        return kod switch
        {
            HttpStatusCode.TooManyRequests => new ChatServisiException(HataTuru.Kota,
                "Kullanım kotası doldu ya da çok sık mesaj gönderildi. Biraz bekleyip tekrar deneyin."),
            HttpStatusCode.NotFound => new ChatServisiException(HataTuru.Sunucu,
                "Model ya da servis adresi bulunamadı. Ayarlardaki Model ve BaseUrl değerlerini kontrol edin."),
            >= HttpStatusCode.InternalServerError => new ChatServisiException(HataTuru.Sunucu,
                $"Yapay zekâ sunucusu şu anda yanıt veremiyor (HTTP {(int)kod}). Biraz sonra tekrar deneyin."),
            _ => new ChatServisiException(HataTuru.Sunucu,
                $"Sunucu isteği kabul etmedi (HTTP {(int)kod}).")
        };
    }

    /// <summary>Yanıttaki choices[0].message.content alanını okur.</summary>
    private static string YanitiCoz(string json)
    {
        string? metin;
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            metin = belge.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException
                                       or InvalidOperationException or IndexOutOfRangeException)
        {
            // JSON geçersiz, beklenen alan yok, alanın türü farklı ya da choices listesi boş.
            throw new ChatServisiException(HataTuru.BozukYanit,
                "Sunucudan beklenmeyen biçimde bir yanıt geldi. Lütfen tekrar deneyin.", ex);
        }

        if (string.IsNullOrWhiteSpace(metin))
            throw new ChatServisiException(HataTuru.BozukYanit,
                "Model boş bir yanıt döndürdü. Mesajınızı değiştirip tekrar deneyin.");

        return metin.Trim();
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
