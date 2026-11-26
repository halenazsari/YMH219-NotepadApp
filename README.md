# Not Defteri — YMH219-NotepadApp

Notları bilgisayarda **kalıcı olarak** saklayan bir Windows Forms not defteri uygulaması.
Notlar `List<Not>` koleksiyonunda tutulur, **System.Text.Json** ile JSON dosyasına
serileştirilerek kaydedilir ve uygulama her açıldığında otomatik olarak geri yüklenir.
Uygulama kapatılıp açılsa bile notlar korunur.

> YMH 219 — Nesne Tabanlı Programlama · Ek Uygulama Ödevi (Dosya İşlemleri + Serileştirme)

## Öğrenci Bilgileri

| | |
|---|---|
| **Adı Soyadı** | _Ad Soyad_ |
| **Öğrenci No** | _Öğrenci numarası_ |

## Kullanılan Teknolojiler

- **C# / .NET 8** (`net8.0-windows`)
- **Windows Forms** (MenuStrip, ListBox, TextBox, ComboBox, RichTextBox, Button, StatusStrip, SplitContainer)
- **System.IO** — `File`, `Directory`, `Path`, `StreamReader`, `StreamWriter`
- **System.Text.Json** — `JsonSerializer` ile serileştirme (.NET ile birlikte gelir, ek paket gerekmez)
- **xUnit** — birim testleri (yalnızca `NotepadApp.Tests` projesinde)

### NuGet Paketleri

| Proje | Paket | Açıklama |
|-------|-------|----------|
| NotepadApp | — | Ek paket kullanılmadı, yalnızca .NET kütüphaneleri |
| NotepadApp.Tests | `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` | Birim testleri |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
ve isteğe bağlı olarak Visual Studio 2022 (".NET masaüstü geliştirme" iş yükü ile).

