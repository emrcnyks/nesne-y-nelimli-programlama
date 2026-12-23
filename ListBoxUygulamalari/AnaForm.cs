namespace ListBoxUygulamalari;

public class AnaForm : Form
{
    private readonly NumericUpDown alt = new() { Minimum = -1000, Maximum = 1000, Value = 1, Width = 70 };
    private readonly NumericUpDown ust = new() { Minimum = -1000, Maximum = 1000, Value = 100, Width = 70 };
    private readonly ListBox sayilar = Liste(), tekler = Liste(), ciftler = Liste();
    private readonly ListBox sehirler = Liste(), secilenler = Liste();
    private readonly TextBox sehirAdi = new() { Width = 130 };
    private readonly Random rastgele = new();

    public AnaForm()
    {
        Text = "ListBox Uygulamaları";
        ClientSize = new Size(700, 420);
        StartPosition = FormStartPosition.CenterScreen;

        var sekmeler = new TabControl { Dock = DockStyle.Fill };
        sekmeler.TabPages.Add(Sayfa("Sayılar",
            new Control[] { Etiket("Alt:"), alt, Etiket("Üst:"), ust, Dugme("10 sayı üret", SayiUret), Dugme("Tek / çift ayır", Ayir) },
            ("Sayılar", sayilar), ("Tekler (azalan)", tekler), ("Çiftler (artan)", ciftler)));
        sekmeler.TabPages.Add(Sayfa("Şehirler",
            new Control[] { sehirAdi, Dugme("Ekle", SehirEkle), Dugme("Seçileni sil", SehirSil), Dugme("Ara", SehirAra), Dugme("Aktar →", Aktar) },
            ("Şehirler", sehirler), ("Aktarılanlar", secilenler)));
        Controls.Add(sekmeler);

        sehirler.SelectionMode = SelectionMode.MultiExtended;
        sehirler.Items.AddRange(new object[] { "Ankara", "Bursa", "Edirne", "İstanbul", "İzmir", "Trabzon" });
    }

    private void SayiUret()
    {
        if (alt.Value > ust.Value) { Uyar("Alt sınır üst sınırdan büyük olamaz."); return; }
        Doldur(sayilar, SayiIslemleri.Uret((int)alt.Value, (int)ust.Value, 10, rastgele));
        tekler.Items.Clear();
        ciftler.Items.Clear();
    }

    private void Ayir()
    {
        var liste = sayilar.Items.Cast<int>().ToList();
        Doldur(tekler, SayiIslemleri.Tekler(liste));
        Doldur(ciftler, SayiIslemleri.Ciftler(liste));
    }

    private void SehirEkle()
    {
        string ad = sehirAdi.Text.Trim();
        if (ad == "") return;
        if (sehirler.FindStringExact(ad) >= 0) { Uyar("Bu şehir listede var."); return; }
        sehirler.Items.Add(ad);
        sehirAdi.Clear();
    }

    private void SehirSil()
    {
        // Silerken sıralar kaymasın diye sondan başa gidilir.
        for (int i = sehirler.SelectedIndices.Count - 1; i >= 0; i--)
            sehirler.Items.RemoveAt(sehirler.SelectedIndices[i]);
    }

    private void SehirAra()
    {
        if (sehirAdi.Text.Trim() == "") return;
        int sira = sehirler.FindString(sehirAdi.Text.Trim());
        sehirler.ClearSelected();
        if (sira < 0) Uyar("Şehir bulunamadı.");
        else sehirler.SetSelected(sira, true);
    }

    private void Aktar()
    {
        foreach (object sehir in sehirler.SelectedItems)
            if (!secilenler.Items.Contains(sehir)) secilenler.Items.Add(sehir);
    }

    private static void Doldur(ListBox liste, List<int> degerler)
    {
        liste.Items.Clear();
        foreach (int d in degerler) liste.Items.Add(d);
    }

    private void Uyar(string mesaj) => MessageBox.Show(mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
    private static ListBox Liste() => new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private static Label Etiket(string yazi) => new() { Text = yazi, AutoSize = true, Padding = new Padding(0, 6, 0, 0) };

    private static Button Dugme(string yazi, Action islem)
    {
        var dugme = new Button { Text = yazi, AutoSize = true };
        dugme.Click += (_, _) => islem();
        return dugme;
    }

    private static TabPage Sayfa(string baslik, Control[] ust, params (string Baslik, ListBox Liste)[] listeler)
    {
        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = listeler.Length };
        foreach (var (ad, liste) in listeler)
        {
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / listeler.Length));
            var kutu = new GroupBox { Text = ad, Dock = DockStyle.Fill };
            kutu.Controls.Add(liste);
            tablo.Controls.Add(kutu);
        }
        var cubuk = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40 };
        cubuk.Controls.AddRange(ust);
        var sayfa = new TabPage(baslik);
        sayfa.Controls.Add(tablo);
        sayfa.Controls.Add(cubuk);
        return sayfa;
    }
}
