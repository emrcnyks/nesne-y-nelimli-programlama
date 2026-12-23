CREATE TABLE Araclar (
    AracId INTEGER PRIMARY KEY,
    Tur TEXT NOT NULL CHECK (Tur IN ('Otomobil', 'Kamyon')),
    Plaka TEXT NOT NULL UNIQUE,
    Marka TEXT NOT NULL,
    Model TEXT NOT NULL,
    UretimYili INTEGER NOT NULL,
    GunlukKurus INTEGER NOT NULL CHECK (GunlukKurus > 0),
    Yakit TEXT,
    YukTon INTEGER
);
CREATE TABLE Kiralamalar (
    KiralamaId INTEGER PRIMARY KEY,
    AracId INTEGER NOT NULL REFERENCES Araclar (AracId),
    Musteri TEXT NOT NULL,
    Baslangic TEXT NOT NULL,
    Gun INTEGER NOT NULL CHECK (Gun > 0),
    UcretKurus INTEGER NOT NULL,
    TeslimTarihi TEXT
);
-- Bir aracın aynı anda en fazla bir açık kiralaması olabilir.
CREATE UNIQUE INDEX AcikKiralama ON Kiralamalar (AracId) WHERE TeslimTarihi IS NULL;
INSERT INTO Araclar (Tur, Plaka, Marka, Model, UretimYili, GunlukKurus, Yakit, YukTon) VALUES
    ('Otomobil', '34 ABC 101', 'Hyundai', 'i20', 2023, 140000, 'Benzin', NULL),
    ('Otomobil', '34 ABC 102', 'Peugeot', '308', 2024, 210000, 'Dizel', NULL),
    ('Kamyon', '34 ABC 103', 'Isuzu', 'NPR', 2021, 380000, NULL, 5);
