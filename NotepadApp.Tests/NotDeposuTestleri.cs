using NotepadApp.Models;
using NotepadApp.Services;
using Xunit;

namespace NotepadApp.Tests
{
    public class NotDeposuTestleri : IDisposable
    {
        private readonly string _klasor;
        private readonly string _dosya;

        public NotDeposuTestleri()
        {
            _klasor = Path.Combine(Path.GetTempPath(), "NotepadAppTest_" + Guid.NewGuid().ToString("N"));
            _dosya = Path.Combine(_klasor, "notlar.json");
        }

        public void Dispose()
        {
            if (Directory.Exists(_klasor))
            {
                Directory.Delete(_klasor, recursive: true);
            }
        }

        [Fact]
        public void Yukle_DosyaYoksa_BosListeVeDosyaBulunamadiDoner()
        {
            var depo = new NotDeposu(_dosya);

            var durum = depo.Yukle();

            Assert.Equal(YuklemeDurumu.DosyaBulunamadi, durum);
            Assert.Empty(depo.Notlar);
        }

        [Fact]
        public void KaydetVeYukle_NotlarAynenGeriGelir()
        {
            var depo = new NotDeposu(_dosya);
            var not = new Not("Alışveriş", "Süt, ekmek, çay — ığüşöç", "Kişisel");
            depo.Ekle(not);
            depo.Ekle(new Not("Ödev", "NTP ödevini bitir", "Okul"));

            depo.Kaydet();
            var yeniDepo = new NotDeposu(_dosya);
            var durum = yeniDepo.Yukle();

            Assert.Equal(YuklemeDurumu.Basarili, durum);
            Assert.Equal(2, yeniDepo.Notlar.Count);
            var okunan = yeniDepo.Notlar.Single(n => n.Id == not.Id);
            Assert.Equal(not.Baslik, okunan.Baslik);
            Assert.Equal(not.Icerik, okunan.Icerik);
            Assert.Equal(not.Kategori, okunan.Kategori);
            Assert.Equal(not.OlusturmaTarihi, okunan.OlusturmaTarihi);
        }

        [Fact]
        public void Yukle_BozukDosya_YedekAlinirVeBosListeDoner()
        {
            Directory.CreateDirectory(_klasor);
            File.WriteAllText(_dosya, "{ bu geçerli bir json değil");
            var depo = new NotDeposu(_dosya);

            var durum = depo.Yukle();

            Assert.Equal(YuklemeDurumu.DosyaBozuk, durum);
            Assert.Empty(depo.Notlar);
            Assert.NotNull(depo.SonBozukDosyaYedegi);
            Assert.True(File.Exists(depo.SonBozukDosyaYedegi));
        }

        [Fact]
        public void Yukle_EksikAlanlar_VarsayilanDegerlerleDoldurulur()
        {
            Directory.CreateDirectory(_klasor);
            File.WriteAllText(_dosya, "[{\"Baslik\":null,\"Icerik\":\"merhaba\"}]");
            var depo = new NotDeposu(_dosya);

            depo.Yukle();

            var not = Assert.Single(depo.Notlar);
            Assert.Equal(string.Empty, not.Baslik);
            Assert.Equal(string.Empty, not.Kategori);
            Assert.NotEqual(Guid.Empty, not.Id);
        }

        [Fact]
        public void Sil_NotListedenKaldirilir()
        {
            var depo = new NotDeposu(_dosya);
            var not = new Not("Silinecek", "x");
            depo.Ekle(not);

            Assert.True(depo.Sil(not));
            Assert.Empty(depo.Notlar);
        }

        [Fact]
        public void Guncelle_DuzenlemeTarihiDegisirOlusturmaTarihiDegismez()
        {
            var not = new Not("Eski", "eski içerik");
            var olusturma = not.OlusturmaTarihi;
            Thread.Sleep(15);

            not.Guncelle("Yeni", "yeni içerik", null, "Okul");

            Assert.Equal("Yeni", not.Baslik);
            Assert.Equal(olusturma, not.OlusturmaTarihi);
            Assert.True(not.DuzenlemeTarihi > olusturma);
        }

        [Fact]
        public void Filtrele_BaslikIcerikVeKategorideArar()
        {
            var depo = new NotDeposu(_dosya);
            depo.Ekle(new Not("Market", "domates", "Kişisel"));
            depo.Ekle(new Not("Proje", "rapor yaz", "Okul"));
            depo.Ekle(new Not("Toplantı", "Okul aile birliği", "İş"));

            Assert.Equal(2, depo.Filtrele("okul").Count);
            Assert.Single(depo.Filtrele("DOMATES"));
            Assert.Single(depo.Filtrele("", "Okul"));
            Assert.Equal(3, depo.Filtrele("").Count);
        }

        [Fact]
        public void TxtOlarakDisaAktar_BaslikVeIcerikDosyayaYazilir()
        {
            Directory.CreateDirectory(_klasor);
            var hedef = Path.Combine(_klasor, "not.txt");
            var not = new Not("Başlığım", "İçerik satırı", "Okul");

            NotDeposu.TxtOlarakDisaAktar(not, hedef);

            var metin = File.ReadAllText(hedef);
            Assert.Contains("Başlığım", metin);
            Assert.Contains("İçerik satırı", metin);
            Assert.Contains("Okul", metin);
        }

        [Fact]
        public void JsondanIceAktar_AyniNotlarIkinciKezEklenmez()
        {
            var kaynak = new NotDeposu(Path.Combine(_klasor, "kaynak.json"));
            kaynak.Ekle(new Not("A", "1"));
            kaynak.Ekle(new Not("B", "2"));
            kaynak.Kaydet();

            var depo = new NotDeposu(_dosya);
            Assert.Equal(2, depo.JsondanIceAktar(kaynak.DosyaYolu));
            Assert.Equal(0, depo.JsondanIceAktar(kaynak.DosyaYolu));
            Assert.Equal(2, depo.Notlar.Count);
        }

        [Fact]
        public void JsondanIceAktar_DosyaYoksa_FileNotFoundExceptionFirlatir()
        {
            var depo = new NotDeposu(_dosya);

            Assert.Throws<FileNotFoundException>(() => depo.JsondanIceAktar(Path.Combine(_klasor, "yok.json")));
        }

        [Fact]
        public void Kategoriler_BenzersizVeSiraliDoner()
        {
            var depo = new NotDeposu(_dosya);
            depo.Ekle(new Not("1", "", "Okul"));
            depo.Ekle(new Not("2", "", "okul"));
            depo.Ekle(new Not("3", "", "Ev"));
            depo.Ekle(new Not("4", "", ""));

            Assert.Equal(new[] { "Ev", "Okul" }, depo.Kategoriler());
        }
    }
}
