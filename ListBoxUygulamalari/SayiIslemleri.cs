namespace ListBoxUygulamalari;

public static class SayiIslemleri
{
    /// <summary>Alt ve üst sınır dahil rastgele sayılar üretir.</summary>
    public static List<int> Uret(int alt, int ust, int adet, Random rastgele)
    {
        if (alt > ust) throw new ArgumentException("Alt sınır üst sınırdan büyük olamaz.");
        return Enumerable.Range(0, adet).Select(_ => rastgele.Next(alt, ust + 1)).ToList();
    }

    public static List<int> Tekler(IEnumerable<int> sayilar) =>
        sayilar.Where(s => s % 2 != 0).OrderByDescending(s => s).ToList();

    public static List<int> Ciftler(IEnumerable<int> sayilar) =>
        sayilar.Where(s => s % 2 == 0).OrderBy(s => s).ToList();
}
