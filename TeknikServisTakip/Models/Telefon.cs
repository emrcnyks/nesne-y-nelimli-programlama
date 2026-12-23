using System;

namespace TeknikServisTakip.Models
{
    // Not: Buradaki "Telefon" bir cihaz sınıfıdır; Kisi.Telefon ise numara property'sidir.
    public class Telefon : Cihaz, IBakimYapilabilir
    {
        private string isletimSistemi;

        public Telefon() : base()
        {
        }

        public Telefon(int id, string marka, string model, string seriNo, string isletimSistemi)
            : base(id, marka, model, seriNo)
        {
            IsletimSistemi = isletimSistemi;
        }

        public string IsletimSistemi
        {
            get { return isletimSistemi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Telefon için işletim sistemi bilgisi zorunludur.");
                isletimSistemi = value.Trim();
            }
        }

        public override string BilgiGetir()
        {
            return "Telefon: " + base.BilgiGetir() + ", İşletim Sistemi: " + IsletimSistemi;
        }

        public string BakimOnerisi()
        {
            return "Batarya sağlığı ve yazılım güncellemesi kontrol edilmeli.";
        }
    }
}
