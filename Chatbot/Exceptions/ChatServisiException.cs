namespace Chatbot.Exceptions;

/// <summary>
/// Sohbet servisinin tek hata tipi. Message özelliği doğrudan kullanıcıya gösterilebilecek
/// Türkçe açıklamayı, Tur özelliği hatanın nedenini taşır.
/// </summary>
public sealed class ChatServisiException : Exception
{
    /// <summary>Hatayı türü, kullanıcıya gösterilecek mesajı ve varsa asıl nedeniyle (icHata) oluşturur.</summary>
    public ChatServisiException(HataTuru tur, string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
        Tur = tur;
    }

    /// <summary>Hatanın nedeni; arayüz buna göre farklı davranabilir.</summary>
    public HataTuru Tur { get; }
}
