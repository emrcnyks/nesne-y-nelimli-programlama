namespace TeknikServisTakip.Models
{
    public enum CihazTuru
    {
        Bilgisayar,
        Telefon
    }

    public enum IsEmriDurumu
    {
        Bekliyor,
        Inceleniyor,
        ParcaBekliyor,
        Tamamlandi
    }

    public static class DurumMetni
    {
        /// <summary>Enum değerini ekranda gösterilecek Türkçe metne çevirir.</summary>
        public static string Getir(IsEmriDurumu durum)
        {
            switch (durum)
            {
                case IsEmriDurumu.Inceleniyor: return "İnceleniyor";
                case IsEmriDurumu.ParcaBekliyor: return "Parça Bekliyor";
                case IsEmriDurumu.Tamamlandi: return "Tamamlandı";
                default: return "Bekliyor";
            }
        }
    }
}
