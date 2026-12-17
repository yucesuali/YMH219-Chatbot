namespace Chatbot.Models;

/// <summary>Bir mesajın kime ait olduğunu belirtir.</summary>
public enum MesajRolu
{
    /// <summary>Botun nasıl davranacağını anlatan talimat; ekranda gösterilmez.</summary>
    Sistem,

    /// <summary>Kullanıcının yazdığı mesaj.</summary>
    Kullanici,

    /// <summary>Dil modelinin verdiği yanıt.</summary>
    Asistan
}
