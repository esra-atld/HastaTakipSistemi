using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HastaTakipSistemi
{
    public partial class FrmHastaDetay : Form
    {
        public FrmHastaDetay()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // Ana formun buradaki verilere erişebilmesi için STATİK değişkenler
        public static string aktarilacakAd = "";
        public static string aktarilacakSoyad = "";

        // Ana formdan buraya veri gelmesini sağlayan değişkenler
        public string gelenDosyaNo = "";
        public int baslangicSekmesi = 0;

        private void FrmHastaDetay_Load(object sender, EventArgs e)
        {
            // Statik değişkenleri her açılışta sıfırlayalım ki eski veri kalmasın
            aktarilacakAd = "";
            aktarilacakSoyad = "";

            // Sekme ayarı
            try
            {
                if (tabControl1 != null) tabControl1.SelectedIndex = baslangicSekmesi;
            }
            catch { }

            // Cinsiyet kutusunu doldur
            if (cmbCinsiyet != null && cmbCinsiyet.Items.Count == 0)
            {
                cmbCinsiyet.Items.Add("Erkek");
                cmbCinsiyet.Items.Add("Kadın");
            }

            // Eğer dosya no varsa (Düzenleme modu), veritabanından çek
            if (!string.IsNullOrEmpty(gelenDosyaNo))
            {
                this.Text = "Hasta Detay - Dosya No: " + gelenDosyaNo;
                BilgileriVeritabanindanGetir();
            }
        }

        private void BilgileriVeritabanindanGetir()
        {
            try
            {
                SqlCommand komut = new SqlCommand("SELECT * FROM hasta WHERE dosyano=@p1", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", gelenDosyaNo);

                SqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    if (txtTC != null) txtTC.Text = dr["tc"].ToString();
                    if (txtAd != null) txtAd.Text = dr["ad"].ToString();
                    if (txtSoyad != null) txtSoyad.Text = dr["soyad"].ToString();
                    if (cmbCinsiyet != null) cmbCinsiyet.Text = dr["cinsiyet"].ToString();
                    if (txtTel != null) txtTel.Text = dr["ceptel"].ToString();
                    if (txtAdres != null) txtAdres.Text = dr["adres"].ToString();
                }
                bgl.baglanti().Close();
            }
            catch (Exception ex) { MessageBox.Show("Veri getirme hatası: " + ex.Message); }
        }

        // Güncelle / Tamam Butonu
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. ADIM: Bilgileri ana forma aktarmak üzere statik değişkenlere hapsediyoruz
                aktarilacakAd = txtAd.Text;
                aktarilacakSoyad = txtSoyad.Text;

                // 2. ADIM: Eğer bir dosya no varsa veritabanını da güncelle (Opsiyonel)
                if (!string.IsNullOrEmpty(gelenDosyaNo))
                {
                    string sorgu = "UPDATE hasta SET tc=@p1, ad=@p2, soyad=@p3, cinsiyet=@p4, ceptel=@p5, adres=@p6 WHERE dosyano=@p7";
                    SqlCommand komut = new SqlCommand(sorgu, bgl.baglanti());
                    komut.Parameters.AddWithValue("@p1", txtTC.Text);
                    komut.Parameters.AddWithValue("@p2", txtAd.Text);
                    komut.Parameters.AddWithValue("@p3", txtSoyad.Text);
                    komut.Parameters.AddWithValue("@p4", cmbCinsiyet.Text);
                    komut.Parameters.AddWithValue("@p5", txtTel.Text);
                    komut.Parameters.AddWithValue("@p6", txtAdres.Text);
                    komut.Parameters.AddWithValue("@p7", gelenDosyaNo);
                    komut.ExecuteNonQuery();
                    MessageBox.Show("Bilgiler güncellendi ve aktarılıyor.");
                }
                else
                {
                    MessageBox.Show("Bilgiler ana ekrana aktarıldı.");
                }

                this.Close(); // Formu kapatınca ana forma geri döner
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void label5_Click(object sender, EventArgs e) { }
        private void tabPage1_Click(object sender, EventArgs e) { }
    }
}