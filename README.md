# YMH219-Chatbot – LLM ile Sohbet Botu

Büyük dil modeline (Google Gemini) bağlanan bir Windows Forms sohbet uygulaması. Kullanıcı mesaj yazar, botun yanıtı
sohbet balonu olarak görünür. Uygulama konuşma geçmişini tutar ve her istekte modele yeniden gönderir; böylece bot
önceki mesajları hatırlar.

## Kullanılan teknolojiler / NuGet paketleri

- C# / .NET 8 (`net8.0-windows`), Windows Forms, `RollForward=Major` (daha yeni .NET çalışma zamanlarında da çalışır)
- **Ek NuGet paketi yoktur.** Kullanılan kütüphaneler .NET'in içinde gelir:
  - `HttpClient` – API'ye `async/await` ile POST isteği gönderme
  - `System.Text.Json` – istek gövdesini oluşturma, yanıtı çözme, ayarları okuma, sohbeti kaydetme ve açma

## Model tercihi

Yerel bir model yerine **bulut API** kullanıldı: **Google Gemini**, OpenAI uyumlu uç nokta
(`/v1beta/openai/chat/completions`). Varsayılan model `gemini-3.5-flash-lite`.

- Bilgisayara model indirmek ya da güçlü bir ekran kartı gerekmez; .NET kurulu bir Windows bilgisayar yeterlidir.
- Google AI Studio üzerinden, deneme için yeterli bir ücretsiz kullanım kotasıyla anahtar alınabilir.
- Türkçe yanıtları akıcıdır ve "flash-lite" modeli sohbet için yeterince hızlıdır.
- OpenAI uyumlu istek biçimi yaygındır; aynı biçimi destekleyen başka bir servise geçmek için çoğunlukla ayar
  dosyasındaki adres, model ve anahtarı değiştirmek yeterlidir.

## Kurulum ve çalıştırma

