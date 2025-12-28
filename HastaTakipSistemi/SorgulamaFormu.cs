using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace HastaTakipSistemi
{
    public partial class SorgulamaFormu : Form
    {
        public SorgulamaFormu()
        {
            InitializeComponent();
            pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;
        }

        SQLBaglantisi bgl = new SQLBaglantisi();
        private PrintDocument pd;
        private int printRowIndex = 0;

        private void btnSorgula_Click_1(object sender, EventArgs e)
        {
            // Immediate diagnostic to confirm click handler is invoked
            MessageBox.Show("Sorgula clicked - handler entered", "Diagnostic", MessageBoxButtons.OK, MessageBoxIcon.Information);

            try
            {
                DateTime baslangic = dateTimePicker1.Value.Date;
                DateTime bitis = dateTimePicker2.Value.Date.AddDays(1).AddTicks(-1);

                string sBas = baslangic.ToString("yyyy-MM-dd HH:mm:ss");
                string sBit = bitis.ToString("yyyy-MM-dd HH:mm:ss");
                string dBas = baslangic.ToString("dd.MM.yyyy");
                string dBit = bitis.ToString("dd.MM.yyyy");

                string sorgu = @"
SELECT s.dosyano as 'Dosya No', h.ad as 'Ad', h.soyad as 'Soyad',
       s.sevktarihi as 'Sevk Tarihi', s.poliklinik as 'Poliklinik',
       s.yapilanislem as 'İşlem', s.drkod as 'Doktor',
       s.toplamtutar as 'Tutar', s.taburcu as 'Durum',
       TRY_CONVERT(datetime, s.sevktarihi) AS sevk_dt
FROM sevk s
LEFT JOIN hasta h ON s.dosyano = h.dosyano
WHERE (
    TRY_CONVERT(datetime, s.sevktarihi) BETWEEN @t1 AND @t2
    OR (s.sevktarihi >= @s1 AND s.sevktarihi <= @s2)
    OR (s.sevktarihi LIKE '%' + @d1 + '%' OR s.sevktarihi LIKE '%' + @d2 + '%')
)";

                if (radioButton1.Checked)
                    sorgu += " AND s.taburcu = 'Taburcu'";
                else if (radioButton2.Checked)
                    sorgu += " AND (s.taburcu <> 'Taburcu' OR s.taburcu IS NULL)";

                DataTable dt = new DataTable();
                using (SqlConnection conn = bgl.baglanti())
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    cmd.Parameters.Add("@t1", SqlDbType.DateTime).Value = baslangic;
                    cmd.Parameters.Add("@t2", SqlDbType.DateTime).Value = bitis;
                    cmd.Parameters.AddWithValue("@s1", sBas);
                    cmd.Parameters.AddWithValue("@s2", sBit);
                    cmd.Parameters.AddWithValue("@d1", dBas);
                    cmd.Parameters.AddWithValue("@d2", dBit);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                // show debug info to user
                int count = dt.Rows.Count;
                string sample = "";
                if (count > 0)
                {
                    var r = dt.Rows[0];
                    sample = $"DosyaNo={r["Dosya No"]}, Sevk={r["Sevk Tarihi"]}, sevk_dt={r["sevk_dt"]}";
                }
                MessageBox.Show($"Sorgu dönen satır sayısı: {count}\nÖrnek: {sample}", "Diagnostik", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = dt;

                // if still zero, show last raw records
                if (count == 0)
                {
                    DataTable raw = new DataTable();
                    using (SqlConnection conn = bgl.baglanti())
                    using (SqlCommand cmd2 = new SqlCommand("SELECT TOP 50 sevkid, dosyano, sevktarihi, taburcu, toplamtutar FROM sevk ORDER BY sevkid DESC", conn))
                    using (SqlDataAdapter da2 = new SqlDataAdapter(cmd2))
                    {
                        da2.Fill(raw);
                    }
                    if (raw.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = raw;
                        MessageBox.Show("Filtre sonucu boş. Ham veritabanı kayıtları eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri çekme hatası: " + ex.Message);
            }
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("Yazdırılacak veri bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                printRowIndex = 0;
                PrintPreviewDialog ppd = new PrintPreviewDialog { Document = pd, Width = 1000, Height = 700 };
                if (ppd.ShowDialog() == DialogResult.OK)
                {
                    // nothing
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yazdırma Hatası: " + ex.Message);
            }
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Font headerFont = new Font("Arial", 12, FontStyle.Bold);
                Font cellFont = new Font("Arial", 10);
                int left = e.MarginBounds.Left;
                int top = e.MarginBounds.Top;
                int right = e.MarginBounds.Right;

                // Draw title
                e.Graphics.DrawString("Hasta Kabul Raporu", new Font("Arial", 14, FontStyle.Bold), Brushes.Black, left, top - 40);

                // Prepare column widths (distribute available width)
                int totalWidth = e.MarginBounds.Width;
                int colCount = dataGridView1.Columns.Count;
                if (colCount == 0)
                {
                    e.HasMorePages = false;
                    return;
                }

                int[] colWidths = new int[colCount];
                int baseWidth = totalWidth / colCount;
                for (int i = 0; i < colCount; i++) colWidths[i] = baseWidth;

                // Draw header row
                int x = left;
                int y = top;
                for (int i = 0; i < colCount; i++)
                {
                    string colName = dataGridView1.Columns[i].HeaderText;
                    Rectangle rect = new Rectangle(x, y, colWidths[i], 25);
                    e.Graphics.FillRectangle(Brushes.LightGray, rect);
                    e.Graphics.DrawRectangle(Pens.Black, rect);
                    e.Graphics.DrawString(colName, headerFont, Brushes.Black, rect);
                    x += colWidths[i];
                }

                y += 25;

                // Draw rows until page full
                int rowHeight = 20;
                while (printRowIndex < dataGridView1.Rows.Count)
                {
                    x = left;
                    var row = dataGridView1.Rows[printRowIndex];
                    // Skip new row placeholder
                    if (row.IsNewRow)
                    {
                        printRowIndex++;
                        continue;
                    }

                    // Check if next row fits on page
                    if (y + rowHeight > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    for (int i = 0; i < colCount; i++)
                    {
                        string text = row.Cells[i].Value?.ToString() ?? string.Empty;
                        Rectangle rect = new Rectangle(x, y, colWidths[i], rowHeight);
                        e.Graphics.DrawRectangle(Pens.Black, rect);
                        e.Graphics.DrawString(text, cellFont, Brushes.Black, rect);
                        x += colWidths[i];
                    }

                    y += rowHeight;
                    printRowIndex++;
                }

                // No more pages
                e.HasMorePages = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yazdırma sırasında hata: " + ex.Message);
                e.HasMorePages = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            if (radioButton3 != null) radioButton3.Checked = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SorgulamaFormu_Load_1(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}