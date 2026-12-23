CREATE TABLE Kitaplar (
    KitapId INTEGER PRIMARY KEY,
    Ad TEXT NOT NULL,
    Yazar TEXT NOT NULL,
    Adet INTEGER NOT NULL CHECK (Adet > 0)
);
CREATE TABLE Uyeler (
    UyeId INTEGER PRIMARY KEY,
    AdSoyad TEXT NOT NULL,
    Telefon TEXT
);
CREATE TABLE Oduncler (
    OduncId INTEGER PRIMARY KEY,
    KitapId INTEGER NOT NULL REFERENCES Kitaplar (KitapId),
    UyeId INTEGER NOT NULL REFERENCES Uyeler (UyeId),
    AlisTarihi TEXT NOT NULL,
    SonTarih TEXT NOT NULL,
    IadeTarihi TEXT
);
INSERT INTO Kitaplar (Ad, Yazar, Adet) VALUES
    ('Çalıkuşu', 'Reşat Nuri Güntekin', 2),
    ('İnce Memed', 'Yaşar Kemal', 1),
    ('Saatleri Ayarlama Enstitüsü', 'Ahmet Hamdi Tanpınar', 3);
INSERT INTO Uyeler (AdSoyad, Telefon) VALUES ('Örnek Üye 1', NULL), ('Örnek Üye 2', NULL);
