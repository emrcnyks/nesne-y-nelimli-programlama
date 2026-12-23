using System;
using System.Linq;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmPersonel : Form
    {
        private readonly PersonelRepository depo = new PersonelRepository();
        private int seciliId;

        public FrmPersonel()
        {
            InitializeComponent();
            Shown += (s, e) => Listele();
        }

        private void Listele()
        {
            try
            {
                dgvPersoneller.DataSource = depo.Listele()
                    .Select(p => new { p.Id, p.AdSoyad, p.Telefon, p.PersonelNo, p.Uzmanlik })
                    .ToList();

                dgvPersoneller.Columns["AdSoyad"].HeaderText = "Ad Soyad";
                dgvPersoneller.Columns["PersonelNo"].HeaderText = "Personel No";
                dgvPersoneller.Columns["Uzmanlik"].HeaderText = "Uzmanlık";                Temizle();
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
                depo.Kaydet(new Personel(id, txtAdSoyad.Text, txtTelefon.Text, txtPersonelNo.Text, txtUzmanlik.Text));
                Mesaj.Bilgi(id == 0 ? "Personel kaydedildi." : "Personel güncellendi.");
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
                Mesaj.Bilgi("Güncellemek için listeden bir personel seçin.");
            else
                Kaydet(seciliId);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvPersoneller_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPersoneller.SelectedRows.Count == 0) return;
            DataGridViewRow satir = dgvPersoneller.SelectedRows[0];
            seciliId = (int)satir.Cells["Id"].Value;
            txtAdSoyad.Text = (string)satir.Cells["AdSoyad"].Value;
            txtTelefon.Text = (string)satir.Cells["Telefon"].Value;
            txtPersonelNo.Text = (string)satir.Cells["PersonelNo"].Value;
            txtUzmanlik.Text = (string)satir.Cells["Uzmanlik"].Value;
        }

        private void Temizle()
        {
            dgvPersoneller.ClearSelection();
            seciliId = 0;
            txtAdSoyad.Clear();
            txtTelefon.Clear();
            txtPersonelNo.Clear();
            txtUzmanlik.Clear();
            txtAdSoyad.Focus();
        }
    }
}
