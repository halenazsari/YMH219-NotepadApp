#nullable disable

namespace NotepadApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.dosyaMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.yeniNotMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kaydetMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.silMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dosyaAyirici1 = new System.Windows.Forms.ToolStripSeparator();
            this.txtDisaAktarMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jsonIceAktarMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jsonYedekleMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dosyadanYenidenYukleMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.veriKlasoruMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dosyaAyirici2 = new System.Windows.Forms.ToolStripSeparator();
            this.cikisMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bicimMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.kalinMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.italikMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.altiCiziliMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bicimAyirici = new System.Windows.Forms.ToolStripSeparator();
            this.yaziTipiMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yaziRengiMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bicimiTemizleMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yardimMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.hakkindaMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.durumLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.dosyaYoluLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.notlarListBox = new System.Windows.Forms.ListBox();
            this.notSayisiLabel = new System.Windows.Forms.Label();
            this.kategoriFiltreComboBox = new System.Windows.Forms.ComboBox();
            this.aramaTextBox = new System.Windows.Forms.TextBox();
            this.notlarBaslikLabel = new System.Windows.Forms.Label();
            this.icerikRichTextBox = new System.Windows.Forms.RichTextBox();
            this.tarihLabel = new System.Windows.Forms.Label();
            this.butonPaneli = new System.Windows.Forms.FlowLayoutPanel();
            this.yeniButton = new System.Windows.Forms.Button();
            this.kaydetButton = new System.Windows.Forms.Button();
            this.silButton = new System.Windows.Forms.Button();
            this.txtDisaAktarButton = new System.Windows.Forms.Button();
            this.ustBilgiPaneli = new System.Windows.Forms.TableLayoutPanel();
            this.baslikLabel = new System.Windows.Forms.Label();
            this.baslikTextBox = new System.Windows.Forms.TextBox();
            this.kategoriLabel = new System.Windows.Forms.Label();
            this.kategoriComboBox = new System.Windows.Forms.ComboBox();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.butonPaneli.SuspendLayout();
            this.ustBilgiPaneli.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaMenu,
            this.bicimMenu,
            this.yardimMenu});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(984, 24);
            this.menuStrip.TabIndex = 0;
            //
            // dosyaMenu
            //
            this.dosyaMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yeniNotMenuItem,
            this.kaydetMenuItem,
            this.silMenuItem,
            this.dosyaAyirici1,
            this.txtDisaAktarMenuItem,
            this.jsonIceAktarMenuItem,
            this.jsonYedekleMenuItem,
            this.dosyadanYenidenYukleMenuItem,
            this.veriKlasoruMenuItem,
            this.dosyaAyirici2,
            this.cikisMenuItem});
            this.dosyaMenu.Name = "dosyaMenu";
            this.dosyaMenu.Text = "&Dosya";
            //
            // yeniNotMenuItem
            //
            this.yeniNotMenuItem.Name = "yeniNotMenuItem";
            this.yeniNotMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.yeniNotMenuItem.Text = "&Yeni Not";
            this.yeniNotMenuItem.Click += new System.EventHandler(this.yeniButton_Click);
            //
            // kaydetMenuItem
            //
            this.kaydetMenuItem.Name = "kaydetMenuItem";
            this.kaydetMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.kaydetMenuItem.Text = "&Kaydet";
            this.kaydetMenuItem.Click += new System.EventHandler(this.kaydetButton_Click);
            //
            // silMenuItem
            //
            this.silMenuItem.Name = "silMenuItem";
            this.silMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.silMenuItem.Text = "&Sil";
            this.silMenuItem.Click += new System.EventHandler(this.silButton_Click);
            //
            // txtDisaAktarMenuItem
            //
            this.txtDisaAktarMenuItem.Name = "txtDisaAktarMenuItem";
            this.txtDisaAktarMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.txtDisaAktarMenuItem.Text = "Notu .txt Olarak Dışa &Aktar...";
            this.txtDisaAktarMenuItem.Click += new System.EventHandler(this.txtDisaAktarButton_Click);
            //
            // jsonIceAktarMenuItem
            //
            this.jsonIceAktarMenuItem.Name = "jsonIceAktarMenuItem";
            this.jsonIceAktarMenuItem.Text = "JSON Dosyasından &İçe Aktar...";
            this.jsonIceAktarMenuItem.Click += new System.EventHandler(this.jsonIceAktarMenuItem_Click);
            //
            // jsonYedekleMenuItem
            //
            this.jsonYedekleMenuItem.Name = "jsonYedekleMenuItem";
            this.jsonYedekleMenuItem.Text = "Tüm Notları JSON Olarak &Yedekle...";
            this.jsonYedekleMenuItem.Click += new System.EventHandler(this.jsonYedekleMenuItem_Click);
            //
            // dosyadanYenidenYukleMenuItem
            //
            this.dosyadanYenidenYukleMenuItem.Name = "dosyadanYenidenYukleMenuItem";
            this.dosyadanYenidenYukleMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.dosyadanYenidenYukleMenuItem.Text = "Dosyadan &Yeniden Yükle";
            this.dosyadanYenidenYukleMenuItem.Click += new System.EventHandler(this.dosyadanYenidenYukleMenuItem_Click);
            //
            // veriKlasoruMenuItem
            //
            this.veriKlasoruMenuItem.Name = "veriKlasoruMenuItem";
            this.veriKlasoruMenuItem.Text = "Veri Klasörünü &Aç";
            this.veriKlasoruMenuItem.Click += new System.EventHandler(this.veriKlasoruMenuItem_Click);
            //
            // cikisMenuItem
            //
            this.cikisMenuItem.Name = "cikisMenuItem";
            this.cikisMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.cikisMenuItem.Text = "Çı&kış";
            this.cikisMenuItem.Click += new System.EventHandler(this.cikisMenuItem_Click);
            //
            // bicimMenu
            //
            this.bicimMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kalinMenuItem,
            this.italikMenuItem,
            this.altiCiziliMenuItem,
            this.bicimAyirici,
            this.yaziTipiMenuItem,
            this.yaziRengiMenuItem,
            this.bicimiTemizleMenuItem});
            this.bicimMenu.Name = "bicimMenu";
            this.bicimMenu.Text = "&Biçim";
            //
            // kalinMenuItem
            //
            this.kalinMenuItem.Name = "kalinMenuItem";
            this.kalinMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.kalinMenuItem.Text = "&Kalın";
            this.kalinMenuItem.Click += new System.EventHandler(this.kalinMenuItem_Click);
            //
            // italikMenuItem
            //
            this.italikMenuItem.Name = "italikMenuItem";
            this.italikMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I)));
            this.italikMenuItem.Text = "&İtalik";
            this.italikMenuItem.Click += new System.EventHandler(this.italikMenuItem_Click);
            //
            // altiCiziliMenuItem
            //
            this.altiCiziliMenuItem.Name = "altiCiziliMenuItem";
            this.altiCiziliMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.altiCiziliMenuItem.Text = "&Altı Çizili";
            this.altiCiziliMenuItem.Click += new System.EventHandler(this.altiCiziliMenuItem_Click);
            //
            // yaziTipiMenuItem
            //
            this.yaziTipiMenuItem.Name = "yaziTipiMenuItem";
            this.yaziTipiMenuItem.Text = "&Yazı Tipi...";
            this.yaziTipiMenuItem.Click += new System.EventHandler(this.yaziTipiMenuItem_Click);
            //
            // yaziRengiMenuItem
            //
            this.yaziRengiMenuItem.Name = "yaziRengiMenuItem";
            this.yaziRengiMenuItem.Text = "Yazı &Rengi...";
            this.yaziRengiMenuItem.Click += new System.EventHandler(this.yaziRengiMenuItem_Click);
            //
            // bicimiTemizleMenuItem
            //
            this.bicimiTemizleMenuItem.Name = "bicimiTemizleMenuItem";
            this.bicimiTemizleMenuItem.Text = "Biçimi &Temizle";
            this.bicimiTemizleMenuItem.Click += new System.EventHandler(this.bicimiTemizleMenuItem_Click);
            //
            // yardimMenu
            //
            this.yardimMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hakkindaMenuItem});
            this.yardimMenu.Name = "yardimMenu";
            this.yardimMenu.Text = "&Yardım";
            //
            // hakkindaMenuItem
            //
            this.hakkindaMenuItem.Name = "hakkindaMenuItem";
            this.hakkindaMenuItem.Text = "&Hakkında";
            this.hakkindaMenuItem.Click += new System.EventHandler(this.hakkindaMenuItem_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.durumLabel,
            this.dosyaYoluLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 589);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(984, 22);
            this.statusStrip.TabIndex = 2;
            //
            // durumLabel
            //
            this.durumLabel.Name = "durumLabel";
            this.durumLabel.Spring = true;
            this.durumLabel.Text = "Hazır";
            this.durumLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dosyaYoluLabel
            //
            this.dosyaYoluLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.dosyaYoluLabel.Name = "dosyaYoluLabel";
            this.dosyaYoluLabel.Text = "";
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer.Location = new System.Drawing.Point(0, 24);
            this.splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.notlarListBox);
            this.splitContainer.Panel1.Controls.Add(this.notSayisiLabel);
            this.splitContainer.Panel1.Controls.Add(this.kategoriFiltreComboBox);
            this.splitContainer.Panel1.Controls.Add(this.aramaTextBox);
            this.splitContainer.Panel1.Controls.Add(this.notlarBaslikLabel);
            this.splitContainer.Panel1.Padding = new System.Windows.Forms.Padding(8);
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.icerikRichTextBox);
            this.splitContainer.Panel2.Controls.Add(this.tarihLabel);
            this.splitContainer.Panel2.Controls.Add(this.butonPaneli);
            this.splitContainer.Panel2.Controls.Add(this.ustBilgiPaneli);
            this.splitContainer.Panel2.Padding = new System.Windows.Forms.Padding(8);
            this.splitContainer.Size = new System.Drawing.Size(984, 565);
            this.splitContainer.SplitterDistance = 320;
            this.splitContainer.TabIndex = 1;
            //
            // notlarListBox
            //
            this.notlarListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.notlarListBox.FormattingEnabled = true;
            this.notlarListBox.IntegralHeight = false;
            this.notlarListBox.ItemHeight = 15;
            this.notlarListBox.Location = new System.Drawing.Point(8, 87);
            this.notlarListBox.Name = "notlarListBox";
            this.notlarListBox.Size = new System.Drawing.Size(304, 451);
            this.notlarListBox.TabIndex = 3;
            this.notlarListBox.SelectedIndexChanged += new System.EventHandler(this.notlarListBox_SelectedIndexChanged);
            //
            // notSayisiLabel
            //
            this.notSayisiLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.notSayisiLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.notSayisiLabel.Location = new System.Drawing.Point(8, 538);
            this.notSayisiLabel.Name = "notSayisiLabel";
            this.notSayisiLabel.Size = new System.Drawing.Size(304, 19);
            this.notSayisiLabel.TabIndex = 4;
            this.notSayisiLabel.Text = "0 not";
            this.notSayisiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // kategoriFiltreComboBox
            //
            this.kategoriFiltreComboBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.kategoriFiltreComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.kategoriFiltreComboBox.FormattingEnabled = true;
            this.kategoriFiltreComboBox.Location = new System.Drawing.Point(8, 64);
            this.kategoriFiltreComboBox.Name = "kategoriFiltreComboBox";
            this.kategoriFiltreComboBox.Size = new System.Drawing.Size(304, 23);
            this.kategoriFiltreComboBox.TabIndex = 2;
            this.toolTip.SetToolTip(this.kategoriFiltreComboBox, "Notları kategoriye göre filtrele");
            this.kategoriFiltreComboBox.SelectedIndexChanged += new System.EventHandler(this.filtre_Changed);
            //
            // aramaTextBox
            //
            this.aramaTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.aramaTextBox.Location = new System.Drawing.Point(8, 41);
            this.aramaTextBox.Name = "aramaTextBox";
            this.aramaTextBox.PlaceholderText = "🔍 Başlık, içerik veya kategoride ara...";
            this.aramaTextBox.Size = new System.Drawing.Size(304, 23);
            this.aramaTextBox.TabIndex = 1;
            this.aramaTextBox.TextChanged += new System.EventHandler(this.filtre_Changed);
            //
            // notlarBaslikLabel
            //
            this.notlarBaslikLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.notlarBaslikLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.notlarBaslikLabel.Location = new System.Drawing.Point(8, 8);
            this.notlarBaslikLabel.Name = "notlarBaslikLabel";
            this.notlarBaslikLabel.Size = new System.Drawing.Size(304, 33);
            this.notlarBaslikLabel.TabIndex = 0;
            this.notlarBaslikLabel.Text = "Notlarım";
            this.notlarBaslikLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // icerikRichTextBox
            //
            this.icerikRichTextBox.AcceptsTab = true;
            this.icerikRichTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.icerikRichTextBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.icerikRichTextBox.Location = new System.Drawing.Point(8, 70);
            this.icerikRichTextBox.Name = "icerikRichTextBox";
            this.icerikRichTextBox.Size = new System.Drawing.Size(644, 430);
            this.icerikRichTextBox.TabIndex = 1;
            this.icerikRichTextBox.Text = "";
            this.icerikRichTextBox.TextChanged += new System.EventHandler(this.editor_Changed);
            //
            // tarihLabel
            //
            this.tarihLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tarihLabel.ForeColor = System.Drawing.SystemColors.GrayText;
            this.tarihLabel.Location = new System.Drawing.Point(8, 500);
            this.tarihLabel.Name = "tarihLabel";
            this.tarihLabel.Size = new System.Drawing.Size(644, 20);
            this.tarihLabel.TabIndex = 2;
            this.tarihLabel.Text = "Yeni not";
            this.tarihLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // butonPaneli
            //
            this.butonPaneli.AutoSize = true;
            this.butonPaneli.Controls.Add(this.yeniButton);
            this.butonPaneli.Controls.Add(this.kaydetButton);
            this.butonPaneli.Controls.Add(this.silButton);
            this.butonPaneli.Controls.Add(this.txtDisaAktarButton);
            this.butonPaneli.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.butonPaneli.Location = new System.Drawing.Point(8, 520);
            this.butonPaneli.Name = "butonPaneli";
            this.butonPaneli.Size = new System.Drawing.Size(644, 37);
            this.butonPaneli.TabIndex = 3;
            //
            // yeniButton
            //
            this.yeniButton.AutoSize = true;
            this.yeniButton.Location = new System.Drawing.Point(3, 3);
            this.yeniButton.MinimumSize = new System.Drawing.Size(100, 31);
            this.yeniButton.Name = "yeniButton";
            this.yeniButton.Size = new System.Drawing.Size(100, 31);
            this.yeniButton.TabIndex = 0;
            this.yeniButton.Text = "Yeni Not";
            this.toolTip.SetToolTip(this.yeniButton, "Yeni boş not (Ctrl+N)");
            this.yeniButton.UseVisualStyleBackColor = true;
            this.yeniButton.Click += new System.EventHandler(this.yeniButton_Click);
            //
            // kaydetButton
            //
            this.kaydetButton.AutoSize = true;
            this.kaydetButton.Location = new System.Drawing.Point(109, 3);
            this.kaydetButton.MinimumSize = new System.Drawing.Size(100, 31);
            this.kaydetButton.Name = "kaydetButton";
            this.kaydetButton.Size = new System.Drawing.Size(100, 31);
            this.kaydetButton.TabIndex = 1;
            this.kaydetButton.Text = "Kaydet";
            this.toolTip.SetToolTip(this.kaydetButton, "Notu kaydet (Ctrl+S)");
            this.kaydetButton.UseVisualStyleBackColor = true;
            this.kaydetButton.Click += new System.EventHandler(this.kaydetButton_Click);
            //
            // silButton
            //
            this.silButton.AutoSize = true;
            this.silButton.Location = new System.Drawing.Point(215, 3);
            this.silButton.MinimumSize = new System.Drawing.Size(100, 31);
            this.silButton.Name = "silButton";
            this.silButton.Size = new System.Drawing.Size(100, 31);
            this.silButton.TabIndex = 2;
            this.silButton.Text = "Sil";
            this.toolTip.SetToolTip(this.silButton, "Seçili notu sil (Ctrl+D)");
            this.silButton.UseVisualStyleBackColor = true;
            this.silButton.Click += new System.EventHandler(this.silButton_Click);
            //
            // txtDisaAktarButton
            //
            this.txtDisaAktarButton.AutoSize = true;
            this.txtDisaAktarButton.Location = new System.Drawing.Point(321, 3);
            this.txtDisaAktarButton.MinimumSize = new System.Drawing.Size(100, 31);
            this.txtDisaAktarButton.Name = "txtDisaAktarButton";
            this.txtDisaAktarButton.Size = new System.Drawing.Size(130, 31);
            this.txtDisaAktarButton.TabIndex = 3;
            this.txtDisaAktarButton.Text = ".txt Dışa Aktar";
            this.toolTip.SetToolTip(this.txtDisaAktarButton, "Seçili notu düz metin dosyası olarak kaydet (Ctrl+E)");
            this.txtDisaAktarButton.UseVisualStyleBackColor = true;
            this.txtDisaAktarButton.Click += new System.EventHandler(this.txtDisaAktarButton_Click);
            //
            // ustBilgiPaneli
            //
            this.ustBilgiPaneli.AutoSize = true;
            this.ustBilgiPaneli.ColumnCount = 2;
            this.ustBilgiPaneli.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.ustBilgiPaneli.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.ustBilgiPaneli.Controls.Add(this.baslikLabel, 0, 0);
            this.ustBilgiPaneli.Controls.Add(this.baslikTextBox, 1, 0);
            this.ustBilgiPaneli.Controls.Add(this.kategoriLabel, 0, 1);
            this.ustBilgiPaneli.Controls.Add(this.kategoriComboBox, 1, 1);
            this.ustBilgiPaneli.Dock = System.Windows.Forms.DockStyle.Top;
            this.ustBilgiPaneli.Location = new System.Drawing.Point(8, 8);
            this.ustBilgiPaneli.Name = "ustBilgiPaneli";
            this.ustBilgiPaneli.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.ustBilgiPaneli.RowCount = 2;
            this.ustBilgiPaneli.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ustBilgiPaneli.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.ustBilgiPaneli.Size = new System.Drawing.Size(644, 62);
            this.ustBilgiPaneli.TabIndex = 0;
            //
            // baslikLabel
            //
            this.baslikLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.baslikLabel.AutoSize = true;
            this.baslikLabel.Name = "baslikLabel";
            this.baslikLabel.TabIndex = 0;
            this.baslikLabel.Text = "Başlık:";
            //
            // baslikTextBox
            //
            this.baslikTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.baslikTextBox.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.baslikTextBox.MaxLength = 200;
            this.baslikTextBox.Name = "baslikTextBox";
            this.baslikTextBox.PlaceholderText = "Not başlığı";
            this.baslikTextBox.TabIndex = 1;
            this.baslikTextBox.TextChanged += new System.EventHandler(this.editor_Changed);
            //
            // kategoriLabel
            //
            this.kategoriLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.kategoriLabel.AutoSize = true;
            this.kategoriLabel.Name = "kategoriLabel";
            this.kategoriLabel.TabIndex = 2;
            this.kategoriLabel.Text = "Kategori:";
            //
            // kategoriComboBox
            //
            this.kategoriComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kategoriComboBox.FormattingEnabled = true;
            this.kategoriComboBox.MaxLength = 50;
            this.kategoriComboBox.Name = "kategoriComboBox";
            this.kategoriComboBox.TabIndex = 3;
            this.toolTip.SetToolTip(this.kategoriComboBox, "Listeden seçin veya yeni bir kategori yazın");
            this.kategoriComboBox.TextChanged += new System.EventHandler(this.editor_Changed);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 611);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(720, 450);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Not Defteri";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel1.PerformLayout();
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.butonPaneli.ResumeLayout(false);
            this.butonPaneli.PerformLayout();
            this.ustBilgiPaneli.ResumeLayout(false);
            this.ustBilgiPaneli.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem dosyaMenu;
        private System.Windows.Forms.ToolStripMenuItem yeniNotMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kaydetMenuItem;
        private System.Windows.Forms.ToolStripMenuItem silMenuItem;
        private System.Windows.Forms.ToolStripSeparator dosyaAyirici1;
        private System.Windows.Forms.ToolStripMenuItem txtDisaAktarMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jsonIceAktarMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jsonYedekleMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dosyadanYenidenYukleMenuItem;
        private System.Windows.Forms.ToolStripMenuItem veriKlasoruMenuItem;
        private System.Windows.Forms.ToolStripSeparator dosyaAyirici2;
        private System.Windows.Forms.ToolStripMenuItem cikisMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bicimMenu;
        private System.Windows.Forms.ToolStripMenuItem kalinMenuItem;
        private System.Windows.Forms.ToolStripMenuItem italikMenuItem;
        private System.Windows.Forms.ToolStripMenuItem altiCiziliMenuItem;
        private System.Windows.Forms.ToolStripSeparator bicimAyirici;
        private System.Windows.Forms.ToolStripMenuItem yaziTipiMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yaziRengiMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bicimiTemizleMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yardimMenu;
        private System.Windows.Forms.ToolStripMenuItem hakkindaMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel durumLabel;
        private System.Windows.Forms.ToolStripStatusLabel dosyaYoluLabel;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.ListBox notlarListBox;
        private System.Windows.Forms.Label notSayisiLabel;
        private System.Windows.Forms.ComboBox kategoriFiltreComboBox;
        private System.Windows.Forms.TextBox aramaTextBox;
        private System.Windows.Forms.Label notlarBaslikLabel;
        private System.Windows.Forms.RichTextBox icerikRichTextBox;
        private System.Windows.Forms.Label tarihLabel;
        private System.Windows.Forms.FlowLayoutPanel butonPaneli;
        private System.Windows.Forms.Button yeniButton;
        private System.Windows.Forms.Button kaydetButton;
        private System.Windows.Forms.Button silButton;
        private System.Windows.Forms.Button txtDisaAktarButton;
        private System.Windows.Forms.TableLayoutPanel ustBilgiPaneli;
        private System.Windows.Forms.Label baslikLabel;
        private System.Windows.Forms.TextBox baslikTextBox;
        private System.Windows.Forms.Label kategoriLabel;
        private System.Windows.Forms.ComboBox kategoriComboBox;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
