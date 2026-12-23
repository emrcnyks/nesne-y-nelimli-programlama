using System.Data;
using Microsoft.Data.Sqlite;

namespace KutuphaneOtomasyonu;

/// <summary>SQLite bağlantısı ve parametreli sorgular.</summary>
public static class Veritabani
{
    public static string Dosya = Path.Combine(AppContext.BaseDirectory, "kutuphaneotomasyonu.db");

    public static SqliteConnection Baglan()
    {
        var baglanti = new SqliteConnection("Data Source=" + Dosya);
        baglanti.Open();
        Calistir(baglanti, "PRAGMA foreign_keys = ON");
        return baglanti;
    }

    /// <summary>Dosya yoksa tabloları ve örnek kayıtları oluşturur.</summary>
    public static void Hazirla()
    {
        if (File.Exists(Dosya)) return;
        using var akis = typeof(Veritabani).Assembly.GetManifestResourceStream("schema.sql");
        using var okuyucu = new StreamReader(akis);
        using var baglanti = Baglan();
        Calistir(baglanti, okuyucu.ReadToEnd());
    }

    private static SqliteCommand Komut(SqliteConnection baglanti, string sql, (string Ad, object Deger)[] p)
    {
        var komut = baglanti.CreateCommand();
        komut.CommandText = sql;
        foreach (var (ad, deger) in p) komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
        return komut;
    }

    public static int Calistir(SqliteConnection baglanti, string sql, params (string, object)[] p)
    {
        using var komut = Komut(baglanti, sql, p);
        return komut.ExecuteNonQuery();
    }

    public static int Calistir(string sql, params (string, object)[] p)
    {
        using var baglanti = Baglan();
        return Calistir(baglanti, sql, p);
    }

    public static DataTable Tablo(string sql, params (string, object)[] p)
    {
        using var baglanti = Baglan();
        using var komut = Komut(baglanti, sql, p);
        using var okuyucu = komut.ExecuteReader();
        var satirlar = new List<object[]>();
        while (okuyucu.Read())
        {
            var satir = new object[okuyucu.FieldCount];
            okuyucu.GetValues(satir);
            satirlar.Add(satir);
        }
        var tablo = new DataTable();
        for (int i = 0; i < okuyucu.FieldCount; i++)
        {
            bool sayi = satirlar.Count > 0 && satirlar.All(s => s[i] is long);
            tablo.Columns.Add(okuyucu.GetName(i), sayi ? typeof(long) : typeof(string));
        }
        foreach (var satir in satirlar) tablo.Rows.Add(satir);
        return tablo;
    }

    public static long Sayi(string sql, params (string, object)[] p) => Convert.ToInt64(Tablo(sql, p).Rows[0][0]);

    public static string Tarih(DateTime t) => t.ToString("yyyy-MM-dd");
}
