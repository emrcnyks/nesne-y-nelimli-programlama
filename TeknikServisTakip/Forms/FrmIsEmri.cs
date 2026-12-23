using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmIsEmri : Form
    {
        private readonly MusteriRepository musteriDepo = new MusteriRepository();
        private readonly PersonelRepository personelDepo = new PersonelRepository();
        private readonly CihazRepository cihazDepo = new CihazRepository();
        private readonly IsEmriRepository isEmriDepo = new IsEmriRepository();

        public FrmIsEmri()
        {
            InitializeComponent();
            Load += (s, e) => Yukle();
        }

        private void Yukle()
        {
            try
            {
                cmbCihazTuru.DataSource = Enum.GetValues(typeof(CihazTuru));
                cmbDurum.Items.Clear();
                foreach (IsEmriDurumu durum in Enum.GetValues(typeof(IsEmriDurumu)))
                    cmbDurum.Items.Add(DurumMetni.Getir(durum));
                cmbMusteri.DataSource = musteriDepo.Listele();
                cmbPersonel.DataSource = personelDepo.Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        // Müşteri değişince onun daha önce kaydedilmiş cihazları listelenir.
        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                cmbKayitliCihaz.Items.Clear();
                cmbKayitliCihaz.Items.Add("(Yeni cihaz)");
                Musteri musteri = cmbMusteri.SelectedItem as Musteri;
                if (musteri != null)
                {
                    foreach (Cihaz cihaz in cihazDepo.MusteriyeGoreListele(musteri.Id))
                        cmbKayitliCihaz.Items.Add(cihaz);
                }
                cmbKayitliCihaz.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void cmbKayitliCihaz_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cihaz cihaz = cmbKayitliCihaz.SelectedItem as Cihaz;
            bool yeni = cihaz == null;

            cmbCihazTuru.Enabled = yeni;
            foreach (TextBox kutu in new[] { txtMarka, txtModel, txtSeriNo, txtRam, txtIslemci, txtIsletimSistemi })
            {
                kutu.Enabled = yeni;
                kutu.Clear();
            }
            if (yeni) return;

            cmbCihazTuru.SelectedItem = cihaz is Telefon ? CihazTuru.Telefon : CihazTuru.Bilgisayar;
            txtMarka.Text = cihaz.Marka;
            txtModel.Text = cihaz.Model;
            txtSeriNo.Text = cihaz.SeriNo;
            Telefon telefon = cihaz as Telefon;
            if (telefon != null) txtIsletimSistemi.Text = telefon.IsletimSistemi;
            Bilgisayar pc = cihaz as Bilgisayar;
            if (pc != null)
            {
                txtRam.Text = pc.Ram;
                txtIslemci.Text = pc.Islemci;
            }
        }

        private void cmbCihazTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool telefonMu = cmbCihazTuru.SelectedItem is CihazTuru &&
                             (CihazTuru)cmbCihazTuru.SelectedItem == CihazTuru.Telefon;
            lblIsletimSistemi.Visible = txtIsletimSistemi.Visible = telefonMu;
            lblRam.Visible = txtRam.Visible = !telefonMu;
            lblIslemci.Visible = txtIslemci.Visible = !telefonMu;
        }

        // Yapılan işlem yalnızca Tamamlandı durumunda zorunludur.
        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblYapilanIslem.Text = cmbDurum.SelectedIndex == (int)IsEmriDurumu.Tamamlandi
                ? "Yapılan işlem *" : "Yapılan işlem";
        }

        private Cihaz CihazOlustur()
        {
            Cihaz kayitli = cmbKayitliCihaz.SelectedItem as Cihaz;
            if (kayitli != null) return kayitli;

            // Seçilen türe göre farklı alt sınıf oluşturulur.
            if ((CihazTuru)cmbCihazTuru.SelectedItem == CihazTuru.Telefon)
                return new Telefon(0, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtIsletimSistemi.Text);

            return new Bilgisayar(0, txtMarka.Text, txtModel.Text, txtSeriNo.Text, txtRam.Text, txtIslemci.Text);
        }

        // "1500", "1500,50" veya "1500.50" kabul edilir. "1.500" belirsiz olduğu için reddedilir.
        private static bool UcretCoz(string metin, out decimal ucret)
        {
            ucret = 0;
            metin = metin.Trim();
            if (!Regex.IsMatch(metin, @"^-?[0-9]{1,9}([.,][0-9]{1,2})?$")) return false;
            return decimal.TryParse(metin.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out ucret);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                Musteri musteri = cmbMusteri.SelectedItem as Musteri;
                Personel personel = cmbPersonel.SelectedItem as Personel;
                if (musteri == null) throw new ArgumentException("Müşteri seçilmelidir.");
                if (personel == null) throw new ArgumentException("Personel seçilmelidir.");

                decimal ucret;
                if (!UcretCoz(txtUcret.Text, out ucret))
                    throw new ArgumentException("Tahmini ücret sayı olmalıdır (örnek: 1500 veya 1500,50).");

                IsEmri emir = new IsEmri(musteri, CihazOlustur(), personel, txtAriza.Text, ucret);
                emir.DurumDegistir((IsEmriDurumu)cmbDurum.SelectedIndex, txtYapilanIslem.Text);
                isEmriDepo.Ekle(emir);

                Mesaj.Bilgi("İş emri kaydedildi.");
                Temizle();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        // Formu boşaltır ve cihaz listesini yeniler.
        private void Temizle()
        {
            cmbMusteri.SelectedIndex = -1;
            cmbPersonel.SelectedIndex = -1;
            cmbMusteri_SelectedIndexChanged(this, EventArgs.Empty);
            cmbKayitliCihaz_SelectedIndexChanged(this, EventArgs.Empty);
            cmbCihazTuru.SelectedIndex = 0;
            cmbCihazTuru_SelectedIndexChanged(this, EventArgs.Empty);
            cmbDurum.SelectedIndex = 0;
            txtAriza.Clear();
            txtUcret.Clear();
            txtYapilanIslem.Clear();
        }
    }
}
