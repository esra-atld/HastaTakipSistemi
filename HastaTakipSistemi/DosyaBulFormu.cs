using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    public partial class DosyaBulFormu : Form
    {
        public DosyaBulFormu()
        {
            InitializeComponent();
            // Elle eklediğimiz olayları kaldırdım çünkü senin tasarımın 
            // zaten arka planda bunları bağlamış durumda.
        }

        SQLBaglantisi bgl = new SQLBaglantisi();
        public static string SecilenDosyaNo = "";

        // --- FORM YÜKLENİRKEN ---
        private void DosyaBulFormu_Load(object sender, EventArgs e)
        {
            SecilenDosyaNo = "";
            try
            {
                if (cmbKriter != null)
                {
                    cmbKriter.Items.Clear();
                    cmbKriter.Items.Add("Ad");
                    cmbKriter.Items.Add("Soyad");
                    cmbKriter.Items.Add("Dosya No");
                    cmbKriter.Items.Add("TC Kimlik");
                    cmbKriter.SelectedIndex = 0;
                }
                Listele();
            }
            catch { }
        }

        void Listele()
        {
            try
            {
                string sorgu = "Select dosyano as 'Dosya No', ad as 'Ad', soyad as 'Soyad', tc as 'TC Kimlik', kurumadi as 'Kurum' From hasta";
                SqlDataAdapter da = new SqlDataAdapter(sorgu, bgl.baglanti());
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridDosyalar.DataSource = dt;
            }
            catch { }
        }

        // --- İŞTE HATAYI ÇÖZEN KISIM BURASI ---
        // Bilgisayarın ısrarla "_1" ile biten bu metodu arıyordu.
        // Biz de adını tam onun istediği gibi yaptık.
        private void txtAranan_TextChanged_1(object sender, EventArgs e)
        {
            AramaYap();
        }

        // Eğer normal TextChanged'i de ararsa diye bunu da ekledik
        private void txtAranan_TextChanged(object sender, EventArgs e)
        {
            AramaYap();
        }

        // Hata listende bu metodu da aradığını söylüyordu, boş da olsa ekledik.
        private void cmbKriter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Gerekirse buraya kod yazılır şimdilik boş kalsın hata vermesin
        }

        // Ortak Arama Fonksiyonu
        void AramaYap()
        {
            try
            {
                string kriter = "ad";
                if (cmbKriter != null && cmbKriter.Text == "Soyad") kriter = "soyad";
                else if (cmbKriter != null && cmbKriter.Text == "Dosya No") kriter = "dosyano";
                else if (cmbKriter != null && cmbKriter.Text == "TC Kimlik") kriter = "tc";

                string sorgu = "";
                if (txtAranan.Text == "")
                    sorgu = "Select dosyano as 'Dosya No', ad as 'Ad', soyad as 'Soyad', tc as 'TC Kimlik', kurumadi as 'Kurum' From hasta";
                else
                    sorgu = "Select dosyano as 'Dosya No', ad as 'Ad', soyad as 'Soyad', tc as 'TC Kimlik', kurumadi as 'Kurum' From hasta WHERE " + kriter + " LIKE '%" + txtAranan.Text + "%'";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, bgl.baglanti());
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridDosyalar.DataSource = dt;
            }
            catch { }
        }

        private void gridDosyalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SecilenDosyaNo = gridDosyalar.Rows[e.RowIndex].Cells[0].Value.ToString();
                this.Close();
            }
        }
    }
}