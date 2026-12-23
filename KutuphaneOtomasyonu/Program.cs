namespace KutuphaneOtomasyonu;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Veritabani.Hazirla();
        Application.Run(new AnaForm());
    }
}
