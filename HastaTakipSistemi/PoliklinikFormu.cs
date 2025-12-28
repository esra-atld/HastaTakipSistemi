using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    public partial class PoliklinikFormu : Form
    {
        public PoliklinikFormu()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();

        // Hata listesindeki CS0103 hatasını çözmek için bu metodu ekledik
        private void PoliklinikFormu_Load(object sender, EventArgs e)
        {
            // Form açıldığında yapılmasını istediğin bir işlem varsa buraya yazabilirsin
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string durum = chkDurum.Checked ? "true" : "false";

                SqlCommand komut = new SqlCommand("insert into poliklinik (poliklinikadi, durum) values (@p1,@p2)", bgl.baglanti());
                komut.Parameters.AddWithValue("@p1", cmbPoliklinikAd.Text);
                komut.Parameters.AddWithValue("@p2", durum);

                komut.ExecuteNonQuery();
                bgl.baglanti().Close();

                MessageBox.Show(cmbPoliklinikAd.Text + " polikliniği başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cmbPoliklinikAd.Text = "";
                chkDurum.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}