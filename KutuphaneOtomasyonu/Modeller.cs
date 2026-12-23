namespace KutuphaneOtomasyonu;

/// <summary>Veritabanına kaydedilebilen varlıkların ortak davranışı.</summary>
public abstract class Kayit
{
    protected static string Zorunlu(string deger, string alan) =>
        string.IsNullOrWhiteSpace(deger) ? throw new ArgumentException(alan + " boş olamaz.") : deger.Trim();

    public abstract void Ekle();
}

public class Kitap : Kayit
{
    public string Ad { get; }
    public string Yazar { get; }
    public int Adet { get; }

    public Kitap(string ad, string yazar, int adet)
    {
        Ad = Zorunlu(ad, "Kitap adı");
        Yazar = Zorunlu(yazar, "Yazar");
        Adet = adet > 0 ? adet : throw new ArgumentException("Adet en az 1 olmalı.");
    }

    public override void Ekle() => Veritabani.Calistir(
        "INSERT INTO Kitaplar (Ad, Yazar, Adet) VALUES (@ad, @yazar, @adet)",
        ("@ad", Ad), ("@yazar", Yazar), ("@adet", Adet));
}

public class Uye : Kayit
{
    public string AdSoyad { get; }
    public string Telefon { get; }

    public Uye(string adSoyad, string telefon)
    {
        AdSoyad = Zorunlu(adSoyad, "Ad soyad");
        Telefon = string.IsNullOrWhiteSpace(telefon) ? null : telefon.Trim();
    }

    public override void Ekle() => Veritabani.Calistir(
        "INSERT INTO Uyeler (AdSoyad, Telefon) VALUES (@ad, @tel)", ("@ad", AdSoyad), ("@tel", Telefon));
}
