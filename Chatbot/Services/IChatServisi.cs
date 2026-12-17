using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Arayüzün sohbet için kullandığı sözleşme. Form yalnızca bu arayüzü bilir;
/// HTTP ve JSON ayrıntıları uygulayan sınıfta kalır.
/// </summary>
public interface IChatServisi
{
    /// <summary>Konuşma geçmişi (eskiden yeniye). Dışarıdan değiştirilemez.</summary>
    IReadOnlyList<Mesaj> Gecmis { get; }

    /// <summary>Botun rolü. Değişirse sonraki mesajdan itibaren geçerli olur.</summary>
    BotRolu Rol { get; set; }

    /// <summary>İsteklerde kullanılacak dil modelinin adı.</summary>
    string Model { get; set; }

    /// <summary>Seçilebilecek modellerin adları.</summary>
    IReadOnlyList<string> Modeller { get; }

    /// <summary>Mesajı önceki konuşmayla birlikte modele gönderir ve yanıtı döndürür.</summary>
    /// <exception cref="ArgumentException">Mesaj boşsa.</exception>
    /// <exception cref="Exceptions.ChatServisiException">Yanıt alınamazsa.</exception>
    /// <exception cref="OperationCanceledException">Kullanıcı isteği iptal ederse.</exception>
    Task<Mesaj> MesajGonderAsync(string metin, CancellationToken iptal = default);

    /// <summary>Konuşma geçmişini siler.</summary>
    void GecmisiTemizle();

    /// <summary>Geçmişi verilen mesajlarla değiştirir (kayıtlı sohbeti sürdürmek için).</summary>
    void GecmisiYukle(IEnumerable<Mesaj> mesajlar);
}