**Gereksinimler:** Windows 10/11, .NET 8 SDK veya daha yenisi, internet bağlantısı ve bir Gemini API anahtarı
([Google AI Studio](https://aistudio.google.com/apikey) adresinden alınır).

1. Projeyi indirin ve örnek ayar dosyasını `appsettings.json` adıyla **kopyalayın**:

   ```powershell
   git clone https://github.com/yucesuali/YMH219-Chatbot.git
   cd YMH219-Chatbot
   Copy-Item appsettings.ornek.json appsettings.json
   ```

2. `appsettings.json` dosyasını açıp `BURAYA_GEMINI_API_ANAHTARINIZI_YAZIN` yazan yere kendi anahtarınızı yapıştırın:

   ```powershell
   notepad appsettings.json
   ```

3. Derleyip çalıştırın:

   ```powershell
   dotnet run --project Chatbot
   ```

Visual Studio ile: `Chatbot.sln` dosyasını açıp çalıştırın. Ayar dosyası derleme sırasında uygulamanın yanına
kopyalanır; anahtarı sonradan değiştirirseniz projeyi yeniden derleyin.

> `appsettings.json` dosyası `.gitignore` içindedir ve repoya girmez. API anahtarınızı kimseyle paylaşmayın.

| Ayar | Anlamı |
|---|---|
| `ApiAnahtari` | Gemini API anahtarı |
| `Model` | Uygulama açıldığında seçili olan model |
| `BaseUrl` | İsteklerin gönderildiği OpenAI uyumlu adres |
| `ZamanAsimiSaniye` | Yanıt için beklenecek en uzun süre (1–600, varsayılan 60) |

## Temel özellikler

- **Bağlamı koruyan sohbet:** Her istekte sistem talimatı ve tüm konuşma geçmişi gönderilir.
- **Sohbet balonları:** Kullanıcı sağda, bot solda; her mesajda saat bilgisi ve otomatik aşağı kaydırma.
- **Klavye kullanımı:** Enter gönderir, Shift+Enter yeni satır açar.
- **Donmayan arayüz:** İstek sürerken "Bot yazıyor..." görünür, Gönder kapanır; **Durdur** isteği iptal eder.
- **Bot rolü seçimi:** Genel asistan, NTP ders asistanı, İngilizce pratik arkadaşı.
- **Model seçimi:** Ayar dosyasındaki model, `gemini-flash-latest` ve `gemini-flash-lite-latest`.
- **Yeni sohbet:** Düğmeyle ya da `/temizle` komutuyla, onay alınarak geçmiş silinir.
- **Kaydet / Aç:** Sohbet JSON dosyasına yazılır; açıldığında rolüyle birlikte kaldığı yerden sürer.
- **Hata yönetimi:** Eksik ya da yanlış anahtar, kota aşımı, internet kesintisi, zaman aşımı, sunucu hatası ve bozuk
  dosya için Türkçe açıklama gösterilir. Gönderilemeyen mesaj kutuya geri konur. Sunucu yoğunsa (HTTP 503) istek bir kez
  kendiliğinden yinelenir.

## Ekran görüntüleri

**Bağlamı hatırlayan sohbet** – bot, konuşmanın başında söylenen adı ve dersi hatırlıyor:

![Bağlamı hatırlayan sohbet](screenshots/baglamli-sohbet.png)

**NTP ders asistanı rolü** – kavram açıklaması ve C# örneği:

![NTP ders asistanının kod örnekli yanıtı](screenshots/ders-asistani.png)

**Rol ve model seçimi** – İngilizce pratik arkadaşı hatayı düzeltip sohbeti sürdürüyor:

![Rol ve model seçimi](screenshots/rol-model-secimi.png)

**Hata şeridi** – internet yokken yazılan mesaj kaybolmuyor, "Tekrar dene" ile yeniden gönderilebiliyor:

![İnternet yokken hata şeridi](screenshots/hata-seridi.png)

## Proje yapısı

```
YMH219-Chatbot/
├── Chatbot.sln
├── appsettings.ornek.json            Örnek ayar dosyası (anahtarsız)
├── Chatbot/
│   ├── Program.cs                    Ayarları okur, servisi oluşturur, pencereyi açar
│   ├── Models/
│   │   ├── Mesaj.cs, MesajRolu.cs    Tek bir mesaj ve sahibi
│   │   ├── BotRolu.cs                Rolün adı ve sistem talimatı
│   │   └── SohbetKaydi.cs            Dosyaya yazılan sohbet
│   ├── Services/
│   │   ├── IChatServisi.cs           Arayüzün kullandığı sözleşme
│   │   ├── ChatServisi.cs            Geçmişi tutar, isteği gönderir, yanıtı çözer
│   │   ├── SohbetDosyasi.cs          Sohbeti kaydeder ve açar
│   │   └── Ayarlar.cs                appsettings.json dosyasını okur ve doğrular
│   ├── Exceptions/                   ChatServisiException, HataTuru, SohbetDosyasiException
│   └── UI/
│       ├── AnaForm.cs                Sohbet ekranı (+ AnaForm.Designer.cs)
│       ├── SohbetPaneli.cs           Balonları dizer ve kaydırır
│       ├── MesajBalonu.cs            Tek bir balonu çizer
│       └── Renkler.cs                Arayüz renkleri
└── screenshots/                      README ekran görüntüleri
```

Sohbet mantığı `ChatServisi` sınıfındadır. Form bu sınıfı `IChatServisi` arayüzü üzerinden kullanır; HTTP isteğinin ve
JSON'un ayrıntılarını bilmez.

## Bilinen sınırlamalar / geliştirme notları

- İnternet bağlantısı gerekir. Yazılan mesajlar Google sunucularına gönderilir; kişisel ya da gizli bilgi yazmayın.
- Her istekte tüm geçmiş gönderildiği için sohbet uzadıkça kullanılan kota artar. Uzun sohbetlerden sonra
  **Yeni sohbet** açmak yararlıdır.
- Yanıt süresi modele ve sunucunun yoğunluğuna bağlıdır; denemelerde `gemini-flash-latest` zaman zaman 60 saniyeyi aştı.
- Dil modeli yanlış bilgi verebilir; önemli yanıtlar doğrulanmalıdır.
- Yanıt parça parça akmaz, tamamı gelince gösterilir.
- Balonlar düz metin gösterir ve balondaki yazı fareyle seçilip kopyalanamaz.
- Mesaj kutusu en fazla 32.767 karakter alır. Yaklaşık 2.850 satırı geçen tek bir mesajın sonu balonda görünmez
  (modele eksiksiz gönderilir).
- Sohbet kendiliğinden kaydedilmez; kapatmadan önce **Kaydet** kullanılmalıdır.
- Geliştirme fikirleri: yanıtı yazılırken gösterme (streaming), kod bloklarını biçimlendirme, balondan kopyalama,
  uzun geçmişi özetleyerek gönderme.

## Öğrenci

**Muhammed Ali Yücesu – 250541065**
Nesne Tabanlı Programlama (YMH 219) – LLM ile Sohbet Botu ödevi
