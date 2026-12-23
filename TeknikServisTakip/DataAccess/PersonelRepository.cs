using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public class PersonelRepository
    {
        public List<Personel> Listele()
        {
            List<Personel> liste = new List<Personel>();
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = new SqliteCommand(
                "SELECT Id, AdSoyad, Telefon, PersonelNo, Uzmanlik FROM Personeller ORDER BY AdSoyad", baglanti))
            using (SqliteDataReader oku = komut.ExecuteReader())
            {
                while (oku.Read())
                {
                    liste.Add(new Personel(oku.GetInt32(0), oku.GetString(1), oku.GetString(2),
                        oku.GetString(3), oku.IsDBNull(4) ? "" : oku.GetString(4)));
                }
            }
            return liste;
        }

        public void Kaydet(Personel personel)
        {
            string sql = personel.Id == 0
                ? "INSERT INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik) VALUES (@ad, @tel, @no, @uzmanlik)"
                : "UPDATE Personeller SET AdSoyad=@ad, Telefon=@tel, PersonelNo=@no, Uzmanlik=@uzmanlik WHERE Id=@id";

            using (SqliteConnection baglanti = Veritabani.Baglan())
            {
                using (SqliteCommand kontrol = new SqliteCommand(
                    "SELECT COUNT(*) FROM Personeller WHERE PersonelNo=@no AND Id<>@id", baglanti))
                {
                    kontrol.Parameters.AddWithValue("@no", personel.PersonelNo);
                    kontrol.Parameters.AddWithValue("@id", personel.Id);
                    if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("Bu Personel No başka bir personele ait.");
                }

                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", personel.AdSoyad);
                    komut.Parameters.AddWithValue("@tel", personel.Telefon);
                    komut.Parameters.AddWithValue("@no", personel.PersonelNo);
                    komut.Parameters.AddWithValue("@uzmanlik", personel.Uzmanlik);
                    if (personel.Id != 0) komut.Parameters.AddWithValue("@id", personel.Id);
                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}
