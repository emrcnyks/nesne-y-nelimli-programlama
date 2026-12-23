using System.Globalization;

namespace HesapMakinesi;

public class AnaForm : Form
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    private readonly HesapMotoru motor = new();
    private readonly TextBox ekran = new()
    {
        Dock = DockStyle.Top, ReadOnly = true, Text = "0",
        TextAlign = HorizontalAlignment.Right, Font = new Font("Segoe UI", 24)
    };
    private bool yeniSayi = true;
    private bool islemBekliyor;

    public AnaForm()
    {
        Text = "Hesap Makinesi";
        ClientSize = new Size(320, 420);
        StartPosition = FormStartPosition.CenterScreen;

        var tuslar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 5 };
        for (int i = 0; i < 4; i++) tuslar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        for (int i = 0; i < 5; i++) tuslar.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

        string[] yazilar =
        {
            "C", "⌫", "±", "÷",
            "7", "8", "9", "×",
            "4", "5", "6", "-",
            "1", "2", "3", "+",
            "0", ",", "="
        };
        foreach (string yazi in yazilar)
        {
            var tus = new Button { Text = yazi, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 14) };
            tus.Click += (_, _) => TusaBas(yazi);
            tuslar.Controls.Add(tus);
            if (yazi == "=") tuslar.SetColumnSpan(tus, 2);
        }
        Controls.Add(tuslar);
        Controls.Add(ekran);
    }

    private void TusaBas(string tus)
    {
        try
        {
            switch (tus)
            {
                case "C": Sifirla(); break;
                case "⌫": SonHaneyiSil(); break;
                case "±": Goster(-Sayi()); islemBekliyor = false; break;
                case "+": case "-": case "×": case "÷": IslemSec(tus[0]); break;
                case "=": Goster(motor.Esittir(Sayi())); yeniSayi = true; islemBekliyor = false; break;
                default: Yaz(tus); break;
            }
        }
        catch (DivideByZeroException)
        {
            Sifirla();
            MessageBox.Show("Sıfıra bölünemez.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (OverflowException)
        {
            Sifirla();
            MessageBox.Show("Sayı çok büyük.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Yaz(string tus)
    {
        if (yeniSayi) ekran.Text = "0";
        yeniSayi = islemBekliyor = false;
        if (tus == ",")
        {
            if (!ekran.Text.Contains(',')) ekran.Text += ",";
        }
        else ekran.Text = ekran.Text == "0" ? tus : ekran.Text + tus;
    }

    private void IslemSec(char islem)
    {
        if (islemBekliyor) motor.IslemDegistir(islem);
        else Goster(motor.IslemSec(islem, Sayi()));
        yeniSayi = islemBekliyor = true;
    }

    private void SonHaneyiSil()
    {
        if (yeniSayi) return;
        string kalan = ekran.Text[..^1];
        ekran.Text = kalan is "" or "-" ? "0" : kalan;
    }

    private void Sifirla()
    {
        motor.Temizle();
        ekran.Text = "0";
        yeniSayi = true;
        islemBekliyor = false;
    }

    private decimal Sayi() => decimal.Parse(ekran.Text, NumberStyles.Number, Tr);
    private void Goster(decimal sayi) => ekran.Text = sayi.ToString("0.############", Tr);
}
