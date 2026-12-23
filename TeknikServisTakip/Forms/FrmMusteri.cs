using System;
using System.Linq;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmMusteri : Form
    {
        private readonly MusteriRepository depo = new MusteriRepository();
        private int seciliId;

        public FrmMusteri()
        {
            InitializeComponent();
            Shown += (s, e) => Listele();
        }

        private void Listele()
        {
            try
            {
                dgvMusteriler.DataSource = depo.Listele()
                    .Select(m => new { m.Id, m.AdSoyad, m.Telefon, m.Eposta, m.Adres })
                    .ToList();

                dgvMusteriler.Columns["AdSoyad"].HeaderText = "Ad Soyad";
                dgvMusteriler.Columns["Eposta"].HeaderText = "E-posta";                Temizle();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void Kaydet(int id)
        {
            try
            {
                Musteri musteri = new Musteri(id, txtAdSoyad.Text, txtTelefon.Text, txtEposta.Text, txtAdres.Text);
                depo.Kaydet(musteri);
                Mesaj.Bilgi(id == 0 ? "Müşteri kaydedildi." : "Müşteri güncellendi.");
                Listele();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Kaydet(0);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliId == 0)
                Mesaj.Bilgi("Güncellemek için listeden bir müşteri seçin.");
            else
                Kaydet(seciliId);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvMusteriler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMusteriler.SelectedRows.Count == 0) return;
            DataGridViewRow satir = dgvMusteriler.SelectedRows[0];
            seciliId = (int)satir.Cells["Id"].Value;
            txtAdSoyad.Text = (string)satir.Cells["AdSoyad"].Value;
            txtTelefon.Text = (string)satir.Cells["Telefon"].Value;
            txtEposta.Text = (string)satir.Cells["Eposta"].Value;
            txtAdres.Text = (string)satir.Cells["Adres"].Value;
        }

        private void Temizle()
        {
            dgvMusteriler.ClearSelection();
            seciliId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            txtAdSoyad.Focus();
        }
    }
}
