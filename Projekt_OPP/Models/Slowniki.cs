using Projekt_OPP.Models;
using System;

namespace Projekt_OPP.Models;

public class Kategoria : EncjaBazowa
{
    public string Nazwa { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public override string PobierzPodsumowanie() => Nazwa;
}

public class Producent : EncjaBazowa
{
    public string Nazwa { get; set; } = string.Empty;
    public string Kraj { get; set; } = "Polska";
    public string? EmailKontaktowy { get; set; }
    public string? Telefon { get; set; }
    public override string PobierzPodsumowanie() => Nazwa;
}

public class LokalizacjaMagazynowa : EncjaBazowa
{
    public string Sektor { get; set; } = string.Empty;
    public string Regal { get; set; } = string.Empty;
    public string Polka { get; set; } = string.Empty;
    public string? OpisLokalizacji { get; set; }
    public string Kod => $"{Sektor}-{Regal}-{Polka}";
    public override string PobierzPodsumowanie() => $"{Kod} ({OpisLokalizacji})";
}

public class StanMagazynowy : EncjaBazowa
{
    private int _ilosc;

    public int IdProduktu { get; set; }
    public int IdLokalizacji { get; set; }
    public string NazwaProduktu { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string KodLokalizacji { get; set; } = string.Empty;
    public int StanMinimalny { get; set; }
    public string DataOstatniejZmiany { get; set; } = string.Empty;

    public int Ilosc
    {
        get => _ilosc;
        set
        {
            if (value < 0)
                throw new ArgumentException("Ilość na stanie nie może być ujemna.");
            _ilosc = value;
        }
    }

    public bool CzyPonizejMinimum => Ilosc < StanMinimalny;

    public override string PobierzPodsumowanie()
        => $"{Sku} @ {KodLokalizacji}: {Ilosc} szt.";
}

public class Adres : EncjaBazowa
{
    public int IdKlienta { get; set; }
    public string Ulica { get; set; } = string.Empty;
    public string KodPocztowy { get; set; } = string.Empty;
    public string Miasto { get; set; } = string.Empty;
    public string Kraj { get; set; } = "Polska";

    public override string PobierzPodsumowanie()
        => $"{Ulica}, {KodPocztowy} {Miasto}";
}