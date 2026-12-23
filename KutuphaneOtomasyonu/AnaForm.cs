namespace KutuphaneOtomasyonu;

public class AnaForm : Form
{
    private readonly DataGridView kitaplar = Izgara(), uyeler = Izgara(), oduncler = Izgara(), rapor = Izgara();
    private readonly TextBox arama = new() { Width = 130 };
    private readonly TextBox kitapAdi = new() { Width = 150 }, yazar = new() { Width = 130 };
    private readonly NumericUpDown adet = new() { Minimum = 1, Maximum = 1000, Width = 55 };
    private readonly TextBox adSoyad = new() { Width = 170 }, telefon = new() { Width = 120 };
    private readonly ComboBox uyeSec = Secim(170), kitapSec = Secim(230);

    public AnaForm()
    {
        Text = "Kütüphane Otomasyonu";
        ClientSize = new Size(880, 500);
        StartPosition = FormStartPosition.CenterScreen;

        var sekmeler = new TabControl { Dock = DockStyle.Fill };
        sekmeler.TabPages.Add(Sayfa("Kitaplar", kitaplar, Etiket("Ad"), kitapAdi, Etiket("Yazar"), yazar, Etiket("Adet"), adet,
            Dugme("Ekle", KitapEkle), Dugme("Sil", () => SorarakSil(kitaplar, Kutuphane.KitapSil)), Etiket("Ara"), arama));
        sekmeler.TabPages.Add(Sayfa("Üyeler", uyeler, Etiket("Ad soyad"), adSoyad, Etiket("Telefon"), telefon,
            Dugme("Ekle", UyeEkle), Dugme("Sil", () => SorarakSil(uyeler, Kutuphane.UyeSil))));
        sekmeler.TabPages.Add(Sayfa("Ödünç", oduncler, Etiket("Üye"), uyeSec, Etiket("Kitap"), kitapSec,
            Dugme("Ödünç ver", OduncVer), Dugme("İade al", () => Kutuphane.IadeAl(SeciliId(oduncler)))));
        sekmeler.TabPages.Add(Sayfa("Raporlar", rapor,
            Dugme("En çok okunan kitaplar", () => rapor.DataSource = Kutuphane.EnCokOkunanlar()),
            Dugme("Aktif üyeler", () => rapor.DataSource = Kutuphane.AktifUyeler())));
        Controls.Add(sekmeler);

        arama.TextChanged += (_, _) => Goster(kitaplar, Kutuphane.Kitaplar(arama.Text));
        // Geciken ödünçler kırmızı görünür.
        oduncler.CellFormatting += (_, e) =>
        {
            if (e.RowIndex >= 0 && Equals(oduncler.Rows[e.RowIndex].Cells["Durum"].Value, "Gecikti"))
                e.CellStyle.ForeColor = Color.Firebrick;
        };
        Load += (_, _) => Yenile();
    }

    private void Yenile()
    {
        Goster(kitaplar, Kutuphane.Kitaplar(arama.Text));
        Goster(uyeler, Kutuphane.Uyeler());
        Goster(oduncler, Kutuphane.Oduncler());
        Doldur(uyeSec, Kutuphane.Uyeler(), "Ad Soyad");
        Doldur(kitapSec, Kutuphane.Kitaplar(), "Ad");
    }

    private void KitapEkle()
    {
        new Kitap(kitapAdi.Text, yazar.Text, (int)adet.Value).Ekle();
        kitapAdi.Clear(); yazar.Clear();
    }

    private void UyeEkle()
    {
        new Uye(adSoyad.Text, telefon.Text).Ekle();
        adSoyad.Clear(); telefon.Clear();
    }

    private void OduncVer()
    {
        if (uyeSec.SelectedValue == null || kitapSec.SelectedValue == null)
            throw new InvalidOperationException("Önce üye ve kitap seçin.");
        Kutuphane.OduncVer(Convert.ToInt64(kitapSec.SelectedValue), Convert.ToInt64(uyeSec.SelectedValue));
    }

    private void SorarakSil(DataGridView izgara, Action<long> sil)
    {
        long id = SeciliId(izgara);
        if (MessageBox.Show("Seçili kayıt silinsin mi?", Text, MessageBoxButtons.YesNo) == DialogResult.Yes) sil(id);
    }

    private static long SeciliId(DataGridView izgara) => izgara.CurrentRow is { } satir
        ? Convert.ToInt64(satir.Cells["Id"].Value)
        : throw new InvalidOperationException("Önce listeden bir satır seçin.");

    private static void Goster(DataGridView izgara, System.Data.DataTable tablo)
    {
        izgara.DataSource = tablo;
        if (izgara.Columns.Contains("Id")) izgara.Columns["Id"].Visible = false;
    }

    private static void Doldur(ComboBox kutu, System.Data.DataTable tablo, string gorunen)
    {
        kutu.DisplayMember = gorunen;
        kutu.ValueMember = "Id";
        kutu.DataSource = tablo;
    }

    private Button Dugme(string yazi, Action islem)
    {
        var dugme = new Button { Text = yazi, AutoSize = true };
        dugme.Click += (_, _) =>
        {
            try { islem(); Yenile(); }
            catch (Exception hata) { MessageBox.Show(hata.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        };
        return dugme;
    }

    private static TabPage Sayfa(string baslik, Control icerik, params Control[] ust)
    {
        var cubuk = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false };
        cubuk.Controls.AddRange(ust);
        var sayfa = new TabPage(baslik);
        sayfa.Controls.Add(icerik);
        sayfa.Controls.Add(cubuk);
        return sayfa;
    }

    private static Label Etiket(string yazi) => new() { Text = yazi, AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
    private static ComboBox Secim(int genislik) => new() { Width = genislik, DropDownStyle = ComboBoxStyle.DropDownList };

    private static DataGridView Izgara() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = SystemColors.Window
    };
}
