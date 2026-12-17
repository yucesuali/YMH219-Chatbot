using Chatbot.Exceptions;
using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot.UI;

/// <summary>
/// Sohbet ekranı. Yalnızca IChatServisi'ni bilir; isteğin nasıl gönderildiğiyle ilgilenmez.
/// </summary>
public partial class AnaForm : Form
{
    private const string TemizleKomutu = "/temizle";
    private const string DosyaFiltresi = "Sohbet dosyası (*.json)|*.json";

    private readonly IChatServisi _servis;
    private CancellationTokenSource? _iptal; // null değilse istek sürüyor

    /// <summary>Servisi dışarıdan alır; listeleri doldurur ve düğme olaylarını bağlar.</summary>
    public AnaForm(IChatServisi servis)
    {
        _servis = servis;
        InitializeComponent();

        // Olaylar listeler doldurulduktan sonra bağlanır; ilk seçim "değişiklik" sayılmasın.
        cmbRol.Items.AddRange(BotRolu.Hepsi.ToArray());
        cmbRol.SelectedItem = _servis.Rol;
        cmbRol.SelectionChangeCommitted += (_, _) => RoluDegistir((BotRolu)cmbRol.SelectedItem!);

        cmbModel.Items.AddRange(_servis.Modeller.ToArray());
        cmbModel.SelectedItem = _servis.Model;
        cmbModel.SelectionChangeCommitted += (_, _) => ModeliDegistir((string)cmbModel.SelectedItem!);

        btnYeni.Click += (_, _) => YeniSohbet();
        btnKaydet.Click += (_, _) => SohbetiKaydet();
        btnAc.Click += (_, _) => SohbetAc();
        btnGonder.Click += async (_, _) => await GonderAsync();
        btnTekrarDene.Click += async (_, _) => await GonderAsync();
        btnDurdur.Click += (_, _) => _iptal?.Cancel();
        txtMesaj.KeyDown += TxtMesaj_KeyDown;
        FormClosing += (_, _) => _iptal?.Cancel();

        BilgileriGuncelle();
    }

