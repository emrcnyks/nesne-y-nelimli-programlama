using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace TeknikServisTakip.DataAccess
{
    /// <summary>Bağlantı kodu yalnızca bu sınıftadır; formlarda tekrar edilmez.</summary>
    public static class Veritabani
    {
        private static readonly string Klasor = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string BaglantiMetni =
            "Data Source=" + Path.Combine(Klasor, "teknikservis.db");

        /// <summary>Açık bir bağlantı döndürür. Çağıran taraf using ile kapatmalıdır.</summary>
        public static SqliteConnection Baglan()
        {
            SqliteConnection baglanti = new SqliteConnection(BaglantiMetni);
            baglanti.Open();
            using (SqliteCommand komut = new SqliteCommand("PRAGMA foreign_keys = ON;", baglanti))
            {
                komut.ExecuteNonQuery();
            }
            return baglanti;
        }

        /// <summary>Tabloları oluşturur; personel yoksa örnek iki personel ekler.</summary>
        public static void Hazirla()
        {
            string sql = File.ReadAllText(Path.Combine(Klasor, "Database", "schema.sql"));
            using (SqliteConnection baglanti = Baglan())
            {
                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

                using (SqliteCommand say = new SqliteCommand("SELECT COUNT(*) FROM Personeller", baglanti))
                {
                    if (Convert.ToInt32(say.ExecuteScalar()) > 0) return;
                }

                const string ekle = "INSERT INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik) VALUES " +
                    "('Ahmet Yılmaz', '0532 111 22 33', 'P001', 'Bilgisayar'), " +
                    "('Ayşe Demir', '0533 444 55 66', 'P002', 'Telefon ve Tablet')";
                using (SqliteCommand komut = new SqliteCommand(ekle, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}
