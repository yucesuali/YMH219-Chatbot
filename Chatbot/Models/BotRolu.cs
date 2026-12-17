namespace Chatbot.Models;

/// <summary>Botun üstlendiği rol: ekranda görünen adı ve modele gönderilen sistem talimatı.</summary>
public sealed class BotRolu
{
    // Balonlar biçimlendirme göstermediği için her role eklenen ortak kural.
    private const string DuzMetinKurali =
        " Yanıtlarını düz metin olarak yaz; yıldızla vurgulama, başlık ve kod bloğu gibi Markdown işaretleri " +
        "kullanma. Programlama dilinin adı C# olarak yazılır.";

    /// <summary>Verilen ad ve sistem talimatıyla bir rol oluşturur.</summary>
    public BotRolu(string ad, string sistemTalimati)
    {
        Ad = ad;
        SistemTalimati = sistemTalimati;
    }

    /// <summary>Başka bir rol seçilmediğinde kullanılan rol.</summary>
    public static BotRolu GenelAsistan { get; } = new(
        "Genel asistan",
        "Sen yardımsever bir sohbet asistanısın. Türkçe, kısa ve anlaşılır yanıtlar ver. " +
        "Emin olmadığın konularda bunu açıkça söyle." + DuzMetinKurali);

    /// <summary>C# ve nesne tabanlı programlama sorularına öğretici yanıt veren rol.</summary>
    public static BotRolu DersAsistani { get; } = new(
        "NTP ders asistanı",
        "Sen Nesne Tabanlı Programlama dersinin asistanısın. C# ve nesne tabanlı programlama sorularını " +
        "üniversite öğrencisine anlatır gibi Türkçe, adım adım ve öğretici biçimde yanıtla. " +
        "Önce kavramı açıkla, sonra kısa bir C# örneği ver. Ders dışı sorularda kibarca derse yönlendir." + DuzMetinKurali);

    /// <summary>İngilizce sohbet eden ve hataları düzelten rol.</summary>
    public static BotRolu IngilizceArkadasi { get; } = new(
        "İngilizce pratik arkadaşı",
        "Sen İngilizce pratik yapmak isteyen bir öğrencinin sohbet arkadaşısın. Her zaman basit ve günlük " +
        "İngilizceyle yanıt ver. Öğrenci İngilizce hata yaparsa doğrusunu kısaca Türkçe açıkla. " +
        "Sohbeti sürdürmek için yanıtını İngilizce kısa bir soruyla bitir." + DuzMetinKurali);

    /// <summary>Arayüzde seçilebilen roller.</summary>
    public static IReadOnlyList<BotRolu> Hepsi { get; } = new[] { GenelAsistan, DersAsistani, IngilizceArkadasi };

    /// <summary>Arayüzdeki listede görünen ad.</summary>
    public string Ad { get; }

    /// <summary>Her isteğin başında modele gönderilen davranış talimatı.</summary>
    public string SistemTalimati { get; }

    /// <summary>Açılır liste rolü bu metinle gösterir.</summary>
    public override string ToString() => Ad;
}
