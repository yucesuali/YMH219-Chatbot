namespace Chatbot.Exceptions;

/// <summary>Sohbet servisinde oluşabilecek hata türleri.</summary>
public enum HataTuru
{
    /// <summary>Ayar dosyası okunamadı ya da API anahtarı girilmemiş.</summary>
    AnahtarYok,

    /// <summary>API anahtarı geçersiz veya yetkisi yok.</summary>
    YetkiYok,

    /// <summary>Kullanım kotası doldu ya da çok sık istek gönderildi.</summary>
    Kota,

    /// <summary>Sunucu isteği işleyemedi.</summary>
    Sunucu,

    /// <summary>Sunucuya hiç ulaşılamadı.</summary>
    Ag,

    /// <summary>Sunucu verilen sürede yanıt vermedi.</summary>
    ZamanAsimi,

    /// <summary>Yanıt geldi ama beklenen biçimde değil.</summary>
    BozukYanit
}
