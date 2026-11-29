namespace YMH219_NotepadApp;

/// <summary>
/// Notları bir <see cref="List{T}"/> içinde tutar; ekleme, güncelleme ve silme
/// işlemlerini yapar. Dosya işlemleri <see cref="NoteStorage"/> sınıfındadır.
/// </summary>
public class NoteManager
{
    private readonly List<Note> _notes = new();

    /// <summary>Tüm notlar (salt okunur görünüm).</summary>
    public IReadOnlyList<Note> Notes => _notes;

    /// <summary>Mevcut notların listesini verilen koleksiyonla değiştirir.</summary>
    public void Load(IEnumerable<Note> notes)
    {
        _notes.Clear();
        _notes.AddRange(notes);
    }

    public Note Add(string title, string content, string? category = null, string? richContent = null)
    {
        ValidateTitle(title);

        var note = new Note(title.Trim(), content);
        note.Category = NormalizeCategory(category);
        note.RichContent = richContent;
        _notes.Add(note);
        return note;
    }

    /// <summary>Notun alanlarını değiştirir ve düzenleme tarihini günceller.</summary>
    public void Update(Note note, string title, string content, string? category = null, string? richContent = null)
    {
        ArgumentNullException.ThrowIfNull(note);
        if (!_notes.Contains(note))
        {
            throw new InvalidOperationException("Güncellenmek istenen not listede bulunamadı.");
        }
        ValidateTitle(title);

        note.Title = title.Trim();
        note.Content = content;
        note.Category = NormalizeCategory(category);
        note.RichContent = richContent;
        note.UpdatedAt = DateTime.Now;
    }

    public bool Delete(Note note) => _notes.Remove(note);

    /// <summary>
    /// Başlığında veya içeriğinde <paramref name="query"/> geçen notları,
    /// son düzenlenen en üstte olacak şekilde döndürür.
    /// </summary>
    /// <param name="category">null ise tüm kategoriler listelenir.</param>
    public IEnumerable<Note> Search(string? query, string? category = null)
    {
        return _notes
            .Where(n => n.Matches(query))
            .Where(n => category == null
                || string.Equals(n.Category, category, StringComparison.CurrentCultureIgnoreCase))
            .OrderByDescending(n => n.UpdatedAt);
    }

    /// <summary>Notlarda kullanılan kategorilerin alfabetik ve tekrarsız listesi.</summary>
    public IReadOnlyList<string> GetCategories()
    {
        return _notes
            .Select(n => n.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(c => c, StringComparer.CurrentCulture)
            .ToList();
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(title));
        }
    }

    private static string NormalizeCategory(string? category)
    {
        return string.IsNullOrWhiteSpace(category) ? Note.DefaultCategory : category.Trim();
    }
}
