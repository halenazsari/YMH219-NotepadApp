using System.Text;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Services
{
    /// <summary>
    /// Yükleme işleminin sonucunu kullanıcıya bildirmek için kullanılır.
    /// </summary>
    public enum YuklemeDurumu
    {
        /// <summary>Dosya başarıyla okundu.</summary>
        Basarili,
        /// <summary>Dosya bulunamadı; boş liste ile başlandı (ilk çalıştırma).</summary>
        DosyaBulunamadi,
        /// <summary>Dosya bozuktu; yedeği alındı ve boş liste ile başlandı.</summary>
        DosyaBozuk
    }

    /// <summary>
    /// Notları bir koleksiyonda (List&lt;Not&gt;) tutar; JSON dosyasına
    /// serileştirerek kaydeder ve dosyadan geri yükler.
    /// </summary>
    public class NotDeposu
    {
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly List<Not> _notlar = new();

        /// <summary>Notların kaydedildiği JSON dosyasının tam yolu.</summary>
        public string DosyaYolu { get; }

        /// <summary>Bozuk dosya bulunduğunda alınan yedeğin yolu (yoksa null).</summary>
        public string? SonBozukDosyaYedegi { get; private set; }

        /// <summary>Notların salt okunur listesi.</summary>
        public IReadOnlyList<Not> Notlar => _notlar;

        public NotDeposu(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        /// <summary>
        /// Varsayılan veri dosyası: %AppData%\YMH219-NotepadApp\notlar.json
        /// </summary>
        public static string VarsayilanDosyaYolu()
        {
            var klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-NotepadApp");
            return Path.Combine(klasor, "notlar.json");
        }

        public void Ekle(Not not)
        {
            ArgumentNullException.ThrowIfNull(not);
            _notlar.Add(not);
        }

        public bool Sil(Not not)
        {
            return _notlar.Remove(not);
        }

        /// <summary>
        /// Aranan metne göre filtrelenmiş ve son düzenlenen en üstte olacak şekilde
        /// sıralanmış notları döndürür.
        /// </summary>
        public List<Not> Filtrele(string arananMetin, string? kategori = null)
        {
            return _notlar
                .Where(n => n.Eslesir(arananMetin))
                .Where(n => string.IsNullOrEmpty(kategori)
                            || string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase))
                .OrderByDescending(n => n.DuzenlemeTarihi)
                .ToList();
        }

        /// <summary>Notlarda kullanılan benzersiz kategoriler.</summary>
        public List<string> Kategoriler()
        {
            return _notlar
                .Select(n => n.Kategori.Trim())
                .Where(k => k.Length > 0)
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(k => k, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        /// <summary>
        /// Notları JSON dosyasına serileştirerek kaydeder.
        /// Önce geçici bir dosyaya yazılır, ardından asıl dosyanın yerine taşınır;
        /// böylece yazma sırasında bir hata olursa eski veriler bozulmaz.
        /// </summary>
        /// <exception cref="IOException">Dosyaya yazılamazsa.</exception>
        /// <exception cref="UnauthorizedAccessException">Klasöre yazma izni yoksa.</exception>
        public void Kaydet()
        {
            var klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            var json = JsonSerializer.Serialize(_notlar, JsonAyarlari);
            var geciciDosya = DosyaYolu + ".tmp";

            using (var yazici = new StreamWriter(geciciDosya, false, new UTF8Encoding(false)))
            {
                yazici.Write(json);
            }

            File.Move(geciciDosya, DosyaYolu, overwrite: true);
        }

        /// <summary>
        /// Notları JSON dosyasından okur. Dosya yoksa veya bozuksa uygulama
        /// çökmez; boş liste ile devam edilir ve durum geri döndürülür.
        /// </summary>
        /// <exception cref="IOException">Dosya okunamazsa (ör. başka bir program kilitlediyse).</exception>
        public YuklemeDurumu Yukle()
        {
            _notlar.Clear();
            SonBozukDosyaYedegi = null;

            if (!File.Exists(DosyaYolu))
            {
                return YuklemeDurumu.DosyaBulunamadi;
            }

            string json;
            using (var okuyucu = new StreamReader(DosyaYolu, Encoding.UTF8))
            {
                json = okuyucu.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                return YuklemeDurumu.Basarili;
            }

            try
            {
                var okunan = JsonSerializer.Deserialize<List<Not>>(json, JsonAyarlari);
                if (okunan != null)
                {
                    // Eksik alanlara (null) karşı koruma
                    foreach (var not in okunan.Where(n => n != null))
                    {
                        not.Baslik ??= string.Empty;
                        not.Icerik ??= string.Empty;
                        not.Kategori ??= string.Empty;
                        if (not.Id == Guid.Empty)
                        {
                            not.Id = Guid.NewGuid();
                        }
                        _notlar.Add(not);
                    }
                }
                return YuklemeDurumu.Basarili;
            }
            catch (JsonException)
            {
                // Bozuk dosyayı silmek yerine yedeğini al; kullanıcı verisi kaybolmasın.
                SonBozukDosyaYedegi = Path.Combine(
                    Path.GetDirectoryName(DosyaYolu) ?? string.Empty,
                    $"{Path.GetFileNameWithoutExtension(DosyaYolu)}.bozuk-{DateTime.Now:yyyyMMdd-HHmmss}.json");
                File.Copy(DosyaYolu, SonBozukDosyaYedegi, overwrite: true);
                return YuklemeDurumu.DosyaBozuk;
            }
        }

        /// <summary>
        /// Tek bir notu düz metin (.txt) dosyası olarak dışa aktarır.
        /// </summary>
        public static void TxtOlarakDisaAktar(Not not, string hedefDosya)
        {
            ArgumentNullException.ThrowIfNull(not);
            using var yazici = new StreamWriter(hedefDosya, false, new UTF8Encoding(true));
            yazici.Write(not.DuzMetneCevir());
        }

        /// <summary>
        /// Başka bir JSON dosyasındaki notları mevcut notlara ekler (içe aktarma).
        /// Aynı kimliğe sahip notlar tekrar eklenmez.
        /// </summary>
        /// <returns>Eklenen not sayısı.</returns>
        /// <exception cref="FileNotFoundException">Dosya yoksa.</exception>
        /// <exception cref="JsonException">Dosya geçerli bir not listesi değilse.</exception>
        public int JsondanIceAktar(string kaynakDosya)
        {
            if (!File.Exists(kaynakDosya))
            {
                throw new FileNotFoundException("İçe aktarılacak dosya bulunamadı.", kaynakDosya);
            }

            string json;
            using (var okuyucu = new StreamReader(kaynakDosya, Encoding.UTF8))
            {
                json = okuyucu.ReadToEnd();
            }

            var okunan = JsonSerializer.Deserialize<List<Not>>(json, JsonAyarlari)
                         ?? throw new JsonException("Dosyada not listesi bulunamadı.");

            var mevcutIdler = _notlar.Select(n => n.Id).ToHashSet();
            var eklenen = 0;
            foreach (var not in okunan.Where(n => n != null && !mevcutIdler.Contains(n.Id)))
            {
                not.Baslik ??= string.Empty;
                not.Icerik ??= string.Empty;
                not.Kategori ??= string.Empty;
                _notlar.Add(not);
                eklenen++;
            }
            return eklenen;
        }

        /// <summary>
        /// Tüm notları seçilen bir konuma JSON olarak yedekler.
        /// </summary>
        public void JsonaDisaAktar(string hedefDosya)
        {
            var json = JsonSerializer.Serialize(_notlar, JsonAyarlari);
            using var yazici = new StreamWriter(hedefDosya, false, new UTF8Encoding(false));
            yazici.Write(json);
        }
    }
}
