using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>Sohbetteki tek bir mesaj. Oluşturulduktan sonra değiştirilemez.</summary>
public sealed class Mesaj
{
    /// <summary>Mesajı tüm bilgileriyle oluşturur. İki kurucu olduğundan, dosyadan okurken bunun kullanılacağı belirtilir.</summary>
    [JsonConstructor]
    public Mesaj(MesajRolu rol, string icerik, DateTime zaman)
    {
        Rol = rol;
        Icerik = icerik;
        Zaman = zaman;
    }

    /// <summary>Zamanı "şu an" olan yeni bir mesaj oluşturur.</summary>
    public Mesaj(MesajRolu rol, string icerik) : this(rol, icerik, DateTime.Now)
    {
    }

    /// <summary>Mesajın sahibi.</summary>
    public MesajRolu Rol { get; }

    /// <summary>Mesajın metni.</summary>
    public string Icerik { get; }

    /// <summary>Mesajın yazıldığı an; balonda saat olarak görünür.</summary>
    public DateTime Zaman { get; }
}
