namespace TeknikServisTakip.Forms
{
    partial class FrmMusteri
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
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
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
            // lblEposta
            this.lblEposta.Location = new System.Drawing.Point(420, 18);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(80, 20);
            this.lblEposta.TabIndex = 4;
            this.lblEposta.Text = "E-posta";
            this.Controls.Add(this.lblEposta);
            // txtEposta
            this.txtEposta.Location = new System.Drawing.Point(505, 15);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(295, 23);
            this.txtEposta.TabIndex = 5;
            this.Controls.Add(this.txtEposta);
            // lblAdres
            this.lblAdres.Location = new System.Drawing.Point(420, 50);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(80, 20);
            this.lblAdres.TabIndex = 6;
            this.lblAdres.Text = "Adres";
            this.Controls.Add(this.lblAdres);
            // txtAdres
            this.txtAdres.Location = new System.Drawing.Point(505, 47);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(295, 55);
            this.txtAdres.TabIndex = 7;
            this.txtAdres.Multiline = true;
            this.txtAdres.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Controls.Add(this.txtAdres);
            // btnKaydet
            this.btnKaydet.Location = new System.Drawing.Point(130, 110);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(110, 30);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            this.Controls.Add(this.btnKaydet);
            // btnGuncelle
            this.btnGuncelle.Location = new System.Drawing.Point(250, 110);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(110, 30);
            this.btnGuncelle.TabIndex = 9;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.Controls.Add(this.btnGuncelle);
            // btnTemizle
            this.btnTemizle.Location = new System.Drawing.Point(370, 110);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(110, 30);
            this.btnTemizle.TabIndex = 10;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.Controls.Add(this.btnTemizle);
            // dgvMusteriler
            this.dgvMusteriler.Location = new System.Drawing.Point(15, 155);
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.Size = new System.Drawing.Size(790, 310);
            this.dgvMusteriler.TabIndex = 11;
            this.dgvMusteriler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.AllowUserToAddRows = false;
            this.dgvMusteriler.AllowUserToDeleteRows = false;
            this.dgvMusteriler.MultiSelect = false;
            this.dgvMusteriler.RowHeadersVisible = false;
            this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteriler.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvMusteriler.SelectionChanged += new System.EventHandler(this.dgvMusteriler_SelectionChanged);
            this.Controls.Add(this.dgvMusteriler);
            // FrmMusteri
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 480);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmMusteri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Müşteri Yönetimi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.DataGridView dgvMusteriler;
    }
}
