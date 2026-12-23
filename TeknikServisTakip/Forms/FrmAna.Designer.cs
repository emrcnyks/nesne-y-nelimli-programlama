namespace TeknikServisTakip.Forms
{
    partial class FrmAna
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnPersoneller = new System.Windows.Forms.Button();
            this.btnYeniIsEmri = new System.Windows.Forms.Button();
            this.btnTakip = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // btnMusteriler
            this.btnMusteriler.Location = new System.Drawing.Point(60, 25);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(240, 42);
            this.btnMusteriler.TabIndex = 0;
            this.btnMusteriler.Text = "Müşteri Yönetimi";
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);
            this.Controls.Add(this.btnMusteriler);
            // btnPersoneller
            this.btnPersoneller.Location = new System.Drawing.Point(60, 78);
            this.btnPersoneller.Name = "btnPersoneller";
            this.btnPersoneller.Size = new System.Drawing.Size(240, 42);
            this.btnPersoneller.TabIndex = 1;
            this.btnPersoneller.Text = "Personel Yönetimi";
            this.btnPersoneller.Click += new System.EventHandler(this.btnPersoneller_Click);
            this.Controls.Add(this.btnPersoneller);
            // btnYeniIsEmri
            this.btnYeniIsEmri.Location = new System.Drawing.Point(60, 131);
            this.btnYeniIsEmri.Name = "btnYeniIsEmri";
            this.btnYeniIsEmri.Size = new System.Drawing.Size(240, 42);
            this.btnYeniIsEmri.TabIndex = 2;
            this.btnYeniIsEmri.Text = "Cihaz / İş Emri Oluştur";
            this.btnYeniIsEmri.Click += new System.EventHandler(this.btnYeniIsEmri_Click);
            this.Controls.Add(this.btnYeniIsEmri);
            // btnTakip
            this.btnTakip.Location = new System.Drawing.Point(60, 184);
            this.btnTakip.Name = "btnTakip";
            this.btnTakip.Size = new System.Drawing.Size(240, 42);
            this.btnTakip.TabIndex = 3;
            this.btnTakip.Text = "İş Emri Takip";
            this.btnTakip.Click += new System.EventHandler(this.btnTakip_Click);
            this.Controls.Add(this.btnTakip);
            // FrmAna
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmAna";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Teknik Servis Takip Sistemi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnPersoneller;
        private System.Windows.Forms.Button btnYeniIsEmri;
        private System.Windows.Forms.Button btnTakip;
    }
}
