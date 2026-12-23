namespace AracKiralama;

/// <summary>Bütün araçların ortak alanları ve temel ücret hesabı.</summary>
public abstract class Arac
{
    public string Plaka { get; }
    public string Marka { get; }
    public string Model { get; }
    public int UretimYili { get; }
    public decimal GunlukUcret { get; }
    public abstract string Tur { get; }

    protected Arac(string plaka, string marka, string model, int uretimYili, decimal gunlukUcret)
    {
        if (string.IsNullOrWhiteSpace(plaka) || string.IsNullOrWhiteSpace(marka) || string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Plaka, marka ve model boş olamaz.");
        if (gunlukUcret <= 0) throw new ArgumentException("Günlük ücret sıfırdan büyük olmalı.");
        Plaka = plaka.Trim().ToUpperInvariant();
        Marka = marka.Trim();
        Model = model.Trim();
        UretimYili = uretimYili;
        GunlukUcret = gunlukUcret;
    }

    /// <summary>7 gün ve üzeri kiralamalarda %10 indirim uygulanır.</summary>
    public virtual decimal KiralamaUcreti(int gun)
    {
        if (gun < 1) throw new ArgumentException("Gün sayısı en az 1 olmalı.");
        decimal toplam = GunlukUcret * gun;
        return Math.Round(gun >= 7 ? toplam * 0.90m : toplam, 2);
    }

    public virtual string BilgiGetir() => $"{Plaka} {Marka} {Model} ({UretimYili})";
}

public class Otomobil : Arac
{
    public string Yakit { get; }
    public override string Tur => "Otomobil";

    public Otomobil(string plaka, string marka, string model, int yil, decimal gunluk, string yakit)
        : base(plaka, marka, model, yil, gunluk) => Yakit = yakit;

    public override string BilgiGetir() => base.BilgiGetir() + ", " + Yakit;
}

public class Kamyon : Arac
{
    private const decimal SigortaOrani = 1.15m;
    public int YukTon { get; }
    public override string Tur => "Kamyon";

    public Kamyon(string plaka, string marka, string model, int yil, decimal gunluk, int yukTon)
        : base(plaka, marka, model, yil, gunluk)
    {
        if (yukTon < 1) throw new ArgumentException("Yük kapasitesi en az 1 ton olmalı.");
        YukTon = yukTon;
    }

    /// <summary>Ağır vasıta sigortası için %15 eklenir.</summary>
    public override decimal KiralamaUcreti(int gun) => Math.Round(base.KiralamaUcreti(gun) * SigortaOrani, 2);

    public override string BilgiGetir() => base.BilgiGetir() + $", {YukTon} ton";
}
