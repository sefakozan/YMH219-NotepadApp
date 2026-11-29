using System.Text;

namespace YMH219_NotepadApp;

/// <summary>Bir notu düz metin (.txt) dosyası olarak dışa aktarır.</summary>
public static class TextExporter
{
    /// <summary>Notu başlık, tarih bilgileri ve içerikle birlikte .txt dosyasına yazar.</summary>
    public static void Export(Note note, string path)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);
        writer.WriteLine(note.Title);
        writer.WriteLine(new string('=', Math.Max(note.Title.Length, 10)));
        writer.WriteLine($"Oluşturma tarihi : {note.CreatedAt:dd.MM.yyyy HH:mm}");
        writer.WriteLine($"Son düzenleme    : {note.UpdatedAt:dd.MM.yyyy HH:mm}");
        writer.WriteLine();
        writer.Write(note.Content);
    }

    /// <summary>Not başlığından, dosya adında kullanılamayan karakterleri ayıklanmış bir ad üretir.</summary>
    public static string SuggestFileName(Note note)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        string name = new string(note.Title.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
        return (name.Length == 0 ? "not" : name) + ".txt";
    }
}
