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

    public Note Add(string title, string content)
    {
        ValidateTitle(title);

        var note = new Note(title.Trim(), content);
        _notes.Add(note);
        return note;
    }

    /// <summary>Notun alanlarını değiştirir ve düzenleme tarihini günceller.</summary>
    public void Update(Note note, string title, string content)
    {
        ArgumentNullException.ThrowIfNull(note);
        if (!_notes.Contains(note))
        {
            throw new InvalidOperationException("Güncellenmek istenen not listede bulunamadı.");
        }
        ValidateTitle(title);

        note.Title = title.Trim();
        note.Content = content;
        note.UpdatedAt = DateTime.Now;
    }

    public bool Delete(Note note) => _notes.Remove(note);

    /// <summary>
    /// Başlığında veya içeriğinde <paramref name="query"/> geçen notları,
    /// son düzenlenen en üstte olacak şekilde döndürür.
    /// </summary>
    public IEnumerable<Note> Search(string? query)
    {
        return _notes
            .Where(n => n.Matches(query))
            .OrderByDescending(n => n.UpdatedAt);
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Not başlığı boş olamaz.", nameof(title));
        }
    }
}
