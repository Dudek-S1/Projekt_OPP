using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Projekt_OPP.Data;
using Projekt_OPP.Models;
using Microsoft.Data.Sqlite;

namespace Projekt_OPP
{
    public partial class Form1 : Form
    {
        private readonly SlownikRepository _slownikRepo;
        private readonly ProduktRepository _produktRepo;
        private readonly KlientRepository _klientRepo;
        private readonly StanMagazynowyRepository _stanRepo;
        private readonly ZamowienieRepository _zamowienieRepo;
        private readonly DostawaRepository _dostawaRepo;

        private readonly CechaRepository _cechaRepo;
        private TabControl _tabs = null!;
        private TabPage _tabCechy = null!;

        // Kontrolki - Produkty
        private DataGridView _dgvProdukty = null!;
        private TextBox _txtSzukajProd = null!, _txtProdNazwa = null!, _txtProdSku = null!,
            _txtProdCenaZak = null!, _txtProdCenaSprz = null!, _txtProdStanMin = null!, _txtProdWaga = null!;
        private ComboBox _cbFiltrKat = null!, _cbProdKat = null!, _cbProdProd = null!;
        private CheckBox _chkProdAktywny = null!;
        private int _wybranyProduktId;

        // Kontrolki - Stany
        private DataGridView _dgvStany = null!;
        private CheckBox _chkTylkoBraki = null!;
        private ComboBox _cbStanProd = null!, _cbStanLok = null!;
        private NumericUpDown _numStanIlosc = null!;
        private int _wybranyStanId;

        // Kontrolki - Klienci
        private DataGridView _dgvKlienci = null!;
        private TextBox _txtKlNazwa = null!, _txtKlNip = null!, _txtKlEmail = null!, _txtKlTel = null!,
            _txtAdrUlica = null!, _txtAdrKod = null!, _txtAdrMiasto = null!;
        private ComboBox _cbKlTyp = null!;
        private int _wybranyKlientId;

        // Kontrolki - Zamówienia
        private DataGridView _dgvZamowienia = null!;
        private ComboBox _cbZamStatus = null!, _cbNoweZamKlient = null!, _cbNoweZamAdres = null!, _cbNoweZamProd = null!;
        private NumericUpDown _numNoweZamIlosc = null!;
        private TextBox _txtNoweZamWysylka = null!;
        private int _wybraneZamowienieId;

        // Kontrolki - Dostawy PZ
        private DataGridView _dgvDostawy = null!;
        private ComboBox _cbPzProd = null!, _cbPzProdukt = null!, _cbPzLok = null!;
        private TextBox _txtPzNumer = null!, _txtPzCena = null!, _txtPzUwagi = null!;
        private NumericUpDown _numPzIlosc = null!;
        private DateTimePicker _dtpPzData = null!;

        // Kontrolki - Cechy techniczne
        private ComboBox _cbCechaProdukt = null!, _cbCechaSlownik = null!;
        private DataGridView _dgvProduktCechy = null!, _dgvSlownikCech = null!;
        private TextBox _txtCechaWartosc = null!, _txtSlownikCechaNazwa = null!, _txtSlownikCechaJedn = null!;
        private int _wybranaCechaProduktuId, _wybranaDefCechyId;

        public Form1(DatabaseContext db)
        {
            _slownikRepo = new SlownikRepository(db);
            _produktRepo = new ProduktRepository(db);
            _klientRepo = new KlientRepository(db);
            _stanRepo = new StanMagazynowyRepository(db);
            _zamowienieRepo = new ZamowienieRepository(db);
            _dostawaRepo = new DostawaRepository(db);
            _cechaRepo = new CechaRepository(db);

            Text = "System Zarządzania Magazynem – Technika Grzewcza, Wentylacyjna i Metalowa";
            Size = new Size(1260, 760);
            MinimumSize = new Size(1050, 650);
            StartPosition = FormStartPosition.CenterScreen;

            _tabs = new TabControl { Dock = DockStyle.Fill };
            _tabs.TabPages.Add(ZbudujZakladkeProdukty());
            _tabs.TabPages.Add(ZbudujZakladkeStany());
            _tabs.TabPages.Add(ZbudujZakladkeKlienci());
            _tabs.TabPages.Add(ZbudujZakladkeZamowienia());
            _tabs.TabPages.Add(ZbudujZakladkeDostawy());
            _tabCechy = ZbudujZakladkeCechy();
            _tabs.TabPages.Add(_tabCechy);
            Controls.Add(_tabs);

            OdswiezWszystko();
        }

        private static DataGridView NowyGrid() => new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        };

        private static decimal ParsujDecimal(string tekst, string nazwaPola)
        {
            string norm = tekst.Trim().Replace(',', '.');
            if (!decimal.TryParse(norm, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal wynik))
                throw new ArgumentException($"Niepoprawna liczba w polu '{nazwaPola}'.");
            return wynik;
        }

