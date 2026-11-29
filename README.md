# NotepadApp — Kalıcı Not Defteri (Dosya İşlemleri ve JSON)

**YMH219 Nesne Tabanlı Programlama  ·  6. Ödev  ·  C# / .NET 8  ·  Windows Forms**

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi (6. Ödev) kapsamında geliştirilmiş,
notları bilgisayarda **kalıcı olarak** saklayan bir Windows Forms not defteri uygulamasıdır.
Notlar `System.Text.Json` ile **JSON** dosyasına serileştirilir ve uygulama her açıldığında
otomatik olarak geri yüklenir; uygulama kapatılıp açılsa bile notlar korunur.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms (`ListBox`, `TextBox`, `ComboBox`, `RichTextBox`, `MenuStrip`, `StatusStrip`)
- `System.IO` — `File`, `StreamReader`, `StreamWriter`
- `System.Text.Json` — serileştirme / geri yükleme

> Harici bir NuGet paketi kullanılmamıştır; `System.Text.Json` .NET ile birlikte gelir.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/sefakozan/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.csproj` dosyasını Visual Studio 2022 ile açın (.NET 8 SDK gerekir).
3. `F5` ile çalıştırın.

Komut satırından:

```bash
dotnet run --project YMH219-NotepadApp.csproj
```

Notlar şu dosyada saklanır:

```
%APPDATA%\YMH219-NotepadApp\notes.json
```

## Temel Özellikler

**Not işlemleri**
- Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme ve silme**.
- Her notun **oluşturma** ve **son düzenleme** tarihi tutulur ve düzenleme alanının altında gösterilir.
- Liste, son düzenlenen not en üstte olacak şekilde sıralanır.
- Seçili not **.txt** dosyası olarak dışa aktarılabilir (başlık, tarihler ve içerik).

**Kaydetme / yükleme**
- Notlar `List<Note>` olarak JSON dosyasına yazılır, açılışta otomatik yüklenir.
- Dosya bulunamazsa boş bir not defteriyle başlanır ve kullanıcı durum çubuğundan bilgilendirilir.
- Dosya bozuksa kullanıcıya uyarı gösterilir ve bozuk dosyanın bir kopyası (`notes.bozuk-<tarih>.json`) saklanır.
- Yazma işlemi önce geçici dosyaya yapılır, sonra asıl dosyanın yerine taşınır; yazma yarıda kalırsa mevcut notlar bozulmaz.
- Kaydedilmemiş değişiklik varken not değiştirme, yeniden yükleme ve çıkışta kullanıcıya sorulur.

**Ek özellikler (isteğe bağlı geliştirmeler)**
- **Arama:** başlıkta veya içerikte geçen ifadeye göre anlık filtreleme.
- **Kategori desteği:** her nota kategori atanabilir, liste kategoriye göre filtrelenebilir.
- **Otomatik kaydetme:** her ekleme/düzenleme/silme işleminden sonra dosyaya otomatik yazılır (kapatılabilir).
- **Zengin metin:** `RichTextBox` ile kalın, italik, altı çizili ve renkli yazı; biçimlendirme RTF olarak saklanır.

**Kısayollar**

| Kısayol | İşlem |
|---|---|
| `Ctrl+N` | Yeni not |
| `Ctrl+S` | Dosyaya kaydet |
| `Ctrl+E` | Notu .txt olarak dışa aktar |
| `Ctrl+B` / `Ctrl+I` / `Ctrl+U` | Kalın / İtalik / Altı çizili |

## Sınıf Tasarımı

| Sınıf | Sorumluluk |
|-------|------------|
| `Note` | Tek bir not: kimlik, başlık, içerik, RTF içerik, kategori, oluşturma/düzenleme tarihi |
| `NoteManager` | `List<Note>` üzerinde ekleme, güncelleme, silme, arama ve kategori listesi |
| `NoteStorage` | JSON serileştirme, `StreamReader`/`StreamWriter` ile dosya okuma/yazma ve hata yönetimi |
| `NoteStorageException` | Dosya hatalarını kullanıcıya gösterilebilir mesajla taşır |
| `TextExporter` | Notu düz metin (.txt) olarak dışa aktarır |
| `MainForm` | Arayüz, olay yönetimi ve kullanıcı geri bildirimi |

Örnek `notes.json` içeriği:

```json
[
  {
    "Id": "6f1c2a0e-3b7d-4e7a-9b1e-2d4f5a6b7c8d",
    "Title": "Alışveriş listesi",
    "Content": "Süt, ekmek, yumurta",
    "RichContent": "{\\rtf1 ... }",
    "Category": "Ev",
    "CreatedAt": "2026-11-29T10:15:00",
    "UpdatedAt": "2026-11-29T10:20:00"
  }
]
```

## Ekran Görüntüleri

| Biçimlendirme | Kategoriye göre filtreleme |
|---|---|
| ![Biçimlendirme](screenshots/notepad.png) | ![Kategori filtresi](screenshots/kategori.png) |

## Bilinen Sınırlamalar ve Geliştirme Notları

- Uygulama Windows Forms kullandığı için yalnızca Windows üzerinde çalışır.
- Tüm notlar tek bir JSON dosyasında tutulur; çok sayıda ve uzun notta her kayıtta dosyanın tamamı yeniden yazılır.
- Biçimlendirilmiş notlarda RTF içeriği de saklandığından dosya boyutu düz metne göre büyüktür.
- Arama düz metin üzerinde yapılır; joker karakter veya düzenli ifade desteklenmez.
- `.txt` dışa aktarmada biçimlendirme (kalın, renk vb.) korunmaz.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Sefa Kozan
- **Öğrenci No:** 250541057
