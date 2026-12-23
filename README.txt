AKILLI TEKNİK SERVİS VE İŞ EMRİ TAKİP SİSTEMİ

NASIL ÇALIŞTIRILIR
1. Gerekenler: Windows, Visual Studio 2022 veya üstü (".NET masaüstü geliştirme" iş yükü), .NET 8 SDK.
2. TeknikServisTakip.sln dosyasını açın.
3. İlk derlemede Microsoft.Data.Sqlite paketi NuGet'ten indirilir (internet gerekir).
4. F5 ile çalıştırın.
Not: .NET 8 destek süresi dolduğu için Visual Studio uyarı verebilir. .NET 8 kurulu değilse
.csproj içinde net8.0-windows yerine net10.0-windows yazın (Visual Studio 2026 gerekir).
Paketle ilgili sarı güvenlik uyarısı çıkarsa derlemeyi engellemez.

KULLANIM SIRASI
Müşteri Yönetimi -> (isterseniz Personel Yönetimi) -> Cihaz / İş Emri Oluştur -> İş Emri Takip
İlk açılışta iki örnek personel eklenir.
Aynı cihaz tekrar servise gelirse "Kayıtlı cihaz" listesinden seçilir.

VERİTABANI
SQLite. Dosya: bin\Debug\net8.0-windows\teknikservis.db (ilk açılışta oluşur).
SQL scripti: TeknikServisTakip\Database\schema.sql
İlişkiler: Musteriler 1-N Cihazlar 1-N IsEmirleri N-1 Personeller

SINIFLAR
Kisi            : temel sınıf (Id, AdSoyad, Telefon)
  Musteri       : Eposta, Adres
  Personel      : PersonelNo, Uzmanlik
Cihaz           : temel sınıf (Id, Marka, Model, SeriNo)
  Bilgisayar    : Ram, Islemci     (IBakimYapilabilir)
  Telefon       : IsletimSistemi   (IBakimYapilabilir)
IsEmri          : Musteri + Cihaz + Personel + Durum + Ucret
Enum            : CihazTuru, IsEmriDurumu

KATMANLAR
Models      : sınıflar ve iş kuralları
DataAccess  : Veritabani ve Repository sınıfları (parametreli SQL)
Forms       : FrmAna, FrmMusteri, FrmPersonel, FrmIsEmri, FrmTakip

İŞ KURALI YORUMU
Tamamlanan iş emri yalnızca Bekliyor'a değil, hiçbir duruma geri alınamaz. Aksi halde
Tamamlandı -> İnceleniyor -> Bekliyor yoluyla kural aşılabilirdi.
