namespace HastaTakipSistemi
{
    partial class FrmHastaDetay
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnGuncelle = new Button();
            txtAdres = new RichTextBox();
            cmbCinsiyet = new ComboBox();
            txtTel = new MaskedTextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            txtTC = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tabPage2 = new TabPage();
            dataGridViewGecmis = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGecmis).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = SystemColors.GradientActiveCaption;
            tabPage1.Controls.Add(btnGuncelle);
            tabPage1.Controls.Add(txtAdres);
            tabPage1.Controls.Add(cmbCinsiyet);
            tabPage1.Controls.Add(txtTel);
            tabPage1.Controls.Add(txtSoyad);
            tabPage1.Controls.Add(txtAd);
            tabPage1.Controls.Add(txtTC);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 417);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Bilgi Düzenle";
            tabPage1.Click += tabPage1_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = SystemColors.ActiveCaption;
            btnGuncelle.Location = new Point(621, 347);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(152, 50);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Bilgileri Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(157, 268);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(203, 94);
            txtAdres.TabIndex = 11;
            txtAdres.Text = "";
            // 
            // cmbCinsiyet
            // 
            cmbCinsiyet.FormattingEnabled = true;
            cmbCinsiyet.Items.AddRange(new object[] { "kadın", "erkek" });
            cmbCinsiyet.Location = new Point(157, 174);
            cmbCinsiyet.Name = "cmbCinsiyet";
            cmbCinsiyet.Size = new Size(203, 28);
            cmbCinsiyet.TabIndex = 10;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(157, 220);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(203, 27);
            txtTel.TabIndex = 9;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(157, 126);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(203, 27);
            txtSoyad.TabIndex = 8;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(157, 78);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(203, 27);
            txtAd.TabIndex = 7;
            // 
            // txtTC
            // 
            txtTC.Location = new Point(157, 30);
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(203, 27);
            txtTC.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(28, 268);
            label6.Name = "label6";
            label6.Size = new Size(47, 20);
            label6.TabIndex = 5;
            label6.Text = "Adres";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 177);
            label5.Name = "label5";
            label5.Size = new Size(60, 20);
            label5.TabIndex = 4;
            label5.Text = "Cinsiyet";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 220);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 3;
            label4.Text = "Telefon";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 126);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 2;
            label3.Text = "Soyad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 78);
            label2.Name = "label2";
            label2.Size = new Size(28, 20);
            label2.TabIndex = 1;
            label2.Text = "Ad";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 33);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 0;
            label1.Text = "T.C. Kimlik No";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dataGridViewGecmis);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 417);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Geçmiş İşlemler";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridViewGecmis
            // 
            dataGridViewGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGecmis.Dock = DockStyle.Fill;
            dataGridViewGecmis.Location = new Point(3, 3);
            dataGridViewGecmis.Name = "dataGridViewGecmis";
            dataGridViewGecmis.RowHeadersWidth = 51;
            dataGridViewGecmis.Size = new Size(786, 411);
            dataGridViewGecmis.TabIndex = 0;
            // 
            // FrmHastaDetay
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "FrmHastaDetay";
            Text = "FrmHastaDetay";
            Load += FrmHastaDetay_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewGecmis).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private RichTextBox txtAdres;
        private ComboBox cmbCinsiyet;
        private MaskedTextBox txtTel;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private TextBox txtTC;
        private Button btnGuncelle;
        private DataGridView dataGridViewGecmis;
    }
}