using System;
using System.Windows.Forms;
using TeknikServisTakip.DataAccess;
using TeknikServisTakip.Forms;

namespace TeknikServisTakip
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Veritabani.Hazirla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hazırlanamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FrmAna());
        }
    }
}
