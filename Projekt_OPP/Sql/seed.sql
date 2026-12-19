INSERT INTO Kategorie (nazwa, opis) VALUES
('Kratki i wentylacja', 'Kratki wentylacyjne, anemostaty oraz akcesoria nawiewno-wywiewne'),
('Rury i przewody Spiro', 'Przewody wentylacyjne spiro, rury stalowe i kwasoodporne'),
('Ksztaltki kominowe', 'Kolana, trojniki, redukcje i elementy systemow kominowych'),
('Nasady kominowe', 'Nasady kominowe, strazaki, podstawy i zakonczenia kominow'),
('Drzwiczki rewizyjne', 'Drzwiczki wyczystkowe i rewizyjne do szachtow oraz kominow'),
('Akcesoria montazowe', 'Obejmy, zlaczki, uszczelki i mocowania');

INSERT INTO Producenci (nazwa, kraj, email_kontaktowy, telefon) VALUES
('Stalflex', 'Polska', 'biuro@stalflex.pl', '+48 600 101 201'),
('Darco', 'Polska', 'kontakt@darco.com.pl', '+48 600 101 202'),
('Alnor Systemy Wentylacji', 'Polska', 'sprzedaz@alnor.com.pl', '+48 600 101 203'),
('Kratki.pl', 'Polska', 'zamowienia@kratki.pl', '+48 600 101 204'),
('MK Systemy Kominowe', 'Polska', 'bok@mk-komin.pl', '+48 600 101 205'),
('Fenix Metale', 'Polska', 'handlowy@fenixmetale.pl', '+48 600 101 206');

INSERT INTO Cechy_Techniczne (nazwa_cechy, jednostka) VALUES
('Srednica fi', 'mm'),
('Kat', 'stopnie'),
('Dlugosc', 'm'),
('Material', NULL),
('Wymiary', 'cm'),
('Zamykana', NULL);

INSERT INTO Produkty (id_kategorii, id_producenta, nazwa, sku, cena_zakupu_netto, cena_sprzedazy_netto, stan_minimalny, waga_kg, aktywny) VALUES
(1, 4, 'Kratka FI100 z Kolnierzem 20mm Zamykana Rura 100', 'KRT-FI100-ZAM-20', 24.50, 42.00, 10, 0.350, 1),
(2, 1, 'Rura Spiro Stal kwasoodporna 120 mm 1,5 m Stalflex Do Piecyka Gazowego', 'SPI-KW120-150-SFX', 68.00, 112.00, 8, 2.400, 1),
(3, 1, 'Kolano Kwasowe kwasoodporne 90 stopni fi 125 Komin', 'KOL-KW90-FI125-KOM', 49.00, 84.00, 10, 1.150, 1),
(4, 5, 'Podstawa pod Strazaka Nasade Kominowa fi 160 Kwas Nasada Komin Plyta', 'POD-STR-FI160-KW', 75.00, 129.00, 6, 1.950, 1),
(5, 1, 'Drzwiczki Kominowe Rewizyjne Kwasoodporne Komin Wyczystka Rewizja 14x21', 'DRZ-REW-KW-14X21', 54.00, 92.00, 8, 1.300, 1),
(1, 3, 'Kratka wentylacyjna okragla fi 125 stal ocynkowana z siatka', 'KRT-FI125-OC-SIA', 16.00, 29.00, 15, 0.280, 1),
(2, 3, 'Rura spiro ocynkowana fi 160 dlugosc 1,0 m', 'SPI-OC160-100-ALN', 28.00, 49.00, 12, 1.650, 1),
(3, 1, 'Kolano kwasoodporne 45 stopni fi 150', 'KOL-KW45-FI150-KOM', 52.00, 89.00, 8, 1.250, 1),
(4, 2, 'Nasada kominowa obrotowa strazak fi 150 kwasoodporna', 'NAS-STR-FI150-KW', 115.00, 189.00, 5, 2.800, 1),
(5, 6, 'Drzwiczki rewizyjne stalowe malowane proszkowo 20x30 cm', 'DRZ-REW-ST-20X30', 36.00, 64.00, 10, 1.100, 1),
(6, 3, 'Obejma stalowa z gumowa uszczelka fi 120', 'OBE-GUM-FI120-ALN', 9.50, 18.00, 20, 0.190, 1),
(6, 1, 'Zlaczka nyplowa kwasoodporna fi 125', 'ZLA-NYP-FI125-KW', 19.00, 34.00, 12, 0.420, 1);

INSERT INTO Produkt_Cechy (id_produktu, id_cechy, wartosc) VALUES
(1, 1, '100'),
(1, 4, 'Stal / Tworzywo'),
(1, 6, 'Tak'),
(2, 1, '120'),
(2, 3, '1.5'),
(2, 4, 'Stal kwasoodporna 1.4404'),
(3, 1, '125'),
(3, 2, '90'),
(3, 4, 'Stal kwasoodporna'),
(4, 1, '160'),
(4, 4, 'Stal kwasoodporna'),
(4, 5, '25x25'),
(5, 4, 'Stal kwasoodporna'),
(5, 5, '14x21'),
(6, 1, '125'),
(7, 1, '160'),
(8, 1, '150'),
(9, 1, '150');

