using System;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace TeknikServisTakip.Models
{
    /// <summary>Servise bırakılan cihazların temel sınıfı.</summary>
    public class Cihaz
    {
        private int id;
        private string marka;
        private string model;
        // VERİ GİZLEME: readonly alan yalnızca constructor içinde değer alır.
        private readonly string seriNo;

        public Cihaz()
        {
            Debug.WriteLine("Cihaz nesnesi oluşturuldu: " + GetType().Name);
        }

        public Cihaz(int id, string marka, string model, string seriNo) : this()
        {
            Id = id;
            Marka = marka;
            Model = model;
            this.seriNo = SeriNoDogrula(seriNo);
        }

        // Finalizer (destructor): YALNIZCA EĞİTİM AMAÇLIDIR.
        // Ne zaman çalışacağına Garbage Collector karar verir; çalışma zamanı garanti edilmez.
        // Veritabanı bağlantısı gibi kaynaklar burada değil, using/Dispose ile kapatılır.
        ~Cihaz()
        {
            Debug.WriteLine("Cihaz finalizer çalıştı.");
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

        public string Marka
        {
            get { return marka; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Marka boş olamaz.");
                marka = value.Trim();
            }
        }

        public string Model
        {
            get { return model; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model boş olamaz.");
                model = value.Trim();
            }
        }

        // set yok: seri numarası nesne oluştuktan sonra değiştirilemez.
        public string SeriNo
        {
            get { return seriNo; }
        }

        // DOĞRULAMA 3: seri no 5-30 karakter olmalıdır.
        private static string SeriNoDogrula(string deger)
        {
            string metin = (deger ?? "").Trim().ToUpperInvariant();
            if (!Regex.IsMatch(metin, "^[A-Z0-9-]{5,30}$"))
                throw new ArgumentException("Seri No 5-30 karakter olmalı; yalnızca İngilizce harf, rakam ve - içerebilir.");
            return metin;
        }

        // POLİMORFİZM: alt sınıflar bu metodu kendine göre yeniden yazar.
        public virtual string BilgiGetir()
        {
            return Marka + " " + Model + " (Seri No: " + SeriNo + ")";
        }

        public override string ToString()
        {
            return Marka + " " + Model + " - " + SeriNo;
        }
    }
}
