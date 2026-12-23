using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public class IsEmriRepository
    {
        /// <summary>
        /// İş emrini kaydeder. Cihaz yeniyse (Id = 0) önce cihaz eklenir.
        /// İkisi tek transaction içindedir: biri başarısız olursa hiçbiri kaydedilmez.
        /// </summary>
        public void Ekle(IsEmri emir)
        {
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteTransaction islem = baglanti.BeginTransaction())
            {
                int cihazId = emir.Cihaz.Id;
                if (cihazId == 0)
                    cihazId = CihazEkle(baglanti, islem, emir);

                using (SqliteCommand komut = new SqliteCommand(
                    "INSERT INTO IsEmirleri (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem) " +
                    "VALUES (@cihaz, @personel, @ariza, @durum, @tarih, @ucret, @islem)", baglanti, islem))
                {
                    komut.Parameters.AddWithValue("@cihaz", cihazId);
                    komut.Parameters.AddWithValue("@personel", emir.Personel.Id);
                    komut.Parameters.AddWithValue("@ariza", emir.ArizaAciklamasi);
                    komut.Parameters.AddWithValue("@durum", emir.Durum.ToString());
                    komut.Parameters.AddWithValue("@tarih", emir.TeslimTarihi.ToString("s", CultureInfo.InvariantCulture));
                    komut.Parameters.AddWithValue("@ucret", (double)emir.TahminiUcret);
                    komut.Parameters.AddWithValue("@islem", emir.YapilanIslem);
                    komut.ExecuteNonQuery();
                }
                islem.Commit();
            }
        }

        private int CihazEkle(SqliteConnection baglanti, SqliteTransaction islem, IsEmri emir)
        {
            Cihaz cihaz = emir.Cihaz;

            // İŞ KURALI: aynı seri numarası ikinci kez kaydedilemez.
            using (SqliteCommand kontrol = new SqliteCommand(
                "SELECT COUNT(*) FROM Cihazlar WHERE SeriNo=@seri", baglanti, islem))
            {
                kontrol.Parameters.AddWithValue("@seri", cihaz.SeriNo);
                if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        "Bu seri numarasıyla kayıtlı bir cihaz zaten var. Aynı cihaz tekrar geldiyse 'Kayıtlı cihaz' listesinden seçin.");
            }

            string tur;
            string ekBilgi;
            Telefon telefon = cihaz as Telefon;
            if (telefon != null)
            {
                tur = CihazTuru.Telefon.ToString();
                ekBilgi = telefon.IsletimSistemi;
            }
            else
            {
                Bilgisayar pc = (Bilgisayar)cihaz;
                tur = CihazTuru.Bilgisayar.ToString();
                ekBilgi = pc.Ram + "|" + pc.Islemci;
            }

            using (SqliteCommand komut = new SqliteCommand(
                "INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi) " +
                "VALUES (@musteri, @tur, @marka, @model, @seri, @ek); SELECT last_insert_rowid();", baglanti, islem))
            {
                komut.Parameters.AddWithValue("@musteri", emir.Musteri.Id);
                komut.Parameters.AddWithValue("@tur", tur);
                komut.Parameters.AddWithValue("@marka", cihaz.Marka);
                komut.Parameters.AddWithValue("@model", cihaz.Model);
                komut.Parameters.AddWithValue("@seri", cihaz.SeriNo);
                komut.Parameters.AddWithValue("@ek", ekBilgi);
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public List<IsEmri> Listele()
        {
            const string sql =
                "SELECT e.Id, e.ArizaAciklamasi, e.TahminiUcret, e.TeslimTarihi, e.Durum, e.YapilanIslem, " +
                "       m.Id, m.AdSoyad, m.Telefon, m.Eposta, m.Adres, " +
                "       c.Id, c.CihazTuru, c.Marka, c.Model, c.SeriNo, c.EkBilgi, " +
                "       p.Id, p.AdSoyad, p.Telefon, p.PersonelNo, p.Uzmanlik " +
                "FROM IsEmirleri e " +
                "JOIN Cihazlar c ON c.Id = e.CihazId " +
                "JOIN Musteriler m ON m.Id = c.MusteriId " +
                "JOIN Personeller p ON p.Id = e.PersonelId " +
                "ORDER BY e.Id DESC";

            List<IsEmri> liste = new List<IsEmri>();
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
            using (SqliteDataReader oku = komut.ExecuteReader())
            {
                while (oku.Read())
                {
                    Musteri musteri = new Musteri(oku.GetInt32(6), oku.GetString(7), oku.GetString(8),
                        oku.IsDBNull(9) ? "" : oku.GetString(9), oku.IsDBNull(10) ? "" : oku.GetString(10));
                    Cihaz cihaz = CihazRepository.Olustur(oku.GetInt32(11), oku.GetString(12), oku.GetString(13),
                        oku.GetString(14), oku.GetString(15), oku.GetString(16));
                    Personel personel = new Personel(oku.GetInt32(17), oku.GetString(18), oku.GetString(19),
                        oku.GetString(20), oku.IsDBNull(21) ? "" : oku.GetString(21));

                    liste.Add(new IsEmri(oku.GetInt32(0), musteri, cihaz, personel, oku.GetString(1),
                        Convert.ToDecimal(oku.GetDouble(2)),
                        DateTime.Parse(oku.GetString(3), CultureInfo.InvariantCulture),
                        (IsEmriDurumu)Enum.Parse(typeof(IsEmriDurumu), oku.GetString(4)),
                        oku.IsDBNull(5) ? "" : oku.GetString(5)));
                }
            }
            return liste;
        }

        public void DurumGuncelle(IsEmri emir)
        {
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = new SqliteCommand(
                "UPDATE IsEmirleri SET Durum=@durum, YapilanIslem=@islem WHERE Id=@id", baglanti))
            {
                komut.Parameters.AddWithValue("@durum", emir.Durum.ToString());
                komut.Parameters.AddWithValue("@islem", emir.YapilanIslem);
                komut.Parameters.AddWithValue("@id", emir.Id);
                komut.ExecuteNonQuery();
            }
        }
    }
}
