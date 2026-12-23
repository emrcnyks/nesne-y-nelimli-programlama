namespace HesapMakinesi;

/// <summary>Hesaplama mantığı. Arayüzden bağımsızdır.</summary>
public class HesapMotoru
{
    private decimal birikmis;
    private char? bekleyenIslem;

    /// <summary>Bekleyen işlemi yapar, sonucu döndürür ve yeni işlemi bekletir.</summary>
    public decimal IslemSec(char islem, decimal sayi)
    {
        birikmis = Hesapla(sayi);
        bekleyenIslem = islem;
        return birikmis;
    }

    /// <summary>Sayı girilmeden başka işlem seçilirse yalnızca işlemi değiştirir.</summary>
    public void IslemDegistir(char islem) => bekleyenIslem = islem;

    public decimal Esittir(decimal sayi)
    {
        decimal sonuc = Hesapla(sayi);
        Temizle();
        return sonuc;
    }

    public void Temizle()
    {
        birikmis = 0;
        bekleyenIslem = null;
    }

    private decimal Hesapla(decimal sayi) => bekleyenIslem switch
    {
        null => sayi,
        '+' => birikmis + sayi,
        '-' => birikmis - sayi,
        '×' => birikmis * sayi,
        '÷' => birikmis / sayi,
        _ => throw new InvalidOperationException("Bilinmeyen işlem")
    };
}
