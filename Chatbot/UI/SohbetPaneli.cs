using Chatbot.Models;

namespace Chatbot.UI;

/// <summary>Balonları alt alta dizen kaydırılabilir alan: kullanıcı sağda, bot solda.</summary>
internal sealed class SohbetPaneli : Panel
{
    private const string BosMetin = "Sohbete başlamak için aşağıya bir mesaj yazın.";

    public SohbetPaneli()
    {
        DoubleBuffered = true;
        AutoScroll = true;
        BackColor = Renkler.Zemin;
    }

    private int Bosluk => LogicalToDeviceUnits(12);

    /// <summary>Mesajı en alta ekler ve görünür olması için aşağı kaydırır.</summary>
    public MesajBalonu MesajEkle(Mesaj mesaj)
    {
        var balon = new MesajBalonu(mesaj);
        Controls.Add(balon);
        BalonlariDiz();
        EnAltaKaydir();
        return balon;
    }

    public void BalonuKaldir(MesajBalonu balon)
    {
        Controls.Remove(balon);
        balon.Dispose();
        BalonlariDiz();
        EnAltaKaydir();
    }

    // Pencere boyutu değişince satırlar yeniden bölünür, balonlar yeniden dizilir.
    protected override void OnClientSizeChanged(EventArgs e)
    {
        base.OnClientSizeChanged(e);
        BalonlariDiz();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Controls.Count == 0)
            TextRenderer.DrawText(e.Graphics, BosMetin, Font, ClientRectangle, Renkler.SolukYazi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
    }

    private void BalonlariDiz()
    {
        // Balon, satırın en fazla dörtte üçünü kaplar; böylece kimin yazdığı konumundan anlaşılır.
        int enFazlaGenislik = Math.Max(LogicalToDeviceUnits(120), ClientSize.Width * 3 / 4);

        AutoScrollMargin = new Size(0, Bosluk);
        SuspendLayout();

        // AutoScrollPosition kaydırılmış alanda negatiftir; konumlar buna göre hesaplanmalıdır.
        int ust = Bosluk + AutoScrollPosition.Y;
        foreach (MesajBalonu balon in Controls.OfType<MesajBalonu>())
        {
            balon.BoyutuAyarla(enFazlaGenislik);
            int sol = balon.KullanicininMi ? ClientSize.Width - balon.Width - Bosluk : Bosluk;
            balon.Location = new Point(sol, ust);
            ust += balon.Height + Bosluk;
        }

        ResumeLayout(true);
    }

    private void EnAltaKaydir()
    {
        AutoScrollPosition = new Point(0, DisplayRectangle.Height);
        Invalidate();
    }
}
