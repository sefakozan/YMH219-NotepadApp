namespace YMH219_NotepadApp;

/// <summary>
/// Not defterindeki tek bir notu temsil eder.
/// Özellikleri System.Text.Json ile dosyaya serileştirilir.
/// </summary>
public class Note
{
    /// <summary>Kategori belirtilmeyen notların varsayılan kategorisi.</summary>
    public const string DefaultCategory = "Genel";

    /// <summary>Parametresiz yapıcı; JSON'dan geri yükleme sırasında kullanılır.</summary>
    public Note()
    {
    }

    public Note(string title, string content)
    {
        Title = title;
        Content = content;
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
    }

    /// <summary>Notun benzersiz kimliği.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    /// <summary>Notun düz metin içeriği (arama ve .txt dışa aktarma bu alanı kullanır).</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Biçimlendirilmiş içerik (RTF). Boşsa not, <see cref="Content"/> ile düz metin olarak gösterilir.
    /// </summary>
    public string? RichContent { get; set; }

    public string Category { get; set; } = DefaultCategory;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Başlık veya içerik verilen ifadeyi içeriyorsa true döner (büyük/küçük harf duyarsız).
    /// Boş ifade her notla eşleşir.
    /// </summary>
    public bool Matches(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return true;
        }

        string q = query.Trim();
        return Title.Contains(q, StringComparison.CurrentCultureIgnoreCase)
            || Content.Contains(q, StringComparison.CurrentCultureIgnoreCase);
    }

    /// <summary>ListBox'ta notun başlığı görünür.</summary>
    public override string ToString() => string.IsNullOrWhiteSpace(Title) ? "(başlıksız)" : Title;
}
