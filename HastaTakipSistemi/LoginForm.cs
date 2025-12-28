using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtSifre.PasswordChar = '*'; // Şifreyi gizler
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                // SQL tablonuzdaki 'kullaniciAd' sütun ismine göre sorgu güncellendi
                SqlCommand komut = new SqlCommand("SELECT * FROM kullanici WHERE kullaniciAd=@p1 AND sifre=@p2", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text);
                komut.Parameters.AddWithValue("@p2", txtSifre.Text);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    MessageBox.Show("Giriş Başarılı! Hoşgeldiniz.", "Sistem", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                bgl.baglanti().Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı Hatası: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            txtKullaniciAdi.Focus();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Hata listesindeki boş metodları susturmak için:
        private void LoginForm_Load(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { btnGiris_Click(null, null); }
        private void button2_Click(object sender, EventArgs e) { btnTemizle_Click(null, null); }
        private void button3_Click(object sender, EventArgs e) { btnCikis_Click(null, null); }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (this.DialogResult != DialogResult.OK)
            {
                Application.Exit();
            }
        }
    }
}