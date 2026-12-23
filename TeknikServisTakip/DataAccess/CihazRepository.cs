using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public class CihazRepository
    {
        /// <summary>Veritabanı satırından doğru alt sınıfı (Bilgisayar/Telefon) oluşturur.</summary>
        public static Cihaz Olustur(int id, string tur, string marka, string model, string seriNo, string ekBilgi)
        {
            if (tur == CihazTuru.Telefon.ToString())
                return new Telefon(id, marka, model, seriNo, ekBilgi);

            string[] parcalar = ekBilgi.Split(new[] { '|' }, 2);
            return new Bilgisayar(id, marka, model, seriNo, parcalar[0], parcalar.Length > 1 ? parcalar[1] : "");
        }

        public List<Cihaz> MusteriyeGoreListele(int musteriId)
        {
            List<Cihaz> liste = new List<Cihaz>();
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = new SqliteCommand(
                "SELECT Id, CihazTuru, Marka, Model, SeriNo, EkBilgi FROM Cihazlar WHERE MusteriId=@m ORDER BY Marka", baglanti))
            {
                komut.Parameters.AddWithValue("@m", musteriId);
                using (SqliteDataReader oku = komut.ExecuteReader())
                {
                    while (oku.Read())
                    {
                        liste.Add(Olustur(oku.GetInt32(0), oku.GetString(1), oku.GetString(2),
                            oku.GetString(3), oku.GetString(4), oku.GetString(5)));
                    }
                }
            }
            return liste;
        }
    }
}
