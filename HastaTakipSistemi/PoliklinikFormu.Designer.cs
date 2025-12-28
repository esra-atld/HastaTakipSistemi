namespace HastaTakipSistemi
{
    partial class PoliklinikFormu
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
            label1 = new Label();
            cmbPoliklinikAd = new ComboBox();
            chkDurum = new CheckBox();
            btnEkle = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(39, 108);
            label1.Name = "label1";
            label1.Size = new Size(231, 50);
            label1.TabIndex = 0;
            label1.Text = "Poliklinik Adı";
            // 
            // cmbPoliklinikAd
            // 
            cmbPoliklinikAd.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbPoliklinikAd.FormattingEnabled = true;
            cmbPoliklinikAd.Location = new Point(316, 112);
            cmbPoliklinikAd.Name = "cmbPoliklinikAd";
            cmbPoliklinikAd.Size = new Size(332, 49);
            cmbPoliklinikAd.TabIndex = 2;
            // 
            // chkDurum
            // 
            chkDurum.AutoSize = true;
            chkDurum.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            chkDurum.Location = new Point(316, 198);
            chkDurum.Name = "chkDurum";
            chkDurum.Size = new Size(304, 54);
            chkDurum.TabIndex = 3;
            chkDurum.Text = "Geçerli/Geçersiz";
            chkDurum.UseVisualStyleBackColor = true;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = SystemColors.ActiveCaption;
            btnEkle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEkle.Location = new Point(664, 359);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(124, 79);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // PoliklinikFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEkle);
            Controls.Add(chkDurum);
            Controls.Add(cmbPoliklinikAd);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "PoliklinikFormu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SOHATS-Poliklinik Tanıtma";
            Load += PoliklinikFormu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbPoliklinikAd;
        private CheckBox chkDurum;
        private Button btnEkle;
    }
}