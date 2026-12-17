using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Chatbot.Exceptions;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>Sohbeti JSON dosyasına yazar ve geri okur.</summary>
public static class SohbetDosyasi
{
    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,

        // Türkçe harfler dosyada ı gibi kodlarla değil, okunduğu gibi yazılsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,

        // MesajRolu sayı yerine adıyla ("Kullanici") yazılsın.
        Converters = { new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false) }
    };

    /// <exception cref="SohbetDosyasiException">Dosya yazılamazsa.</exception>
    public static void Kaydet(string dosyaYolu, SohbetKaydi kayit)
    {
        try
        {
            File.WriteAllText(dosyaYolu, JsonSerializer.Serialize(kayit, Secenekler));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new SohbetDosyasiException(
                "Sohbet kaydedilemedi. Klasöre yazma izniniz olduğundan ve dosyanın başka bir programda açık olmadığından emin olun.", ex);
        }
    }

    /// <exception cref="SohbetDosyasiException">Dosya okunamazsa ya da geçerli bir sohbet içermiyorsa.</exception>
    public static SohbetKaydi Ac(string dosyaYolu)
    {
        SohbetKaydi? kayit;
        try
        {
            kayit = JsonSerializer.Deserialize<SohbetKaydi>(File.ReadAllText(dosyaYolu), Secenekler);
        }
        catch (JsonException ex)
        {
            throw new SohbetDosyasiException("Dosya bozuk ya da bu uygulamanın kaydettiği bir sohbet değil.", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new SohbetDosyasiException("Dosya okunamadı. Dosyanın yerinde durduğundan emin olun.", ex);
        }

        // JSON geçerli olsa da alanlar eksik olabilir; yarım sohbet yüklenmez.
        if (kayit?.Mesajlar is not { Count: > 0 } mesajlar || !mesajlar.All(GecerliMi))
            throw new SohbetDosyasiException("Dosyada geçerli bir sohbet bulunamadı.");

        return kayit;
    }

    // Sistem talimatı dosyaya yazılmaz; dosyada görünmesi dosyanın elle değiştirildiğini gösterir.
    private static bool GecerliMi(Mesaj? mesaj) =>
        mesaj is { Rol: MesajRolu.Kullanici or MesajRolu.Asistan } && !string.IsNullOrWhiteSpace(mesaj.Icerik);
}
