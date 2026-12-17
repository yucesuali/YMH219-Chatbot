namespace Chatbot.UI;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null!;

    private FlowLayoutPanel pnlUst;
    private Label lblRol;
    private ComboBox cmbRol;
    private Label lblModelSecimi;
    private ComboBox cmbModel;
    private Button btnYeni;
    private Button btnKaydet;
    private Button btnAc;
    private TableLayoutPanel tblAna;
    private SohbetPaneli pnlSohbet;
    private Label lblYaziyor;
    private TableLayoutPanel tblHata;
    private Label lblHata;
    private Button btnTekrarDene;
    private TableLayoutPanel tblGiris;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Button btnDurdur;
    private StatusStrip durumCubugu;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblModel;
    private ToolStripStatusLabel lblMesajSayisi;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlUst = new FlowLayoutPanel();
        lblRol = new Label();
        cmbRol = new ComboBox();
        lblModelSecimi = new Label();
        cmbModel = new ComboBox();
        btnYeni = new Button();
        btnKaydet = new Button();
        btnAc = new Button();
        tblAna = new TableLayoutPanel();
        pnlSohbet = new SohbetPaneli();
        lblYaziyor = new Label();
        tblHata = new TableLayoutPanel();
        lblHata = new Label();
        btnTekrarDene = new Button();
        tblGiris = new TableLayoutPanel();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        btnDurdur = new Button();
        durumCubugu = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblModel = new ToolStripStatusLabel();
        lblMesajSayisi = new ToolStripStatusLabel();
        pnlUst.SuspendLayout();
        tblAna.SuspendLayout();
        tblHata.SuspendLayout();
        tblGiris.SuspendLayout();
        durumCubugu.SuspendLayout();
        SuspendLayout();

        // tblAna: yukarıdan aşağıya sohbet, "yazıyor" göstergesi, hata şeridi, giriş alanı
        tblAna.ColumnCount = 1;
        tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblAna.RowCount = 4;
        tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblAna.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tblAna.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblAna.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
        tblAna.Controls.Add(pnlSohbet, 0, 0);
        tblAna.Controls.Add(lblYaziyor, 0, 1);
        tblAna.Controls.Add(tblHata, 0, 2);
        tblAna.Controls.Add(tblGiris, 0, 3);
        tblAna.Dock = DockStyle.Fill;

        // pnlUst: sohbet seçenekleri
        pnlUst.BackColor = Renkler.AltZemin;
        pnlUst.Controls.Add(lblRol);
        pnlUst.Controls.Add(cmbRol);
        pnlUst.Controls.Add(lblModelSecimi);
        pnlUst.Controls.Add(cmbModel);
        pnlUst.Controls.Add(btnYeni);
        pnlUst.Controls.Add(btnKaydet);
        pnlUst.Controls.Add(btnAc);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Padding = new Padding(8, 6, 8, 6);
        pnlUst.Size = new Size(884, 48);
        pnlUst.WrapContents = false;

        // lblRol
        lblRol.Anchor = AnchorStyles.Left;
        lblRol.AutoSize = true;
        lblRol.Margin = new Padding(4, 0, 0, 0);
        lblRol.Text = "Rol:";

        // cmbRol
        cmbRol.AccessibleName = "Bot rolü";
        cmbRol.Anchor = AnchorStyles.Left;
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Size = new Size(190, 25);
        cmbRol.TabIndex = 0;

        // lblModelSecimi
        lblModelSecimi.Anchor = AnchorStyles.Left;
        lblModelSecimi.AutoSize = true;
        lblModelSecimi.Margin = new Padding(10, 0, 0, 0);
        lblModelSecimi.Text = "Model:";

        // cmbModel
        cmbModel.AccessibleName = "Dil modeli";
        cmbModel.Anchor = AnchorStyles.Left;
        cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModel.Size = new Size(180, 25);
        cmbModel.TabIndex = 1;

        // btnYeni
        btnYeni.Anchor = AnchorStyles.Left;
        btnYeni.Margin = new Padding(12, 0, 0, 0);
        btnYeni.Size = new Size(110, 32);
        btnYeni.TabIndex = 2;
        btnYeni.Text = "Yeni sohbet";

        // btnKaydet
        btnKaydet.Anchor = AnchorStyles.Left;
        btnKaydet.Margin = new Padding(6, 0, 0, 0);
        btnKaydet.Size = new Size(80, 32);
        btnKaydet.TabIndex = 3;
        btnKaydet.Text = "Kaydet";

        // btnAc
        btnAc.Anchor = AnchorStyles.Left;
        btnAc.Margin = new Padding(6, 0, 0, 0);
        btnAc.Size = new Size(60, 32);
        btnAc.TabIndex = 4;
        btnAc.Text = "Aç";

        // pnlSohbet
        pnlSohbet.Dock = DockStyle.Fill;
        pnlSohbet.Margin = Padding.Empty;

        // lblYaziyor: yer değişmesin diye satır hep durur, yalnızca metni değişir
        lblYaziyor.BackColor = Renkler.Zemin;
        lblYaziyor.Dock = DockStyle.Fill;
        lblYaziyor.ForeColor = Renkler.SolukYazi;
        lblYaziyor.Margin = Padding.Empty;
        lblYaziyor.Padding = new Padding(12, 0, 0, 0);
        lblYaziyor.TextAlign = ContentAlignment.MiddleLeft;

        // tblHata: hata olduğunda görünen kırmızı şerit
        tblHata.BackColor = Renkler.HataZemini;
        tblHata.ColumnCount = 2;
        tblHata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblHata.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
        tblHata.RowCount = 1;
        tblHata.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblHata.Controls.Add(lblHata, 0, 0);
        tblHata.Controls.Add(btnTekrarDene, 1, 0);
        tblHata.Dock = DockStyle.Fill;
        tblHata.Margin = Padding.Empty;
        tblHata.Size = new Size(884, 56);
        tblHata.Visible = false;

        // lblHata
        lblHata.AutoEllipsis = true;
        lblHata.Dock = DockStyle.Fill;
        lblHata.ForeColor = Renkler.HataYazisi;
        lblHata.Margin = new Padding(12, 4, 4, 4);
        lblHata.TextAlign = ContentAlignment.MiddleLeft;
        lblHata.UseMnemonic = false;

        // btnTekrarDene
        btnTekrarDene.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnTekrarDene.BackColor = Color.White;
        btnTekrarDene.FlatStyle = FlatStyle.Flat;
        btnTekrarDene.ForeColor = Renkler.HataYazisi;
        btnTekrarDene.Margin = new Padding(4, 4, 12, 4);
        btnTekrarDene.Size = new Size(110, 34);
        btnTekrarDene.Text = "Tekrar dene";

        // tblGiris: solda mesaj kutusu, sağda düğmeler
        tblGiris.BackColor = Renkler.AltZemin;
        tblGiris.ColumnCount = 2;
        tblGiris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblGiris.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        tblGiris.RowCount = 2;
        tblGiris.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblGiris.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblGiris.Controls.Add(txtMesaj, 0, 0);
        tblGiris.Controls.Add(btnGonder, 1, 0);
        tblGiris.Controls.Add(btnDurdur, 1, 1);
        tblGiris.SetRowSpan(txtMesaj, 2);
        tblGiris.Dock = DockStyle.Fill;
        tblGiris.Margin = Padding.Empty;
        tblGiris.Padding = new Padding(8);

        // txtMesaj
        txtMesaj.AccessibleName = "Mesaj";
        txtMesaj.BorderStyle = BorderStyle.FixedSingle;
        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Margin = new Padding(4);
        txtMesaj.Multiline = true;
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.TabIndex = 0;

        // btnGonder
        btnGonder.Dock = DockStyle.Fill;
        btnGonder.Margin = new Padding(4);
        btnGonder.TabIndex = 1;
        btnGonder.Text = "Gönder";

        // btnDurdur
        btnDurdur.Dock = DockStyle.Fill;
        btnDurdur.Enabled = false;
        btnDurdur.Margin = new Padding(4);
        btnDurdur.TabIndex = 2;
        btnDurdur.Text = "Durdur";

        // durumCubugu: solda son durum, sağda model adı ve mesaj sayısı
        durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum, lblModel, lblMesajSayisi });
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblModel.BorderSides = ToolStripStatusLabelBorderSides.Left;
        lblMesajSayisi.BorderSides = ToolStripStatusLabelBorderSides.Left;

        // AnaForm
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Renkler.Zemin;
        ClientSize = new Size(884, 611);
        Controls.Add(tblAna);
        Controls.Add(pnlUst);
        Controls.Add(durumCubugu);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(860, 450);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Sohbet Botu";
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        tblAna.ResumeLayout(false);
        tblHata.ResumeLayout(false);
        tblGiris.ResumeLayout(false);
        tblGiris.PerformLayout();
        durumCubugu.ResumeLayout(false);
        durumCubugu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
