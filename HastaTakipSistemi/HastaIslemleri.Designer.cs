namespace HastaTakipSistemi
{
    partial class HastaIslemleri
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button3 = new Button();
            label7 = new Label();
            txtKurumAdi = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            button2 = new Button();
            btnBul = new Button();
            comboBox1 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            txtDosyaNo = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            cmbPoliklinik = new ComboBox();
            label8 = new Label();
            panel3 = new Panel();
            textBox5 = new TextBox();
            label9 = new Label();
            panel4 = new Panel();
            cmbIslem = new ComboBox();
            label10 = new Label();
            panel5 = new Panel();
            cmbDoktor = new ComboBox();
            label11 = new Label();
            panel6 = new Panel();
            txtBirimFiyat = new TextBox();
            label13 = new Label();
            panel7 = new Panel();
            numMiktar = new NumericUpDown();
            label12 = new Label();
            btnEkle = new Button();
            groupBox1 = new GroupBox();
            gridIslemler = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            btnYazdir = new Button();
            button9 = new Button();
            button10 = new Button();
            panel8 = new Panel();
            lblToplamTutar = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMiktar).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridIslemler).BeginInit();
            panel8.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtKurumAdi);
            panel1.Controls.Add(txtSoyad);
            panel1.Controls.Add(txtAd);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnBul);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(txtDosyaNo);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(986, 107);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.Location = new Point(747, 52);
            button3.Name = "button3";
            button3.Size = new Size(205, 43);
            button3.TabIndex = 15;
            button3.Text = "Hasta Bilgileri";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnHastaBilgileri_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(735, 12);
            label7.Name = "label7";
            label7.Size = new Size(233, 20);
            label7.TabIndex = 14;
            label7.Text = "Sağlık Ocağı Hasta Takip Sistemi";
            // 
            // txtKurumAdi
            // 
            txtKurumAdi.Location = new Point(497, 72);
            txtKurumAdi.Name = "txtKurumAdi";
            txtKurumAdi.Size = new Size(177, 27);
            txtKurumAdi.TabIndex = 13;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(497, 37);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(177, 27);
            txtSoyad.TabIndex = 12;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(497, 5);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(177, 27);
            txtAd.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(411, 72);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 10;
            label6.Text = "Kurum Adı";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(437, 36);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 9;
            label5.Text = "Soyadı";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(417, 5);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 8;
            label4.Text = "Hasta Adı";
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.Location = new Point(270, 69);
            button2.Name = "button2";
            button2.Size = new Size(45, 29);
            button2.TabIndex = 7;
            button2.Text = "Git";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnGit_Click;
            // 
            // btnBul
            // 
            btnBul.BackColor = SystemColors.ActiveCaption;
            btnBul.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnBul.Location = new Point(267, 1);
            btnBul.Name = "btnBul";
            btnBul.Size = new Size(48, 29);
            btnBul.TabIndex = 6;
            btnBul.Text = "Bul";
            btnBul.UseVisualStyleBackColor = false;
            btnBul.Click += btnBul_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(136, 69);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(125, 28);
            comboBox1.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(136, 36);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(231, 27);
            dateTimePicker1.TabIndex = 4;
            // 
            // txtDosyaNo
            // 
            txtDosyaNo.Location = new Point(136, 3);
            txtDosyaNo.Name = "txtDosyaNo";
            txtDosyaNo.Size = new Size(125, 27);
            txtDosyaNo.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 72);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 2;
            label3.Text = "Önceki İşlemler";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 36);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 1;
            label2.Text = "Sevk Tarihi";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 5);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 0;
            label1.Text = "Dosya No";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(cmbPoliklinik);
            panel2.Controls.Add(label8);
            panel2.Location = new Point(2, 116);
            panel2.Name = "panel2";
            panel2.Size = new Size(168, 51);
            panel2.TabIndex = 1;
            // 
            // cmbPoliklinik
            // 
            cmbPoliklinik.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPoliklinik.FormattingEnabled = true;
            cmbPoliklinik.Location = new Point(0, 20);
            cmbPoliklinik.Name = "cmbPoliklinik";
            cmbPoliklinik.Size = new Size(169, 28);
            cmbPoliklinik.TabIndex = 6;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(46, 0);
            label8.Name = "label8";
            label8.Size = new Size(67, 20);
            label8.TabIndex = 6;
            label8.Text = "Poliklinik";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveCaption;
            panel3.Controls.Add(textBox5);
            panel3.Controls.Add(label9);
            panel3.Location = new Point(176, 116);
            panel3.Name = "panel3";
            panel3.Size = new Size(168, 51);
            panel3.TabIndex = 2;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(0, 21);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(169, 27);
            textBox5.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(54, 0);
            label9.Name = "label9";
            label9.Size = new Size(66, 20);
            label9.TabIndex = 6;
            label9.Text = "SIRA NO";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ActiveCaption;
            panel4.Controls.Add(cmbIslem);
            panel4.Controls.Add(label10);
            panel4.Location = new Point(351, 116);
            panel4.Name = "panel4";
            panel4.Size = new Size(193, 51);
            panel4.TabIndex = 2;
            // 
            // cmbIslem
            // 
            cmbIslem.FormattingEnabled = true;
            cmbIslem.Location = new Point(0, 21);
            cmbIslem.Name = "cmbIslem";
            cmbIslem.Size = new Size(193, 28);
            cmbIslem.TabIndex = 6;
            cmbIslem.SelectedIndexChanged += cmbIslem_SelectedIndexChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(47, 0);
            label10.Name = "label10";
            label10.Size = new Size(96, 20);
            label10.TabIndex = 6;
            label10.Text = "Yapılan İşlem";
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.ActiveCaption;
            panel5.Controls.Add(cmbDoktor);
            panel5.Controls.Add(label11);
            panel5.Location = new Point(549, 116);
            panel5.Name = "panel5";
            panel5.Size = new Size(110, 51);
            panel5.TabIndex = 3;
            // 
            // cmbDoktor
            // 
            cmbDoktor.FormattingEnabled = true;
            cmbDoktor.Location = new Point(1, 21);
            cmbDoktor.Name = "cmbDoktor";
            cmbDoktor.Size = new Size(109, 28);
            cmbDoktor.TabIndex = 6;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(21, 0);
            label11.Name = "label11";
            label11.Size = new Size(67, 20);
            label11.TabIndex = 6;
            label11.Text = "Dr. Kodu";
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.ActiveCaption;
            panel6.Controls.Add(txtBirimFiyat);
            panel6.Controls.Add(label13);
            panel6.Location = new Point(762, 116);
            panel6.Name = "panel6";
            panel6.Size = new Size(93, 51);
            panel6.TabIndex = 4;
            // 
            // txtBirimFiyat
            // 
            txtBirimFiyat.Location = new Point(0, 24);
            txtBirimFiyat.Name = "txtBirimFiyat";
            txtBirimFiyat.Size = new Size(93, 27);
            txtBirimFiyat.TabIndex = 6;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(3, 0);
            label13.Name = "label13";
            label13.Size = new Size(79, 20);
            label13.TabIndex = 6;
            label13.Text = "Birim Fiyat";
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ActiveCaption;
            panel7.Controls.Add(numMiktar);
            panel7.Controls.Add(label12);
            panel7.Location = new Point(665, 116);
            panel7.Name = "panel7";
            panel7.Size = new Size(91, 51);
            panel7.TabIndex = 4;
            // 
            // numMiktar
            // 
            numMiktar.Location = new Point(0, 24);
            numMiktar.Name = "numMiktar";
            numMiktar.Size = new Size(91, 27);
            numMiktar.TabIndex = 6;
            numMiktar.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label12
            // 
            label12.Location = new Point(0, 0);
            label12.Name = "label12";
            label12.Size = new Size(100, 23);
            label12.TabIndex = 7;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = SystemColors.ActiveCaption;
            btnEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEkle.Location = new Point(870, 127);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(118, 40);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.GradientActiveCaption;
            groupBox1.Controls.Add(gridIslemler);
            groupBox1.Location = new Point(2, 173);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(978, 253);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Yapılan Tahlil ve İşlemler";
            // 
            // gridIslemler
            // 
            gridIslemler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridIslemler.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
            gridIslemler.Location = new Point(0, 20);
            gridIslemler.Name = "gridIslemler";
            gridIslemler.RowHeadersWidth = 51;
            gridIslemler.Size = new Size(978, 233);
            gridIslemler.TabIndex = 0;
            gridIslemler.CellContentClick += gridIslemler_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Poliklinik";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Sıra No";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Saat";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Yapılan İşlem";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Dr. Kodu";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "Miktar";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 125;
            // 
            // Column7
            // 
            Column7.HeaderText = "Birim Fiyatı";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 125;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ActiveCaption;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Location = new Point(11, 453);
            button5.Name = "button5";
            button5.Size = new Size(94, 51);
            button5.TabIndex = 7;
            button5.Text = "Yeni";
            button5.UseVisualStyleBackColor = false;
            button5.Click += btnYeni_Click;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.ActiveCaption;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button6.ForeColor = Color.Red;
            button6.Location = new Point(112, 453);
            button6.Name = "button6";
            button6.Size = new Size(94, 51);
            button6.TabIndex = 8;
            button6.Text = "Seç-Sil";
            button6.UseVisualStyleBackColor = false;
            button6.Click += btnSecSil_Click;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.ActiveCaption;
            button7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button7.Location = new Point(230, 453);
            button7.Name = "button7";
            button7.Size = new Size(94, 51);
            button7.TabIndex = 9;
            button7.Text = "Taburcu";
            button7.UseVisualStyleBackColor = false;
            button7.Click += btnTaburcu_Click;
            // 
            // btnYazdir
            // 
            btnYazdir.BackColor = SystemColors.ActiveCaption;
            btnYazdir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnYazdir.Location = new Point(330, 453);
            btnYazdir.Name = "btnYazdir";
            btnYazdir.Size = new Size(94, 51);
            btnYazdir.TabIndex = 10;
            btnYazdir.Text = "Yazdır";
            btnYazdir.UseVisualStyleBackColor = false;
            btnYazdir.Click += btnYazdir_Click;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.ActiveCaption;
            button9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button9.Location = new Point(439, 453);
            button9.Name = "button9";
            button9.Size = new Size(94, 51);
            button9.TabIndex = 11;
            button9.Text = "Baskı Önizleme";
            button9.UseVisualStyleBackColor = false;
            button9.Click += btnOnizleme_Click;
            // 
            // button10
            // 
            button10.BackColor = SystemColors.ActiveCaption;
            button10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button10.Location = new Point(886, 471);
            button10.Name = "button10";
            button10.Size = new Size(94, 44);
            button10.TabIndex = 12;
            button10.Text = "Çıkış";
            button10.UseVisualStyleBackColor = false;
            button10.Click += btnCikis_Click;
            // 
            // panel8
            // 
            panel8.BackColor = Color.RoyalBlue;
            panel8.Controls.Add(lblToplamTutar);
            panel8.Location = new Point(730, 432);
            panel8.Name = "panel8";
            panel8.Size = new Size(250, 35);
            panel8.TabIndex = 13;
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.AutoSize = true;
            lblToplamTutar.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamTutar.Location = new Point(0, 9);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(165, 25);
            lblToplamTutar.TabIndex = 14;
            lblToplamTutar.Text = "Toplam Tutar:0 TL";
            // 
            // HastaIslemleri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(992, 517);
            Controls.Add(panel8);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(btnYazdir);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(groupBox1);
            Controls.Add(btnEkle);
            Controls.Add(panel7);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "HastaIslemleri";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hasta İşlemleri";
            Load += HastaIslemleri_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numMiktar).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridIslemler).EndInit();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBul;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox txtDosyaNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtKurumAdi;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.ComboBox cmbPoliklinik;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmbIslem;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbDoktor;
        private System.Windows.Forms.TextBox txtBirimFiyat;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown numMiktar;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView gridIslemler;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button btnYazdir;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label lblToplamTutar;
    }
}