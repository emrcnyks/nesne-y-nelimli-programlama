namespace TeknikServisTakip.Forms
{
    partial class FrmIsEmri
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
            this.lblMusteri = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblPersonel = new System.Windows.Forms.Label();
            this.cmbPersonel = new System.Windows.Forms.ComboBox();
            this.lblKayitliCihaz = new System.Windows.Forms.Label();
            this.cmbKayitliCihaz = new System.Windows.Forms.ComboBox();
            this.lblCihazTuru = new System.Windows.Forms.Label();
            this.cmbCihazTuru = new System.Windows.Forms.ComboBox();
            this.lblMarka = new System.Windows.Forms.Label();
            this.txtMarka = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblSeriNo = new System.Windows.Forms.Label();
            this.txtSeriNo = new System.Windows.Forms.TextBox();
            this.lblRam = new System.Windows.Forms.Label();
            this.txtRam = new System.Windows.Forms.TextBox();
            this.lblIslemci = new System.Windows.Forms.Label();
            this.txtIslemci = new System.Windows.Forms.TextBox();
            this.lblIsletimSistemi = new System.Windows.Forms.Label();
            this.txtIsletimSistemi = new System.Windows.Forms.TextBox();
            this.lblAriza = new System.Windows.Forms.Label();
            this.txtAriza = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblUcret = new System.Windows.Forms.Label();
            this.txtUcret = new System.Windows.Forms.TextBox();
            this.lblYapilanIslem = new System.Windows.Forms.Label();
            this.txtYapilanIslem = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblMusteri
            this.lblMusteri.Location = new System.Drawing.Point(20, 18);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(110, 20);
            this.lblMusteri.TabIndex = 0;
            this.lblMusteri.Text = "Müşteri";
            this.Controls.Add(this.lblMusteri);
            // cmbMusteri
            this.cmbMusteri.Location = new System.Drawing.Point(150, 15);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(310, 23);
            this.cmbMusteri.TabIndex = 1;
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.SelectedIndexChanged += new System.EventHandler(this.cmbMusteri_SelectedIndexChanged);
            this.Controls.Add(this.cmbMusteri);
            // lblPersonel
            this.lblPersonel.Location = new System.Drawing.Point(20, 50);
            this.lblPersonel.Name = "lblPersonel";
            this.lblPersonel.Size = new System.Drawing.Size(110, 20);
            this.lblPersonel.TabIndex = 2;
            this.lblPersonel.Text = "Personel";
            this.Controls.Add(this.lblPersonel);
            // cmbPersonel
            this.cmbPersonel.Location = new System.Drawing.Point(150, 47);
            this.cmbPersonel.Name = "cmbPersonel";
            this.cmbPersonel.Size = new System.Drawing.Size(310, 23);
            this.cmbPersonel.TabIndex = 3;
            this.cmbPersonel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbPersonel);
            // lblKayitliCihaz
            this.lblKayitliCihaz.Location = new System.Drawing.Point(20, 82);
            this.lblKayitliCihaz.Name = "lblKayitliCihaz";
            this.lblKayitliCihaz.Size = new System.Drawing.Size(110, 20);
            this.lblKayitliCihaz.TabIndex = 4;
            this.lblKayitliCihaz.Text = "Kayıtlı cihaz";
            this.Controls.Add(this.lblKayitliCihaz);
            // cmbKayitliCihaz
            this.cmbKayitliCihaz.Location = new System.Drawing.Point(150, 79);
            this.cmbKayitliCihaz.Name = "cmbKayitliCihaz";
            this.cmbKayitliCihaz.Size = new System.Drawing.Size(310, 23);
            this.cmbKayitliCihaz.TabIndex = 5;
            this.cmbKayitliCihaz.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKayitliCihaz.SelectedIndexChanged += new System.EventHandler(this.cmbKayitliCihaz_SelectedIndexChanged);
            this.Controls.Add(this.cmbKayitliCihaz);
            // lblCihazTuru
            this.lblCihazTuru.Location = new System.Drawing.Point(20, 124);
            this.lblCihazTuru.Name = "lblCihazTuru";
            this.lblCihazTuru.Size = new System.Drawing.Size(110, 20);
            this.lblCihazTuru.TabIndex = 6;
            this.lblCihazTuru.Text = "Cihaz türü";
            this.Controls.Add(this.lblCihazTuru);
            // cmbCihazTuru
            this.cmbCihazTuru.Location = new System.Drawing.Point(150, 121);
            this.cmbCihazTuru.Name = "cmbCihazTuru";
            this.cmbCihazTuru.Size = new System.Drawing.Size(310, 23);
            this.cmbCihazTuru.TabIndex = 7;
            this.cmbCihazTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCihazTuru.SelectedIndexChanged += new System.EventHandler(this.cmbCihazTuru_SelectedIndexChanged);
            this.Controls.Add(this.cmbCihazTuru);
            // lblMarka
            this.lblMarka.Location = new System.Drawing.Point(20, 156);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(110, 20);
            this.lblMarka.TabIndex = 8;
            this.lblMarka.Text = "Marka";
            this.Controls.Add(this.lblMarka);
            // txtMarka
            this.txtMarka.Location = new System.Drawing.Point(150, 153);
            this.txtMarka.Name = "txtMarka";
            this.txtMarka.Size = new System.Drawing.Size(310, 23);
            this.txtMarka.TabIndex = 9;
            this.Controls.Add(this.txtMarka);
            // lblModel
            this.lblModel.Location = new System.Drawing.Point(20, 188);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(110, 20);
            this.lblModel.TabIndex = 10;
            this.lblModel.Text = "Model";
            this.Controls.Add(this.lblModel);
            // txtModel
            this.txtModel.Location = new System.Drawing.Point(150, 185);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(310, 23);
            this.txtModel.TabIndex = 11;
            this.Controls.Add(this.txtModel);
            // lblSeriNo
            this.lblSeriNo.Location = new System.Drawing.Point(20, 220);
            this.lblSeriNo.Name = "lblSeriNo";
            this.lblSeriNo.Size = new System.Drawing.Size(110, 20);
            this.lblSeriNo.TabIndex = 12;
            this.lblSeriNo.Text = "Seri No";
            this.Controls.Add(this.lblSeriNo);
            // txtSeriNo
            this.txtSeriNo.Location = new System.Drawing.Point(150, 217);
            this.txtSeriNo.Name = "txtSeriNo";
            this.txtSeriNo.Size = new System.Drawing.Size(310, 23);
            this.txtSeriNo.TabIndex = 13;
            this.Controls.Add(this.txtSeriNo);
            // lblRam
            this.lblRam.Location = new System.Drawing.Point(20, 252);
            this.lblRam.Name = "lblRam";
            this.lblRam.Size = new System.Drawing.Size(110, 20);
            this.lblRam.TabIndex = 14;
            this.lblRam.Text = "RAM";
            this.Controls.Add(this.lblRam);
            // txtRam
            this.txtRam.Location = new System.Drawing.Point(150, 249);
            this.txtRam.Name = "txtRam";
            this.txtRam.Size = new System.Drawing.Size(310, 23);
            this.txtRam.TabIndex = 15;
            this.Controls.Add(this.txtRam);
            // lblIslemci
            this.lblIslemci.Location = new System.Drawing.Point(20, 284);
            this.lblIslemci.Name = "lblIslemci";
            this.lblIslemci.Size = new System.Drawing.Size(110, 20);
            this.lblIslemci.TabIndex = 16;
            this.lblIslemci.Text = "İşlemci";
            this.Controls.Add(this.lblIslemci);
            // txtIslemci
            this.txtIslemci.Location = new System.Drawing.Point(150, 281);
            this.txtIslemci.Name = "txtIslemci";
            this.txtIslemci.Size = new System.Drawing.Size(310, 23);
            this.txtIslemci.TabIndex = 17;
            this.Controls.Add(this.txtIslemci);
            // lblIsletimSistemi
            this.lblIsletimSistemi.Location = new System.Drawing.Point(20, 252);
            this.lblIsletimSistemi.Name = "lblIsletimSistemi";
            this.lblIsletimSistemi.Size = new System.Drawing.Size(110, 20);
            this.lblIsletimSistemi.TabIndex = 18;
            this.lblIsletimSistemi.Text = "İşletim sistemi";
            this.Controls.Add(this.lblIsletimSistemi);
            // txtIsletimSistemi
            this.txtIsletimSistemi.Location = new System.Drawing.Point(150, 249);
            this.txtIsletimSistemi.Name = "txtIsletimSistemi";
            this.txtIsletimSistemi.Size = new System.Drawing.Size(310, 23);
            this.txtIsletimSistemi.TabIndex = 19;
            this.Controls.Add(this.txtIsletimSistemi);
            // lblAriza
            this.lblAriza.Location = new System.Drawing.Point(20, 322);
            this.lblAriza.Name = "lblAriza";
            this.lblAriza.Size = new System.Drawing.Size(110, 20);
            this.lblAriza.TabIndex = 20;
            this.lblAriza.Text = "Arıza açıklaması";
            this.Controls.Add(this.lblAriza);
            // txtAriza
            this.txtAriza.Location = new System.Drawing.Point(150, 319);
            this.txtAriza.Name = "txtAriza";
            this.txtAriza.Size = new System.Drawing.Size(310, 90);
            this.txtAriza.TabIndex = 21;
            this.txtAriza.Multiline = true;
            this.txtAriza.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Controls.Add(this.txtAriza);
            // lblDurum
            this.lblDurum.Location = new System.Drawing.Point(20, 422);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(110, 20);
            this.lblDurum.TabIndex = 22;
            this.lblDurum.Text = "Durum";
            this.Controls.Add(this.lblDurum);
            // cmbDurum
            this.cmbDurum.Location = new System.Drawing.Point(150, 419);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(310, 23);
            this.cmbDurum.TabIndex = 23;
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.SelectedIndexChanged += new System.EventHandler(this.cmbDurum_SelectedIndexChanged);
            this.Controls.Add(this.cmbDurum);
            // lblUcret
            this.lblUcret.Location = new System.Drawing.Point(20, 454);
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.Size = new System.Drawing.Size(125, 20);
            this.lblUcret.TabIndex = 24;
            this.lblUcret.Text = "Tahmini ücret (TL)";
            this.Controls.Add(this.lblUcret);
            // txtUcret
            this.txtUcret.Location = new System.Drawing.Point(150, 451);
            this.txtUcret.Name = "txtUcret";
            this.txtUcret.Size = new System.Drawing.Size(310, 23);
            this.txtUcret.TabIndex = 25;
            this.Controls.Add(this.txtUcret);
            // lblYapilanIslem
            this.lblYapilanIslem.Location = new System.Drawing.Point(20, 486);
            this.lblYapilanIslem.Name = "lblYapilanIslem";
            this.lblYapilanIslem.Size = new System.Drawing.Size(110, 20);
            this.lblYapilanIslem.TabIndex = 26;
            this.lblYapilanIslem.Text = "Yapılan işlem";
            this.Controls.Add(this.lblYapilanIslem);
            // txtYapilanIslem
            this.txtYapilanIslem.Location = new System.Drawing.Point(150, 483);
            this.txtYapilanIslem.Name = "txtYapilanIslem";
            this.txtYapilanIslem.Size = new System.Drawing.Size(310, 23);
            this.txtYapilanIslem.TabIndex = 27;
            this.Controls.Add(this.txtYapilanIslem);
            // btnKaydet
            this.btnKaydet.Location = new System.Drawing.Point(150, 518);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(150, 32);
            this.btnKaydet.TabIndex = 28;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            this.Controls.Add(this.btnKaydet);
            // btnTemizle
            this.btnTemizle.Location = new System.Drawing.Point(310, 518);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(150, 32);
            this.btnTemizle.TabIndex = 29;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            this.Controls.Add(this.btnTemizle);
            // FrmIsEmri
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmIsEmri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cihaz / İş Emri Oluşturma";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Label lblPersonel;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.Label lblKayitliCihaz;
        private System.Windows.Forms.ComboBox cmbKayitliCihaz;
        private System.Windows.Forms.Label lblCihazTuru;
        private System.Windows.Forms.ComboBox cmbCihazTuru;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.TextBox txtMarka;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblSeriNo;
        private System.Windows.Forms.TextBox txtSeriNo;
        private System.Windows.Forms.Label lblRam;
        private System.Windows.Forms.TextBox txtRam;
        private System.Windows.Forms.Label lblIslemci;
        private System.Windows.Forms.TextBox txtIslemci;
        private System.Windows.Forms.Label lblIsletimSistemi;
        private System.Windows.Forms.TextBox txtIsletimSistemi;
        private System.Windows.Forms.Label lblAriza;
        private System.Windows.Forms.TextBox txtAriza;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.TextBox txtUcret;
        private System.Windows.Forms.Label lblYapilanIslem;
        private System.Windows.Forms.TextBox txtYapilanIslem;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnTemizle;
    }
}
