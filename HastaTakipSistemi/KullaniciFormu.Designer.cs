namespace HastaTakipSistemi
{
    partial class KullaniciFormu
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
            btnEkle = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label1 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            txtTC = new TextBox();
            txtMaas = new TextBox();
            txtTel = new TextBox();
            txtAdres = new TextBox();
            cmbYetki = new ComboBox();
            label10 = new Label();
            label11 = new Label();
            dtpDogumTarihi = new DateTimePicker();
            dtpIseBaslama = new DateTimePicker();
            SuspendLayout();
            // 
            // btnEkle
            // 
            btnEkle.BackColor = SystemColors.ActiveCaption;
            btnEkle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEkle.ForeColor = Color.ForestGreen;
            btnEkle.Location = new Point(455, 325);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(317, 54);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Yeni Kullanıcı Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 3;
            label2.Text = "Kullanıcı Adı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 61);
            label3.Name = "label3";
            label3.Size = new Size(39, 20);
            label3.TabIndex = 4;
            label3.Text = "Şifre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 115);
            label4.Name = "label4";
            label4.Size = new Size(28, 20);
            label4.TabIndex = 5;
            label4.Text = "Ad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 171);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 6;
            label5.Text = "Soyad";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 230);
            label6.Name = "label6";
            label6.Size = new Size(101, 20);
            label6.TabIndex = 7;
            label6.Text = "T.C. Kimlik No";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(455, 9);
            label7.Name = "label7";
            label7.Size = new Size(40, 20);
            label7.TabIndex = 8;
            label7.Text = "Yetki";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(451, 81);
            label1.Name = "label1";
            label1.Size = new Size(44, 20);
            label1.TabIndex = 9;
            label1.Text = "Maaş";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(451, 171);
            label8.Name = "label8";
            label8.Size = new Size(58, 20);
            label8.TabIndex = 10;
            label8.Text = "Telefon";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(455, 269);
            label9.Name = "label9";
            label9.Size = new Size(47, 20);
            label9.TabIndex = 11;
            label9.Text = "Adres";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(146, 5);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(125, 27);
            txtKullaniciAdi.TabIndex = 12;
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(146, 61);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(125, 27);
            txtSifre.TabIndex = 13;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(146, 115);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(125, 27);
            txtAd.TabIndex = 14;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(146, 168);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(125, 27);
            txtSoyad.TabIndex = 15;
            // 
            // txtTC
            // 
            txtTC.Location = new Point(146, 230);
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(125, 27);
            txtTC.TabIndex = 16;
            // 
            // txtMaas
            // 
            txtMaas.Location = new Point(534, 95);
            txtMaas.Name = "txtMaas";
            txtMaas.Size = new Size(125, 27);
            txtMaas.TabIndex = 17;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(534, 181);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(125, 27);
            txtTel.TabIndex = 18;
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(534, 266);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(125, 27);
            txtAdres.TabIndex = 19;
            // 
            // cmbYetki
            // 
            cmbYetki.FormattingEnabled = true;
            cmbYetki.Items.AddRange(new object[] { "Admin", "Doktor" });
            cmbYetki.Location = new Point(534, 5);
            cmbYetki.Name = "cmbYetki";
            cmbYetki.Size = new Size(151, 28);
            cmbYetki.TabIndex = 20;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(15, 294);
            label10.Name = "label10";
            label10.Size = new Size(98, 20);
            label10.TabIndex = 21;
            label10.Text = "Doğum Tarihi";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(17, 342);
            label11.Name = "label11";
            label11.Size = new Size(87, 20);
            label11.TabIndex = 22;
            label11.Text = "İşe Başlama";
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Location = new Point(146, 289);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(250, 27);
            dtpDogumTarihi.TabIndex = 23;
            // 
            // dtpIseBaslama
            // 
            dtpIseBaslama.Location = new Point(146, 337);
            dtpIseBaslama.Name = "dtpIseBaslama";
            dtpIseBaslama.Size = new Size(250, 27);
            dtpIseBaslama.TabIndex = 24;
            // 
            // KullaniciFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(dtpIseBaslama);
            Controls.Add(dtpDogumTarihi);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(cmbYetki);
            Controls.Add(txtAdres);
            Controls.Add(txtTel);
            Controls.Add(txtMaas);
            Controls.Add(txtTC);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnEkle);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "KullaniciFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SOHATS-Kullanıcı Tanıtma";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnEkle;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label1;
        private Label label8;
        private Label label9;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private TextBox txtTC;
        private TextBox txtMaas;
        private TextBox txtTel;
        private TextBox txtAdres;
        private ComboBox cmbYetki;
        private Label label10;
        private Label label11;
        private DateTimePicker dtpDogumTarihi;
        private DateTimePicker dtpIseBaslama;
    }
}