using System.Diagnostics;
using System.Text.Json;
using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp
{
    /// <summary>
    /// Ana pencere: not listesi, arama/filtreleme ve not düzenleyici.
    /// Tüm dosya işlemleri <see cref="NotDeposu"/> sınıfına devredilir.
    /// </summary>
    public partial class MainForm : Form
    {
        private const string TumKategoriler = "(Tüm kategoriler)";

        private readonly NotDeposu _depo;

        /// <summary>Düzenleyicide açık olan not; yeni (henüz kaydedilmemiş) not için null.</summary>
        private Not? _aktifNot;

        /// <summary>Düzenleyicide kaydedilmemiş değişiklik var mı?</summary>
        private bool _degisiklikVar;

        /// <summary>Kod ile kontrol doldurulurken olayların tetiklenmesini engeller.</summary>
        private bool _arayuzGuncelleniyor;

        public MainForm()
        {
            InitializeComponent();
            _depo = new NotDeposu(NotDeposu.VarsayilanDosyaYolu());
        }

        #region Form olayları

        private void MainForm_Load(object? sender, EventArgs e)
        {
            dosyaYoluLabel.Text = _depo.DosyaYolu;
            NotlariDosyadanYukle();
            YeniNotBaslat();
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!KaydedilmemisDegisiklikleriSor())
            {
                e.Cancel = true;
            }
        }

        #endregion

        #region Yükleme / kaydetme

        /// <summary>
        /// Notları JSON dosyasından yükler ve sonucu kullanıcıya bildirir.
        /// </summary>
        private void NotlariDosyadanYukle()
        {
            try
            {
                var durum = _depo.Yukle();
                switch (durum)
                {
                    case YuklemeDurumu.Basarili:
                        DurumYaz($"{_depo.Notlar.Count} not yüklendi.");
                        break;

                    case YuklemeDurumu.DosyaBulunamadi:
                        DurumYaz("Kayıtlı not dosyası bulunamadı. İlk notunuzu kaydettiğinizde dosya oluşturulacak.");
                        break;

                    case YuklemeDurumu.DosyaBozuk:
                        MessageBox.Show(this,
                            "Not dosyası okunamadı çünkü bozuk görünüyor.\n\n" +
                            "Verilerinizi kaybetmemeniz için dosyanın bir yedeği alındı:\n" +
                            _depo.SonBozukDosyaYedegi + "\n\n" +
                            "Uygulama boş bir not listesiyle açılıyor.",
                            "Bozuk dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DurumYaz("Bozuk dosya yedeklendi; boş liste ile başlandı.");
                        break;
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this,
                    "Not dosyası okunurken bir hata oluştu:\n" + ex.Message,
                    "Yükleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Notlar yüklenemedi.");
            }

            KategorileriYenile();
            ListeyiYenile();
        }

        /// <summary>
        /// Tüm notları dosyaya yazar (her işlemden sonra otomatik çağrılır).
        /// </summary>
        /// <returns>Kaydetme başarılıysa true.</returns>
        private bool DosyayaKaydet()
        {
            try
            {
                _depo.Kaydet();
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this,
                    "Notlar dosyaya kaydedilemedi:\n" + ex.Message + "\n\n" +
                    "Değişiklikleriniz yalnızca bellekte duruyor; lütfen tekrar deneyin.",
                    "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Kaydetme başarısız!");
                return false;
            }
        }

        #endregion

        #region Not işlemleri (ekle / düzenle / sil)

        private void yeniButton_Click(object? sender, EventArgs e)
        {
            if (!KaydedilmemisDegisiklikleriSor())
            {
                return;
            }

            notlarListBox.ClearSelected();
            YeniNotBaslat();
            DurumYaz("Yeni not oluşturuluyor.");
        }

        private void kaydetButton_Click(object? sender, EventArgs e)
        {
            AktifNotuKaydet();
        }

        /// <summary>
        /// Düzenleyicideki bilgileri yeni bir nota ya da açık olan nota yazar ve dosyaya kaydeder.
        /// </summary>
        /// <returns>İşlem tamamlandıysa true.</returns>
        private bool AktifNotuKaydet()
        {
            var baslik = baslikTextBox.Text.Trim();
            var kategori = kategoriComboBox.Text.Trim();
            var icerik = icerikRichTextBox.Text;

            if (baslik.Length == 0)
            {
                if (string.IsNullOrWhiteSpace(icerik))
                {
                    MessageBox.Show(this, "Boş bir not kaydedilemez. Lütfen bir başlık girin.",
                        "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    baslikTextBox.Focus();
                    return false;
                }

                // Başlık girilmemişse içeriğin ilk satırını başlık yap.
                baslik = IlkSatiriBaslikYap(icerik);
                _arayuzGuncelleniyor = true;
                baslikTextBox.Text = baslik;
                _arayuzGuncelleniyor = false;
            }

            // Biçimlendirmenin (kalın, italik, renk...) korunması için RTF de saklanır.
            var rtf = icerikRichTextBox.Rtf;
            bool yeniMi = _aktifNot == null;

            if (_aktifNot == null)
            {
                _aktifNot = new Not(baslik, icerik, kategori) { RtfIcerik = rtf };
                _depo.Ekle(_aktifNot);
            }
            else
            {
                _aktifNot.Guncelle(baslik, icerik, rtf, kategori);
            }

            if (!DosyayaKaydet())
            {
                return false;
            }

            _degisiklikVar = false;
            KategorileriYenile();
            ListeyiYenile(_aktifNot);
            TarihBilgisiniGoster();
            DurumYaz(yeniMi ? $"\"{baslik}\" eklendi ve kaydedildi." : $"\"{baslik}\" güncellendi ve kaydedildi.");
            return true;
        }

        private void silButton_Click(object? sender, EventArgs e)
        {
            if (_aktifNot == null)
            {
                if (_degisiklikVar)
                {
                    // Kaydedilmemiş yeni notu temizle
                    YeniNotBaslat();
                    DurumYaz("Kaydedilmemiş not temizlendi.");
                }
                else
                {
                    MessageBox.Show(this, "Silmek için listeden bir not seçin.",
                        "Not seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            var cevap = MessageBox.Show(this,
                $"\"{_aktifNot.Baslik}\" başlıklı not kalıcı olarak silinecek. Emin misiniz?",
                "Notu sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            var silinenBaslik = _aktifNot.Baslik;
            _depo.Sil(_aktifNot);
            DosyayaKaydet();

            YeniNotBaslat();
            KategorileriYenile();
            ListeyiYenile();
            DurumYaz($"\"{silinenBaslik}\" silindi.");
        }

        private void notlarListBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_arayuzGuncelleniyor || notlarListBox.SelectedItem is not Not secilen || secilen == _aktifNot)
            {
                return;
            }

            if (!KaydedilmemisDegisiklikleriSor())
            {
                // Kullanıcı iptal etti: eski seçime geri dön.
                _arayuzGuncelleniyor = true;
                if (_aktifNot != null && notlarListBox.Items.Contains(_aktifNot))
                {
                    notlarListBox.SelectedItem = _aktifNot;
                }
                else
                {
                    notlarListBox.ClearSelected();
                }
                _arayuzGuncelleniyor = false;
                return;
            }

            NotuDuzenleyicideAc(secilen);
        }

        #endregion

        #region Dışa / içe aktarma

        private void txtDisaAktarButton_Click(object? sender, EventArgs e)
        {
            if (_aktifNot == null || _degisiklikVar)
            {
                if (_aktifNot == null && !_degisiklikVar)
                {
                    MessageBox.Show(this, "Dışa aktarmak için bir not seçin veya yazın.",
                        "Not seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var cevap = MessageBox.Show(this,
                    "Dışa aktarmadan önce not kaydedilmeli. Şimdi kaydedilsin mi?",
                    "Kaydet", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (cevap != DialogResult.OK || !AktifNotuKaydet())
                {
                    return;
                }
            }

            var not = _aktifNot!;
            using var dialog = new SaveFileDialog
            {
                Title = "Notu düz metin olarak kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*",
                FileName = GecerliDosyaAdi(not.Baslik) + ".txt",
                DefaultExt = "txt",
                AddExtension = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                NotDeposu.TxtOlarakDisaAktar(not, dialog.FileName);
                DurumYaz($"Not dışa aktarıldı: {dialog.FileName}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Dosya yazılamadı:\n" + ex.Message,
                    "Dışa aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void jsonIceAktarMenuItem_Click(object? sender, EventArgs e)
        {
            if (!KaydedilmemisDegisiklikleriSor())
            {
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "İçe aktarılacak not dosyasını seçin",
                Filter = "JSON dosyası (*.json)|*.json|Tüm dosyalar (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                var eklenen = _depo.JsondanIceAktar(dialog.FileName);
                DosyayaKaydet();
                KategorileriYenile();
                ListeyiYenile(_aktifNot);
                DurumYaz($"{eklenen} not içe aktarıldı.");
                MessageBox.Show(this, $"{eklenen} yeni not içe aktarıldı.",
                    "İçe aktarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(this, "Seçilen dosya bulunamadı.",
                    "İçe aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (JsonException)
            {
                MessageBox.Show(this, "Seçilen dosya geçerli bir not dosyası değil.",
                    "İçe aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Dosya okunamadı:\n" + ex.Message,
                    "İçe aktarma hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void jsonYedekleMenuItem_Click(object? sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Tüm notları yedekle",
                Filter = "JSON dosyası (*.json)|*.json",
                FileName = $"notlar-yedek-{DateTime.Now:yyyyMMdd}.json",
                DefaultExt = "json",
                AddExtension = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _depo.JsonaDisaAktar(dialog.FileName);
                DurumYaz($"{_depo.Notlar.Count} not yedeklendi: {dialog.FileName}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Yedek dosyası yazılamadı:\n" + ex.Message,
                    "Yedekleme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dosyadanYenidenYukleMenuItem_Click(object? sender, EventArgs e)
        {
            if (!KaydedilmemisDegisiklikleriSor())
            {
                return;
            }

            NotlariDosyadanYukle();
            YeniNotBaslat();
        }

        private void veriKlasoruMenuItem_Click(object? sender, EventArgs e)
        {
            var klasor = Path.GetDirectoryName(_depo.DosyaYolu)!;
            try
            {
                Directory.CreateDirectory(klasor);
                Process.Start(new ProcessStartInfo { FileName = klasor, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Klasör açılamadı:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cikisMenuItem_Click(object? sender, EventArgs e)
        {
            Close();
        }

        #endregion

        #region Biçimlendirme (RichTextBox)

        private void kalinMenuItem_Click(object? sender, EventArgs e) => YaziStiliniDegistir(FontStyle.Bold);

        private void italikMenuItem_Click(object? sender, EventArgs e) => YaziStiliniDegistir(FontStyle.Italic);

        private void altiCiziliMenuItem_Click(object? sender, EventArgs e) => YaziStiliniDegistir(FontStyle.Underline);

        /// <summary>
        /// Seçili metnin kalın/italik/altı çizili özelliğini açar veya kapatır.
        /// </summary>
        private void YaziStiliniDegistir(FontStyle stil)
        {
            var mevcutFont = icerikRichTextBox.SelectionFont ?? icerikRichTextBox.Font;
            var yeniStil = mevcutFont.Style ^ stil;
            icerikRichTextBox.SelectionFont = new Font(mevcutFont, yeniStil);
            icerikRichTextBox.Focus();
        }

        private void yaziTipiMenuItem_Click(object? sender, EventArgs e)
        {
            using var dialog = new FontDialog
            {
                Font = icerikRichTextBox.SelectionFont ?? icerikRichTextBox.Font,
                ShowEffects = true
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                icerikRichTextBox.SelectionFont = dialog.Font;
            }
        }

        private void yaziRengiMenuItem_Click(object? sender, EventArgs e)
        {
            using var dialog = new ColorDialog { Color = icerikRichTextBox.SelectionColor };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                icerikRichTextBox.SelectionColor = dialog.Color;
            }
        }

        private void bicimiTemizleMenuItem_Click(object? sender, EventArgs e)
        {
            if (icerikRichTextBox.SelectionLength == 0)
            {
                icerikRichTextBox.SelectAll();
            }

            icerikRichTextBox.SelectionFont = icerikRichTextBox.Font;
            icerikRichTextBox.SelectionColor = icerikRichTextBox.ForeColor;
            DurumYaz("Biçimlendirme temizlendi.");
        }

        #endregion

        #region Arama / filtreleme

        private void filtre_Changed(object? sender, EventArgs e)
        {
            if (_arayuzGuncelleniyor)
            {
                return;
            }

            ListeyiYenile(_aktifNot);
        }

        #endregion

        #region Yardım

        private void hakkindaMenuItem_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Not Defteri\n\n" +
                "YMH 219 — Nesne Tabanlı Programlama\n" +
                "Dosya İşlemleri ve Serileştirme Ödevi\n\n" +
                "Notlar şu dosyada saklanır:\n" + _depo.DosyaYolu,
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Yardımcı metotlar

        private void editor_Changed(object? sender, EventArgs e)
        {
            if (_arayuzGuncelleniyor)
            {
                return;
            }

            _degisiklikVar = true;
            BasligiGuncelle();
        }

        /// <summary>
        /// Kaydedilmemiş değişiklik varsa kullanıcıya sorar.
        /// </summary>
        /// <returns>İşleme devam edilebilirse true, kullanıcı iptal ettiyse false.</returns>
        private bool KaydedilmemisDegisiklikleriSor()
        {
            if (!_degisiklikVar)
            {
                return true;
            }

            // Boş yeni bir not için sormaya gerek yok.
            if (_aktifNot == null
                && string.IsNullOrWhiteSpace(baslikTextBox.Text)
                && string.IsNullOrWhiteSpace(icerikRichTextBox.Text))
            {
                return true;
            }

            var cevap = MessageBox.Show(this,
                "Notta kaydedilmemiş değişiklikler var. Kaydetmek ister misiniz?",
                "Kaydedilmemiş değişiklikler",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            return cevap switch
            {
                DialogResult.Yes => AktifNotuKaydet(),
                DialogResult.No => true,
                _ => false
            };
        }

        /// <summary>Düzenleyiciyi boş, yeni bir not için hazırlar.</summary>
        private void YeniNotBaslat()
        {
            _arayuzGuncelleniyor = true;
            _aktifNot = null;
            baslikTextBox.Clear();
            kategoriComboBox.Text = string.Empty;
            icerikRichTextBox.Clear();
            icerikRichTextBox.SelectionFont = icerikRichTextBox.Font;
            icerikRichTextBox.SelectionColor = icerikRichTextBox.ForeColor;
            notlarListBox.ClearSelected();
            _arayuzGuncelleniyor = false;

            _degisiklikVar = false;
            TarihBilgisiniGoster();
            BasligiGuncelle();
            baslikTextBox.Focus();
        }

        /// <summary>Seçilen notu düzenleyiciye yükler.</summary>
        private void NotuDuzenleyicideAc(Not not)
        {
            _arayuzGuncelleniyor = true;
            _aktifNot = not;
            baslikTextBox.Text = not.Baslik;
            kategoriComboBox.Text = not.Kategori;

            if (!string.IsNullOrEmpty(not.RtfIcerik))
            {
                try
                {
                    icerikRichTextBox.Rtf = not.RtfIcerik;
                }
                catch (ArgumentException)
                {
                    // RTF bozuksa düz metne geri dön.
                    icerikRichTextBox.Text = not.Icerik;
                }
            }
            else
            {
                icerikRichTextBox.Clear();
                icerikRichTextBox.SelectionFont = icerikRichTextBox.Font;
                icerikRichTextBox.Text = not.Icerik;
            }

            _arayuzGuncelleniyor = false;
            _degisiklikVar = false;
            TarihBilgisiniGoster();
            BasligiGuncelle();
            DurumYaz($"\"{not.Baslik}\" açıldı.");
        }

        /// <summary>
        /// Listeyi arama metni ve kategori filtresine göre yeniden doldurur.
        /// </summary>
        private void ListeyiYenile(Not? secilecek = null)
        {
            var kategori = kategoriFiltreComboBox.SelectedItem as string;
            if (kategori == TumKategoriler)
            {
                kategori = null;
            }

            var liste = _depo.Filtrele(aramaTextBox.Text.Trim(), kategori);

            _arayuzGuncelleniyor = true;
            notlarListBox.BeginUpdate();
            notlarListBox.Items.Clear();
            foreach (var not in liste)
            {
                notlarListBox.Items.Add(not);
            }

            if (secilecek != null && liste.Contains(secilecek))
            {
                notlarListBox.SelectedItem = secilecek;
            }
            notlarListBox.EndUpdate();
            _arayuzGuncelleniyor = false;

            var toplam = _depo.Notlar.Count;
            notSayisiLabel.Text = liste.Count == toplam
                ? $"{toplam} not"
                : $"{liste.Count} / {toplam} not gösteriliyor";
        }

        /// <summary>
        /// Kategori filtresi ve not kategorisi açılır listelerini günceller.
        /// </summary>
        private void KategorileriYenile()
        {
            var kategoriler = _depo.Kategoriler();
            var seciliFiltre = kategoriFiltreComboBox.SelectedItem as string;
            var yazilanKategori = kategoriComboBox.Text;

            _arayuzGuncelleniyor = true;

            kategoriFiltreComboBox.Items.Clear();
            kategoriFiltreComboBox.Items.Add(TumKategoriler);
            foreach (var k in kategoriler)
            {
                kategoriFiltreComboBox.Items.Add(k);
            }
            kategoriFiltreComboBox.SelectedItem =
                seciliFiltre != null && kategoriFiltreComboBox.Items.Contains(seciliFiltre)
                    ? seciliFiltre
                    : TumKategoriler;

            kategoriComboBox.Items.Clear();
            foreach (var k in kategoriler)
            {
                kategoriComboBox.Items.Add(k);
            }
            kategoriComboBox.Text = yazilanKategori;

            _arayuzGuncelleniyor = false;
        }

        private void TarihBilgisiniGoster()
        {
            tarihLabel.Text = _aktifNot == null
                ? "Yeni not (henüz kaydedilmedi)"
                : $"Oluşturma: {_aktifNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}    •    " +
                  $"Son düzenleme: {_aktifNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }

        /// <summary>Pencere başlığında açık notu ve kaydedilmemiş değişiklik işaretini gösterir.</summary>
        private void BasligiGuncelle()
        {
            var notAdi = _aktifNot?.Baslik ?? "Yeni not";
            Text = $"{(_degisiklikVar ? "* " : string.Empty)}{notAdi} - Not Defteri";
        }

        private void DurumYaz(string mesaj)
        {
            durumLabel.Text = $"[{DateTime.Now:HH:mm:ss}] {mesaj}";
        }

        private static string IlkSatiriBaslikYap(string icerik)
        {
            var ilkSatir = icerik.Trim().Split('\n')[0].Trim();
            return ilkSatir.Length > 50 ? ilkSatir[..50] + "..." : ilkSatir;
        }

        private static string GecerliDosyaAdi(string baslik)
        {
            var gecersiz = Path.GetInvalidFileNameChars();
            var temiz = new string(baslik.Select(c => gecersiz.Contains(c) ? '_' : c).ToArray()).Trim();
            return string.IsNullOrEmpty(temiz) ? "not" : temiz;
        }

        #endregion
    }
}
