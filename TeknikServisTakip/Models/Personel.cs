using System;

namespace TeknikServisTakip.Models
{
    public class Personel : Kisi
    {
        private string personelNo;
        private string uzmanlik = "";

        public Personel() : base()
        {
        }

        public Personel(int id, string adSoyad, string telefon, string personelNo, string uzmanlik)
            : base(id, adSoyad, telefon)
        {
            PersonelNo = personelNo;
            Uzmanlik = uzmanlik;
        }

        public string PersonelNo
        {
            get { return personelNo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Personel No boş olamaz.");
                personelNo = value.Trim();
            }
        }

        public string Uzmanlik
        {
            get { return uzmanlik; }
            set { uzmanlik = (value ?? "").Trim(); }
        }

        public override string BilgiGetir()
        {
            return "Personel " + PersonelNo + ": " + base.BilgiGetir();
        }
    }
}