### Visual Studio ile

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/halenazsari/YMH219-NotepadApp.git
   ```
2. `NotepadApp.sln` dosyasını Visual Studio 2022 ile açın.
3. Başlangıç projesi olarak **NotepadApp** seçili olsun, **F5** ile çalıştırın.

### Komut satırı ile

```bash
cd YMH219-NotepadApp
dotnet run --project NotepadApp
```

Birim testlerini çalıştırmak için:

```bash
dotnet test
```

### Notlar nerede saklanır?

```
%AppData%\YMH219-NotepadApp\notlar.json
```

Uygulamadaki **Dosya → Veri Klasörünü Aç** menüsü bu klasörü doğrudan açar.

## Temel Özellikler

**Asgari gereksinimler**

- ✅ Başlık ve içerikten oluşan not **ekleme, listeleme, düzenleme ve silme**
- ✅ Notların **JSON** dosyasına serileştirilerek kaydedilmesi, açılışta **otomatik geri yüklenmesi**
- ✅ Seçili notu **düz metin (.txt)** olarak dışa aktarma
- ✅ Kaydet/Yükle sırasında **hata yönetimi**
  - Dosya yoksa (ilk çalıştırma) uygulama boş listeyle açılır ve durum çubuğunda bilgi verir.
  - Dosya bozuksa silinmez; `notlar.bozuk-<tarih>.json` adıyla **yedeği alınır** ve kullanıcı uyarılır.
  - Eksik alanlar (ör. `null` başlık) varsayılan değerlerle doldurulur.
  - Yazma/okuma izni yoksa veya dosya kilitliyse anlaşılır bir hata mesajı gösterilir.
  - Kayıt önce geçici dosyaya yazılıp sonra asıl dosyanın yerine taşınır; yazma yarıda kalırsa eski veri bozulmaz.
- ✅ Notlar `Not` sınıfı ve `List<Not>` koleksiyonu ile yönetilir (`NotDeposu` sınıfı)
- ✅ Her notun **oluşturma ve son düzenleme tarihi** tutulur ve düzenleyicinin altında gösterilir

**İsteğe bağlı geliştirmeler**

- ✅ Başlık, içerik veya kategoriye göre **anlık arama** ve **kategori filtresi**
- ✅ Her işlemden (ekle/düzenle/sil/içe aktar) sonra **otomatik kaydetme**
- ✅ **Kategori/etiket** desteği (listeden seçme veya yeni yazma)
- ✅ **RichTextBox** ile kalın, italik, altı çizili, yazı tipi ve renk biçimlendirme (biçim RTF olarak saklanır)
- ➕ Tüm notları JSON olarak yedekleme ve başka bir JSON dosyasından içe aktarma
- ➕ Kaydedilmemiş değişiklik uyarısı (başka nota geçerken, yeni not açarken, kapatırken)
- ➕ Klavye kısayolları ve durum çubuğu geri bildirimleri

### Klavye Kısayolları

| Kısayol | İşlem |
|---------|-------|
| `Ctrl+N` | Yeni not |
| `Ctrl+S` | Kaydet |
| `Ctrl+D` | Seçili notu sil |
| `Ctrl+E` | Notu .txt olarak dışa aktar |
| `Ctrl+B` / `Ctrl+I` / `Ctrl+U` | Kalın / İtalik / Altı çizili |
| `F5` | Notları dosyadan yeniden yükle |

## Ekran Görüntüleri

**Ana ekran**

![Ana ekran](docs/ekran-goruntuleri/ana-ekran.png)

**Arama ve kategori filtreleme**

![Arama ve filtreleme](docs/ekran-goruntuleri/arama-filtreleme.png)

## Proje Yapısı

```
YMH219-NotepadApp/
├── NotepadApp.sln
├── NotepadApp/                    # Windows Forms uygulaması
│   ├── Models/
│   │   └── Not.cs                 # Not sınıfı (Id, Baslik, Icerik, RtfIcerik, Kategori, tarihler)
│   ├── Services/
│   │   └── NotDeposu.cs           # List<Not> yönetimi, JSON kaydet/yükle, .txt dışa aktarma
│   ├── MainForm.cs                # Form olayları ve kullanıcı etkileşimi
│   ├── MainForm.Designer.cs       # Form tasarımı (kontroller)
│   └── Program.cs                 # Giriş noktası
├── NotepadApp.Tests/              # xUnit birim testleri (NotDeposu ve Not)
└── docs/ekran-goruntuleri/        # README ekran görüntüleri
```

### Sınıf Tasarımı

- **`Not`** — Tek bir notu temsil eder. Notu güncelleyen (`Guncelle`), aramaya uyup uymadığını
  söyleyen (`Eslesir`) ve düz metne çeviren (`DuzMetneCevir`) metotları kendi içinde barındırır.
- **`NotDeposu`** — `List<Not>` koleksiyonunu kapsüller (dışarıya `IReadOnlyList<Not>` olarak açar);
  ekleme, silme, filtreleme ve tüm dosya işlemlerinden sorumludur. Arayüzden bağımsız olduğu
  için birim testleriyle doğrulanabilir.
- **`MainForm`** — Yalnızca kullanıcı etkileşiminden sorumludur; veri işlemlerini `NotDeposu`'na devreder
  ve hataları kullanıcıya anlaşılır mesajlarla bildirir.

### Örnek JSON Dosyası

```json
[
  {
    "Id": "3f2b7c1e-8a4d-4f7e-9c2a-1b5d6e7f8a90",
    "Baslik": "Ödev",
    "Icerik": "NTP ödevini bitir",
    "RtfIcerik": "{\\rtf1\\ansi ...}",
    "Kategori": "Okul",
    "OlusturmaTarihi": "2026-11-26T14:05:12",
    "DuzenlemeTarihi": "2026-11-26T15:40:03"
  }
]
```

## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama Windows Forms kullandığı için yalnızca **Windows** üzerinde çalışır.
- Tüm notlar tek bir JSON dosyasında tutulur; çok sayıda (binlerce) not için bir veritabanı (ör. SQLite) daha uygun olur.
- Aynı anda iki uygulama penceresi açılırsa son kaydeden pencerenin verisi geçerli olur (eşzamanlı düzenleme desteği yok).
- `.txt` dışa aktarmada biçimlendirme (kalın, renk vb.) kaybolur; yalnızca düz metin yazılır.
- Not dosyası şifrelenmez; hassas bilgiler için uygun değildir.
- Geliştirme fikirleri: notları sabitleme, sürükle-bırak ile sıralama, karanlık tema, otomatik kaydetme zamanlayıcısı.
