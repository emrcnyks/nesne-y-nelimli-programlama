using System;
using System.Diagnostics;
using System.Linq;

namespace TeknikServisTakip.Models
{
    /// <summary>Müşteri ve personelin ortak temel sınıfı.</summary>
    public class Kisi
    {
        // KAPSÜLLEME: alanlar private, dışarıdan yalnızca property ile erişilir.
        private int id;
        private string adSoyad;
        private string telefon;

        // Parametresiz constructor
        public Kisi()
        {
            Debug.WriteLine("Kisi nesnesi oluşturuldu: " + GetType().Name);
        }

        // Parametreli constructor. this() ile parametresiz constructor'ı çağırır (constructor chaining).
        public Kisi(int id, string adSoyad, string telefon) : this()
        {
            Id = id;
            AdSoyad = adSoyad;
            Telefon = telefon;
        }

        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Id negatif olamaz.");
                id = value;
            }
        }

        // DOĞRULAMA 1: ad boş olamaz.
        public string AdSoyad
        {
            get { return adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new ArgumentException("Ad Soyad boş olamaz ve en az 3 karakter olmalıdır.");
                adSoyad = value.Trim();
            }
        }

        // DOĞRULAMA 2: boş veya anlamsız telefon numarası kabul edilmez.
        public string Telefon
        {
            get { return telefon; }
            set
            {
                string metin = (value ?? "").Trim();
                string rakamlar = new string(metin.Where(char.IsDigit).ToArray());

                bool gecersizKarakter = metin.Any(c => !char.IsDigit(c) && " +-()".IndexOf(c) < 0);
                bool gecersizUzunluk = rakamlar.Length < 10 || rakamlar.Length > 12;
                bool hepsiAyni = rakamlar.Distinct().Count() <= 1;

                if (gecersizKarakter || gecersizUzunluk || hepsiAyni)
                    throw new ArgumentException("Geçerli bir telefon numarası giriniz (10-12 rakam).");
                telefon = metin;
            }
        }

        // Alt sınıflar bu metodu override edebilir.
        public virtual string BilgiGetir()
        {
            return AdSoyad + " - " + Telefon;
        }

        // ComboBox içinde nesnenin adının görünmesi için.
        public override string ToString()
        {
            return AdSoyad;
        }
    }
}