        private static void PokazBlad(Exception ex)
        {
            string msg = ex is SqliteException sqlEx && sqlEx.SqliteErrorCode == 19
                ? $"Operacja narusza ograniczenie bazy danych (duplikat wartości unikalnej lub powiązanie kluczem obcym).\n\nSzczegóły: {sqlEx.Message}"
                : ex.Message;
            MessageBox.Show(msg, "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static Label Lbl(string text, int x, int y) =>
            new() { Text = text, Location = new Point(x, y), AutoSize = true };

        // ==================== ZAKŁADKA: PRODUKTY ====================
        private TabPage ZbudujZakladkeProdukty()
        {
            var page = new TabPage("Produkty");

            var top = new Panel { Dock = DockStyle.Top, Height = 44 };
            _txtSzukajProd = new TextBox { Location = new Point(70, 10), Width = 220 };
            _cbFiltrKat = new ComboBox { Location = new Point(380, 10), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            var btnSzukaj = new Button { Text = "Filtruj", Location = new Point(605, 8), Width = 80 };
            var btnReset = new Button { Text = "Pokaż wszystkie", Location = new Point(695, 8), Width = 115 };
            btnSzukaj.Click += (_, _) => OdswiezProdukty();
            btnReset.Click += (_, _) => { _txtSzukajProd.Clear(); _cbFiltrKat.SelectedIndex = 0; OdswiezProdukty(); };
            top.Controls.AddRange(new Control[] { Lbl("Szukaj:", 15, 13), _txtSzukajProd, Lbl("Kategoria:", 305, 13), _cbFiltrKat, btnSzukaj, btnReset });

            _dgvProdukty = NowyGrid();
            _dgvProdukty.SelectionChanged += DgvProdukty_SelectionChanged;
            _dgvProdukty.CellFormatting += (_, e) =>
            {
                if (e.RowIndex >= 0 && _dgvProdukty.Rows[e.RowIndex].DataBoundItem is ProduktBazowy p && p.CzyNiskiStan)
                    e.CellStyle.BackColor = Color.MistyRose;
            };

            var bottom = new GroupBox { Text = "Edycja produktu (czerwone wiersze = stan poniżej minimum)", Dock = DockStyle.Bottom, Height = 155 };
            _txtProdNazwa = new TextBox { Location = new Point(75, 25), Width = 320 };
            _txtProdSku = new TextBox { Location = new Point(450, 25), Width = 170 };
            _cbProdKat = new ComboBox { Location = new Point(700, 25), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            _cbProdProd = new ComboBox { Location = new Point(985, 25), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };

            _txtProdCenaZak = new TextBox { Location = new Point(105, 62), Width = 90 };
            _txtProdCenaSprz = new TextBox { Location = new Point(315, 62), Width = 90 };
            _txtProdStanMin = new TextBox { Location = new Point(495, 62), Width = 70 };
            _txtProdWaga = new TextBox { Location = new Point(645, 62), Width = 80 };
            _chkProdAktywny = new CheckBox { Text = "Aktywny", Location = new Point(745, 64), Checked = true, AutoSize = true };

            var btnDodaj = new Button { Text = "Dodaj", Location = new Point(15, 105), Width = 100, Height = 32 };
            var btnZapisz = new Button { Text = "Zapisz zmiany", Location = new Point(125, 105), Width = 120, Height = 32 };
            var btnUsun = new Button { Text = "Usuń", Location = new Point(255, 105), Width = 95, Height = 32 };
            var btnCzysc = new Button { Text = "Wyczyść", Location = new Point(360, 105), Width = 95, Height = 32 };
            var btnOop = new Button { Text = "Szczegóły OOP wybranego", Location = new Point(465, 105), Width = 185, Height = 32 };

            var btnCechy = new Button { Text = "Cechy techniczne", Location = new Point(660, 105), Width = 145, Height = 32 };
            btnCechy.Click += (_, _) =>
            {
                if (_dgvProdukty.CurrentRow?.DataBoundItem is not ProduktBazowy p)
                {
                    MessageBox.Show("Najpierw wybierz produkt z tabeli.", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                _tabs.SelectedTab = _tabCechy;
                _cbCechaProdukt.SelectedValue = p.Id;
            };

            btnDodaj.Click += (_, _) => Wykonaj(() => { _produktRepo.Dodaj(ZbudujProduktZFormularza(0)); OdswiezWszystko(); });
            btnZapisz.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranyProduktId == 0) throw new ArgumentException("Najpierw wybierz produkt z tabeli.");
                _produktRepo.Aktualizuj(ZbudujProduktZFormularza(_wybranyProduktId));
                OdswiezWszystko();
            });
            btnUsun.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranyProduktId == 0) return;
                if (MessageBox.Show("Usunąć wybrany produkt?", "Potwierdzenie", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _produktRepo.Usun(_wybranyProduktId);
                    WyczyscProdukt();
                    OdswiezWszystko();
                }
            });
            btnCzysc.Click += (_, _) => WyczyscProdukt();
            btnOop.Click += (_, _) =>
            {
                if (_dgvProdukty.CurrentRow?.DataBoundItem is ProduktBazowy p)
                {
                    MessageBox.Show(
                        $"Klasa obiektu: {p.GetType().Name}\n" +
                        $"Podsumowanie: {p.PobierzPodsumowanie()}\n" +
                        $"Marża netto: {p.MarzaNetto:F2} zł\n" +
                        $"Cena brutto (23% VAT): {p.ObliczCeneBrutto():F2} zł\n" +
                        $"Specjalne składowanie: {(p.CzyWymagaSpecjalnegoSkladowania() ? "TAK" : "NIE")}",
                        "Demonstracja polimorfizmu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            bottom.Controls.AddRange(new Control[]
            {
            Lbl("Nazwa:", 15, 28), _txtProdNazwa,
            Lbl("SKU:", 410, 28), _txtProdSku,
            Lbl("Kategoria:", 635, 28), _cbProdKat,
            Lbl("Producent:", 915, 28), _cbProdProd,
            Lbl("Zakup netto:", 15, 65), _txtProdCenaZak,
            Lbl("Sprzedaż netto:", 215, 65), _txtProdCenaSprz,
            Lbl("Stan min.:", 425, 65), _txtProdStanMin,
            Lbl("Waga kg:", 580, 65), _txtProdWaga, _chkProdAktywny,
            btnDodaj, btnZapisz, btnUsun, btnCzysc, btnOop,btnCechy
            });

            page.Controls.Add(_dgvProdukty);
            page.Controls.Add(top);
            page.Controls.Add(bottom);
            return page;
        }

        private ProduktBazowy ZbudujProduktZFormularza(int id)
        {
            if (_cbProdKat.SelectedItem is not Kategoria kat) throw new ArgumentException("Wybierz kategorię.");
            if (_cbProdProd.SelectedItem is not Producent prod) throw new ArgumentException("Wybierz producenta.");
            if (!int.TryParse(_txtProdStanMin.Text.Trim(), out int stanMin)) throw new ArgumentException("Niepoprawny stan minimalny.");

            return ProduktFactory.Utworz(
                id, kat.Id, prod.Id, _txtProdNazwa.Text, _txtProdSku.Text,
                ParsujDecimal(_txtProdCenaZak.Text, "Zakup netto"),
                ParsujDecimal(_txtProdCenaSprz.Text, "Sprzedaż netto"),
                stanMin,
                ParsujDecimal(_txtProdWaga.Text, "Waga kg"),
                _chkProdAktywny.Checked
            );
        }

        private void DgvProdukty_SelectionChanged(object? sender, EventArgs e)
        {
            if (_dgvProdukty.CurrentRow?.DataBoundItem is not ProduktBazowy p) return;
            _wybranyProduktId = p.Id;
            _txtProdNazwa.Text = p.Nazwa;
            _txtProdSku.Text = p.Sku;
            _txtProdCenaZak.Text = p.CenaZakupuNetto.ToString("F2", CultureInfo.InvariantCulture);
            _txtProdCenaSprz.Text = p.CenaSprzedazyNetto.ToString("F2", CultureInfo.InvariantCulture);
            _txtProdStanMin.Text = p.StanMinimalny.ToString();
            _txtProdWaga.Text = p.WagaKg.ToString("F3", CultureInfo.InvariantCulture);
            _chkProdAktywny.Checked = p.Aktywny;
            _cbProdKat.SelectedValue = p.IdKategorii;
            _cbProdProd.SelectedValue = p.IdProducenta;
        }

        private void WyczyscProdukt()
        {
            _wybranyProduktId = 0;
            _txtProdNazwa.Clear(); _txtProdSku.Clear(); _txtProdCenaZak.Clear();
            _txtProdCenaSprz.Clear(); _txtProdStanMin.Text = "5"; _txtProdWaga.Clear();
            _chkProdAktywny.Checked = true;
        }

        // ==================== ZAKŁADKA: STANY MAGAZYNOWE ====================
        private TabPage ZbudujZakladkeStany()
        {
            var page = new TabPage("Stany magazynowe");
            var top = new Panel { Dock = DockStyle.Top, Height = 40 };
            _chkTylkoBraki = new CheckBox { Text = "Pokaż tylko lokalizacje poniżej stanu minimalnego", Location = new Point(15, 10), AutoSize = true };
            _chkTylkoBraki.CheckedChanged += (_, _) => OdswiezStany();
            top.Controls.Add(_chkTylkoBraki);

            _dgvStany = NowyGrid();
            _dgvStany.SelectionChanged += (_, _) =>
            {
                if (_dgvStany.CurrentRow?.DataBoundItem is not StanMagazynowy s) return;
                _wybranyStanId = s.Id;
                _cbStanProd.SelectedValue = s.IdProduktu;
                _cbStanLok.SelectedValue = s.IdLokalizacji;
                _numStanIlosc.Value = s.Ilosc;
            };
            _dgvStany.CellFormatting += (_, e) =>
            {
                if (e.RowIndex >= 0 && _dgvStany.Rows[e.RowIndex].DataBoundItem is StanMagazynowy s && s.CzyPonizejMinimum)
                    e.CellStyle.BackColor = Color.MistyRose;
            };

            var bottom = new GroupBox { Text = "Zarządzanie stanem produktu w lokalizacji", Dock = DockStyle.Bottom, Height = 120 };
            _cbStanProd = new ComboBox { Location = new Point(75, 28), Width = 440, DropDownStyle = ComboBoxStyle.DropDownList };
            _cbStanLok = new ComboBox { Location = new Point(605, 28), Width = 310, DropDownStyle = ComboBoxStyle.DropDownList };
            _numStanIlosc = new NumericUpDown { Location = new Point(975, 28), Width = 100, Maximum = 100000 };

            var btnDodaj = new Button { Text = "Dodaj wpis", Location = new Point(15, 70), Width = 110, Height = 32 };
            var btnZapisz = new Button { Text = "Aktualizuj ilość", Location = new Point(135, 70), Width = 130, Height = 32 };
            var btnUsun = new Button { Text = "Usuń wpis", Location = new Point(275, 70), Width = 110, Height = 32 };

            btnDodaj.Click += (_, _) => Wykonaj(() =>
            {
                _stanRepo.Dodaj(new StanMagazynowy
                {
                    IdProduktu = ((ProduktBazowy)_cbStanProd.SelectedItem!).Id,
                    IdLokalizacji = ((LokalizacjaMagazynowa)_cbStanLok.SelectedItem!).Id,
                    Ilosc = (int)_numStanIlosc.Value
                });
                OdswiezWszystko();
            });
            btnZapisz.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranyStanId == 0) throw new ArgumentException("Wybierz wiersz stanu z tabeli.");
                _stanRepo.Aktualizuj(new StanMagazynowy
                {
                    Id = _wybranyStanId,
                    IdProduktu = ((ProduktBazowy)_cbStanProd.SelectedItem!).Id,
                    IdLokalizacji = ((LokalizacjaMagazynowa)_cbStanLok.SelectedItem!).Id,
                    Ilosc = (int)_numStanIlosc.Value
                });
                OdswiezWszystko();
            });
            btnUsun.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranyStanId == 0) return;
                _stanRepo.Usun(_wybranyStanId);
                _wybranyStanId = 0;
                OdswiezWszystko();
            });

            bottom.Controls.AddRange(new Control[]
            {
            Lbl("Produkt:", 15, 31), _cbStanProd,
            Lbl("Lokalizacja:", 530, 31), _cbStanLok,
            Lbl("Ilość:", 930, 31), _numStanIlosc,
            btnDodaj, btnZapisz, btnUsun
            });

            page.Controls.Add(_dgvStany);
            page.Controls.Add(top);
            page.Controls.Add(bottom);
            return page;
        }

        // ==================== ZAKŁADKA: KLIENCI ====================
        private TabPage ZbudujZakladkeKlienci()
        {
            var page = new TabPage("Klienci");
            _dgvKlienci = NowyGrid();
            _dgvKlienci.SelectionChanged += (_, _) =>
            {
                if (_dgvKlienci.CurrentRow?.DataBoundItem is not KlientBazowy k) return;
                _wybranyKlientId = k.Id;
                _txtKlNazwa.Text = k.NazwaLubImie;
                _txtKlNip.Text = k.Nip ?? string.Empty;
                _txtKlEmail.Text = k.Email;
                _txtKlTel.Text = k.Telefon ?? string.Empty;
                _cbKlTyp.SelectedItem = k.TypKlienta;
            };

            var bottom = new GroupBox { Text = "Dane klienta i dodawanie adresu dostawy", Dock = DockStyle.Bottom, Height = 165 };
            _txtKlNazwa = new TextBox { Location = new Point(105, 25), Width = 230 };
            _txtKlNip = new TextBox { Location = new Point(380, 25), Width = 140 };
            _txtKlEmail = new TextBox { Location = new Point(575, 25), Width = 210 };
            _txtKlTel = new TextBox { Location = new Point(845, 25), Width = 140 };
            _cbKlTyp = new ComboBox { Location = new Point(1030, 25), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            _cbKlTyp.Items.AddRange(new object[] { "DETAL", "INSTALATOR", "FIRMA" });
            _cbKlTyp.SelectedIndex = 0;

            var btnDodaj = new Button { Text = "Dodaj klienta", Location = new Point(15, 62), Width = 115, Height = 30 };
            var btnZapisz = new Button { Text = "Zapisz zmiany", Location = new Point(140, 62), Width = 115, Height = 30 };
            var btnUsun = new Button { Text = "Usuń klienta", Location = new Point(265, 62), Width = 110, Height = 30 };
            var btnRabat = new Button { Text = "Test rabatu dla 1000 zł", Location = new Point(385, 62), Width = 165, Height = 30 };

            btnDodaj.Click += (_, _) => Wykonaj(() => { _klientRepo.Dodaj(ZbudujKlientaZFormularza(0)); OdswiezWszystko(); });
            btnZapisz.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranyKlientId == 0) throw new ArgumentException("Wybierz klienta z tabeli.");
                _klientRepo.Aktualizuj(ZbudujKlientaZFormularza(_wybranyKlientId));
                OdswiezWszystko();
            });
            btnUsun.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranyKlientId == 0) return;
                _klientRepo.Usun(_wybranyKlientId);
                _wybranyKlientId = 0;
                OdswiezWszystko();
            });
            btnRabat.Click += (_, _) =>
            {
                if (_dgvKlienci.CurrentRow?.DataBoundItem is KlientBazowy k)
                    MessageBox.Show($"Klasa: {k.GetType().Name}\n{k.PobierzPodsumowanie()}\nRabat od 1000 zł netto: {k.ObliczRabat(1000m):F2} zł", "Polimorficzny rabat");
            };

            _txtAdrUlica = new TextBox { Location = new Point(125, 112), Width = 240 };
            _txtAdrKod = new TextBox { Location = new Point(445, 112), Width = 90 };
            _txtAdrMiasto = new TextBox { Location = new Point(600, 112), Width = 180 };
            var btnDodajAdr = new Button { Text = "Dodaj adres wybranemu klientowi", Location = new Point(800, 109), Width = 230, Height = 29 };
            btnDodajAdr.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranyKlientId == 0) throw new ArgumentException("Najpierw wybierz klienta.");
                if (string.IsNullOrWhiteSpace(_txtAdrUlica.Text) || string.IsNullOrWhiteSpace(_txtAdrKod.Text) || string.IsNullOrWhiteSpace(_txtAdrMiasto.Text))
                    throw new ArgumentException("Uzupełnij ulicę, kod pocztowy i miasto.");
                _klientRepo.DodajAdres(new Adres
                {
                    IdKlienta = _wybranyKlientId,
                    Ulica = _txtAdrUlica.Text,
                    KodPocztowy = _txtAdrKod.Text,
                    Miasto = _txtAdrMiasto.Text
                });
                _txtAdrUlica.Clear(); _txtAdrKod.Clear(); _txtAdrMiasto.Clear();
                OdswiezAdresyNowegoZamowienia();
                MessageBox.Show("Adres został dodany.");
            });

            bottom.Controls.AddRange(new Control[]
            {
            Lbl("Nazwa/Imię:", 15, 28), _txtKlNazwa,
            Lbl("NIP:", 345, 28), _txtKlNip,
            Lbl("Email:", 530, 28), _txtKlEmail,
            Lbl("Tel.:", 805, 28), _txtKlTel,
            Lbl("Typ:", 995, 28), _cbKlTyp,
            btnDodaj, btnZapisz, btnUsun, btnRabat,
            Lbl("Nowy adres (ul.):", 15, 115), _txtAdrUlica,
            Lbl("Kod poczt.:", 375, 115), _txtAdrKod,
            Lbl("Miasto:", 545, 115), _txtAdrMiasto,
            btnDodajAdr
            });

            page.Controls.Add(_dgvKlienci);
            page.Controls.Add(bottom);
            return page;
        }

        private KlientBazowy ZbudujKlientaZFormularza(int id)
            => KlientFactory.Utworz(id, _cbKlTyp.SelectedItem?.ToString() ?? "DETAL",
                _txtKlNazwa.Text, _txtKlNip.Text, _txtKlEmail.Text, _txtKlTel.Text);

        // ==================== ZAKŁADKA: ZAMÓWIENIA ====================
        private TabPage ZbudujZakladkeZamowienia()
        {
            var page = new TabPage("Zamówienia");
            var top = new Panel { Dock = DockStyle.Top, Height = 44 };
            _cbZamStatus = new ComboBox { Location = new Point(120, 10), Width = 170, DropDownStyle = ComboBoxStyle.DropDownList };
            _cbZamStatus.Items.AddRange(new object[] { "NOWE", "W_KOMPLETACJI", "WYSLANE", "ZREALIZOWANE", "ANULOWANE" });
            var btnStatus = new Button { Text = "Zmień status", Location = new Point(305, 8), Width = 120 };
            var btnUsun = new Button { Text = "Usuń zamówienie", Location = new Point(440, 8), Width = 140 };
            btnStatus.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybraneZamowienieId == 0) throw new ArgumentException("Wybierz zamówienie z tabeli.");
                _zamowienieRepo.ZmienStatus(_wybraneZamowienieId, _cbZamStatus.SelectedItem!.ToString()!);
                OdswiezZamowienia();
            });
            btnUsun.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybraneZamowienieId == 0) return;
                _zamowienieRepo.Usun(_wybraneZamowienieId);
                _wybraneZamowienieId = 0;
                OdswiezZamowienia();
            });
            top.Controls.AddRange(new Control[] { Lbl("Nowy status:", 15, 13), _cbZamStatus, btnStatus, btnUsun });

            _dgvZamowienia = NowyGrid();
            _dgvZamowienia.SelectionChanged += (_, _) =>
            {
                if (_dgvZamowienia.CurrentRow?.DataBoundItem is not Zamowienie z) return;
                _wybraneZamowienieId = z.Id;
                _cbZamStatus.SelectedItem = z.StatusZamowienia;
            };

            var bottom = new GroupBox { Text = "Nowe zamówienie (transakcja: sprawdzenie stanu + zdjęcie z magazynu)", Dock = DockStyle.Bottom, Height = 125 };
            _cbNoweZamKlient = new ComboBox { Location = new Point(70, 28), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            _cbNoweZamKlient.SelectedIndexChanged += (_, _) => OdswiezAdresyNowegoZamowienia();
            _cbNoweZamAdres = new ComboBox { Location = new Point(415, 28), Width = 330, DropDownStyle = ComboBoxStyle.DropDownList };
            _cbNoweZamProd = new ComboBox { Location = new Point(70, 72), Width = 440, DropDownStyle = ComboBoxStyle.DropDownList };
            _numNoweZamIlosc = new NumericUpDown { Location = new Point(560, 72), Width = 80, Minimum = 1, Maximum = 1000, Value = 1 };
            _txtNoweZamWysylka = new TextBox { Location = new Point(740, 72), Width = 90, Text = "24.00" };
            var btnUtworz = new Button { Text = "Utwórz zamówienie", Location = new Point(860, 68), Width = 170, Height = 32 };

            btnUtworz.Click += (_, _) => Wykonaj(() =>
            {
                if (_cbNoweZamKlient.SelectedItem is not KlientBazowy kl) throw new ArgumentException("Wybierz klienta.");
                if (_cbNoweZamAdres.SelectedItem is not Adres adr) throw new ArgumentException("Klient nie ma adresu. Dodaj go w zakładce Klienci.");
                if (_cbNoweZamProd.SelectedItem is not ProduktBazowy pr) throw new ArgumentException("Wybierz produkt.");
                _zamowienieRepo.UtworzZamowienieZPozycja(kl.Id, adr.Id, ParsujDecimal(_txtNoweZamWysylka.Text, "Wysyłka"), pr.Id, (int)_numNoweZamIlosc.Value);
                OdswiezWszystko();
                MessageBox.Show("Zamówienie utworzone i stan magazynowy zaktualizowany.");
            });

            bottom.Controls.AddRange(new Control[]
            {
            Lbl("Klient:", 15, 31), _cbNoweZamKlient,
            Lbl("Adres:", 365, 31), _cbNoweZamAdres,
            Lbl("Produkt:", 15, 75), _cbNoweZamProd,
            Lbl("Ilość:", 520, 75), _numNoweZamIlosc,
            Lbl("Wysyłka zł:", 655, 75), _txtNoweZamWysylka,
            btnUtworz
            });

            page.Controls.Add(_dgvZamowienia);
            page.Controls.Add(top);
            page.Controls.Add(bottom);
            return page;
        }

        // ==================== ZAKŁADKA: DOSTAWY PZ ====================
        private TabPage ZbudujZakladkeDostawy()
        {
            var page = new TabPage("Dostawy PZ");
            _dgvDostawy = NowyGrid();

            var bottom = new GroupBox { Text = "Przyjęcie nowej dostawy PZ (transakcja: dokument + zwiększenie stanu)", Dock = DockStyle.Bottom, Height = 125 };
            _cbPzProd = new ComboBox { Location = new Point(95, 28), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            _txtPzNumer = new TextBox { Location = new Point(400, 28), Width = 170, Text = $"PZ/{DateTime.Now:yyyy/MM}/099" };
            _dtpPzData = new DateTimePicker { Location = new Point(635, 28), Width = 130, Format = DateTimePickerFormat.Short };
            _txtPzUwagi = new TextBox { Location = new Point(830, 28), Width = 330 };

            _cbPzProdukt = new ComboBox { Location = new Point(95, 72), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
            _cbPzLok = new ComboBox { Location = new Point(540, 72), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
            _numPzIlosc = new NumericUpDown { Location = new Point(820, 72), Width = 80, Minimum = 1, Maximum = 10000, Value = 10 };
            _txtPzCena = new TextBox { Location = new Point(960, 72), Width = 80, Text = "50.00" };
            var btnPrzyjmij = new Button { Text = "Przyjmij PZ", Location = new Point(1060, 68), Width = 110, Height = 32 };

            btnPrzyjmij.Click += (_, _) => Wykonaj(() =>
            {
                _dostawaRepo.PrzyjmijDostaweZPozycja(
                    ((Producent)_cbPzProd.SelectedItem!).Id,
                    _txtPzNumer.Text,
                    _dtpPzData.Value,
                    _txtPzUwagi.Text,
                    ((ProduktBazowy)_cbPzProdukt.SelectedItem!).Id,
                    ((LokalizacjaMagazynowa)_cbPzLok.SelectedItem!).Id,
                    (int)_numPzIlosc.Value,
                    ParsujDecimal(_txtPzCena.Text, "Cena zakupu")
                );
                OdswiezWszystko();
                MessageBox.Show("Dostawa PZ przyjęta i stan magazynowy zwiększony.");
            });

            bottom.Controls.AddRange(new Control[]
            {
            Lbl("Producent:", 15, 31), _cbPzProd,
            Lbl("Nr PZ:", 345, 31), _txtPzNumer,
            Lbl("Data:", 585, 31), _dtpPzData,
            Lbl("Uwagi:", 780, 31), _txtPzUwagi,
            Lbl("Produkt:", 15, 75), _cbPzProdukt,
            Lbl("Lokalizacja:", 465, 75), _cbPzLok,
            Lbl("Ilość:", 780, 75), _numPzIlosc,
            Lbl("Cena:", 915, 75), _txtPzCena,
            btnPrzyjmij
            });

            page.Controls.Add(_dgvDostawy);
            page.Controls.Add(bottom);
            return page;
        }

        private TabPage ZbudujZakladkeCechy()
        {
            var page = new TabPage("Cechy techniczne");
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(6)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // --- LEWA STRONA: cechy wybranego produktu ---
            var leftPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 6, 0) };

            var topLeft = new Panel { Dock = DockStyle.Top, Height = 46 };
            _cbCechaProdukt = new ComboBox
            {
                Location = new Point(70, 10),
                Width = 420,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cbCechaProdukt.SelectedIndexChanged += (_, _) => OdswiezCechyProduktu();
            topLeft.Controls.AddRange(new Control[] { Lbl("Produkt:", 10, 13), _cbCechaProdukt });

            _dgvProduktCechy = NowyGrid();
            _dgvProduktCechy.DataBindingComplete += (_, _) =>
            {
                UkryjKolumne(_dgvProduktCechy, "Id");
                UkryjKolumne(_dgvProduktCechy, "IdProduktu");
                UkryjKolumne(_dgvProduktCechy, "IdCechy");
                UstawNaglowek(_dgvProduktCechy, "NazwaCechy", "Cecha");
                UstawNaglowek(_dgvProduktCechy, "Wartosc", "Wartość");
                UstawNaglowek(_dgvProduktCechy, "Jednostka", "Jednostka");
                UstawNaglowek(_dgvProduktCechy, "WartoscZJednostka", "Pełny zapis");
            };
            _dgvProduktCechy.SelectionChanged += (_, _) =>
            {
                if (_dgvProduktCechy.CurrentRow?.DataBoundItem is not ProduktCecha pc) return;
                _wybranaCechaProduktuId = pc.IdCechy;
                _cbCechaSlownik.SelectedValue = pc.IdCechy;
                _txtCechaWartosc.Text = pc.Wartosc;
            };

            var bottomLeft = new GroupBox
            {
                Text = "Dodaj / edytuj cechę wybranego produktu",
                Dock = DockStyle.Bottom,
                Height = 125
            };
            _cbCechaSlownik = new ComboBox
            {
                Location = new Point(62, 26),
                Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _txtCechaWartosc = new TextBox { Location = new Point(365, 26), Width = 170 };

            var btnZapiszCecheProd = new Button { Text = "Dodaj / Zapisz wartość", Location = new Point(10, 70), Width = 175, Height = 32 };
            var btnUsunCecheProd = new Button { Text = "Usuń z produktu", Location = new Point(195, 70), Width = 135, Height = 32 };
            var btnCzyscCecheProd = new Button { Text = "Wyczyść", Location = new Point(340, 70), Width = 95, Height = 32 };

            btnZapiszCecheProd.Click += (_, _) => Wykonaj(() =>
            {
                if (_cbCechaProdukt.SelectedItem is not ProduktBazowy prod)
                    throw new ArgumentException("Wybierz produkt.");
                if (_cbCechaSlownik.SelectedItem is not CechaTechniczna cecha)
                    throw new ArgumentException("Wybierz cechę ze słownika.");
                _cechaRepo.ZapiszCecheProduktu(prod.Id, cecha.Id, _txtCechaWartosc.Text);
                OdswiezCechyProduktu();
            });
            btnUsunCecheProd.Click += (_, _) => Wykonaj(() =>
            {
                if (_cbCechaProdukt.SelectedItem is not ProduktBazowy prod || _wybranaCechaProduktuId == 0)
                    throw new ArgumentException("Wybierz cechę produktu do usunięcia.");
                if (MessageBox.Show("Usunąć wybraną cechę z tego produktu?", "Potwierdzenie", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _cechaRepo.UsunCecheProduktu(prod.Id, _wybranaCechaProduktuId);
                    OdswiezCechyProduktu();
                }
            });
            btnCzyscCecheProd.Click += (_, _) => WyczyscCecheProduktu();

            bottomLeft.Controls.AddRange(new Control[]
            {
        Lbl("Cecha:", 10, 29), _cbCechaSlownik,
        Lbl("Wartość:", 302, 29), _txtCechaWartosc,
        btnZapiszCecheProd, btnUsunCecheProd, btnCzyscCecheProd
            });

            leftPanel.Controls.Add(_dgvProduktCechy);
            leftPanel.Controls.Add(topLeft);
            leftPanel.Controls.Add(bottomLeft);

            // --- PRAWA STRONA: słownik cech technicznych ---
            var rightPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(6, 0, 0, 0) };

            var topRight = new Panel { Dock = DockStyle.Top, Height = 46 };
            topRight.Controls.Add(Lbl("Słownik dostępnych cech technicznych", 10, 13));

            _dgvSlownikCech = NowyGrid();
            _dgvSlownikCech.DataBindingComplete += (_, _) =>
            {
                UkryjKolumne(_dgvSlownikCech, "Etykieta");
                UstawNaglowek(_dgvSlownikCech, "Id", "ID");
                UstawNaglowek(_dgvSlownikCech, "NazwaCechy", "Nazwa cechy");
                UstawNaglowek(_dgvSlownikCech, "Jednostka", "Jednostka");
            };
            _dgvSlownikCech.SelectionChanged += (_, _) =>
            {
                if (_dgvSlownikCech.CurrentRow?.DataBoundItem is not CechaTechniczna c) return;
                _wybranaDefCechyId = c.Id;
                _txtSlownikCechaNazwa.Text = c.NazwaCechy;
                _txtSlownikCechaJedn.Text = c.Jednostka ?? string.Empty;
            };

            var bottomRight = new GroupBox
            {
                Text = "Zarządzanie słownikiem cech",
                Dock = DockStyle.Bottom,
                Height = 125
            };
            _txtSlownikCechaNazwa = new TextBox { Location = new Point(62, 26), Width = 155 };
            _txtSlownikCechaJedn = new TextBox { Location = new Point(292, 26), Width = 90 };

            var btnDodajDef = new Button { Text = "Dodaj", Location = new Point(10, 70), Width = 80, Height = 32 };
            var btnZapiszDef = new Button { Text = "Zapisz", Location = new Point(98, 70), Width = 80, Height = 32 };
            var btnUsunDef = new Button { Text = "Usuń", Location = new Point(186, 70), Width = 80, Height = 32 };
            var btnCzyscDef = new Button { Text = "Wyczyść", Location = new Point(274, 70), Width = 85, Height = 32 };

            btnDodajDef.Click += (_, _) => Wykonaj(() =>
            {
                _cechaRepo.Dodaj(new CechaTechniczna
                {
                    NazwaCechy = _txtSlownikCechaNazwa.Text,
                    Jednostka = _txtSlownikCechaJedn.Text
                });
                WyczyscDefCechy();
                OdswiezSlownikCech();
            });
            btnZapiszDef.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranaDefCechyId == 0)
                    throw new ArgumentException("Najpierw wybierz cechę ze słownika.");
                _cechaRepo.Aktualizuj(new CechaTechniczna
                {
                    Id = _wybranaDefCechyId,
                    NazwaCechy = _txtSlownikCechaNazwa.Text,
                    Jednostka = _txtSlownikCechaJedn.Text
                });
                OdswiezSlownikCech();
            });
            btnUsunDef.Click += (_, _) => Wykonaj(() =>
            {
                if (_wybranaDefCechyId == 0) return;
                if (MessageBox.Show("Usunąć wybraną cechę ze słownika?", "Potwierdzenie", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _cechaRepo.Usun(_wybranaDefCechyId);
                    WyczyscDefCechy();
                    OdswiezSlownikCech();
                }
            });
            btnCzyscDef.Click += (_, _) => WyczyscDefCechy();

            bottomRight.Controls.AddRange(new Control[]
            {
        Lbl("Nazwa:", 10, 29), _txtSlownikCechaNazwa,
        Lbl("Jednostka:", 225, 29), _txtSlownikCechaJedn,
        btnDodajDef, btnZapiszDef, btnUsunDef, btnCzyscDef
            });

            rightPanel.Controls.Add(_dgvSlownikCech);
            rightPanel.Controls.Add(topRight);
            rightPanel.Controls.Add(bottomRight);

            layout.Controls.Add(leftPanel, 0, 0);
            layout.Controls.Add(rightPanel, 1, 0);
            page.Controls.Add(layout);
            return page;
        }

        // ==================== ODŚWIEŻANIE ====================
        private void OdswiezWszystko()
        {
            var kat = _slownikRepo.PobierzKategorie();
            var filtrKat = new List<Kategoria> { new() { Id = 0, Nazwa = "(Wszystkie)" } };
            filtrKat.AddRange(kat);
            _cbFiltrKat.DataSource = filtrKat; _cbFiltrKat.DisplayMember = "Nazwa"; _cbFiltrKat.ValueMember = "Id";
            _cbProdKat.DataSource = new List<Kategoria>(kat); _cbProdKat.DisplayMember = "Nazwa"; _cbProdKat.ValueMember = "Id";

            var producenci = _slownikRepo.PobierzProducentow();
            _cbProdProd.DataSource = new List<Producent>(producenci); _cbProdProd.DisplayMember = "Nazwa"; _cbProdProd.ValueMember = "Id";
            _cbPzProd.DataSource = new List<Producent>(producenci); _cbPzProd.DisplayMember = "Nazwa"; _cbPzProd.ValueMember = "Id";

            var lokalizacje = _slownikRepo.PobierzLokalizacje();
            _cbStanLok.DataSource = new List<LokalizacjaMagazynowa>(lokalizacje); _cbStanLok.DisplayMember = "Kod"; _cbStanLok.ValueMember = "Id";
            _cbPzLok.DataSource = new List<LokalizacjaMagazynowa>(lokalizacje); _cbPzLok.DisplayMember = "Kod"; _cbPzLok.ValueMember = "Id";

            OdswiezSlownikCech();
            OdswiezProdukty();
            OdswiezStany();
            OdswiezKlientow();
            OdswiezZamowienia();
            _dgvDostawy.DataSource = _dostawaRepo.PobierzWszystkie();
        }

        private void OdswiezProdukty()
        {
            int? idKat = (_cbFiltrKat.SelectedItem as Kategoria)?.Id;
            var lista = _produktRepo.PobierzFiltrowane(_txtSzukajProd.Text, idKat);
            _dgvProdukty.DataSource = lista;

            var wszystkie = _produktRepo.PobierzWszystkie();
            _cbStanProd.DataSource = new List<ProduktBazowy>(wszystkie); _cbStanProd.DisplayMember = "Nazwa"; _cbStanProd.ValueMember = "Id";
            _cbNoweZamProd.DataSource = new List<ProduktBazowy>(wszystkie); _cbNoweZamProd.DisplayMember = "Nazwa"; _cbNoweZamProd.ValueMember = "Id";
            _cbPzProdukt.DataSource = new List<ProduktBazowy>(wszystkie); _cbPzProdukt.DisplayMember = "Nazwa"; _cbPzProdukt.ValueMember = "Id";

            int? idProdCechy = (_cbCechaProdukt.SelectedItem as ProduktBazowy)?.Id;
            _cbCechaProdukt.DisplayMember = "Nazwa";
            _cbCechaProdukt.ValueMember = "Id";
            _cbCechaProdukt.DataSource = new List<ProduktBazowy>(wszystkie);
            if (idProdCechy.HasValue && wszystkie.Any(p => p.Id == idProdCechy.Value))
                _cbCechaProdukt.SelectedValue = idProdCechy.Value;
            OdswiezCechyProduktu();
        }

        private void OdswiezStany() => _dgvStany.DataSource = _stanRepo.PobierzFiltrowane(_chkTylkoBraki.Checked);

        private void OdswiezKlientow()
        {
            var klienci = _klientRepo.PobierzWszystkie();
            _dgvKlienci.DataSource = klienci;
            _cbNoweZamKlient.DataSource = new List<KlientBazowy>(klienci);
            _cbNoweZamKlient.DisplayMember = "NazwaLubImie";
            _cbNoweZamKlient.ValueMember = "Id";
            OdswiezAdresyNowegoZamowienia();
        }

        private void OdswiezAdresyNowegoZamowienia()
        {
            if (_cbNoweZamKlient.SelectedItem is not KlientBazowy k)
            {
                _cbNoweZamAdres.DataSource = null;
                return;
            }
            var adresy = _klientRepo.PobierzAdresyKlienta(k.Id);
            _cbNoweZamAdres.DataSource = adresy;
            _cbNoweZamAdres.DisplayMember = "PobierzPodsumowanie";
            _cbNoweZamAdres.ValueMember = "Id";
        }

        private void OdswiezZamowienia() => _dgvZamowienia.DataSource = _zamowienieRepo.PobierzWszystkie();

        private static void Wykonaj(Action akcja)
        {
            try { akcja(); }
            catch (Exception ex) { PokazBlad(ex); }
        }

        private void OdswiezSlownikCech()
        {
            int? idWybranej = (_cbCechaSlownik.SelectedItem as CechaTechniczna)?.Id;
            var cechy = _cechaRepo.PobierzWszystkie();

            _dgvSlownikCech.DataSource = cechy;
            _cbCechaSlownik.DisplayMember = "Etykieta";
            _cbCechaSlownik.ValueMember = "Id";
            _cbCechaSlownik.DataSource = new List<CechaTechniczna>(cechy);

            if (idWybranej.HasValue && cechy.Any(c => c.Id == idWybranej.Value))
                _cbCechaSlownik.SelectedValue = idWybranej.Value;
            if (cechy.Count == 0)
                WyczyscDefCechy();

            OdswiezCechyProduktu();
        }

        private void OdswiezCechyProduktu()
        {
            if (_cbCechaProdukt.SelectedItem is not ProduktBazowy prod)
            {
                _dgvProduktCechy.DataSource = null;
                WyczyscCecheProduktu();
                return;
            }

            var lista = _cechaRepo.PobierzCechyProduktu(prod.Id);
            _dgvProduktCechy.DataSource = lista;
            if (lista.Count == 0)
                WyczyscCecheProduktu();
        }

        private void WyczyscCecheProduktu()
        {
            _wybranaCechaProduktuId = 0;
            _txtCechaWartosc.Clear();
        }

        private void WyczyscDefCechy()
        {
            _wybranaDefCechyId = 0;
            _txtSlownikCechaNazwa.Clear();
            _txtSlownikCechaJedn.Clear();
        }

        private static void UkryjKolumne(DataGridView grid, string nazwa)
        {
            if (grid.Columns.Contains(nazwa))
                grid.Columns[nazwa].Visible = false;
        }

        private static void UstawNaglowek(DataGridView grid, string nazwa, string tekst)
        {
            if (grid.Columns.Contains(nazwa))
                grid.Columns[nazwa].HeaderText = tekst;
        }
    }
}
