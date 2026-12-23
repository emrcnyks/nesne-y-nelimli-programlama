namespace AracKiralama;

public class AnaForm : Form
{
    private readonly DataGridView araclar = Izgara(), kiralamalar = Izgara();
    private readonly TextBox arama = new() { Width = 150 }, musteri = new() { Width = 150 };
    private readonly CheckBox sadeceMusait = new() { Text = "Sadece müsait", AutoSize = true };
    private readonly NumericUpDown gun = new() { Minimum = 1, Maximum = 365, Width = 60 };
    private readonly Label gelir = new() { AutoSize = true, Padding = new Padding(0, 6, 0, 0) };

    private readonly ComboBox tur = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 85 };
    private readonly TextBox plaka = new() { Width = 85 }, marka = new() { Width = 85 }, model = new() { Width = 85 };
    private readonly NumericUpDown yil = new() { Minimum = 1980, Maximum = 2100, Value = DateTime.Today.Year, Width = 60 };
    private readonly NumericUpDown ucret = new() { Minimum = 1, Maximum = 100000, DecimalPlaces = 2, Value = 1000, Width = 85 };
    private readonly ComboBox yakit = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 80 };
    private readonly NumericUpDown ton = new() { Minimum = 1, Maximum = 40, Width = 50 };

    public AnaForm()
    {
        Text = "Araç Kiralama";
        ClientSize = new Size(960, 600);
        StartPosition = FormStartPosition.CenterScreen;

        tur.Items.AddRange(new object[] { "Otomobil", "Kamyon" });
        yakit.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik" });
        yakit.SelectedIndex = 0;
        tur.SelectedIndexChanged += (_, _) =>
        {
            yakit.Enabled = tur.SelectedIndex == 0;
            ton.Enabled = tur.SelectedIndex == 1;
        };
        tur.SelectedIndex = 0;
        arama.TextChanged += (_, _) => Yenile();
        sadeceMusait.CheckedChanged += (_, _) => Yenile();

        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(8) };
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        duzen.Controls.Add(Satir(tur, Etiket("Plaka"), plaka, Etiket("Marka"), marka, Etiket("Model"), model, yil,
            Etiket("TL/gün"), ucret, yakit, Etiket("Ton"), ton, Dugme("Ekle", Ekle)));
        duzen.Controls.Add(Satir(Etiket("Ara"), arama, sadeceMusait, Dugme("Seçili aracı sil", Sil)));
        duzen.Controls.Add(araclar);
        duzen.Controls.Add(Satir(Etiket("Müşteri"), musteri, Etiket("Gün"), gun, Dugme("Ücret hesapla", Hesapla),
            Dugme("Kirala", Kirala), Dugme("Teslim al", () => KiralamaServisi.TeslimAl(SeciliId())), gelir));
        duzen.Controls.Add(kiralamalar);
        Controls.Add(duzen);
        Load += (_, _) => Yenile();
    }

    private void Yenile()
    {
        araclar.DataSource = KiralamaServisi.Araclar(arama.Text, sadeceMusait.Checked);
        if (araclar.Columns.Contains("AracId")) araclar.Columns["AracId"].Visible = false;
        kiralamalar.DataSource = KiralamaServisi.Kiralamalar();
        gelir.Text = $"Toplam gelir: {KiralamaServisi.ToplamGelir():N2} TL";
    }

    private long SeciliId() => araclar.CurrentRow is { } satir
        ? Convert.ToInt64(satir.Cells["AracId"].Value)
        : throw new InvalidOperationException("Önce listeden bir araç seçin.");

    private void Ekle()
    {
        Arac yeni = tur.SelectedIndex == 1
            ? new Kamyon(plaka.Text, marka.Text, model.Text, (int)yil.Value, ucret.Value, (int)ton.Value)
            : new Otomobil(plaka.Text, marka.Text, model.Text, (int)yil.Value, ucret.Value, yakit.Text);
        KiralamaServisi.Ekle(yeni);
        plaka.Clear(); marka.Clear(); model.Clear();
    }

    private void Sil()
    {
        long id = SeciliId();
        if (MessageBox.Show("Seçili araç silinsin mi?", Text, MessageBoxButtons.YesNo) == DialogResult.Yes)
            KiralamaServisi.Sil(id);
    }

    private void Hesapla()
    {
        Arac arac = KiralamaServisi.Bul(SeciliId());
        MessageBox.Show($"{arac.BilgiGetir()}\n{gun.Value} gün: {arac.KiralamaUcreti((int)gun.Value):N2} TL", Text);
    }

    private void Kirala()
    {
        decimal tutar = KiralamaServisi.Kirala(SeciliId(), musteri.Text, (int)gun.Value);
        musteri.Clear();
        MessageBox.Show($"Kiralama kaydedildi. Ücret: {tutar:N2} TL", Text);
    }

    /// <summary>Düğme işini yapar, hatayı kullanıcıya gösterir ve listeleri yeniler.</summary>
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

    private static Label Etiket(string yazi) => new() { Text = yazi, AutoSize = true, Padding = new Padding(0, 6, 0, 0) };

    private static FlowLayoutPanel Satir(params Control[] ogeler)
    {
        var satir = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        satir.Controls.AddRange(ogeler);
        return satir;
    }

    private static DataGridView Izgara() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = SystemColors.Window
    };
}
