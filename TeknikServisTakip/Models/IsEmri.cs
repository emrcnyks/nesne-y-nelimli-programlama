using System;

namespace TeknikServisTakip.Models
{
    /// <summary>Müşteri, cihaz ve personeli bir araya getiren iş emri.</summary>
    public class IsEmri
    {
        private Musteri musteri;
        private Cihaz cihaz;
        private Personel personel;
        private string arizaAciklamasi;
        private decimal tahminiUcret;

        // Yeni iş emri: durum Bekliyor olarak başlar.
        public IsEmri(Musteri musteri, Cihaz cihaz, Personel personel, string arizaAciklamasi, decimal tahminiUcret)
        {
            if (musteri == null) throw new ArgumentException("Müşteri seçilmelidir.");
            if (cihaz == null) throw new ArgumentException("Cihaz bilgisi girilmelidir.");
            if (personel == null) throw new ArgumentException("Personel seçilmelidir.");

            this.musteri = musteri;
            this.cihaz = cihaz;
            this.personel = personel;
            ArizaAciklamasi = arizaAciklamasi;
            TahminiUcret = tahminiUcret;
            TeslimTarihi = DateTime.Now;
            Durum = IsEmriDurumu.Bekliyor;
            YapilanIslem = "";
        }

        // Veritabanından okunan kayıt için (constructor overloading + this(...) zinciri).
        public IsEmri(int id, Musteri musteri, Cihaz cihaz, Personel personel, string arizaAciklamasi,
                      decimal tahminiUcret, DateTime teslimTarihi, IsEmriDurumu durum, string yapilanIslem)
            : this(musteri, cihaz, personel, arizaAciklamasi, tahminiUcret)
        {
            Id = id;
            TeslimTarihi = teslimTarihi;
            Durum = durum;
            YapilanIslem = yapilanIslem ?? "";
        }

        public int Id { get; private set; }
        public Musteri Musteri { get { return musteri; } }
        public Cihaz Cihaz { get { return cihaz; } }
        public Personel Personel { get { return personel; } }
        public DateTime TeslimTarihi { get; private set; }

        // VERİ GİZLEME: durum dışarıdan doğrudan atanamaz, DurumDegistir kullanılır.
        public IsEmriDurumu Durum { get; private set; }
        public string YapilanIslem { get; private set; }

        public string ArizaAciklamasi
        {
            get { return arizaAciklamasi; }
            set
            {
                if (value == null || value.Trim().Length < 10)
                    throw new ArgumentException("Arıza açıklaması en az 10 karakter olmalıdır.");
                arizaAciklamasi = value.Trim();
            }
        }

        public decimal TahminiUcret
        {
            get { return tahminiUcret; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Tahmini ücret 0'dan küçük olamaz.");
                tahminiUcret = value;
            }
        }

        public void DurumDegistir(IsEmriDurumu yeniDurum, string yapilanIslem)
        {
            // Tamamlanan iş kilitlenir. Böylece "Tamamlandı -> İnceleniyor -> Bekliyor"
            // yoluyla kural dolanılamaz.
            if (Durum == IsEmriDurumu.Tamamlandi && yeniDurum != IsEmriDurumu.Tamamlandi)
                throw new InvalidOperationException("Tamamlanmış bir iş emri Bekliyor veya başka bir duruma geri alınamaz.");

            string islem = (yapilanIslem ?? "").Trim();
            if (yeniDurum == IsEmriDurumu.Tamamlandi && islem.Length == 0)
                throw new InvalidOperationException("İş emri tamamlanırken 'Yapılan İşlem' alanı boş bırakılamaz.");

            Durum = yeniDurum;
            YapilanIslem = islem;
        }
    }
}
