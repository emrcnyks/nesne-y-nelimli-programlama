namespace TeknikServisTakip.Forms
{
    partial class FrmPersonel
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
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblPersonelNo = new System.Windows.Forms.Label();
            this.txtPersonelNo = new System.Windows.Forms.TextBox();
            this.lblUzmanlik = new System.Windows.Forms.Label();
            this.txtUzmanlik = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvPersoneller = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();
            // lblAdSoyad
            this.lblAdSoyad.Location = new System.Drawing.Point(15, 18);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(110, 20);
            this.lblAdSoyad.TabIndex = 0;
            this.lblAdSoyad.Text = "Ad Soyad";
            this.Controls.Add(this.lblAdSoyad);
            // txtAdSoyad
            this.txtAdSoyad.Location = new System.Drawing.Point(130, 15);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(200, 23);
            this.txtAdSoyad.TabIndex = 1;
            this.Controls.Add(this.txtAdSoyad);
            // lblTelefon
            this.lblTelefon.Location = new System.Drawing.Point(15, 50);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(110, 20);
            this.lblTelefon.TabIndex = 2;
            this.lblTelefon.Text = "Telefon";
            this.Controls.Add(this.lblTelefon);
            // txtTelefon
            this.txtTelefon.Location = new System.Drawing.Point(130, 47);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(200, 23);
            this.txtTelefon.TabIndex = 3;
            this.Controls.Add(this.txtTelefon);
            // lblPersonelNo
            this.lblPersonelNo.Location = new System.Drawing.Point(420, 18);
            this.lblPersonelNo.Name = "lblPersonelNo";
            this.lblPersonelNo.Size = new System.Drawing.Size(80, 20);
            this.lblPersonelNo.TabIndex = 4;
            this.lblPersonelNo.Text = "Personel No";
            this.Controls.Add(this.lblPersonelNo);
            // txtPersonelNo
            this.txtPersonelNo.Location = new System.Drawing.Point(505, 15);
            this.txtPersonelNo.Name = "txtPersonelNo";
            this.txtPersonelNo.Size = new System.Drawing.Size(200, 23);
            this.txtPersonelNo.TabIndex = 5;
            this.Controls.Add(this.txtPersonelNo);
            // lblUzmanlik
            this.lblUzmanlik.Location = new System.Drawing.Point(420, 50);
            this.lblUzmanlik.Name = "lblUzmanlik";
            this.lblUzmanlik.Size = new System.Drawing.Size(80, 20);
            this.lblUzmanlik.TabIndex = 6;
            this.lblUzmanlik.Text = "Uzmanlık";
            this.Controls.Add(this.lblUzmanlik);
            // txtUzmanlik
            this.txtUzmanlik.Location = new System.Drawing.Point(505, 47);
            this.txtUzmanlik.Name = "txtUzmanlik";
            this.txtUzmanlik.Size = new System.Drawing.Size(200, 23);
            this.txtUzmanlik.TabIndex = 7;
            this.Controls.Add(this.txtUzmanlik);
            // btnKaydet
            this.btnKaydet.Location = new System.Drawing.Point(130, 90);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(110, 30);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            this.Controls.Add(this.btnKaydet);
            // btnGuncelle
            this.btnGuncelle.Location = new System.Drawing.Point(250, 90);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(110, 30);
            this.btnGuncelle.TabIndex = 9;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.Controls.Add(this.btnGuncelle);
            // btnTemizle
            this.btnTemizle.Location = new System.Drawing.Point(370, 90);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(110, 30);
            this.btnTemizle.TabIndex = 10;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.Controls.Add(this.btnTemizle);
            // dgvPersoneller
            this.dgvPersoneller.Location = new System.Drawing.Point(15, 135);
            this.dgvPersoneller.Name = "dgvPersoneller";
            this.dgvPersoneller.Size = new System.Drawing.Size(790, 300);
            this.dgvPersoneller.TabIndex = 11;
            this.dgvPersoneller.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.dgvPersoneller.ReadOnly = true;
            this.dgvPersoneller.AllowUserToAddRows = false;
            this.dgvPersoneller.AllowUserToDeleteRows = false;
            this.dgvPersoneller.MultiSelect = false;
            this.dgvPersoneller.RowHeadersVisible = false;
            this.dgvPersoneller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPersoneller.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPersoneller.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvPersoneller.SelectionChanged += new System.EventHandler(this.dgvPersoneller_SelectionChanged);
            this.Controls.Add(this.dgvPersoneller);
            // FrmPersonel
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 450);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmPersonel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Personel Yönetimi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblPersonelNo;
        private System.Windows.Forms.TextBox txtPersonelNo;
        private System.Windows.Forms.Label lblUzmanlik;
        private System.Windows.Forms.TextBox txtUzmanlik;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvPersoneller;
    }
}
