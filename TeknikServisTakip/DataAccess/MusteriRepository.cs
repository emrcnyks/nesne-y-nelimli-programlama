using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public class MusteriRepository
    {
        public List<Musteri> Listele()
        {
            List<Musteri> liste = new List<Musteri>();
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = new SqliteCommand(
                "SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler ORDER BY AdSoyad", baglanti))
            using (SqliteDataReader oku = komut.ExecuteReader())
            {
                while (oku.Read())
                {
                    liste.Add(new Musteri(oku.GetInt32(0), oku.GetString(1), oku.GetString(2),
                        oku.IsDBNull(3) ? "" : oku.GetString(3),
                        oku.IsDBNull(4) ? "" : oku.GetString(4)));
                }
            }
            return liste;
        }

        /// <summary>Id 0 ise INSERT, değilse UPDATE yapar.</summary>
        public void Kaydet(Musteri musteri)
        {
            string sql = musteri.Id == 0
                ? "INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres) VALUES (@ad, @tel, @eposta, @adres)"
                : "UPDATE Musteriler SET AdSoyad=@ad, Telefon=@tel, Eposta=@eposta, Adres=@adres WHERE Id=@id";

            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            {
                komut.Parameters.AddWithValue("@ad", musteri.AdSoyad);
                komut.Parameters.AddWithValue("@tel", musteri.Telefon);
                komut.Parameters.AddWithValue("@eposta", musteri.Eposta);
                komut.Parameters.AddWithValue("@adres", musteri.Adres);
                if (musteri.Id != 0) komut.Parameters.AddWithValue("@id", musteri.Id);
                komut.ExecuteNonQuery();
            }
        }
    }
}
