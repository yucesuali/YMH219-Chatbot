namespace Chatbot.Exceptions;

/// <summary>Sohbet dosyası kaydedilemediğinde ya da açılamadığında kullanıcıya gösterilecek mesajı taşır.</summary>
public sealed class SohbetDosyasiException : Exception
{
    public SohbetDosyasiException(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
    }
}
