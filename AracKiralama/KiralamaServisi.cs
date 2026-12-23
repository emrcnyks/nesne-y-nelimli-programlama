using System.Data;

namespace AracKiralama;

public static class KiralamaServisi
{
    public static DataTable Araclar(string arama, bool sadeceMusait) => Veritabani.Tablo(
        @"SELECT a.AracId, a.Tur AS Tür, a.Plaka, a.Marka, a.Model, a.UretimYili AS Yıl,
                 printf('%.2f', a.GunlukKurus / 100.0) AS [Günlük TL],
                 COALESCE(a.Yakit, a.YukTon || ' ton') AS Özellik,
                 CASE WHEN k.AracId IS NULL THEN 'Müsait' ELSE 'Kirada' END AS Durum
          FROM Araclar a LEFT JOIN Kiralamalar k ON k.AracId = a.AracId AND k.TeslimTarihi IS NULL
          WHERE (a.Plaka || ' ' || a.Marka || ' ' || a.Model) LIKE '%' || @arama || '%'
            AND (@musait = 0 OR k.AracId IS NULL)
          ORDER BY a.AracId", ("@arama", arama.Trim()), ("@musait", sadeceMusait ? 1 : 0));

    public static DataTable Kiralamalar() => Veritabani.Tablo(
        @"SELECT a.Plaka, k.Musteri AS Müşteri, k.Baslangic AS Başlangıç, k.Gun AS Gün,
                 printf('%.2f', k.UcretKurus / 100.0) AS [Ücret TL], COALESCE(k.TeslimTarihi, 'Devam ediyor') AS Teslim
          FROM Kiralamalar k JOIN Araclar a USING (AracId) ORDER BY k.KiralamaId DESC");

    public static decimal ToplamGelir() =>
        Veritabani.Sayi("SELECT COALESCE(SUM(UcretKurus), 0) FROM Kiralamalar") / 100m;

    public static void Ekle(Arac arac)
    {
        if (Veritabani.Sayi("SELECT COUNT(*) FROM Araclar WHERE Plaka = @p", ("@p", arac.Plaka)) > 0)
            throw new InvalidOperationException("Bu plaka zaten kayıtlı.");
        Veritabani.Calistir(
            @"INSERT INTO Araclar (Tur, Plaka, Marka, Model, UretimYili, GunlukKurus, Yakit, YukTon)
              VALUES (@tur, @plaka, @marka, @model, @yil, @kurus, @yakit, @ton)",
            ("@tur", arac.Tur), ("@plaka", arac.Plaka), ("@marka", arac.Marka), ("@model", arac.Model),
            ("@yil", arac.UretimYili), ("@kurus", (long)(arac.GunlukUcret * 100)),
            ("@yakit", (arac as Otomobil)?.Yakit), ("@ton", (arac as Kamyon)?.YukTon));
    }

    public static Arac Bul(long id)
    {
        DataRow s = Veritabani.Tablo("SELECT * FROM Araclar WHERE AracId = @id", ("@id", id)).Rows[0];
        string plaka = (string)s["Plaka"], marka = (string)s["Marka"], model = (string)s["Model"];
        int yil = Convert.ToInt32(s["UretimYili"]);
        decimal gunluk = Convert.ToInt64(s["GunlukKurus"]) / 100m;
        return (string)s["Tur"] == "Kamyon"
            ? new Kamyon(plaka, marka, model, yil, gunluk, Convert.ToInt32(s["YukTon"]))
            : new Otomobil(plaka, marka, model, yil, gunluk, s["Yakit"].ToString());
    }

    public static decimal Kirala(long aracId, string musteri, int gun)
    {
        if (string.IsNullOrWhiteSpace(musteri)) throw new ArgumentException("Müşteri adı boş olamaz.");
        if (Veritabani.Sayi("SELECT COUNT(*) FROM Kiralamalar WHERE AracId = @id AND TeslimTarihi IS NULL", ("@id", aracId)) > 0)
            throw new InvalidOperationException("Bu araç şu anda kirada.");
        decimal ucret = Bul(aracId).KiralamaUcreti(gun);
        Veritabani.Calistir(
            "INSERT INTO Kiralamalar (AracId, Musteri, Baslangic, Gun, UcretKurus) VALUES (@id, @m, @b, @g, @u)",
            ("@id", aracId), ("@m", musteri.Trim()), ("@b", Veritabani.Tarih(DateTime.Today)), ("@g", gun),
            ("@u", (long)(ucret * 100)));
        return ucret;
    }

    public static void TeslimAl(long aracId)
    {
        if (Veritabani.Calistir("UPDATE Kiralamalar SET TeslimTarihi = @t WHERE AracId = @id AND TeslimTarihi IS NULL",
                ("@t", Veritabani.Tarih(DateTime.Today)), ("@id", aracId)) == 0)
            throw new InvalidOperationException("Bu araç kirada değil.");
    }

    public static void Sil(long aracId)
    {
        if (Veritabani.Sayi("SELECT COUNT(*) FROM Kiralamalar WHERE AracId = @id", ("@id", aracId)) > 0)
            throw new InvalidOperationException("Kiralama geçmişi olan araç silinemez.");
        Veritabani.Calistir("DELETE FROM Araclar WHERE AracId = @id", ("@id", aracId));
    }
}
