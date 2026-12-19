CREATE TABLE IF NOT EXISTS Kategorie (
    id_kategorii INTEGER PRIMARY KEY AUTOINCREMENT,
    nazwa TEXT NOT NULL UNIQUE,
    opis TEXT NULL
);

CREATE TABLE IF NOT EXISTS Producenci (
    id_producenta INTEGER PRIMARY KEY AUTOINCREMENT,
    nazwa TEXT NOT NULL UNIQUE,
    kraj TEXT NOT NULL DEFAULT 'Polska',
    email_kontaktowy TEXT NULL,
    telefon TEXT NULL
);

CREATE TABLE IF NOT EXISTS Produkty (
    id_produktu INTEGER PRIMARY KEY AUTOINCREMENT,
    id_kategorii INTEGER NOT NULL,
    id_producenta INTEGER NOT NULL,
    nazwa TEXT NOT NULL,
    sku TEXT NOT NULL UNIQUE,
    cena_zakupu_netto REAL NOT NULL CHECK (cena_zakupu_netto > 0),
    cena_sprzedazy_netto REAL NOT NULL CHECK (cena_sprzedazy_netto > 0),
    stan_minimalny INTEGER NOT NULL DEFAULT 5 CHECK (stan_minimalny >= 0),
    waga_kg REAL NOT NULL CHECK (waga_kg > 0),
    aktywny INTEGER NOT NULL DEFAULT 1 CHECK (aktywny IN (0, 1)),
    CONSTRAINT FK_Produkty_Kategorie FOREIGN KEY (id_kategorii)
        REFERENCES Kategorie(id_kategorii),
    CONSTRAINT FK_Produkty_Producenci FOREIGN KEY (id_producenta)
        REFERENCES Producenci(id_producenta),
    CONSTRAINT CHK_Produkty_Ceny CHECK (cena_sprzedazy_netto >= cena_zakupu_netto)
);

CREATE TABLE IF NOT EXISTS Cechy_Techniczne (
    id_cechy INTEGER PRIMARY KEY AUTOINCREMENT,
    nazwa_cechy TEXT NOT NULL UNIQUE,
    jednostka TEXT NULL
);

CREATE TABLE IF NOT EXISTS Produkt_Cechy (
    id_produktu INTEGER NOT NULL,
    id_cechy INTEGER NOT NULL,
    wartosc TEXT NOT NULL,
    CONSTRAINT PK_Produkt_Cechy PRIMARY KEY (id_produktu, id_cechy),
    CONSTRAINT FK_ProduktCechy_Produkty FOREIGN KEY (id_produktu)
        REFERENCES Produkty(id_produktu) ON DELETE CASCADE,
    CONSTRAINT FK_ProduktCechy_Cechy FOREIGN KEY (id_cechy)
        REFERENCES Cechy_Techniczne(id_cechy)
);

CREATE TABLE IF NOT EXISTS Lokalizacje_Magazynowe (
    id_lokalizacji INTEGER PRIMARY KEY AUTOINCREMENT,
    sektor TEXT NOT NULL,
    regal TEXT NOT NULL,
    polka TEXT NOT NULL,
    opis_lokalizacji TEXT NULL,
    CONSTRAINT UQ_Lokalizacja UNIQUE (sektor, regal, polka)
);

CREATE TABLE IF NOT EXISTS Stany_Magazynowe (
    id_stanu INTEGER PRIMARY KEY AUTOINCREMENT,
    id_produktu INTEGER NOT NULL,
    id_lokalizacji INTEGER NOT NULL,
    ilosc INTEGER NOT NULL DEFAULT 0 CHECK (ilosc >= 0),
    data_ostatniej_zmiany TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT UQ_Produkt_Lokalizacja UNIQUE (id_produktu, id_lokalizacji),
    CONSTRAINT FK_Stany_Produkty FOREIGN KEY (id_produktu)
        REFERENCES Produkty(id_produktu),
    CONSTRAINT FK_Stany_Lokalizacje FOREIGN KEY (id_lokalizacji)
        REFERENCES Lokalizacje_Magazynowe(id_lokalizacji)
);

CREATE TABLE IF NOT EXISTS Klienci (
    id_klienta INTEGER PRIMARY KEY AUTOINCREMENT,
    nazwa_lub_imie TEXT NOT NULL,
    nip TEXT NULL,
    email TEXT NOT NULL UNIQUE,
    telefon TEXT NULL,
    typ_klienta TEXT NOT NULL CHECK (typ_klienta IN ('DETAL', 'INSTALATOR', 'FIRMA'))
);

