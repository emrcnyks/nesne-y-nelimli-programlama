using System;
using System.Windows.Forms;

namespace TeknikServisTakip.Forms
{
    /// <summary>Tüm formların ortak mesaj ve hata gösterimi.</summary>
    internal static class Mesaj
    {
        public static void Bilgi(string metin)
        {
            MessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Doğrulama hatalarını olduğu gibi, veritabanı hatalarını açıklamayla gösterir.
        public static void Hata(Exception ex)
        {
            bool kuralHatasi = ex is ArgumentException || ex is InvalidOperationException;
            string metin = kuralHatasi ? ex.Message : "İşlem sırasında bir hata oluştu:\n" + ex.Message;
            MessageBox.Show(metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
