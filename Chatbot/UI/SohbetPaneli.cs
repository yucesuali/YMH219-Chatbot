using Chatbot.Models;

namespace Chatbot.UI;

/// <summary>Balonları alt alta dizen kaydırılabilir alan: kullanıcı sağda, bot solda.</summary>
internal sealed class SohbetPaneli : Panel
{
    private const string BosMetin =
        "Sohbete başlamak için aşağıya bir mesaj yazın.\nEnter: gönder   •   Shift+Enter: yeni satır   •   /temizle: yeni sohbet";

    /// <summary>Kaydırılabilir, titremeyen boş bir sohbet alanı oluşturur.</summary>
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

    /// <summary>Sohbetin parçası olmayan kısa bir bilgiyi (ör. rol değişikliği) ortada gri yazıyla gösterir.</summary>
    public void BilgiEkle(string metin)
    {
        Controls.Add(new Label
        {
            AutoSize = true,
            ForeColor = Renkler.SolukYazi,
            Text = metin,
            TextAlign = ContentAlignment.MiddleCenter,
            UseMnemonic = false
        });
        EnAltaKaydir();
    }

    /// <summary>Paneldekileri silip verilen mesajları gösterir.</summary>
    public void MesajlariGoster(IEnumerable<Mesaj> mesajlar)
    {
        // Yerleşim her balonda değil, hepsi eklendikten sonra bir kez hesaplanır.
        SuspendLayout();
        Temizle();
        Controls.AddRange(mesajlar.Select(m => new MesajBalonu(m)).ToArray());
        ResumeLayout(true);
        EnAltaKaydir();
    }

    /// <summary>Gönderilemeyen mesajın balonunu kaldırır.</summary>
    public void BalonuKaldir(MesajBalonu balon)
    {
        Controls.Remove(balon);
        balon.Dispose();
        EnAltaKaydir();
    }

    /// <summary>Tüm balonları ve bilgi notlarını kaldırır.</summary>
    public void Temizle()
    {
        // Controls.Clear kontrolleri yok etmez; bellekte kalmasınlar diye tek tek Dispose edilir.
        foreach (Control oge in Controls.Cast<Control>().ToArray())
            oge.Dispose();
        Invalidate();
    }

    /// <summary>
    /// Balon eklenince, silinince ya da pencere boyutu değişince çağrılır. Balonlar önce dizilir ki
    /// temel sınıf kaydırma çubuklarını yeni konumlara göre hesaplasın.
    /// </summary>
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

    /// <summary>Her öğenin boyutunu ve yerini yukarıdan aşağıya hesaplar.</summary>
    private void BalonlariDiz()
    {
        // Dikey çubuğun yeri baştan ayrılır; çubuk sonradan çıkınca balonlar taşıp yatay çubuk oluşturmaz.
        int genislik = Width - SystemInformation.VerticalScrollBarWidth;

        // Balon, satırın en fazla dörtte üçünü kaplar; böylece kimin yazdığı konumundan anlaşılır.
        int enFazlaGenislik = Math.Max(LogicalToDeviceUnits(120), genislik * 3 / 4);

        // Balonları taşımak yeni bir yerleşim başlatmasın.
        SuspendLayout();
        AutoScrollMargin = new Size(0, Bosluk);

        // AutoScrollPosition kaydırılmış alanda negatiftir; konumlar buna göre hesaplanmalıdır.
        int ust = Bosluk + AutoScrollPosition.Y;
        foreach (Control oge in Controls)
        {
            int sol;
            if (oge is MesajBalonu balon)
            {
                balon.BoyutuAyarla(enFazlaGenislik);
                sol = balon.KullanicininMi ? genislik - balon.Width - Bosluk : Bosluk;
            }
            else
            {
                // Bilgi notu: satırda ortalanır.
                oge.MaximumSize = new Size(enFazlaGenislik, 0);
                sol = (genislik - oge.Width) / 2;
            }

            oge.Location = new Point(sol, ust);
            ust += oge.Height + Bosluk;
        }

        ResumeLayout(false);
    }

    private void EnAltaKaydir()
    {
        AutoScrollPosition = new Point(0, DisplayRectangle.Height);
        Invalidate();
    }
}
