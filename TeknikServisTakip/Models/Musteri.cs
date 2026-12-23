using System;

namespace TeknikServisTakip.Models
{
    // KALITIM: Musteri, Kisi sınıfından türetilmiştir.
    public class Musteri : Kisi
    {
        private string eposta = "";
        private string adres = "";

        public Musteri() : base()
        {
        }

        // base(...) ile temel sınıfın constructor'ı çağrılır.
        public Musteri(int id, string adSoyad, string telefon, string eposta, string adres)
            : base(id, adSoyad, telefon)
        {
            Eposta = eposta;
            Adres = adres;
        }

        // E-posta isteğe bağlıdır; yazılmışsa biçimi kontrol edilir.
        public string Eposta
        {
            get { return eposta; }
            set
            {
                string metin = (value ?? "").Trim();
                if (metin.Length > 0)
                {
                    int at = metin.IndexOf('@');
                    if (at < 1 || metin.LastIndexOf('.') < at + 2 || metin.EndsWith(".") || metin.Contains(" "))
                        throw new ArgumentException("E-posta adresi geçerli değil.");
                }
                eposta = metin;
            }
        }

        public string Adres
        {
            get { return adres; }
            set { adres = (value ?? "").Trim(); }
        }

        public override string BilgiGetir()
        {
            return "Müşteri: " + base.BilgiGetir();
        }
    }
}
