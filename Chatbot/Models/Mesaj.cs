using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>Sohbetteki tek bir mesaj. Oluşturulduktan sonra değiştirilemez.</summary>
public sealed class Mesaj
{
    // İki kurucu olduğu için dosyadan okurken hangisinin kullanılacağı belirtilir.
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

    public MesajRolu Rol { get; }

    public string Icerik { get; }

    public DateTime Zaman { get; }
}
