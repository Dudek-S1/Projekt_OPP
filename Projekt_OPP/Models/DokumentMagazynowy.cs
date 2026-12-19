using Projekt_OPP.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Projekt_OPP.Models;

public abstract class DokumentMagazynowy : EncjaBazowa
{
    public string NumerDokumentu { get; set; } = string.Empty;
    public DateTime DataDokumentu { get; set; } = DateTime.Now;

    public abstract decimal ObliczWartoscNetto();
}

public class PozycjaZamowienia
{
    private int _ilosc;
    private decimal _cenaJednostkowaNetto;

    public int IdPozycji { get; set; }
    public int IdZamowienia { get; set; }
    public int IdProduktu { get; set; }

    public int Ilosc
    {
        get => _ilosc;
        set
        {
            if (value <= 0) throw new ArgumentException("Ilość musi być większa od 0.");
            _ilosc = value;
        }
    }

    public decimal CenaJednostkowaNetto
    {
        get => _cenaJednostkowaNetto;
        set
        {
            if (value <= 0) throw new ArgumentException("Cena musi być większa od 0.");
            _cenaJednostkowaNetto = value;
        }
    }

    public decimal WartoscNetto => Ilosc * CenaJednostkowaNetto;
}

public class PozycjaDostawy
{
    private int _iloscPrzyjeta;
    private decimal _cenaZakupuNetto;

    public int IdPozycjiDostawy { get; set; }
    public int IdDostawy { get; set; }
    public int IdProduktu { get; set; }
    public int IdLokalizacji { get; set; }

    public int IloscPrzyjeta
    {
        get => _iloscPrzyjeta;
        set
        {
            if (value <= 0) throw new ArgumentException("Ilość przyjęta musi być większa od 0.");
            _iloscPrzyjeta = value;
        }
    }

    public decimal CenaZakupuNetto
    {
        get => _cenaZakupuNetto;
        set
        {
            if (value <= 0) throw new ArgumentException("Cena zakupu musi być większa od 0.");
            _cenaZakupuNetto = value;
        }
    }

    public decimal WartoscNetto => IloscPrzyjeta * CenaZakupuNetto;
}

public class Zamowienie : DokumentMagazynowy
{
    public int IdKlienta { get; set; }
    public int IdAdresuDostawy { get; set; }
    public string NazwaKlienta { get; set; } = string.Empty;
    public string TypKlienta { get; set; } = string.Empty;
    public string AdresPelny { get; set; } = string.Empty;
    public string StatusZamowienia { get; set; } = "NOWE";
    public decimal KosztWysylki { get; set; }
    public decimal SumaPozycjiNetto { get; set; }
    public decimal RabatNetto { get; set; }
    public List<PozycjaZamowienia> Pozycje { get; } = new();

    public decimal WartoscKoncowaNetto => ObliczWartoscNetto();

    public override decimal ObliczWartoscNetto()
    {
        decimal baza = Pozycje.Count > 0 ? Pozycje.Sum(p => p.WartoscNetto) : SumaPozycjiNetto;
        return Math.Round(Math.Max(0m, baza - RabatNetto) + KosztWysylki, 2);
    }

    public override string PobierzPodsumowanie()
        => $"Zamówienie #{Id} | {NazwaKlienta} | {StatusZamowienia} | {WartoscKoncowaNetto:F2} zł netto";
}

public class DostawaPZ : DokumentMagazynowy
{
    public int IdProducenta { get; set; }
    public string NazwaProducenta { get; set; } = string.Empty;
    public string? Uwagi { get; set; }
    public decimal SumaPozycjiNetto { get; set; }
    public List<PozycjaDostawy> Pozycje { get; } = new();

    public decimal WartoscDostawyNetto => ObliczWartoscNetto();

    public override decimal ObliczWartoscNetto()
        => Pozycje.Count > 0 ? Pozycje.Sum(p => p.WartoscNetto) : SumaPozycjiNetto;

    public override string PobierzPodsumowanie()
        => $"{NumerDokumentu} | {NazwaProducenta} | {DataDokumentu:yyyy-MM-dd} | {WartoscDostawyNetto:F2} zł";
}