using System.Drawing.Drawing2D;
using Chatbot.Models;

namespace Chatbot.UI;

/// <summary>Tek bir mesajı yuvarlak köşeli balon içinde, altında saatiyle çizer.</summary>
internal sealed class MesajBalonu : Control
{
    // WordBreak + TextBoxControl: satıra sığmayan uzun kelimeler de bölünür. NoPrefix: "&" harfi olduğu gibi çizilir.
    private const TextFormatFlags YaziBicimi =
        TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;

    private readonly Mesaj _mesaj;
    private readonly Font _saatYaziTipi = new("Segoe UI", 8F);

    /// <summary>Verilen mesaj için balon oluşturur.</summary>
    public MesajBalonu(Mesaj mesaj)
    {
        _mesaj = mesaj;

        // Titremeyi önlemek için çift tampon kullanılır; balon klavye odağı almaz.
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;

        // Balon metnini kendimiz çiziyoruz; Text, ekran okuyucuların mesajı okuyabilmesi için atanır.
        AccessibleRole = AccessibleRole.StaticText;
        Text = $"{(KullanicininMi ? "Siz" : "Bot")}, {SaatMetni}: {mesaj.Icerik}";
    }

    /// <summary>Mesaj kullanıcınınsa true; balonun rengini ve yanını belirler.</summary>
    public bool KullanicininMi => _mesaj.Rol == MesajRolu.Kullanici;

    private string SaatMetni => _mesaj.Zaman.ToString("HH:mm");

    private int IcBosluk => LogicalToDeviceUnits(12);

    /// <summary>Balonu, verilen genişliği aşmayacak şekilde metnin gerektirdiği boyuta getirir.</summary>
    public void BoyutuAyarla(int enFazlaGenislik)
    {
        Size metin = TextRenderer.MeasureText(_mesaj.Icerik, Font,
            new Size(enFazlaGenislik - 2 * IcBosluk, int.MaxValue), YaziBicimi);
        Size saat = TextRenderer.MeasureText(SaatMetni, _saatYaziTipi);

        Size = new Size(
            Math.Max(metin.Width, saat.Width) + 2 * IcBosluk,
            metin.Height + saat.Height + 2 * IcBosluk - LogicalToDeviceUnits(4));
    }

    /// <summary>Balonun zeminini, metni ve saati çizer.</summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using (GraphicsPath yol = YuvarlakDikdortgen(new Rectangle(0, 0, Width - 1, Height - 1), LogicalToDeviceUnits(12)))
        using (var firca = new SolidBrush(KullanicininMi ? Renkler.KullaniciBalonu : Renkler.BotBalonu))
            e.Graphics.FillPath(firca, yol);

        int saatYuksekligi = _saatYaziTipi.Height;
        var metinAlani = new Rectangle(IcBosluk, IcBosluk, Width - 2 * IcBosluk, Height - 2 * IcBosluk - saatYuksekligi + LogicalToDeviceUnits(4));
        TextRenderer.DrawText(e.Graphics, _mesaj.Icerik, Font, metinAlani,
            KullanicininMi ? Renkler.KullaniciYazisi : Renkler.BotYazisi, YaziBicimi);

        var saatAlani = new Rectangle(IcBosluk, Height - saatYuksekligi - LogicalToDeviceUnits(7), Width - 2 * IcBosluk, saatYuksekligi);
        TextRenderer.DrawText(e.Graphics, SaatMetni, _saatYaziTipi, saatAlani,
            KullanicininMi ? Renkler.KullaniciSaati : Renkler.SolukYazi, TextFormatFlags.Right);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _saatYaziTipi.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>Dört köşesi yay olan kapalı bir şekil oluşturur.</summary>
    private static GraphicsPath YuvarlakDikdortgen(Rectangle alan, int yaricap)
    {
        int cap = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(alan.Left, alan.Top, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Top, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.Left, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