    /// <summary>Enter gönderir; Shift+Enter'a karışılmaz, kutu yeni satır ekler.</summary>
    private void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Shift)
            return;

        e.SuppressKeyPress = true;

        // Tuş olayı bittikten sonra çalışır; yoksa /temizle'nin onay penceresi açılırken kutuya boş satır eklenir.
        BeginInvoke(async () => await GonderAsync());
    }

    /// <summary>Kutudaki mesajı gönderir, yanıtı balon olarak ekler; hata olursa şeritte gösterir.</summary>
    private async Task GonderAsync()
    {
        string metin = txtMesaj.Text.Trim();
        if (_iptal != null)
            return;

        if (metin.Length == 0)
        {
            lblDurum.Text = "Boş mesaj gönderilemez.";
            txtMesaj.Focus();
            return;
        }

        // Komutlar modele gönderilmez, uygulamada çalışır.
        if (metin.Equals(TemizleKomutu, StringComparison.OrdinalIgnoreCase))
        {
            txtMesaj.Clear();
            YeniSohbet();
            return;
        }

        MesajBalonu balon = pnlSohbet.MesajEkle(new Mesaj(MesajRolu.Kullanici, metin));
        txtMesaj.Clear();
        tblHata.Visible = false;
        lblDurum.Text = "Yanıt bekleniyor";
        _iptal = new CancellationTokenSource();
        MesgulAyarla(true);

        try
        {
            // await sırasında arayüz donmaz; yanıt gelince buradan devam edilir.
            Mesaj yanit = await _servis.MesajGonderAsync(metin, _iptal.Token);
            pnlSohbet.MesajEkle(yanit);
            lblDurum.Text = "Hazır";
        }
        catch (OperationCanceledException)
        {
            // Kullanıcı durdurdu: bu bir hata değildir, mesaj düzenlenip yeniden gönderilebilir.
            GonderimiGeriAl(balon, metin);
            lblDurum.Text = "İstek durduruldu";
        }
        catch (ChatServisiException ex)
        {
            GonderimiGeriAl(balon, metin);

            // Anahtar yanlışsa aynı isteği tekrarlamak işe yaramaz.
            HataGoster(ex.Message, tekrarDenenebilir: ex.Tur != HataTuru.YetkiYok);
        }
        catch (Exception ex)
        {
            // Öngörülmeyen bir hata da uygulamayı kapatmasın.
            GonderimiGeriAl(balon, metin);
            HataGoster($"Beklenmeyen bir hata oluştu: {ex.Message}", tekrarDenenebilir: true);
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
            MesgulAyarla(false);
        }
    }

    /// <summary>Seçilen rolü servise aktarır ve sohbette bildirir.</summary>
    private void RoluDegistir(BotRolu rol)
    {
        if (rol == _servis.Rol)
            return;

        _servis.Rol = rol;
        pnlSohbet.BilgiEkle($"Bot rolü \"{rol.Ad}\" olarak değiştirildi. Sonraki mesajdan itibaren geçerli.");
        txtMesaj.Focus();
    }

    /// <summary>Seçilen modeli servise aktarır ve sohbette bildirir.</summary>
    private void ModeliDegistir(string model)
    {
        if (model == _servis.Model)
            return;

        _servis.Model = model;
        pnlSohbet.BilgiEkle($"Model \"{model}\" olarak değiştirildi.");
        BilgileriGuncelle();
        txtMesaj.Focus();
    }

    /// <summary>Onay alarak geçmişi ve ekranı temizler.</summary>
    private void YeniSohbet()
    {
        if (_servis.Gecmis.Count > 0 && !OnayAl("Konuşma geçmişi silinecek. Yeni sohbet başlatılsın mı?"))
            return;

        _servis.GecmisiTemizle();
        pnlSohbet.Temizle();
        tblHata.Visible = false;
        lblDurum.Text = "Yeni sohbet başlatıldı";
        BilgileriGuncelle();
        txtMesaj.Focus();
    }

    /// <summary>Sohbeti kullanıcının seçtiği dosyaya yazar.</summary>
    private void SohbetiKaydet()
    {
        if (_servis.Gecmis.Count == 0)
        {
            lblDurum.Text = "Kaydedilecek mesaj yok.";
            return;
        }

        using var pencere = new SaveFileDialog
        {
            Title = "Sohbeti kaydet",
            Filter = DosyaFiltresi,
            FileName = $"sohbet-{DateTime.Now:yyyy-MM-dd-HHmm}.json"
        };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            SohbetDosyasi.Kaydet(pencere.FileName, new SohbetKaydi(_servis.Rol.Ad, _servis.Gecmis));
            lblDurum.Text = $"Kaydedildi: {Path.GetFileName(pencere.FileName)}";
        }
        catch (SohbetDosyasiException ex)
        {
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Kayıtlı sohbeti açar; konuşma kaldığı yerden sürdürülebilir.</summary>
    private void SohbetAc()
    {
        using var pencere = new OpenFileDialog { Title = "Sohbet aç", Filter = DosyaFiltresi };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            // Önce dosya okunur; bozuksa ekrandaki sohbet olduğu gibi kalır.
            SohbetKaydi kayit = SohbetDosyasi.Ac(pencere.FileName);
            if (_servis.Gecmis.Count > 0 && !OnayAl("Ekrandaki sohbetin yerine dosyadaki sohbet açılacak. Devam edilsin mi?"))
                return;

            _servis.GecmisiYukle(kayit.Mesajlar);
            _servis.Rol = BotRolu.Hepsi.FirstOrDefault(r => r.Ad == kayit.RolAdi) ?? _servis.Rol;
            cmbRol.SelectedItem = _servis.Rol;
            pnlSohbet.MesajlariGoster(_servis.Gecmis);
            tblHata.Visible = false;
            lblDurum.Text = $"Açıldı: {Path.GetFileName(pencere.FileName)}";
            BilgileriGuncelle();
            txtMesaj.Focus();
        }
        catch (SohbetDosyasiException ex)
        {
            MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Evet/Hayır sorar. Yanlışlıkla Enter'a basılınca geçmiş silinmesin diye varsayılan düğme "Hayır"dır.</summary>
    private bool OnayAl(string soru) =>
        MessageBox.Show(this, soru, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>İstek sürerken yeni gönderimi kapatır ve "yazıyor" göstergesini açar.</summary>
    private void MesgulAyarla(bool mesgul)
    {
        btnGonder.Enabled = !mesgul;
        btnDurdur.Enabled = mesgul;
        pnlUst.Enabled = !mesgul;
        txtMesaj.ReadOnly = mesgul;
        lblYaziyor.Text = mesgul ? "Bot yazıyor..." : "";
        BilgileriGuncelle();
        txtMesaj.Focus();
    }

    /// <summary>Servis başarısız mesajı geçmişten siler; ekran da aynı duruma döner, metin kutuya geri konur.</summary>
    private void GonderimiGeriAl(MesajBalonu balon, string metin)
    {
        pnlSohbet.BalonuKaldir(balon);
        txtMesaj.Text = metin;
        txtMesaj.SelectionStart = metin.Length;
    }

    /// <summary>Hatayı kırmızı şeritte gösterir.</summary>
    private void HataGoster(string mesaj, bool tekrarDenenebilir)
    {
        lblHata.Text = mesaj;
        btnTekrarDene.Visible = tekrarDenenebilir;
        tblHata.Visible = true;
        lblDurum.Text = "Mesaj gönderilemedi";
    }

    /// <summary>Durum çubuğundaki model adını ve mesaj sayısını yeniler.</summary>
    private void BilgileriGuncelle()
    {
        lblModel.Text = $"Model: {_servis.Model}";
        lblMesajSayisi.Text = $"Mesaj: {_servis.Gecmis.Count}";
    }
}
