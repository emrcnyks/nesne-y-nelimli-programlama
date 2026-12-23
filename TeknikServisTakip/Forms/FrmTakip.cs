using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Forms
{
    public partial class FrmTakip : Form
    {
        private readonly IsEmriRepository depo = new IsEmriRepository();
        private List<IsEmri> emirler = new List<IsEmri>();

        public FrmTakip()
        {
            InitializeComponent();
            Shown += (s, e) => Yukle();
        }

        private void Yukle()
        {
            cmbFiltre.Items.Add("Tümü");
            foreach (IsEmriDurumu durum in Enum.GetValues(typeof(IsEmriDurumu)))
            {
                cmbFiltre.Items.Add(DurumMetni.Getir(durum));
                cmbYeniDurum.Items.Add(DurumMetni.Getir(durum));
            }
            cmbFiltre.SelectedIndex = 0;
            VerileriYenile();
        }

        private void VerileriYenile()
        {
            try
            {
                emirler = depo.Listele();
                OzetGoster();
                Filtrele();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        // Dashboard: durumlara göre iş emri sayısı ve toplam tahmini ücret.
        private void OzetGoster()
        {
            List<string> parcalar = new List<string>();
            foreach (IsEmriDurumu durum in Enum.GetValues(typeof(IsEmriDurumu)))
            {
                List<IsEmri> grup = emirler.Where(x => x.Durum == durum).ToList();
                parcalar.Add(string.Format("{0}: {1} ({2:N2} TL)",
                    DurumMetni.Getir(durum), grup.Count, grup.Sum(x => x.TahminiUcret)));
            }
            lblOzet.Text = string.Join("   |   ", parcalar.ToArray());
        }

        // Durum filtresi + müşteri adı / seri no araması (Türkçe İ-i uyumlu).
        private void Filtrele()
        {
            IEnumerable<IsEmri> sonuc = emirler;

            if (cmbFiltre.SelectedIndex > 0)
            {
                IsEmriDurumu durum = (IsEmriDurumu)(cmbFiltre.SelectedIndex - 1);
                sonuc = sonuc.Where(x => x.Durum == durum);
            }

            string aranan = txtArama.Text.Trim();
            if (aranan.Length > 0)
            {
                CultureInfo turkce = CultureInfo.GetCultureInfo("tr-TR");
                string arananAd = aranan.ToUpper(turkce);
                sonuc = sonuc.Where(x =>
                    x.Musteri.AdSoyad.ToUpper(turkce).Contains(arananAd) ||
                    x.Cihaz.SeriNo.IndexOf(aranan, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            dgvIsEmirleri.DataSource = sonuc.Select(x => new
            {
                x.Id,
                Musteri = x.Musteri.AdSoyad,
                Cihaz = x.Cihaz.Marka + " " + x.Cihaz.Model,
                x.Cihaz.SeriNo,
                Personel = x.Personel.AdSoyad,
                Ariza = x.ArizaAciklamasi,
                Durum = DurumMetni.Getir(x.Durum),
                TeslimTarihi = x.TeslimTarihi.ToString("dd.MM.yyyy HH:mm"),
                Ucret = x.TahminiUcret.ToString("N2"),
                x.YapilanIslem
            }).ToList();

            dgvIsEmirleri.Columns["Musteri"].HeaderText = "Müşteri";
            dgvIsEmirleri.Columns["SeriNo"].HeaderText = "Seri No";
            dgvIsEmirleri.Columns["Ariza"].HeaderText = "Arıza";
            dgvIsEmirleri.Columns["TeslimTarihi"].HeaderText = "Teslim Tarihi";
            dgvIsEmirleri.Columns["Ucret"].HeaderText = "Ücret (TL)";
            dgvIsEmirleri.Columns["YapilanIslem"].HeaderText = "Yapılan İşlem";

            dgvIsEmirleri.ClearSelection();
            cmbYeniDurum.SelectedIndex = -1;
            txtYapilanIslem.Clear();
        }

        private IsEmri SeciliEmir()
        {
            if (dgvIsEmirleri.SelectedRows.Count == 0) return null;
            int id = (int)dgvIsEmirleri.SelectedRows[0].Cells["Id"].Value;
            return emirler.FirstOrDefault(x => x.Id == id);
        }

        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void dgvIsEmirleri_SelectionChanged(object sender, EventArgs e)
        {
            IsEmri emir = SeciliEmir();
            if (emir == null) return;
            cmbYeniDurum.SelectedIndex = (int)emir.Durum;
            txtYapilanIslem.Text = emir.YapilanIslem;
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                IsEmri emir = SeciliEmir();
                if (emir == null) throw new InvalidOperationException("Listeden bir iş emri seçin.");

                emir.DurumDegistir((IsEmriDurumu)cmbYeniDurum.SelectedIndex, txtYapilanIslem.Text);
                depo.DurumGuncelle(emir);

                Mesaj.Bilgi("İş emri güncellendi.");
                VerileriYenile();
            }
            catch (Exception ex)
            {
                Mesaj.Hata(ex);
            }
        }

        // POLİMORFİZM: Bilgisayar ve Telefon aynı List<Cihaz> içinde tutulur,
        // her biri kendi BilgiGetir() metodunu çalıştırır.
        private void btnCihazBilgileri_Click(object sender, EventArgs e)
        {
            List<Cihaz> cihazlar = emirler.Select(x => x.Cihaz)
                .GroupBy(c => c.Id).Select(g => g.First()).ToList();

            StringBuilder metin = new StringBuilder();
            foreach (Cihaz cihaz in cihazlar)
            {
                metin.AppendLine(cihaz.BilgiGetir());

                IBakimYapilabilir bakim = cihaz as IBakimYapilabilir; // interface kullanımı
                if (bakim != null) metin.AppendLine("   Bakım: " + bakim.BakimOnerisi());
                metin.AppendLine();
            }
            Mesaj.Bilgi(cihazlar.Count == 0 ? "Kayıtlı cihaz yok." : metin.ToString());
        }
    }
}
