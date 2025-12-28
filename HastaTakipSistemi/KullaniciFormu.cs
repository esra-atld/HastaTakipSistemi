using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    public partial class KullaniciFormu : Form
    {
        public KullaniciFormu()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // Tasarımındaki 'btnEkle' butonunun olay metodudur
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // SQL tablonuzdaki sütun isimleri ve tasarımındaki isimler
                SqlCommand komut = new SqlCommand("insert into kullanici (kullaniciAd, sifre, ad, soyad, tc, dogumtarihi, isebaslama, maas, ceptel, adres, yetki) values (@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)", bgl.baglanti());

                komut.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);
                komut.Parameters.AddWithValue("@p2", txtSifre.Text);
                komut.Parameters.AddWithValue("@p3", txtAd.Text);
                komut.Parameters.AddWithValue("@p4", txtSoyad.Text);
                komut.Parameters.AddWithValue("@p5", txtTC.Text);
                komut.Parameters.AddWithValue("@p6", dtpDogumTarihi.Value.ToString("yyyy-MM-dd"));
                komut.Parameters.AddWithValue("@p7", dtpIseBaslama.Value.ToString("yyyy-MM-dd"));
                komut.Parameters.AddWithValue("@p8", txtMaas.Text);
                komut.Parameters.AddWithValue("@p9", txtTel.Text);
                komut.Parameters.AddWithValue("@p10", txtAdres.Text);
                komut.Parameters.AddWithValue("@p11", cmbYetki.Text);

                komut.ExecuteNonQuery();
                bgl.baglanti().Close();

                MessageBox.Show("Yeni kullanıcı başarıyla sisteme eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Tasarım dosyasındaki kayıp Load olayını susturmak için
        private void KullaniciFormu_Load_1(object sender, EventArgs e) { }
    }
}