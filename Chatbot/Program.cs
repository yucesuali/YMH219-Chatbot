using Chatbot.Exceptions;
using Chatbot.Services;
using Chatbot.UI;

namespace Chatbot;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using var servis = new ChatServisi(Ayarlar.Yukle());
            Application.Run(new AnaForm(servis));
        }
        catch (ChatServisiException ex)
        {
            // Ayar dosyası ya da anahtar eksikse sohbet başlatılamaz; nedeni gösterilir.
            MessageBox.Show(ex.Message, "Sohbet Botu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