INSERT INTO Lokalizacje_Magazynowe (sektor, regal, polka, opis_lokalizacji) VALUES
('A', 'R01', 'P01', 'Sektor wentylacji - kratki i nawiewniki'),
('A', 'R01', 'P02', 'Sektor wentylacji - kratki i akcesoria'),
('B', 'R02', 'P01', 'Dluzsze rury spiro i przewody kominowe'),
('B', 'R02', 'P02', 'Rury kwasoodporne i przewody spalinowe'),
('C', 'R03', 'P01', 'Ksztaltki kominowe - kolana i trojniki'),
('C', 'R03', 'P02', 'Ksztaltki kominowe - redukcje i zlaczki'),
('D', 'R04', 'P01', 'Nasady kominowe i podstawy montazowe'),
('D', 'R04', 'P02', 'Drzwiczki rewizyjne i wyczystki'),
('E', 'R05', 'P01', 'Drobne akcesoria i obejmy'),
('E', 'R05', 'P02', 'Strefa kompletacji i wydan');

INSERT INTO Stany_Magazynowe (id_produktu, id_lokalizacji, ilosc) VALUES
(1, 1, 34),
(1, 2, 12),
(2, 3, 22),
(2, 4, 9),
(3, 5, 28),
(4, 7, 14),
(5, 8, 19),
(6, 1, 45),
(7, 3, 30),
(8, 5, 16),
(9, 7, 11),
(10, 8, 24),
(11, 9, 85),
(12, 6, 40),
(3, 6, 7);

INSERT INTO Klienci (nazwa_lub_imie, nip, email, telefon, typ_klienta) VALUES
('Jan Kowalski', NULL, 'jan.kowalski@example.pl', '+48 501 111 001', 'DETAL'),
('Anna Nowak', NULL, 'anna.nowak@example.pl', '+48 501 111 002', 'DETAL'),
('TermoInstal Sp. z o.o.', '5213894012', 'zamowienia@termoinstal.pl', '+48 501 111 003', 'INSTALATOR'),
('KominTech Marek Zielinski', '7822451903', 'm.zielinski@komintech.pl', '+48 501 111 004', 'INSTALATOR'),
('Budmax Remonty S.A.', '6342981120', 'zaopatrzenie@budmax.pl', '+48 501 111 005', 'FIRMA'),
('Piotr Wisniewski', NULL, 'piotr.wisniewski@example.pl', '+48 501 111 006', 'DETAL'),
('EkoWentylacja s.c.', '8992741055', 'biuro@ekowentylacja.pl', '+48 501 111 007', 'INSTALATOR'),
('Katarzyna Wojcik', NULL, 'k.wojcik@example.pl', '+48 501 111 008', 'DETAL'),
('Instal-Dom Tomasz Krol', '9452103388', 'tomasz@instaldom.pl', '+48 501 111 009', 'FIRMA'),
('Malgorzata Kaminska', NULL, 'm.kaminska@example.pl', '+48 501 111 010', 'DETAL');

INSERT INTO Adresy (id_klienta, ulica, kod_pocztowy, miasto, kraj) VALUES
(1, 'ul. Lipowa 12', '35-001', 'Rzeszow', 'Polska'),
(2, 'ul. Kwiatowa 5/8', '30-002', 'Krakow', 'Polska'),
(3, 'ul. Przemyslowa 44', '35-105', 'Rzeszow', 'Polska'),
(3, 'ul. Budowlana 9 (Magazyn)', '39-200', 'Debica', 'Polska'),
(4, 'ul. Sloneczna 19', '37-450', 'Stalowa Wola', 'Polska'),
(5, 'ul. Fabryczna 102', '40-001', 'Katowice', 'Polska'),
(6, 'ul. Ogrodowa 3', '38-400', 'Krosno', 'Polska'),
(7, 'ul. Metalowcow 17', '33-100', 'Tarnow', 'Polska'),
(8, 'ul. Lesna 28', '36-100', 'Kolbuszowa', 'Polska'),
(9, 'ul. Kolejowa 61', '22-400', 'Zamosc', 'Polska'),
(9, 'ul. Targowa 14', '20-001', 'Lublin', 'Polska'),
(10, 'ul. Polna 7', '37-500', 'Jaroslaw', 'Polska');

INSERT INTO Dostawy_PZ (id_producenta, numer_pz, data_przyjecia, uwagi) VALUES
(1, 'PZ/2026/01/001', '2026-01-12', 'Dostawa rur kwasoodpornych i kolan Stalflex'),
(4, 'PZ/2026/01/002', '2026-01-18', 'Uzupelnienie kratek wentylacyjnych'),
(5, 'PZ/2026/02/003', '2026-02-05', 'Podstawy kominowe i elementy strazakow'),
(1, 'PZ/2026/02/004', '2026-02-14', 'Drzwiczki rewizyjne i zlaczki kwasoodporne'),
(3, 'PZ/2026/03/005', '2026-03-03', 'Przewody spiro oraz obejmy'),
(2, 'PZ/2026/03/006', '2026-03-19', 'Nasady kominowe obrotowe'),
(6, 'PZ/2026/04/007', '2026-04-08', 'Wyroby metalowe i drzwiczki stalowe'),
(1, 'PZ/2026/04/008', '2026-04-22', 'Biezaca dostawa asortymentu kominowego'),
(3, 'PZ/2026/05/009', '2026-05-04', 'Uzupelnienie stanow rur i kratek wentylacyjnych'),
(5, 'PZ/2026/05/010', '2026-05-12', 'Dostawa elementow kominowych i nasad');

