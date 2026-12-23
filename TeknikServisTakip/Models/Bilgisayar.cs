using System;

namespace TeknikServisTakip.Models
{
    public class Bilgisayar : Cihaz, IBakimYapilabilir
    {
        private string ram;
        private string islemci = "";

        public Bilgisayar() : base()
        {
        }

        public Bilgisayar(int id, string marka, string model, string seriNo, string ram, string islemci)
            : base(id, marka, model, seriNo)
        {
            Ram = ram;
            Islemci = islemci;
        }

        public string Ram
        {
            get { return ram; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Bilgisayar için RAM bilgisi zorunludur.");
                ram = value.Trim();
            }
        }

        public string Islemci
        {
            get { return islemci; }
            set { islemci = (value ?? "").Trim(); }
        }

        public override string BilgiGetir()
        {
            return "Bilgisayar: " + base.BilgiGetir() + ", RAM: " + Ram + ", İşlemci: " + Islemci;
        }

        public string BakimOnerisi()
        {
            return "Fan temizliği ve termal macun kontrolü yapılmalı.";
        }
    }
}
