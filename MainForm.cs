using System.Drawing;
using System.Windows.Forms;

namespace YMH219_NotepadApp;

/// <summary>
/// Not defterinin ana formu. Solda not listesi, sağda seçili notun düzenleme alanı bulunur.
/// Notlar uygulama verileri klasöründeki notes.json dosyasında saklanır ve
/// uygulama açılırken otomatik olarak geri yüklenir.
/// </summary>
public partial class MainForm : Form
{
    private const string AllCategories = "(Tümü)";

    private readonly NoteStorage _storage;
    private readonly NoteManager _manager = new();

    /// <summary>Düzenleme alanında açık olan not; yeni not yazılırken null'dır.</summary>
    private Note? _current;

    /// <summary>Düzenleme alanında, nota henüz uygulanmamış değişiklik var mı?</summary>
    private bool _editorDirty;

    /// <summary>Bellekteki notlarda dosyaya yazılmamış değişiklik var mı?</summary>
    private bool _fileDirty;

    /// <summary>Kontroller kod tarafından doldurulurken olayların tepki vermesini engeller.</summary>
    private bool _updatingUi;

    public MainForm()
    {
        InitializeComponent();

        string dataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-NotepadApp");
        _storage = new NoteStorage(Path.Combine(dataFolder, "notes.json"));

        LoadNotes();
        ClearEditor();
    }

    // ------------------------------------------------------------------
    // Dosya işlemleri
    // ------------------------------------------------------------------

