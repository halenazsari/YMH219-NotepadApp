
namespace NotepadApp.Models
{
    /// <summary>
    /// Tek bir notu temsil eden sınıf. JSON olarak serileştirilir.
    /// </summary>
    public class Not
    {
        /// <summary>Notun benzersiz kimliği.</summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Notun başlığı.</summary>
        public string Baslik { get; set; } = string.Empty;

        /// <summary>Notun düz metin içeriği (arama ve .txt dışa aktarma için).</summary>
        public string Icerik { get; set; } = string.Empty;

        /// <summary>
        /// Notun biçimlendirilmiş (RTF) içeriği. Kalın/italik gibi biçimleri korur.
        /// Boşsa yalnızca <see cref="Icerik"/> kullanılır.
        /// </summary>
        public string? RtfIcerik { get; set; }

        /// <summary>Notun kategorisi / etiketi (ör. "Okul", "Kişisel").</summary>
        public string Kategori { get; set; } = string.Empty;

        /// <summary>Notun oluşturulma tarihi.</summary>
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        /// <summary>Notun son düzenlenme tarihi.</summary>
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        /// <summary>Parametresiz yapıcı (JSON serileştirme için gereklidir).</summary>
        public Not()
        {
        }

        public Not(string baslik, string icerik, string kategori = "")
        {
            Baslik = baslik;
            Icerik = icerik;
            Kategori = kategori;
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        /// <summary>
        /// Notun başlığını, içeriğini ve kategorisini günceller; düzenleme tarihini yeniler.
        /// </summary>
        public void Guncelle(string baslik, string icerik, string? rtfIcerik, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik;
            RtfIcerik = rtfIcerik;
            Kategori = kategori;
            DuzenlemeTarihi = DateTime.Now;
        }

        /// <summary>
        /// Notun başlık, kategori veya içeriğinde aranan metnin geçip geçmediğini döndürür.
        /// </summary>
        public bool Eslesir(string arananMetin)
        {
            if (string.IsNullOrWhiteSpace(arananMetin))
            {
                return true;
            }

            return Baslik.Contains(arananMetin, StringComparison.CurrentCultureIgnoreCase)
                || Icerik.Contains(arananMetin, StringComparison.CurrentCultureIgnoreCase)
                || Kategori.Contains(arananMetin, StringComparison.CurrentCultureIgnoreCase);
        }

        /// <summary>
        /// Notu .txt dosyasına yazılacak düz metin biçimine çevirir.
        /// </summary>
        public string DuzMetneCevir()
        {
            var kategoriSatiri = string.IsNullOrWhiteSpace(Kategori) ? "-" : Kategori;
            return $"Başlık     : {Baslik}{Environment.NewLine}"
                 + $"Kategori   : {kategoriSatiri}{Environment.NewLine}"
                 + $"Oluşturma  : {OlusturmaTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}"
                 + $"Düzenleme  : {DuzenlemeTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}"
                 + new string('-', 40) + Environment.NewLine
                 + Icerik + Environment.NewLine;
        }

        /// <summary>
        /// ListBox içinde görünecek metin.
        /// </summary>
        public override string ToString()
        {
            var baslik = string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız)" : Baslik;
            var kategori = string.IsNullOrWhiteSpace(Kategori) ? string.Empty : $"[{Kategori}] ";
            return $"{kategori}{baslik}  —  {DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }
    }
}