INSERT INTO Pozycje_Dostawy (id_dostawy, id_produktu, id_lokalizacji, ilosc_przyjeta, cena_zakupu_netto) VALUES
(1, 2, 3, 25, 68.00),
(1, 3, 5, 30, 49.00),
(2, 1, 1, 40, 24.50),
(2, 1, 2, 15, 24.50),
(3, 4, 7, 20, 75.00),
(4, 5, 8, 25, 54.00),
(4, 12, 6, 50, 19.00),
(5, 7, 3, 35, 28.00),
(5, 11, 9, 100, 9.50),
(6, 9, 7, 15, 115.00),
(7, 10, 8, 30, 36.00),
(8, 2, 4, 12, 68.50),
(8, 3, 6, 10, 49.50),
(8, 5, 8, 10, 54.00),
(6, 1, 1, 10, 24.50),
(5, 6, 1, 50, 16.00);

INSERT INTO Pozycje_Dostawy (id_dostawy, id_produktu, id_lokalizacji, ilosc_przyjeta, cena_zakupu_netto)
SELECT
    d.id_dostawy,
    p.id_produktu,
    ((d.id_dostawy + p.id_produktu) % 10) + 1,
    ((d.id_dostawy * 3 + p.id_produktu) % 20) + 5,
    p.cena_zakupu_netto
FROM Dostawy_PZ d
CROSS JOIN Produkty p
WHERE NOT EXISTS (
    SELECT 1 FROM Pozycje_Dostawy pd
    WHERE pd.id_dostawy = d.id_dostawy AND pd.id_produktu = p.id_produktu
);

INSERT INTO Zamowienia (id_klienta, id_adresu_dostawy, data_zlozenia, status_zamowienia, koszt_wysylki) VALUES
(1, 1, '2026-02-02 10:15:00', 'ZREALIZOWANE', 19.90),
(2, 2, '2026-02-10 14:20:00', 'ZREALIZOWANE', 18.00),
(3, 3, '2026-02-18 09:05:00', 'WYSLANE', 29.00),
(4, 5, '2026-02-25 11:40:00', 'ZREALIZOWANE', 24.00),
(5, 6, '2026-03-04 15:30:00', 'W_KOMPLETACJI', 35.00),
(6, 7, '2026-03-12 08:50:00', 'NOWE', 19.90),
(7, 8, '2026-03-20 13:10:00', 'ZREALIZOWANE', 25.00),
(8, 9, '2026-03-28 16:45:00', 'ANULOWANE', 18.00),
(9, 10, '2026-04-05 10:00:00', 'WYSLANE', 29.00),
(10, 12, '2026-04-14 12:25:00', 'ZREALIZOWANE', 19.90),
(3, 4, '2026-04-19 14:55:00', 'W_KOMPLETACJI', 32.00),
(4, 5, '2026-04-25 11:15:00', 'NOWE', 24.00);

INSERT INTO Pozycje_Zamowienia (id_zamowienia, id_produktu, ilosc, cena_jednostkowa_netto) VALUES
(1, 1, 2, 42.00),
(1, 11, 4, 18.00),
(2, 2, 3, 112.00),
(2, 3, 2, 84.00),
(3, 2, 10, 112.00),
(3, 3, 8, 84.00),
(3, 4, 4, 129.00),
(4, 5, 5, 92.00),
(4, 12, 10, 34.00),
(5, 1, 8, 42.00),
(5, 6, 12, 29.00),
(5, 7, 6, 49.00),
(6, 4, 2, 129.00),
(6, 9, 1, 189.00),
(7, 2, 6, 112.00),
(7, 8, 5, 89.00),
(8, 10, 3, 64.00),
(9, 3, 6, 84.00),
(9, 5, 4, 92.00),
(9, 11, 15, 18.00),
(10, 1, 3, 42.00),
(11, 2, 8, 112.00),
(11, 7, 10, 49.00),
(12, 4, 3, 129.00);

INSERT INTO Pozycje_Zamowienia (id_zamowienia, id_produktu, ilosc, cena_jednostkowa_netto)
SELECT
    z.id_zamowienia,
    p.id_produktu,
    ((z.id_zamowienia + p.id_produktu) % 5) + 1,
    p.cena_sprzedazy_netto
FROM Zamowienia z
CROSS JOIN Produkty p
WHERE NOT EXISTS (
    SELECT 1 FROM Pozycje_Zamowienia pz
    WHERE pz.id_zamowienia = z.id_zamowienia AND pz.id_produktu = p.id_produktu
);