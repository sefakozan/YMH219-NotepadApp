using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_NotepadApp;

/// <summary>
/// Notların JSON biçiminde dosyaya serileştirilmesinden ve dosyadan geri
/// yüklenmesinden sorumludur. Dosya hataları <see cref="NoteStorageException"/>
/// olarak, kullanıcıya gösterilebilecek bir mesajla iletilir.
/// </summary>
public class NoteStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // Türkçe karakterler dosyada ş gibi kaçış dizileri yerine okunur biçimde kalsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public NoteStorage(string filePath)
    {
        FilePath = filePath;
    }

    /// <summary>Notların saklandığı JSON dosyasının tam yolu.</summary>
    public string FilePath { get; }

    /// <summary>Not dosyası diskte var mı?</summary>
    public bool FileExists => File.Exists(FilePath);

    /// <summary>
    /// Dosyadaki notları okur. Dosya yoksa veya boşsa boş liste döner.
    /// </summary>
    /// <exception cref="NoteStorageException">Dosya okunamazsa veya içeriği bozuksa.</exception>
    public List<Note> Load()
    {
        if (!FileExists)
        {
            return new List<Note>();
        }

        try
        {
            string json;
            using (var reader = new StreamReader(FilePath, Encoding.UTF8))
            {
                json = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Note>();
            }

            return JsonSerializer.Deserialize<List<Note>>(json, JsonOptions) ?? new List<Note>();
        }
        catch (JsonException ex)
        {
            string backup = BackupCorruptFile();
            throw new NoteStorageException(
                "Not dosyası bozuk olduğu için okunamadı. " +
                $"Dosyanın bir kopyası \"{Path.GetFileName(backup)}\" adıyla saklandı.", ex);
        }
        catch (IOException ex)
        {
            throw new NoteStorageException("Not dosyası okunamadı: " + ex.Message, ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new NoteStorageException("Not dosyasını okuma izni yok: " + FilePath, ex);
        }
    }

    /// <summary>Tüm notları JSON olarak dosyaya yazar.</summary>
    /// <exception cref="NoteStorageException">Dosya yazılamazsa.</exception>
    public void Save(IEnumerable<Note> notes)
    {
        try
        {
            string? folder = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string json = JsonSerializer.Serialize(notes, JsonOptions);

            // Önce geçici dosyaya yazılır, ardından asıl dosyanın yerine taşınır.
            // Böylece yazma yarıda kesilirse mevcut notlar bozulmaz.
            string tempPath = FilePath + ".tmp";
            using (var writer = new StreamWriter(tempPath, false, Encoding.UTF8))
            {
                writer.Write(json);
            }
            File.Move(tempPath, FilePath, overwrite: true);
        }
        catch (IOException ex)
        {
            throw new NoteStorageException("Notlar kaydedilemedi: " + ex.Message, ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new NoteStorageException("Not dosyasına yazma izni yok: " + FilePath, ex);
        }
    }

    /// <summary>Bozuk dosyanın üzerine yazılmadan önce bir kopyasını alır.</summary>
    private string BackupCorruptFile()
    {
        string backup = Path.ChangeExtension(FilePath, $".bozuk-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        try
        {
            File.Copy(FilePath, backup, overwrite: true);
        }
        catch (IOException)
        {
            // Yedek alınamazsa asıl hata yine kullanıcıya bildirilir.
        }
        return backup;
    }
}

/// <summary>Not dosyası okunurken veya yazılırken oluşan hata.</summary>
public class NoteStorageException : Exception
{
    public NoteStorageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
