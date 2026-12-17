namespace Chatbot.Exceptions;

/// <summary>
/// Sohbet servisinin tek hata tipi. Message özelliği doğrudan kullanıcıya gösterilebilecek
/// Türkçe açıklamayı, Tur özelliği hatanın nedenini taşır.
/// </summary>
public sealed class ChatServisiException : Exception
{
    public ChatServisiException(HataTuru tur, string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
        Tur = tur;
    }

    public HataTuru Tur { get; }
}
