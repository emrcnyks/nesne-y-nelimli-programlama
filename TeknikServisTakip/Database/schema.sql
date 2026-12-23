CREATE TABLE IF NOT EXISTS Musteriler (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad   TEXT NOT NULL,
    Telefon   TEXT NOT NULL,
    Eposta    TEXT,
    Adres     TEXT
);

CREATE TABLE IF NOT EXISTS Personeller (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad    TEXT NOT NULL,
    Telefon    TEXT NOT NULL,
    PersonelNo TEXT NOT NULL UNIQUE COLLATE NOCASE,
    Uzmanlik   TEXT
);

CREATE TABLE IF NOT EXISTS Cihazlar (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    MusteriId  INTEGER NOT NULL,
    CihazTuru  TEXT NOT NULL CHECK (CihazTuru IN ('Bilgisayar','Telefon')),
    Marka      TEXT NOT NULL,
    Model      TEXT NOT NULL,
    SeriNo     TEXT NOT NULL UNIQUE COLLATE NOCASE,
    EkBilgi    TEXT NOT NULL,              -- Bilgisayar: RAM|İşlemci, Telefon: İşletim sistemi
    FOREIGN KEY (MusteriId) REFERENCES Musteriler(Id)
);

CREATE TABLE IF NOT EXISTS IsEmirleri (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    CihazId         INTEGER NOT NULL,
    PersonelId      INTEGER NOT NULL,
    ArizaAciklamasi TEXT NOT NULL CHECK (length(ArizaAciklamasi) >= 10),
    Durum           TEXT NOT NULL CHECK (Durum IN ('Bekliyor','Inceleniyor','ParcaBekliyor','Tamamlandi')),
    TeslimTarihi    TEXT NOT NULL,
    TahminiUcret    REAL NOT NULL CHECK (TahminiUcret >= 0),
    YapilanIslem    TEXT,
    FOREIGN KEY (CihazId) REFERENCES Cihazlar(Id),
    FOREIGN KEY (PersonelId) REFERENCES Personeller(Id)
);
