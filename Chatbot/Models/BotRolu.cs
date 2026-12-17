namespace Chatbot.Models;

/// <summary>Botun üstlendiği rol: ekranda görünen adı ve modele gönderilen sistem talimatı.</summary>
public sealed class BotRolu
{
    public BotRolu(string ad, string sistemTalimati)
    {
        Ad = ad;
        SistemTalimati = sistemTalimati;
    }

    /// <summary>Başka bir rol seçilmediğinde kullanılan rol.</summary>
    public static BotRolu GenelAsistan { get; } = new(
        "Genel asistan",
        "Sen yardımsever bir sohbet asistanısın. Türkçe, kısa ve anlaşılır yanıtlar ver. " +
        "Emin olmadığın konularda bunu açıkça söyle. Yanıtlarını düz metin olarak yaz, Markdown işaretleri kullanma.");

    public string Ad { get; }

    public string SistemTalimati { get; }

    // Rol bir listede gösterildiğinde adı görünsün.
    public override string ToString() => Ad;
}
