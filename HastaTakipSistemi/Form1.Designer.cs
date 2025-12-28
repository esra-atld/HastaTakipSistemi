namespace HastaTakipSistemi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            referanslarToolStripMenuItem = new ToolStripMenuItem();
            poliklinikTanıtmaToolStripMenuItem = new ToolStripMenuItem();
            kullanıcıTanıtmaToolStripMenuItem = new ToolStripMenuItem();
            doktorTanıtmaToolStripMenuItem = new ToolStripMenuItem();
            hastaKabulToolStripMenuItem = new ToolStripMenuItem();
            hastaİşlemleriToolStripMenuItem = new ToolStripMenuItem();
            raporlarToolStripMenuItem = new ToolStripMenuItem();
            raporlamaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { referanslarToolStripMenuItem, hastaKabulToolStripMenuItem, raporlarToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // referanslarToolStripMenuItem
            // 
            referanslarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { poliklinikTanıtmaToolStripMenuItem, kullanıcıTanıtmaToolStripMenuItem, doktorTanıtmaToolStripMenuItem });
            referanslarToolStripMenuItem.Name = "referanslarToolStripMenuItem";
            referanslarToolStripMenuItem.Size = new Size(97, 24);
            referanslarToolStripMenuItem.Text = "Referanslar";
            referanslarToolStripMenuItem.Click += referanslarToolStripMenuItem_Click;
            // 
            // poliklinikTanıtmaToolStripMenuItem
            // 
            poliklinikTanıtmaToolStripMenuItem.Name = "poliklinikTanıtmaToolStripMenuItem";
            poliklinikTanıtmaToolStripMenuItem.Size = new Size(224, 26);
            poliklinikTanıtmaToolStripMenuItem.Text = "Poliklinik Tanıtma";
            poliklinikTanıtmaToolStripMenuItem.Click += poliklinikTanıtmaToolStripMenuItem_Click;
            // 
            // kullanıcıTanıtmaToolStripMenuItem
            // 
            kullanıcıTanıtmaToolStripMenuItem.Name = "kullanıcıTanıtmaToolStripMenuItem";
            kullanıcıTanıtmaToolStripMenuItem.Size = new Size(224, 26);
            kullanıcıTanıtmaToolStripMenuItem.Text = "Kullanıcı Tanıtma";
            kullanıcıTanıtmaToolStripMenuItem.Click += kullanıcıTanıtmaToolStripMenuItem_Click;
            // 
            // doktorTanıtmaToolStripMenuItem
            // 
            doktorTanıtmaToolStripMenuItem.Name = "doktorTanıtmaToolStripMenuItem";
            doktorTanıtmaToolStripMenuItem.Size = new Size(224, 26);
            doktorTanıtmaToolStripMenuItem.Text = "Doktor Tanıtma";
            // 
            // hastaKabulToolStripMenuItem
            // 
            hastaKabulToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hastaİşlemleriToolStripMenuItem });
            hastaKabulToolStripMenuItem.Name = "hastaKabulToolStripMenuItem";
            hastaKabulToolStripMenuItem.Size = new Size(103, 24);
            hastaKabulToolStripMenuItem.Text = "Hasta Kabul";
            // 
            // hastaİşlemleriToolStripMenuItem
            // 
            hastaİşlemleriToolStripMenuItem.Name = "hastaİşlemleriToolStripMenuItem";
            hastaİşlemleriToolStripMenuItem.Size = new Size(224, 26);
            hastaİşlemleriToolStripMenuItem.Text = "Hasta İşlemleri";
            hastaİşlemleriToolStripMenuItem.Click += hastaİşlemleriToolStripMenuItem_Click;
            // 
            // raporlarToolStripMenuItem
            // 
            raporlarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { raporlamaToolStripMenuItem });
            raporlarToolStripMenuItem.Name = "raporlarToolStripMenuItem";
            raporlarToolStripMenuItem.Size = new Size(80, 24);
            raporlarToolStripMenuItem.Text = "Raporlar";
            // 
            // raporlamaToolStripMenuItem
            // 
            raporlamaToolStripMenuItem.Name = "raporlamaToolStripMenuItem";
            raporlamaToolStripMenuItem.Size = new Size(165, 26);
            raporlamaToolStripMenuItem.Text = "Raporlama";
            raporlamaToolStripMenuItem.Click += raporlamaToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Hasta Kabul Raporlar";
            Load += Form1_Load;
            Shown += Form1_Shown;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem referanslarToolStripMenuItem;
        private ToolStripMenuItem hastaKabulToolStripMenuItem;
        private ToolStripMenuItem raporlarToolStripMenuItem;
        private ToolStripMenuItem poliklinikTanıtmaToolStripMenuItem;
        private ToolStripMenuItem kullanıcıTanıtmaToolStripMenuItem;
        private ToolStripMenuItem doktorTanıtmaToolStripMenuItem;
        private ToolStripMenuItem hastaİşlemleriToolStripMenuItem;
        private ToolStripMenuItem raporlamaToolStripMenuItem;
    }
}
