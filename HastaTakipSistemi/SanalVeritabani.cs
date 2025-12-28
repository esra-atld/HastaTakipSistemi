using System;
using System.Data;

namespace HastaTakipSistemi
{
    public class SanalVeritabani
    {
        // Tüm formlardan erişilecek ortak tablolar
        public static DataTable dtPoliklinik = new DataTable();
        public static DataTable dtDoktor = new DataTable();
        public static DataTable dtIslem = new DataTable();
        public static DataTable dtHasta = new DataTable();
        public static DataTable dtYapilanIslemler = new DataTable(); // YENİ: Geçmiş işlemler için

        static SanalVeritabani()
        {
            VerileriYukle();
        }

        private static void VerileriYukle()
        {
            // --- 1. POLİKLİNİKLER ---
            dtPoliklinik.Columns.Add("PoliklinikAdi");
            dtPoliklinik.Rows.Add("Dahiliye");
            dtPoliklinik.Rows.Add("KBB");
            dtPoliklinik.Rows.Add("Göz");

            // --- 2. DOKTORLAR ---
            dtDoktor.Columns.Add("DoktorKodu");
            dtDoktor.Columns.Add("Ad");
            dtDoktor.Rows.Add("DR001", "Ahmet Yılmaz");
            dtDoktor.Rows.Add("DR002", "Ayşe Demir");

            // --- 3. İŞLEMLER ---
            dtIslem.Columns.Add("IslemAdi");
            dtIslem.Columns.Add("BirimFiyat", typeof(decimal));
            dtIslem.Rows.Add("Muayene", 500);
            dtIslem.Rows.Add("Kan Tahlili", 200);
            dtIslem.Rows.Add("Röntgen", 300);

            // --- 4. HASTALAR ---
            dtHasta.Columns.Add("DosyaNo");
            dtHasta.Columns.Add("TC");
            dtHasta.Columns.Add("Ad");
            dtHasta.Columns.Add("Soyad");
            dtHasta.Columns.Add("Telefon");
            dtHasta.Columns.Add("Cinsiyet");
            dtHasta.Columns.Add("Adres");
            dtHasta.Columns.Add("KurumAdi");

            dtHasta.Rows.Add("100", "12345678901", "Ali", "Veli", "5551112233", "Erkek", "Konya Merkez", "SGK");
            dtHasta.Rows.Add("101", "22233344455", "Ayşe", "Yılmaz", "5442223344", "Kadın", "Ankara Çankaya", "Emekli Sandığı");

            // --- 5. YAPILAN İŞLEMLER (GEÇMİŞ) ---
            dtYapilanIslemler.Columns.Add("DosyaNo");
            dtYapilanIslemler.Columns.Add("Poliklinik");
            dtYapilanIslemler.Columns.Add("Doktor");
            dtYapilanIslemler.Columns.Add("Islem");
            dtYapilanIslemler.Columns.Add("Tarih");
            dtYapilanIslemler.Columns.Add("Sonuc");

            // Örnek Veri: Ali (100) için
            dtYapilanIslemler.Rows.Add("100", "Dahiliye", "Ahmet Yılmaz", "Muayene", "25.12.2025", "İlaç yazıldı");
            dtYapilanIslemler.Rows.Add("100", "Dahiliye", "Ahmet Yılmaz", "Kan Tahlili", "25.12.2025", "Sonuç temiz");

            // Örnek Veri: Ayşe (101) için
            dtYapilanIslemler.Rows.Add("101", "Göz", "Ayşe Demir", "Göz Muayene", "26.12.2025", "Gözlük verildi");
        }
    }
}