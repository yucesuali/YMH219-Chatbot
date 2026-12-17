namespace Chatbot.Models;

/// <summary>Dosyaya yazılan sohbet: konuşmanın yapıldığı rolün adı ve mesajlar.</summary>
public sealed record SohbetKaydi(string RolAdi, IReadOnlyList<Mesaj> Mesajlar);
