namespace YMH219_NotepadApp;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.MenuStrip menuStrip;
    private System.Windows.Forms.ToolStripMenuItem mnuFile;
    private System.Windows.Forms.ToolStripMenuItem mnuNew;
    private System.Windows.Forms.ToolStripMenuItem mnuSaveFile;
    private System.Windows.Forms.ToolStripMenuItem mnuReload;
    private System.Windows.Forms.ToolStripSeparator mnuSeparator1;
    private System.Windows.Forms.ToolStripMenuItem mnuExport;
    private System.Windows.Forms.ToolStripSeparator mnuSeparator2;
    private System.Windows.Forms.ToolStripMenuItem mnuExit;
    private System.Windows.Forms.ToolStripMenuItem mnuFormat;
    private System.Windows.Forms.ToolStripMenuItem mnuBold;
    private System.Windows.Forms.ToolStripMenuItem mnuItalic;
    private System.Windows.Forms.ToolStripMenuItem mnuUnderline;

    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label lblFilter;
    private System.Windows.Forms.ComboBox cmbCategoryFilter;
    private System.Windows.Forms.ListBox lstNotes;
    private System.Windows.Forms.Button btnNew;
    private System.Windows.Forms.Button btnDelete;

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.TextBox txtTitle;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Button btnBold;
    private System.Windows.Forms.Button btnItalic;
    private System.Windows.Forms.Button btnUnderline;
    private System.Windows.Forms.Button btnColor;
    private System.Windows.Forms.RichTextBox rtbContent;
    private System.Windows.Forms.Label lblDates;
    private System.Windows.Forms.Button btnSaveNote;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.CheckBox chkAutoSave;

    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    private System.Windows.Forms.ToolStripStatusLabel lblCount;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.menuStrip = new System.Windows.Forms.MenuStrip();
        this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuNew = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuSaveFile = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReload = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        this.mnuExport = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuSeparator2 = new System.Windows.Forms.ToolStripSeparator();
        this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuFormat = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuBold = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuItalic = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuUnderline = new System.Windows.Forms.ToolStripMenuItem();
        this.lblSearch = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.lblFilter = new System.Windows.Forms.Label();
        this.cmbCategoryFilter = new System.Windows.Forms.ComboBox();
        this.lstNotes = new System.Windows.Forms.ListBox();
        this.btnNew = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.txtTitle = new System.Windows.Forms.TextBox();
        this.lblCategory = new System.Windows.Forms.Label();
        this.cmbCategory = new System.Windows.Forms.ComboBox();
        this.btnBold = new System.Windows.Forms.Button();
        this.btnItalic = new System.Windows.Forms.Button();
        this.btnUnderline = new System.Windows.Forms.Button();
        this.btnColor = new System.Windows.Forms.Button();
        this.rtbContent = new System.Windows.Forms.RichTextBox();
        this.lblDates = new System.Windows.Forms.Label();
        this.btnSaveNote = new System.Windows.Forms.Button();
        this.btnExport = new System.Windows.Forms.Button();
        this.chkAutoSave = new System.Windows.Forms.CheckBox();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblCount = new System.Windows.Forms.ToolStripStatusLabel();
        this.menuStrip.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        //
        // menuStrip
        //
        this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuFormat
        });
        this.menuStrip.Location = new System.Drawing.Point(0, 0);
        this.menuStrip.Name = "menuStrip";
        this.menuStrip.Size = new System.Drawing.Size(960, 24);
        this.menuStrip.TabIndex = 0;
        //
        // mnuFile
        //
        this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNew,
            this.mnuSaveFile,
            this.mnuReload,
            this.mnuSeparator1,
            this.mnuExport,
            this.mnuSeparator2,
            this.mnuExit
        });
        this.mnuFile.Name = "mnuFile";
        this.mnuFile.Text = "&Dosya";
        //
        // mnuNew
        //
        this.mnuNew.Name = "mnuNew";
        this.mnuNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
        this.mnuNew.Text = "Yeni Not";
        this.mnuNew.Click += new System.EventHandler(this.btnNew_Click);
        //
        // mnuSaveFile
        //
        this.mnuSaveFile.Name = "mnuSaveFile";
        this.mnuSaveFile.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
        this.mnuSaveFile.Text = "Dosyaya Kaydet";
        this.mnuSaveFile.Click += new System.EventHandler(this.mnuSaveFile_Click);
        //
        // mnuReload
        //
        this.mnuReload.Name = "mnuReload";
        this.mnuReload.Text = "Dosyadan Yeniden Yükle";
        this.mnuReload.Click += new System.EventHandler(this.mnuReload_Click);
        //
        // mnuExport
        //
        this.mnuExport.Name = "mnuExport";
        this.mnuExport.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
        this.mnuExport.Text = "Notu .txt Olarak Dışa Aktar...";
        this.mnuExport.Click += new System.EventHandler(this.btnExport_Click);
        //
        // mnuExit
        //
        this.mnuExit.Name = "mnuExit";
        this.mnuExit.Text = "Çıkış";
        this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);
        //
        // mnuFormat
        //
        this.mnuFormat.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBold,
            this.mnuItalic,
            this.mnuUnderline
        });
        this.mnuFormat.Name = "mnuFormat";
        this.mnuFormat.Text = "&Biçim";
        //
        // mnuBold
        //
        this.mnuBold.Name = "mnuBold";
        this.mnuBold.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
        this.mnuBold.Text = "Kalın";
        this.mnuBold.Click += new System.EventHandler(this.btnBold_Click);
        //
        // mnuItalic
        //
        this.mnuItalic.Name = "mnuItalic";
        this.mnuItalic.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I)));
        this.mnuItalic.Text = "İtalik";
        this.mnuItalic.Click += new System.EventHandler(this.btnItalic_Click);
        //
        // mnuUnderline
        //
        this.mnuUnderline.Name = "mnuUnderline";
        this.mnuUnderline.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
        this.mnuUnderline.Text = "Altı Çizili";
        this.mnuUnderline.Click += new System.EventHandler(this.btnUnderline_Click);
        //
        // lblSearch
        //
        this.lblSearch.AutoSize = true;
        this.lblSearch.Location = new System.Drawing.Point(12, 36);
        this.lblSearch.Name = "lblSearch";
        this.lblSearch.Size = new System.Drawing.Size(122, 15);
        this.lblSearch.TabIndex = 1;
        this.lblSearch.Text = "Ara (başlık / içerik):";
        //
        // txtSearch
        //
        this.txtSearch.Location = new System.Drawing.Point(12, 56);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Aranacak ifade...";
        this.txtSearch.Size = new System.Drawing.Size(280, 23);
        this.txtSearch.TabIndex = 2;
        this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
        //
        // lblFilter
        //
        this.lblFilter.AutoSize = true;
        this.lblFilter.Location = new System.Drawing.Point(12, 88);
        this.lblFilter.Name = "lblFilter";
        this.lblFilter.Size = new System.Drawing.Size(57, 15);
        this.lblFilter.TabIndex = 3;
        this.lblFilter.Text = "Kategori:";
        //
        // cmbCategoryFilter
        //
        this.cmbCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCategoryFilter.Location = new System.Drawing.Point(12, 108);
        this.cmbCategoryFilter.Name = "cmbCategoryFilter";
        this.cmbCategoryFilter.Size = new System.Drawing.Size(280, 23);
        this.cmbCategoryFilter.TabIndex = 4;
        this.cmbCategoryFilter.SelectedIndexChanged += new System.EventHandler(this.cmbCategoryFilter_SelectedIndexChanged);
        //
        // lstNotes
        //
        this.lstNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lstNotes.IntegralHeight = false;
        this.lstNotes.ItemHeight = 17;
        this.lstNotes.Location = new System.Drawing.Point(12, 140);
        this.lstNotes.Size = new System.Drawing.Size(280, 380);
        this.lstNotes.Name = "lstNotes";
        this.lstNotes.TabIndex = 5;
        this.lstNotes.SelectedIndexChanged += new System.EventHandler(this.lstNotes_SelectedIndexChanged);
        //
        // btnNew
        //
        this.btnNew.Location = new System.Drawing.Point(12, 528);
        this.btnNew.Name = "btnNew";
        this.btnNew.Size = new System.Drawing.Size(136, 32);
        this.btnNew.TabIndex = 6;
        this.btnNew.Text = "Yeni Not";
        this.btnNew.UseVisualStyleBackColor = true;
        this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
        //
        // btnDelete
        //
        this.btnDelete.Location = new System.Drawing.Point(156, 528);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(136, 32);
        this.btnDelete.TabIndex = 7;
        this.btnDelete.Text = "Notu Sil";
        this.btnDelete.UseVisualStyleBackColor = true;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(308, 36);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(42, 15);
        this.lblTitle.TabIndex = 8;
        this.lblTitle.Text = "Başlık:";
        //
        // txtTitle
        //
        this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.txtTitle.Location = new System.Drawing.Point(308, 56);
        this.txtTitle.MaxLength = 120;
        this.txtTitle.Name = "txtTitle";
        this.txtTitle.Size = new System.Drawing.Size(420, 25);
        this.txtTitle.TabIndex = 9;
        this.txtTitle.TextChanged += new System.EventHandler(this.Editor_TextChanged);
        //
        // lblCategory
        //
        this.lblCategory.AutoSize = true;
        this.lblCategory.Location = new System.Drawing.Point(744, 36);
        this.lblCategory.Name = "lblCategory";
        this.lblCategory.Size = new System.Drawing.Size(57, 15);
        this.lblCategory.TabIndex = 10;
        this.lblCategory.Text = "Kategori:";
        //
        // cmbCategory
        //
        this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbCategory.Location = new System.Drawing.Point(744, 56);
        this.cmbCategory.MaxLength = 40;
        this.cmbCategory.Name = "cmbCategory";
        this.cmbCategory.Size = new System.Drawing.Size(204, 25);
        this.cmbCategory.TabIndex = 11;
        this.cmbCategory.TextChanged += new System.EventHandler(this.Editor_TextChanged);
        //
        // btnBold
        //
        this.btnBold.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnBold.Location = new System.Drawing.Point(308, 88);
        this.btnBold.Name = "btnBold";
        this.btnBold.Size = new System.Drawing.Size(34, 28);
        this.btnBold.TabIndex = 12;
        this.btnBold.TabStop = false;
        this.btnBold.Text = "K";
        this.btnBold.UseVisualStyleBackColor = true;
        this.btnBold.Click += new System.EventHandler(this.btnBold_Click);
        //
        // btnItalic
        //
        this.btnItalic.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
        this.btnItalic.Location = new System.Drawing.Point(346, 88);
        this.btnItalic.Name = "btnItalic";
        this.btnItalic.Size = new System.Drawing.Size(34, 28);
        this.btnItalic.TabIndex = 13;
        this.btnItalic.TabStop = false;
        this.btnItalic.Text = "İ";
        this.btnItalic.UseVisualStyleBackColor = true;
        this.btnItalic.Click += new System.EventHandler(this.btnItalic_Click);
        //
        // btnUnderline
        //
        this.btnUnderline.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Underline);
        this.btnUnderline.Location = new System.Drawing.Point(384, 88);
        this.btnUnderline.Name = "btnUnderline";
        this.btnUnderline.Size = new System.Drawing.Size(34, 28);
        this.btnUnderline.TabIndex = 14;
        this.btnUnderline.TabStop = false;
        this.btnUnderline.Text = "A";
        this.btnUnderline.UseVisualStyleBackColor = true;
        this.btnUnderline.Click += new System.EventHandler(this.btnUnderline_Click);
        //
        // btnColor
        //
        this.btnColor.Location = new System.Drawing.Point(422, 88);
        this.btnColor.Name = "btnColor";
        this.btnColor.Size = new System.Drawing.Size(64, 28);
        this.btnColor.TabIndex = 15;
        this.btnColor.TabStop = false;
        this.btnColor.Text = "Renk...";
        this.btnColor.UseVisualStyleBackColor = true;
        this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
        //
        // rtbContent
        //
        this.rtbContent.AcceptsTab = true;
        this.rtbContent.Font = new System.Drawing.Font("Segoe UI", 10.5F);
        this.rtbContent.Location = new System.Drawing.Point(308, 120);
        this.rtbContent.Size = new System.Drawing.Size(640, 376);
        this.rtbContent.Name = "rtbContent";
        this.rtbContent.TabIndex = 16;
        this.rtbContent.Text = "";
        this.rtbContent.TextChanged += new System.EventHandler(this.Editor_TextChanged);
        //
        // lblDates
        //
        this.lblDates.ForeColor = System.Drawing.Color.DimGray;
        this.lblDates.Location = new System.Drawing.Point(308, 502);
        this.lblDates.Name = "lblDates";
        this.lblDates.Size = new System.Drawing.Size(640, 20);
        this.lblDates.TabIndex = 17;
        this.lblDates.Text = "Yeni not";
        //
        // btnSaveNote
        //
        this.btnSaveNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnSaveNote.Location = new System.Drawing.Point(308, 528);
        this.btnSaveNote.Name = "btnSaveNote";
        this.btnSaveNote.Size = new System.Drawing.Size(150, 32);
        this.btnSaveNote.TabIndex = 18;
        this.btnSaveNote.Text = "Notu Kaydet";
        this.btnSaveNote.UseVisualStyleBackColor = true;
        this.btnSaveNote.Click += new System.EventHandler(this.btnSaveNote_Click);
        //
        // btnExport
        //
        this.btnExport.Location = new System.Drawing.Point(466, 528);
        this.btnExport.Name = "btnExport";
        this.btnExport.Size = new System.Drawing.Size(150, 32);
        this.btnExport.TabIndex = 19;
        this.btnExport.Text = ".txt Olarak Dışa Aktar";
        this.btnExport.UseVisualStyleBackColor = true;
        this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
        //
        // chkAutoSave
        //
        this.chkAutoSave.AutoSize = true;
        this.chkAutoSave.Checked = true;
        this.chkAutoSave.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkAutoSave.Location = new System.Drawing.Point(632, 536);
        this.chkAutoSave.Name = "chkAutoSave";
        this.chkAutoSave.Size = new System.Drawing.Size(212, 19);
        this.chkAutoSave.TabIndex = 20;
        this.chkAutoSave.Text = "Her işlemden sonra otomatik kaydet";
        this.chkAutoSave.UseVisualStyleBackColor = true;
        this.chkAutoSave.CheckedChanged += new System.EventHandler(this.chkAutoSave_CheckedChanged);
        //
        // statusStrip
        //
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblCount
        });
        this.statusStrip.Location = new System.Drawing.Point(0, 568);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new System.Drawing.Size(960, 22);
        this.statusStrip.SizingGrip = false;
        this.statusStrip.TabIndex = 21;
        //
        // lblStatus
        //
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Spring = true;
        this.lblStatus.Text = "Hazır";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblCount
        //
        this.lblCount.Name = "lblCount";
        this.lblCount.Text = "0 not";
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(960, 590);
        this.Controls.Add(this.chkAutoSave);
        this.Controls.Add(this.btnExport);
        this.Controls.Add(this.btnSaveNote);
        this.Controls.Add(this.lblDates);
        this.Controls.Add(this.rtbContent);
        this.Controls.Add(this.btnColor);
        this.Controls.Add(this.btnUnderline);
        this.Controls.Add(this.btnItalic);
        this.Controls.Add(this.btnBold);
        this.Controls.Add(this.cmbCategory);
        this.Controls.Add(this.lblCategory);
        this.Controls.Add(this.txtTitle);
        this.Controls.Add(this.lblTitle);
        this.Controls.Add(this.btnDelete);
        this.Controls.Add(this.btnNew);
        this.Controls.Add(this.lstNotes);
        this.Controls.Add(this.cmbCategoryFilter);
        this.Controls.Add(this.lblFilter);
        this.Controls.Add(this.txtSearch);
        this.Controls.Add(this.lblSearch);
        this.Controls.Add(this.statusStrip);
        this.Controls.Add(this.menuStrip);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MainMenuStrip = this.menuStrip;
        this.MaximizeBox = false;
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · Not Defteri";
        this.menuStrip.ResumeLayout(false);
        this.menuStrip.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