    /// <summary>Notları JSON dosyasından yükler; dosya yoksa veya bozuksa boş listeyle başlar.</summary>
    private void LoadNotes()
    {
        if (!_storage.FileExists)
        {
            _manager.Load(Enumerable.Empty<Note>());
            SetStatus("Not dosyası bulunamadı, boş bir not defteri açıldı.");
        }
        else
        {
            try
            {
                _manager.Load(_storage.Load());
                SetStatus($"{_manager.Notes.Count} not yüklendi.");
            }
            catch (NoteStorageException ex)
            {
                _manager.Load(Enumerable.Empty<Note>());
                MessageBox.Show(this, ex.Message, "Notlar Yüklenemedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetStatus("Notlar yüklenemedi, boş bir not defteri açıldı.");
            }
        }

        _fileDirty = false;
        RefreshCategories();
        RefreshList();
    }

    /// <summary>Bellekteki tüm notları dosyaya yazar.</summary>
    private bool SaveToFile()
    {
        try
        {
            _storage.Save(_manager.Notes);
            _fileDirty = false;
            SetStatus($"Notlar kaydedildi ({DateTime.Now:HH:mm:ss}).");
            return true;
        }
        catch (NoteStorageException ex)
        {
            MessageBox.Show(this, ex.Message, "Kaydetme Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("Notlar kaydedilemedi.");
            return false;
        }
    }

    /// <summary>Ekleme, güncelleme veya silme sonrasında listeyi yeniler.</summary>
    private void AfterNotesChanged(string message)
    {
        _fileDirty = true;
        RefreshCategories();
        RefreshList();

        if (chkAutoSave.Checked)
        {
            if (SaveToFile())
            {
                SetStatus(message + " Otomatik kaydedildi.");
            }
        }
        else
        {
            SetStatus(message + " Dosyaya yazmak için Ctrl+S.");
        }
    }

    // ------------------------------------------------------------------
    // Düzenleme alanı
    // ------------------------------------------------------------------

    /// <summary>Düzenleme alanındaki değişiklikleri nota uygular; yeni notsa listeye ekler.</summary>
    private bool ApplyEditor()
    {
        string title = txtTitle.Text.Trim();
        if (title.Length == 0)
        {
            MessageBox.Show(this, "Lütfen not için bir başlık girin.", "Eksik Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtTitle.Focus();
            return false;
        }

        string content = rtbContent.Text;
        string category = cmbCategory.Text;
        string rich = rtbContent.Rtf ?? string.Empty;
        bool isNew = _current == null;

        if (_current == null)
        {
            _current = _manager.Add(title, content, category, rich);
        }
        else
        {
            _manager.Update(_current, title, content, category, rich);
        }

        _editorDirty = false;
        AfterNotesChanged(isNew ? $"\"{title}\" eklendi." : $"\"{title}\" güncellendi.");
        ShowDates(_current);
        UpdateTitle();
        return true;
    }

    /// <summary>
    /// Açık notta uygulanmamış değişiklik varsa kullanıcıya sorar.
    /// İşleme devam edilebilecekse true döner.
    /// </summary>
    private bool ConfirmPendingEdits()
    {
        if (!_editorDirty)
        {
            return true;
        }

        DialogResult answer = MessageBox.Show(this,
            "Açık notta kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
            "Kaydedilmemiş Değişiklik", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        if (answer == DialogResult.Cancel)
        {
            return false;
        }
        if (answer == DialogResult.Yes)
        {
            return ApplyEditor();
        }

        _editorDirty = false;
        return true;
    }

    private void ShowNote(Note note)
    {
        _updatingUi = true;
        try
        {
            _current = note;
            txtTitle.Text = note.Title;
            cmbCategory.Text = note.Category;
            LoadContent(note);
        }
        finally
        {
            _updatingUi = false;
        }

        _editorDirty = false;
        ShowDates(note);
        UpdateTitle();
    }

    /// <summary>Notu biçimlendirmesiyle (RTF) yükler; RTF yoksa veya bozuksa düz metni gösterir.</summary>
    private void LoadContent(Note note)
    {
        if (!string.IsNullOrEmpty(note.RichContent))
        {
            try
            {
                rtbContent.Rtf = note.RichContent;
                return;
            }
            catch (ArgumentException)
            {
                // Geçersiz RTF: aşağıda düz metin gösterilir.
            }
        }

        ResetContentBox();
        rtbContent.Text = note.Content;
    }

    /// <summary>İçerik kutusunu temizler ve yazı biçimini varsayılana döndürür.</summary>
    private void ResetContentBox()
    {
        rtbContent.Clear();
        rtbContent.SelectionFont = rtbContent.Font;
        rtbContent.SelectionColor = rtbContent.ForeColor;
    }

    /// <summary>Düzenleme alanını yeni not yazmak için boşaltır.</summary>
    private void ClearEditor()
    {
        _updatingUi = true;
        try
        {
            _current = null;
            txtTitle.Clear();
            cmbCategory.Text = Note.DefaultCategory;
            ResetContentBox();
            lstNotes.ClearSelected();
        }
        finally
        {
            _updatingUi = false;
        }

        _editorDirty = false;
        ShowDates(null);
        UpdateTitle();
    }

    private void ShowDates(Note? note)
    {
        lblDates.Text = note == null
            ? "Yeni not"
            : $"Oluşturma: {note.CreatedAt:dd.MM.yyyy HH:mm}   ·   Son düzenleme: {note.UpdatedAt:dd.MM.yyyy HH:mm}";
    }

    private void UpdateTitle()
    {
        string name = _current?.Title ?? "Yeni not";
        Text = $"YMH219 · Not Defteri — {name}{(_editorDirty ? " *" : string.Empty)}";
    }

    private void SetStatus(string message)
    {
        lblStatus.Text = message;
    }

    // ------------------------------------------------------------------
    // Not listesi
    // ------------------------------------------------------------------

    /// <summary>Not listesini yeniden doldurur ve açık notu seçili tutar.</summary>
    private void RefreshList()
    {
        string? category = cmbCategoryFilter.SelectedItem as string;
        if (category == AllCategories)
        {
            category = null;
        }
        List<Note> visible = _manager.Search(txtSearch.Text, category).ToList();

        _updatingUi = true;
        try
        {
            lstNotes.BeginUpdate();
            lstNotes.Items.Clear();
            foreach (Note note in visible)
            {
                lstNotes.Items.Add(note);
            }
            lstNotes.EndUpdate();

            lstNotes.SelectedIndex = _current == null ? -1 : lstNotes.Items.IndexOf(_current);
        }
        finally
        {
            _updatingUi = false;
        }

        lblCount.Text = visible.Count == _manager.Notes.Count
            ? $"{visible.Count} not"
            : $"{visible.Count} / {_manager.Notes.Count} not";
    }

    private void SelectInList(Note? note)
    {
        _updatingUi = true;
        try
        {
            lstNotes.SelectedIndex = note == null ? -1 : lstNotes.Items.IndexOf(note);
        }
        finally
        {
            _updatingUi = false;
        }
    }

    /// <summary>Kategori filtre listesini ve düzenleme alanındaki kategori önerilerini yeniler.</summary>
    private void RefreshCategories()
    {
        IReadOnlyList<string> categories = _manager.GetCategories();
        string? selectedFilter = cmbCategoryFilter.SelectedItem as string;
        string editorCategory = cmbCategory.Text;

        _updatingUi = true;
        try
        {
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add(AllCategories);
            foreach (string category in categories)
            {
                cmbCategoryFilter.Items.Add(category);
            }
            int index = selectedFilter == null ? 0 : cmbCategoryFilter.Items.IndexOf(selectedFilter);
            cmbCategoryFilter.SelectedIndex = index < 0 ? 0 : index;

            cmbCategory.Items.Clear();
            if (!categories.Contains(Note.DefaultCategory))
            {
                cmbCategory.Items.Add(Note.DefaultCategory);
            }
            foreach (string category in categories)
            {
                cmbCategory.Items.Add(category);
            }
            cmbCategory.Text = editorCategory;
        }
        finally
        {
            _updatingUi = false;
        }
    }

    // ------------------------------------------------------------------
    // Olaylar
    // ------------------------------------------------------------------

    private void lstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_updatingUi)
        {
            return;
        }

        var selected = lstNotes.SelectedItem as Note;
        if (selected == null || ReferenceEquals(selected, _current))
        {
            return;
        }

        if (!ConfirmPendingEdits())
        {
            // Vazgeçildi: seçimi açık olan nota geri al.
            SelectInList(_current);
            return;
        }

        ShowNote(selected);
        SelectInList(selected);
    }

    private void Editor_TextChanged(object? sender, EventArgs e)
    {
        if (_updatingUi || _editorDirty)
        {
            return;
        }
        _editorDirty = true;
        UpdateTitle();
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        if (!ConfirmPendingEdits())
        {
            return;
        }
        ClearEditor();
        txtTitle.Focus();
        SetStatus("Yeni not: başlık ve içerik yazıp \"Notu Kaydet\" butonuna basın.");
    }

    private void btnSaveNote_Click(object? sender, EventArgs e)
    {
        ApplyEditor();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_current == null)
        {
            MessageBox.Show(this, "Silmek için listeden bir not seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult answer = MessageBox.Show(this,
            $"\"{_current.Title}\" notu silinsin mi?", "Notu Sil",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        string title = _current.Title;
        _manager.Delete(_current);
        ClearEditor();
        AfterNotesChanged($"\"{title}\" silindi.");
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (_current == null && !_editorDirty)
        {
            MessageBox.Show(this, "Dışa aktarmak için listeden bir not seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // Ekranda görünen son hâlin dışa aktarılması için önce değişiklikler uygulanır.
        if (_editorDirty && !ApplyEditor())
        {
            return;
        }

        Note note = _current!;
        using var dialog = new SaveFileDialog
        {
            Title = "Notu .txt olarak dışa aktar",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            AddExtension = true,
            FileName = TextExporter.SuggestFileName(note)
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            TextExporter.Export(note, dialog.FileName);
            SetStatus("Not dışa aktarıldı: " + dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Dosya yazılamadı: " + ex.Message, "Dışa Aktarma Hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        RefreshList();
    }

    private void cmbCategoryFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_updatingUi)
        {
            RefreshList();
        }
    }

    private void chkAutoSave_CheckedChanged(object? sender, EventArgs e)
    {
        if (chkAutoSave.Checked && _fileDirty)
        {
            SaveToFile();
        }
    }

    // ------------------------------------------------------------------
    // Biçimlendirme
    // ------------------------------------------------------------------

    /// <summary>Seçili metinde verilen yazı stilini açar/kapatır.</summary>
    private void ToggleFontStyle(FontStyle style)
    {
        // Seçimde birden fazla yazı tipi varsa SelectionFont null olur.
        Font current = rtbContent.SelectionFont ?? rtbContent.Font;
        rtbContent.SelectionFont = new Font(current, current.Style ^ style);
        MarkFormattingChanged();
    }

    private void MarkFormattingChanged()
    {
        if (!_editorDirty)
        {
            _editorDirty = true;
            UpdateTitle();
        }
        rtbContent.Focus();
    }

    private void btnBold_Click(object? sender, EventArgs e) => ToggleFontStyle(FontStyle.Bold);

    private void btnItalic_Click(object? sender, EventArgs e) => ToggleFontStyle(FontStyle.Italic);

    private void btnUnderline_Click(object? sender, EventArgs e) => ToggleFontStyle(FontStyle.Underline);

    private void btnColor_Click(object? sender, EventArgs e)
    {
        using var dialog = new ColorDialog { Color = rtbContent.SelectionColor };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            rtbContent.SelectionColor = dialog.Color;
            MarkFormattingChanged();
        }
    }

    // ------------------------------------------------------------------
    // Menü
    // ------------------------------------------------------------------

    private void mnuSaveFile_Click(object? sender, EventArgs e)
    {
        if (_editorDirty && !ApplyEditor())
        {
            return;
        }
        SaveToFile();
    }

    private void mnuReload_Click(object? sender, EventArgs e)
    {
        if (_editorDirty || _fileDirty)
        {
            DialogResult answer = MessageBox.Show(this,
                "Kaydedilmemiş değişiklikler kaybolacak. Notlar dosyadan yeniden yüklensin mi?",
                "Yeniden Yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }
        }

        ClearEditor();
        LoadNotes();
    }

    private void mnuExit_Click(object? sender, EventArgs e)
    {
        Close();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_editorDirty || _fileDirty)
        {
            DialogResult answer = MessageBox.Show(this,
                "Kaydedilmemiş değişiklikler var. Çıkmadan önce kaydedilsin mi?",
                "Çıkış", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel
                || (answer == DialogResult.Yes && _editorDirty && !ApplyEditor())
                || (answer == DialogResult.Yes && _fileDirty && !SaveToFile()))
            {
                e.Cancel = true;
                return;
            }
        }

        base.OnFormClosing(e);
    }
}
