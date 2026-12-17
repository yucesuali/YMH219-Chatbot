using Chatbot.Exceptions;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot.UI;

/// <summary>
/// Sohbet ekranı. Yalnızca IChatServisi'ni bilir; isteğin nasıl gönderildiğiyle ilgilenmez.
/// </summary>
public partial class AnaForm : Form
{
    private readonly IChatServisi _servis;
    private bool _mesgul;

    public AnaForm(IChatServisi servis)
    {
        _servis = servis;
        InitializeComponent();

        btnGonder.Click += async (_, _) => await GonderAsync();
        btnTekrarDene.Click += async (_, _) => await GonderAsync();
        txtMesaj.KeyDown += TxtMesaj_KeyDown;
    }

    // Enter gönderir; Shift+Enter'a karışılmaz, kutu yeni satır ekler.
    private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Shift)
            return;

        e.SuppressKeyPress = true;
        await GonderAsync();
    }

    private async Task GonderAsync()
    {
        string metin = txtMesaj.Text.Trim();
        if (_mesgul)
            return;

        if (metin.Length == 0)
        {
            lblDurum.Text = "Boş mesaj gönderilemez.";
            txtMesaj.Focus();
            return;
        }

        MesajBalonu balon = pnlSohbet.MesajEkle(new Mesaj(MesajRolu.Kullanici, metin));
        txtMesaj.Clear();
        tblHata.Visible = false;
        MesgulAyarla(true);

        try
        {
            // await sırasında arayüz donmaz; yanıt gelince buradan devam edilir.
            Mesaj yanit = await _servis.MesajGonderAsync(metin);
            pnlSohbet.MesajEkle(yanit);
            lblDurum.Text = "Hazır";
        }
        catch (ChatServisiException ex)
        {
            GonderimiGeriAl(balon, metin);
            HataGoster(ex.Message);
        }
        catch (Exception ex)
        {
            // Öngörülmeyen bir hata da uygulamayı kapatmasın.
            GonderimiGeriAl(balon, metin);
            HataGoster($"Beklenmeyen bir hata oluştu: {ex.Message}");
        }
        finally
        {
            MesgulAyarla(false);
        }
    }

    /// <summary>İstek sürerken yeni gönderimi kapatır ve "yazıyor" göstergesini açar.</summary>
    private void MesgulAyarla(bool mesgul)
    {
        _mesgul = mesgul;
        btnGonder.Enabled = !mesgul;
        txtMesaj.ReadOnly = mesgul;
        lblYaziyor.Text = mesgul ? "Bot yazıyor..." : "";
        txtMesaj.Focus();
    }

    // Servis başarısız mesajı geçmişten siler; ekran da aynı duruma döner, metin kutuya geri konur.
    private void GonderimiGeriAl(MesajBalonu balon, string metin)
    {
        pnlSohbet.BalonuKaldir(balon);
        txtMesaj.Text = metin;
        txtMesaj.SelectionStart = metin.Length;
    }

    private void HataGoster(string mesaj)
    {
        lblHata.Text = mesaj;
        tblHata.Visible = true;
        lblDurum.Text = "Mesaj gönderilemedi";
    }
}
