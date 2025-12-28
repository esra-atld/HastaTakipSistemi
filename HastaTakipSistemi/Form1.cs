using System;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // 1. Ana Gri Ekran TAM EKRAN açýlsýn
            this.WindowState = FormWindowState.Maximized;

            // 2. Diðer formlarý içinde tutsun
            this.IsMdiContainer = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Burasý boþ kalsýn
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            // --- ADIM 1: LOGÝN EKRANI ---
            LoginForm giris = new LoginForm();
            giris.StartPosition = FormStartPosition.CenterScreen;
            giris.ShowDialog();

            // --- ADIM 2: HASTA ÝÞLEMLERÝ EKRANI ---
            HastaIslemleri hastaSayfasi = new HastaIslemleri();
            hastaSayfasi.MdiParent = this;
            hastaSayfasi.StartPosition = FormStartPosition.CenterScreen;
            hastaSayfasi.Show();
        }

        private void referanslarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Ýsteðe baðlý iþlem eklenebilir
        }

        private void poliklinikTanýtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PoliklinikFormu pol = new PoliklinikFormu();
            pol.ShowDialog();
        }

        private void raporlamaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SorgulamaFormu sorgu = new SorgulamaFormu();
            sorgu.MdiParent = this; // Ana ekranýn içinde açýlsýn
            sorgu.Show();
        }

        private void kullanýcýTanýtmaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KullaniciFormu fr = new KullaniciFormu();
            fr.ShowDialog();
        }

        // --- BURASI DÜZELTÝLDÝ: Ýç içe metod hatasý giderildi ---
        private void hastaÝþlemleriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Formun zaten açýk olup olmadýðýný kontrol ediyoruz
            HastaIslemleri frm = (HastaIslemleri)Application.OpenForms["HastaIslemleri"];

            if (frm == null) // Eðer form kapalýysa
            {
                frm = new HastaIslemleri();
                frm.MdiParent = this;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
            else // Eðer form zaten arkada açýksa
            {
                frm.Activate();
                frm.WindowState = FormWindowState.Normal;
            }
        }
    }
}