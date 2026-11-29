namespace YMH219_KeyEventLogger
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
            lstKayitlar = new ListBox();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnBaslat = new Button();
            btnKaydet = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // lstKayitlar
            // 
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.Location = new Point(22, 32);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(670, 264);
            lstKayitlar.TabIndex = 0;
            lstKayitlar.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(191, 301);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(163, 53);
            btnDurdur.TabIndex = 1;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += button1_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(360, 301);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(163, 53);
            btnTemizle.TabIndex = 2;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(22, 301);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(163, 53);
            btnBaslat.TabIndex = 3;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += button3_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(529, 301);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(163, 53);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(22, 9);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(136, 20);
            lblDurum.TabIndex = 5;
            lblDurum.Text = "Durum: Durduruldu";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(btnKaydet);
            Controls.Add(btnBaslat);
            Controls.Add(btnTemizle);
            Controls.Add(btnDurdur);
            Controls.Add(lstKayitlar);
            KeyPreview = true;
            Name = "Form1";
            Text = "Key Event Logger";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstKayitlar;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnBaslat;
        private Button btnKaydet;
        private Label lblDurum;
    }
}
