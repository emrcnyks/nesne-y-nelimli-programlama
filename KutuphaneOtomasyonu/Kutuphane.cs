using System.Data;

namespace KutuphaneOtomasyonu;

/// <summary>Listeleme, ödünç verme, iade ve raporlar.</summary>
public static class Kutuphane
{
    public const int OduncGunu = 15;
    private static string Bugun => Veritabani.Tarih(DateTime.Today);

    // Raftaki sayı saklanmaz, açık ödünçlerden hesaplanır.
    private const string RaftaSql =
        "k.Adet - (SELECT COUNT(*) FROM Oduncler o WHERE o.KitapId = k.KitapId AND o.IadeTarihi IS NULL)";

    public static DataTable Kitaplar(string arama = "") => Veritabani.Tablo(
        $@"SELECT k.KitapId AS Id, k.Ad, k.Yazar, k.Adet, {RaftaSql} AS Rafta FROM Kitaplar k
           WHERE k.Ad || ' ' || k.Yazar LIKE '%' || @a || '%' ORDER BY k.Ad", ("@a", arama.Trim()));

    public static DataTable Uyeler() => Veritabani.Tablo(
        "SELECT UyeId AS Id, AdSoyad AS [Ad Soyad], Telefon FROM Uyeler ORDER BY AdSoyad");

    public static DataTable Oduncler() => Veritabani.Tablo(
        @"SELECT o.OduncId AS Id, u.AdSoyad AS Üye, k.Ad AS Kitap, o.AlisTarihi AS Alış, o.SonTarih AS [Son tarih],
                 CASE WHEN o.SonTarih < @bugun THEN 'Gecikti' ELSE 'Ödünçte' END AS Durum
          FROM Oduncler o JOIN Kitaplar k USING (KitapId) JOIN Uyeler u USING (UyeId)
          WHERE o.IadeTarihi IS NULL ORDER BY o.SonTarih", ("@bugun", Bugun));

    public static DataTable EnCokOkunanlar() => Veritabani.Tablo(
        @"SELECT k.Ad AS Kitap, k.Yazar, COUNT(*) AS [Ödünç sayısı] FROM Oduncler o JOIN Kitaplar k USING (KitapId)
          GROUP BY k.KitapId ORDER BY COUNT(*) DESC, k.Ad LIMIT 10");

    public static DataTable AktifUyeler() => Veritabani.Tablo(
        @"SELECT u.AdSoyad AS Üye, COUNT(*) AS [Ödünç sayısı], SUM(o.IadeTarihi IS NULL) AS [Şu an elinde]
          FROM Oduncler o JOIN Uyeler u USING (UyeId) GROUP BY u.UyeId ORDER BY COUNT(*) DESC, u.AdSoyad");

    public static void OduncVer(long kitapId, long uyeId)
    {
        if (Veritabani.Sayi("SELECT COUNT(*) FROM Oduncler WHERE UyeId = @u AND IadeTarihi IS NULL AND SonTarih < @b",
                ("@u", uyeId), ("@b", Bugun)) > 0)
            throw new InvalidOperationException("Üyenin gecikmiş kitabı var, önce iade etmeli.");
        // Stok koşulu INSERT içinde olduğu için kontrol ve kayıt tek adımda yapılır.
        int eklenen = Veritabani.Calistir(
            $@"INSERT INTO Oduncler (KitapId, UyeId, AlisTarihi, SonTarih)
               SELECT k.KitapId, @u, @alis, @son FROM Kitaplar k WHERE k.KitapId = @k AND {RaftaSql} > 0",
            ("@k", kitapId), ("@u", uyeId), ("@alis", Bugun),
            ("@son", Veritabani.Tarih(DateTime.Today.AddDays(OduncGunu))));
        if (eklenen == 0) throw new InvalidOperationException("Bu kitap şu anda rafta yok.");
    }

    public static void IadeAl(long oduncId)
    {
        if (Veritabani.Calistir("UPDATE Oduncler SET IadeTarihi = @b WHERE OduncId = @id AND IadeTarihi IS NULL",
                ("@b", Bugun), ("@id", oduncId)) == 0)
            throw new InvalidOperationException("Bu kitap zaten iade edilmiş.");
    }

    public static void KitapSil(long id) => Sil("Kitaplar", "KitapId", id);
    public static void UyeSil(long id) => Sil("Uyeler", "UyeId", id);

    // tablo ve sutun yalnızca yukarıdaki sabit değerleri alır, kullanıcıdan gelmez.
    private static void Sil(string tablo, string sutun, long id)
    {
        if (Veritabani.Sayi($"SELECT COUNT(*) FROM Oduncler WHERE {sutun} = @id", ("@id", id)) > 0)
            throw new InvalidOperationException("Ödünç geçmişi olan kayıt silinemez.");
        Veritabani.Calistir($"DELETE FROM {tablo} WHERE {sutun} = @id", ("@id", id));
    }
}
