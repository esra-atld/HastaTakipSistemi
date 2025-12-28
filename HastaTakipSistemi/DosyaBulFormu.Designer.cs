namespace HastaTakipSistemi
{
    partial class DosyaBulFormu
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
            txtAranan = new TextBox();
            cmbKriter = new ComboBox();
            label1 = new Label();
            gridDosyalar = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDosyalar).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(txtAranan);
            panel1.Controls.Add(cmbKriter);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 73);
            panel1.TabIndex = 0;
            // 
            // txtAranan
            // 
            txtAranan.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtAranan.Location = new Point(391, 0);
            txtAranan.Name = "txtAranan";
            txtAranan.Size = new Size(385, 43);
            txtAranan.TabIndex = 2;
            txtAranan.TextChanged += txtAranan_TextChanged_1;
            // 
            // cmbKriter
            // 
            cmbKriter.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbKriter.FormattingEnabled = true;
            cmbKriter.Items.AddRange(new object[] { "Hasta Adı Soyadı", "T.C. Kimlik No", "Dosya No" });
            cmbKriter.Location = new Point(185, 0);
            cmbKriter.Name = "cmbKriter";
            cmbKriter.Size = new Size(206, 45);
            cmbKriter.TabIndex = 1;
            cmbKriter.SelectedIndexChanged += cmbKriter_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(3, 3);
            label1.Name = "label1";
            label1.Size = new Size(179, 38);
            label1.TabIndex = 1;
            label1.Text = "Arama Kriteri";
            // 
            // gridDosyalar
            // 
            gridDosyalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDosyalar.Location = new Point(4, 122);
            gridDosyalar.Name = "gridDosyalar";
            gridDosyalar.RowHeadersWidth = 51;
            gridDosyalar.Size = new Size(790, 326);
            gridDosyalar.TabIndex = 1;
            // 
            // DosyaBulFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(gridDosyalar);
            Controls.Add(panel1);
            Name = "DosyaBulFormu";
            Text = "DosyaBulFormu";
            Load += DosyaBulFormu_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridDosyalar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox cmbKriter;
        private Label label1;
        private TextBox txtAranan;
        private DataGridView gridDosyalar;
    }
}