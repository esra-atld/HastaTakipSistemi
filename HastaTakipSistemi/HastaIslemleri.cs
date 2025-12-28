using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HastaTakipSistemi
{
    public partial class HastaIslemleri : Form
    {
        public HastaIslemleri()
        {
            InitializeComponent();
        }

        SQLBaglantisi bgl = new SQLBaglantisi();
        PrintDocument pd = new PrintDocument();
        public bool sayfaYukleniyor = false;

        private void HastaIslemleri_Load(object sender, EventArgs e)
        {
            sayfaYukleniyor = true;
            try
            {
                // POLİKLİNİK LİSTESİNİ DOLDUR
                SqlCommand k1 = new SqlCommand("Select poliklinikadi From poliklinik where durum='true'", bgl.baglanti());
                SqlDataReader dr1 = k1.ExecuteReader();
                cmbPoliklinik.Items.Clear();
                while (dr1.Read()) { cmbPoliklinik.Items.Add(dr1[0].ToString()); }
                bgl.baglanti().Close();

                // DOKTOR LİSTESİNİ DOLDUR
                SqlCommand k2 = new SqlCommand("Select ad, soyad From kullanici where yetki='Doktor'", bgl.baglanti());
                SqlDataReader dr2 = k2.ExecuteReader();
                cmbDoktor.Items.Clear();
                while (dr2.Read()) { cmbDoktor.Items.Add(dr2[0].ToString() + " " + dr2[1].ToString()); }
                bgl.baglanti().Close();

                // İŞLEM LİSTESİNİ DOLDUR
                SqlCommand k3 = new SqlCommand("Select islemadi From islem", bgl.baglanti());
                SqlDataReader dr3 = k3.ExecuteReader();
                cmbIslem.Items.Clear();
                while (dr3.Read()) { cmbIslem.Items.Add(dr3[0].ToString()); }
                bgl.baglanti().Close();

                // GRID SÜTUNLARINI OLUŞTUR
                gridIslemler.Columns.Clear();
                gridIslemler.Columns.Add("Poliklinik", "Poliklinik");
                gridIslemler.Columns.Add("SiraNo", "Sıra No");
                gridIslemler.Columns.Add("Saat", "Saat");
                gridIslemler.Columns.Add("Islem", "Yapılan İşlem");
                gridIslemler.Columns.Add("Doktor", "Dr. Kodu");
                gridIslemler.Columns.Add("Miktar", "Miktar");
                gridIslemler.Columns.Add("Fiyat", "Birim Fiyat");
                gridIslemler.Columns.Add("Toplam", "Toplam Tutar");
                gridIslemler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex) { MessageBox.Show("Yükleme Hatası: " + ex.Message); }
            finally { sayfaYukleniyor = false; }
        }

        // --- GÜNCEL TABURCU ET BUTONU ---
        private void btnTaburcu_Click(object sender, EventArgs e)
        {
            if (gridIslemler.Rows.Count == 0 || (gridIslemler.Rows.Count == 1 && gridIslemler.Rows[0].IsNewRow))
            {
                MessageBox.Show("Kaydedilecek işlem bulunamadı. Lütfen tabloya işlem ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = bgl.baglanti())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    // determine column types
                    string sevkTip = null;
                    string tutarTip = null;
                    using (SqlCommand tipeCmd = new SqlCommand("SELECT DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='sevk' AND COLUMN_NAME='sevktarihi'", conn))
                    {
                        var o = tipeCmd.ExecuteScalar();
                        if (o != null) sevkTip = o.ToString().ToLowerInvariant();
                    }
                    using (SqlCommand tipeCmd2 = new SqlCommand("SELECT DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME='sevk' AND COLUMN_NAME='toplamtutar'", conn))
                    {
                        var o = tipeCmd2.ExecuteScalar();
                        if (o != null) tutarTip = o.ToString().ToLowerInvariant();
                    }

                    int basariliKayitSayisi = 0;

                    foreach (DataGridViewRow row in gridIslemler.Rows)
                    {
                        if (row.IsNewRow) continue;

                        using (SqlCommand komut = new SqlCommand("INSERT INTO sevk (sevktarihi, dosyano, poliklinik, yapilanislem, drkod, toplamtutar, taburcu) VALUES (@p1,@p2,@p3,@p4,@p5,@p6,@p7)", conn))
                        {
                            // sevktarihi param according to column type
                            if (!string.IsNullOrEmpty(sevkTip) && (sevkTip.Contains("date") || sevkTip.Contains("time")))
                            {
                                komut.Parameters.Add("@p1", SqlDbType.DateTime).Value = DateTime.Now;
                            }
                            else
                            {
                                // store ISO string if column is text
                                komut.Parameters.Add("@p1", SqlDbType.NVarChar, 50).Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            }

                            komut.Parameters.AddWithValue("@p2", txtDosyaNo.Text ?? "");
                            komut.Parameters.AddWithValue("@p3", row.Cells["Poliklinik"].Value?.ToString() ?? "");
                            komut.Parameters.AddWithValue("@p4", row.Cells["Islem"].Value?.ToString() ?? "");
                            komut.Parameters.AddWithValue("@p5", row.Cells["Doktor"].Value?.ToString() ?? "");

                            // toplamtutar as decimal if column supports numeric
                            decimal toplamDecimal = 0m;
                            decimal.TryParse(row.Cells["Toplam"].Value?.ToString() ?? "0", out toplamDecimal);
                            if (!string.IsNullOrEmpty(tutarTip) && (tutarTip.Contains("decimal") || tutarTip.Contains("numeric") || tutarTip.Contains("money") || tutarTip.Contains("float") || tutarTip.Contains("int")))
                            {
                                var p6 = komut.Parameters.Add("@p6", SqlDbType.Decimal);
                                p6.Value = toplamDecimal;
                                p6.Precision = 18;
                                p6.Scale = 2;
                            }
                            else
                            {
                                komut.Parameters.Add("@p6", SqlDbType.NVarChar, 50).Value = toplamDecimal.ToString("F2");
                            }

                            komut.Parameters.AddWithValue("@p7", "Taburcu");

                            komut.ExecuteNonQuery();
                            basariliKayitSayisi++;
                        }
                    }

                    conn.Close();
                    MessageBox.Show(basariliKayitSayisi + " adet işlem veritabanına kaydedildi. Sorgulama ekranından listeleyebilirsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                gridIslemler.Rows.Clear();
                btnYeni_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına Kayıt Hatası! Detay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            DosyaBulFormu fr = new DosyaBulFormu();
            fr.ShowDialog();
            if (!string.IsNullOrEmpty(DosyaBulFormu.SecilenDosyaNo))
            {
                txtDosyaNo.Text = DosyaBulFormu.SecilenDosyaNo;
                HastaBilgileriniGetir(txtDosyaNo.Text);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            decimal fiyat = 0;
            decimal.TryParse(txtBirimFiyat.Text, out fiyat);
            decimal toplam = numMiktar.Value * fiyat;
            gridIslemler.Rows.Add(cmbPoliklinik.Text, gridIslemler.Rows.Count + 1, DateTime.Now.ToShortTimeString(), cmbIslem.Text, cmbDoktor.Text, numMiktar.Value, fiyat, toplam);
            GenelToplamiHesapla();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            txtDosyaNo.Clear(); txtAd.Clear(); txtSoyad.Clear(); txtKurumAdi.Clear();
            gridIslemler.Rows.Clear();
            lblToplamTutar.Text = "Toplam Tutar: 0 TL";
        }

        private void btnHastaBilgileri_Click(object sender, EventArgs e)
        {
            FrmHastaDetay fr = new FrmHastaDetay();
            if (!string.IsNullOrEmpty(txtDosyaNo.Text))
            {
                fr.gelenDosyaNo = txtDosyaNo.Text;
            }
            fr.ShowDialog();

            if (!string.IsNullOrEmpty(FrmHastaDetay.aktarilacakAd))
            {
                txtAd.Text = FrmHastaDetay.aktarilacakAd;
                txtSoyad.Text = FrmHastaDetay.aktarilacakSoyad;
            }
        }

        private void HastaBilgileriniGetir(string dosyaNo)
        {
            try
            {
                SqlCommand k = new SqlCommand("Select ad, soyad, kurumadi From hasta where dosyano=@p1", bgl.baglanti());
                k.Parameters.AddWithValue("@p1", dosyaNo);
                SqlDataReader dr = k.ExecuteReader();
                if (dr.Read())
                {
                    txtAd.Text = dr["ad"].ToString();
                    txtSoyad.Text = dr["soyad"].ToString();
                    txtKurumAdi.Text = dr["kurumadi"].ToString();
                }
                bgl.baglanti().Close();
            }
            catch (Exception ex) { MessageBox.Show("Hasta Getirme Hatası: " + ex.Message); }
        }

        private void cmbIslem_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SqlCommand k = new SqlCommand("Select birimfiyat From islem where islemadi=@p1", bgl.baglanti());
                k.Parameters.AddWithValue("@p1", cmbIslem.Text);
                SqlDataReader dr = k.ExecuteReader();
                if (dr.Read()) { txtBirimFiyat.Text = dr[0].ToString(); }
                bgl.baglanti().Close();
            }
            catch { }
        }

        private void GenelToplamiHesapla()
        {
            decimal t = 0;
            foreach (DataGridViewRow r in gridIslemler.Rows)
                if (r.Cells["Toplam"].Value != null) t += Convert.ToDecimal(r.Cells["Toplam"].Value);
            lblToplamTutar.Text = "Toplam Tutar: " + t.ToString("C2");
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            pd.PrintPage -= YazdirmaIslemi;
            pd.PrintPage += YazdirmaIslemi;
            PrintDialog p = new PrintDialog { Document = pd };
            if (p.ShowDialog() == DialogResult.OK) pd.Print();
        }

        private void btnOnizleme_Click(object sender, EventArgs e)
        {
            pd.PrintPage -= YazdirmaIslemi;
            pd.PrintPage += YazdirmaIslemi;
            PrintPreviewDialog p = new PrintPreviewDialog { Document = pd };
            p.ShowDialog();
        }

        private void YazdirmaIslemi(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawString("HASTA TAKİP FİŞİ", new Font("Arial", 14, FontStyle.Bold), Brushes.Black, 100, 50);
            e.Graphics.DrawString("Hasta: " + txtAd.Text + " " + txtSoyad.Text, new Font("Arial", 11), Brushes.Black, 100, 100);
        }

        private void btnGit_Click(object sender, EventArgs e) { btnHastaBilgileri_Click(sender, e); }

        private void btnSecSil_Click(object sender, EventArgs e)
        {
            if (gridIslemler.SelectedRows.Count > 0)
                gridIslemler.Rows.RemoveAt(gridIslemler.SelectedRows[0].Index);
            GenelToplamiHesapla();
        }

        private void btnCikis_Click(object sender, EventArgs e) { this.Close(); }
        private void gridIslemler_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}