namespace Chatbot.Exceptions;

/// <summary>Sohbet dosyası kaydedilemediğinde ya da açılamadığında kullanıcıya gösterilecek mesajı taşır.</summary>
public sealed class SohbetDosyasiException : Exception
{
    /// <summary>Hatayı kullanıcıya gösterilecek mesajla ve varsa asıl nedeniyle (icHata) oluşturur.</summary>
    public SohbetDosyasiException(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
    }
}
