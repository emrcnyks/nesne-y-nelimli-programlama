namespace TeknikServisTakip.Forms
{
    partial class FrmTakip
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
            this.lblFiltre = new System.Windows.Forms.Label();
            this.cmbFiltre = new System.Windows.Forms.ComboBox();
            this.lblArama = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.lblOzet = new System.Windows.Forms.Label();
            this.dgvIsEmirleri = new System.Windows.Forms.DataGridView();
            this.lblYeniDurum = new System.Windows.Forms.Label();
            this.cmbYeniDurum = new System.Windows.Forms.ComboBox();
            this.lblYapilanIslem = new System.Windows.Forms.Label();
            this.txtYapilanIslem = new System.Windows.Forms.TextBox();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnCihazBilgileri = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblFiltre
            this.lblFiltre.Location = new System.Drawing.Point(15, 18);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(90, 20);
            this.lblFiltre.TabIndex = 0;
            this.lblFiltre.Text = "Durum filtresi";
            this.Controls.Add(this.lblFiltre);
            // cmbFiltre
            this.cmbFiltre.Location = new System.Drawing.Point(110, 15);
            this.cmbFiltre.Name = "cmbFiltre";
            this.cmbFiltre.Size = new System.Drawing.Size(160, 23);
            this.cmbFiltre.TabIndex = 1;
            this.cmbFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbFiltre_SelectedIndexChanged);
            this.Controls.Add(this.cmbFiltre);
            // lblArama
            this.lblArama.Location = new System.Drawing.Point(300, 18);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(135, 20);
            this.lblArama.TabIndex = 2;
            this.lblArama.Text = "Müşteri adı / Seri No";
            this.Controls.Add(this.lblArama);
            // txtArama
            this.txtArama.Location = new System.Drawing.Point(440, 15);
            this.txtArama.Name = "txtArama";
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            this.txtArama.Size = new System.Drawing.Size(250, 23);
            this.txtArama.TabIndex = 3;
            this.Controls.Add(this.txtArama);
            // lblOzet
            this.lblOzet.Location = new System.Drawing.Point(15, 48);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(1070, 22);
            this.lblOzet.TabIndex = 4;
            this.lblOzet.Text = "-";
            this.Controls.Add(this.lblOzet);
            // dgvIsEmirleri
            this.dgvIsEmirleri.Location = new System.Drawing.Point(15, 75);
            this.dgvIsEmirleri.Name = "dgvIsEmirleri";
            this.dgvIsEmirleri.Size = new System.Drawing.Size(1070, 385);
            this.dgvIsEmirleri.TabIndex = 5;
            this.dgvIsEmirleri.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.dgvIsEmirleri.ReadOnly = true;
            this.dgvIsEmirleri.AllowUserToAddRows = false;
            this.dgvIsEmirleri.AllowUserToDeleteRows = false;
            this.dgvIsEmirleri.MultiSelect = false;
            this.dgvIsEmirleri.RowHeadersVisible = false;
            this.dgvIsEmirleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIsEmirleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIsEmirleri.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvIsEmirleri.SelectionChanged += new System.EventHandler(this.dgvIsEmirleri_SelectionChanged);
            this.Controls.Add(this.dgvIsEmirleri);
            // lblYeniDurum
            this.lblYeniDurum.Location = new System.Drawing.Point(15, 478);
            this.lblYeniDurum.Name = "lblYeniDurum";
            this.lblYeniDurum.Size = new System.Drawing.Size(90, 20);
            this.lblYeniDurum.TabIndex = 6;
            this.lblYeniDurum.Text = "Yeni durum";
            this.lblYeniDurum.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.Controls.Add(this.lblYeniDurum);
            // cmbYeniDurum
            this.cmbYeniDurum.Location = new System.Drawing.Point(110, 475);
            this.cmbYeniDurum.Name = "cmbYeniDurum";
            this.cmbYeniDurum.Size = new System.Drawing.Size(160, 23);
            this.cmbYeniDurum.TabIndex = 7;
            this.cmbYeniDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYeniDurum.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.Controls.Add(this.cmbYeniDurum);
            // lblYapilanIslem
            this.lblYapilanIslem.Location = new System.Drawing.Point(290, 478);
            this.lblYapilanIslem.Name = "lblYapilanIslem";
            this.lblYapilanIslem.Size = new System.Drawing.Size(90, 20);
            this.lblYapilanIslem.TabIndex = 8;
            this.lblYapilanIslem.Text = "Yapılan işlem";
            this.lblYapilanIslem.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.Controls.Add(this.lblYapilanIslem);
            // txtYapilanIslem
            this.txtYapilanIslem.Location = new System.Drawing.Point(385, 475);
            this.txtYapilanIslem.Name = "txtYapilanIslem";
            this.txtYapilanIslem.Size = new System.Drawing.Size(540, 60);
            this.txtYapilanIslem.TabIndex = 9;
            this.txtYapilanIslem.Multiline = true;
            this.txtYapilanIslem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtYapilanIslem.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.txtYapilanIslem);
            // btnGuncelle
            this.btnGuncelle.Location = new System.Drawing.Point(945, 475);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(140, 32);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnGuncelle.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.btnGuncelle);
            // btnCihazBilgileri
            this.btnCihazBilgileri.Location = new System.Drawing.Point(945, 515);
            this.btnCihazBilgileri.Name = "btnCihazBilgileri";
            this.btnCihazBilgileri.Size = new System.Drawing.Size(140, 32);
            this.btnCihazBilgileri.TabIndex = 11;
            this.btnCihazBilgileri.Text = "Cihaz Bilgileri";
            this.btnCihazBilgileri.Click += new System.EventHandler(this.btnCihazBilgileri_Click);
            this.btnCihazBilgileri.Anchor = (System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.Controls.Add(this.btnCihazBilgileri);
            // FrmTakip
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 620);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmTakip";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İş Emri Takip / Listeleme";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.ComboBox cmbFiltre;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.DataGridView dgvIsEmirleri;
        private System.Windows.Forms.Label lblYeniDurum;
        private System.Windows.Forms.ComboBox cmbYeniDurum;
        private System.Windows.Forms.Label lblYapilanIslem;
        private System.Windows.Forms.TextBox txtYapilanIslem;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnCihazBilgileri;
    }
}
