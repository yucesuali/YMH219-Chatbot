using System.Text.Json;
using Chatbot.Exceptions;

namespace Chatbot.Services;

/// <summary>appsettings.json dosyasından okunan yapay zekâ ayarları.</summary>
public sealed class Ayarlar
{
    private const string DosyaAdi = "appsettings.json";
    private const string BolumAdi = "YapayZeka";
    private const string OrnekAnahtarBaslangici = "BURAYA_";
    private const int VarsayilanZamanAsimi = 60;

    // Ayarlardaki modelin yanında sunulan seçenekler; "latest" adları her zaman güncel sürüme yönlenir.
    private static readonly string[] AlternatifModeller = { "gemini-flash-latest", "gemini-flash-lite-latest" };

    /// <summary>Gemini API anahtarı. Yalnızca istek başlığında kullanılır, ekranda gösterilmez.</summary>
    public required string ApiAnahtari { get; init; }

    /// <summary>Uygulama açıldığında seçili olan model.</summary>
    public required string Model { get; init; }

    /// <summary>Seçilebilecek modeller: ilk sırada ayar dosyasındaki, ardından alternatifler.</summary>
    public IReadOnlyList<string> Modeller => AlternatifModeller.Prepend(Model).Distinct().ToArray();

    /// <summary>İsteklerin gönderildiği OpenAI uyumlu adres.</summary>
    public required Uri BaseUrl { get; init; }

    /// <summary>Yanıt için beklenecek en uzun süre.</summary>
    public TimeSpan ZamanAsimi { get; init; } = TimeSpan.FromSeconds(VarsayilanZamanAsimi);

    /// <summary>Programın yanındaki ayar dosyasını okur ve doğrular.</summary>
    /// <exception cref="ChatServisiException">Dosya yoksa, bozuksa ya da bir ayar eksikse.</exception>
    public static Ayarlar Yukle()
    {
        string dosyaYolu = Path.Combine(AppContext.BaseDirectory, DosyaAdi);

        try
        {
            using JsonDocument belge = JsonDocument.Parse(File.ReadAllText(dosyaYolu));
            JsonElement bolum = belge.RootElement.GetProperty(BolumAdi);

            string anahtar = Oku(bolum, "ApiAnahtari");
            if (anahtar.Length == 0 || anahtar.StartsWith(OrnekAnahtarBaslangici))
                throw AyarHatasi($"API anahtarı girilmemiş. {DosyaAdi} dosyasına Gemini API anahtarınızı yazıp projeyi yeniden derleyin.");

            // Anahtar HTTP başlığında gönderilir; başlıkta yalnızca boşluksuz ASCII karakterler kullanılabilir.
            if (anahtar.Any(harf => harf is <= ' ' or > '~'))
                throw AyarHatasi($"API anahtarında boşluk, satır sonu ya da Türkçe harf var. {DosyaAdi} dosyasına anahtarı yeniden kopyalayın ve projeyi yeniden derleyin.");

            string model = Oku(bolum, "Model");
            if (model.Length == 0)
                throw AyarHatasi($"{DosyaAdi} dosyasında model adı (Model) eksik.");

            if (!Uri.TryCreate(Oku(bolum, "BaseUrl"), UriKind.Absolute, out Uri? adres)
                || (adres.Scheme != Uri.UriSchemeHttps && adres.Scheme != Uri.UriSchemeHttp))
                throw AyarHatasi($"{DosyaAdi} dosyasındaki servis adresi (BaseUrl) geçersiz.");

            // Süre yazılmamışsa ya da makul bir sayı değilse varsayılan değer kullanılır.
            if (!int.TryParse(Oku(bolum, "ZamanAsimiSaniye"), out int saniye) || saniye is < 1 or > 600)
                saniye = VarsayilanZamanAsimi;

            return new Ayarlar
            {
                ApiAnahtari = anahtar,
                Model = model,
                BaseUrl = adres,
                ZamanAsimi = TimeSpan.FromSeconds(saniye)
            };
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            throw AyarHatasi(
                $"{DosyaAdi} bulunamadı. appsettings.ornek.json dosyasını {DosyaAdi} adıyla kopyalayıp " +
                "API anahtarınızı yazın ve projeyi yeniden derleyin.", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw AyarHatasi($"{DosyaAdi} dosyası okunamadı.", ex);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw AyarHatasi($"{DosyaAdi} dosyasının biçimi bozuk. appsettings.ornek.json ile karşılaştırın.", ex);
        }
    }

    // Ayar yoksa boş metin döner; değer tırnaklı da tırnaksız da (60 veya "60") yazılmış olabilir.
    private static string Oku(JsonElement bolum, string ad) =>
        bolum.TryGetProperty(ad, out JsonElement deger) ? deger.ToString().Trim() : "";

    private static ChatServisiException AyarHatasi(string mesaj, Exception? icHata = null) =>
        new(HataTuru.AnahtarYok, mesaj, icHata);
}
