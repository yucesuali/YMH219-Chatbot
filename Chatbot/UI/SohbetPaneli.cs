using Chatbot.Models;

namespace Chatbot.UI;

/// <summary>Balonları alt alta dizen kaydırılabilir alan: kullanıcı sağda, bot solda.</summary>
internal sealed class SohbetPaneli : Panel
{
    private const string BosMetin =
        "Sohbete başlamak için aşağıya bir mesaj yazın.\nEnter: gönder   •   Shift+Enter: yeni satır";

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
        EnAltaKaydir();
        return balon;
    }

    public void BalonuKaldir(MesajBalonu balon)
    {
        Controls.Remove(balon);
        balon.Dispose();
        EnAltaKaydir();
    }

    // Balon eklenince, silinince ya da pencere boyutu değişince çağrılır. Balonlar önce dizilir ki
    // temel sınıf kaydırma çubuklarını yeni konumlara göre hesaplasın.
    protected override void OnLayout(LayoutEventArgs e)
    {
        BalonlariDiz();
        base.OnLayout(e);
    }

    // Pencere küçülünce ya da hata şeridi açılınca son mesaj görünür kalsın.
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        EnAltaKaydir();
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

        // Balonları taşımak yeni bir yerleşim başlatmasın.
        SuspendLayout();
        AutoScrollMargin = new Size(0, Bosluk);

        // AutoScrollPosition kaydırılmış alanda negatiftir; konumlar buna göre hesaplanmalıdır.
        int ust = Bosluk + AutoScrollPosition.Y;
        foreach (MesajBalonu balon in Controls.OfType<MesajBalonu>())
        {
            balon.BoyutuAyarla(enFazlaGenislik);
            int sol = balon.KullanicininMi ? ClientSize.Width - balon.Width - Bosluk : Bosluk;
            balon.Location = new Point(sol, ust);
            ust += balon.Height + Bosluk;
        }

        ResumeLayout(false);
    }

    private void EnAltaKaydir()
    {
        AutoScrollPosition = new Point(0, DisplayRectangle.Height);
        Invalidate();
    }
}