CREATE UNIQUE INDEX IF NOT EXISTS UQ_Klienci_NIP_NotNull
ON Klienci(nip)
WHERE nip IS NOT NULL;

CREATE TABLE IF NOT EXISTS Adresy (
    id_adresu INTEGER PRIMARY KEY AUTOINCREMENT,
    id_klienta INTEGER NOT NULL,
    ulica TEXT NOT NULL,
    kod_pocztowy TEXT NOT NULL,
    miasto TEXT NOT NULL,
    kraj TEXT NOT NULL DEFAULT 'Polska',
    CONSTRAINT FK_Adresy_Klienci FOREIGN KEY (id_klienta)
        REFERENCES Klienci(id_klienta) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Zamowienia (
    id_zamowienia INTEGER PRIMARY KEY AUTOINCREMENT,
    id_klienta INTEGER NOT NULL,
    id_adresu_dostawy INTEGER NOT NULL,
    data_zlozenia TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    status_zamowienia TEXT NOT NULL DEFAULT 'NOWE'
        CHECK (status_zamowienia IN ('NOWE', 'W_KOMPLETACJI', 'WYSLANE', 'ZREALIZOWANE', 'ANULOWANE')),
    koszt_wysylki REAL NOT NULL DEFAULT 0 CHECK (koszt_wysylki >= 0),
    CONSTRAINT FK_Zamowienia_Klienci FOREIGN KEY (id_klienta)
        REFERENCES Klienci(id_klienta),
    CONSTRAINT FK_Zamowienia_Adresy FOREIGN KEY (id_adresu_dostawy)
        REFERENCES Adresy(id_adresu)
);

CREATE TABLE IF NOT EXISTS Pozycje_Zamowienia (
    id_pozycji INTEGER PRIMARY KEY AUTOINCREMENT,
    id_zamowienia INTEGER NOT NULL,
    id_produktu INTEGER NOT NULL,
    ilosc INTEGER NOT NULL CHECK (ilosc > 0),
    cena_jednostkowa_netto REAL NOT NULL CHECK (cena_jednostkowa_netto > 0),
    CONSTRAINT UQ_Zamowienie_Produkt UNIQUE (id_zamowienia, id_produktu),
    CONSTRAINT FK_PozycjeZam_Zamowienia FOREIGN KEY (id_zamowienia)
        REFERENCES Zamowienia(id_zamowienia) ON DELETE CASCADE,
    CONSTRAINT FK_PozycjeZam_Produkty FOREIGN KEY (id_produktu)
        REFERENCES Produkty(id_produktu)
);

CREATE TABLE IF NOT EXISTS Dostawy_PZ (
    id_dostawy INTEGER PRIMARY KEY AUTOINCREMENT,
    id_producenta INTEGER NOT NULL,
    numer_pz TEXT NOT NULL UNIQUE,
    data_przyjecia TEXT NOT NULL,
    uwagi TEXT NULL,
    CONSTRAINT FK_Dostawy_Producenci FOREIGN KEY (id_producenta)
        REFERENCES Producenci(id_producenta)
);

CREATE TABLE IF NOT EXISTS Pozycje_Dostawy (
    id_pozycji_dostawy INTEGER PRIMARY KEY AUTOINCREMENT,
    id_dostawy INTEGER NOT NULL,
    id_produktu INTEGER NOT NULL,
    id_lokalizacji INTEGER NOT NULL,
    ilosc_przyjeta INTEGER NOT NULL CHECK (ilosc_przyjeta > 0),
    cena_zakupu_netto REAL NOT NULL CHECK (cena_zakupu_netto > 0),
    CONSTRAINT FK_PozycjeDost_Dostawy FOREIGN KEY (id_dostawy)
        REFERENCES Dostawy_PZ(id_dostawy) ON DELETE CASCADE,
    CONSTRAINT FK_PozycjeDost_Produkty FOREIGN KEY (id_produktu)
        REFERENCES Produkty(id_produktu),
    CONSTRAINT FK_PozycjeDost_Lokalizacje FOREIGN KEY (id_lokalizacji)
        REFERENCES Lokalizacje_Magazynowe(id_lokalizacji)
);