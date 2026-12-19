using Projekt_OPP.Models;
using System;

namespace Projekt_OPP.Models;

public abstract class ProduktBazowy : EncjaBazowa
{
    private string _nazwa = string.Empty;
    private string _sku = string.Empty;
    private decimal _cenaZakupuNetto;
    private decimal _cenaSprzedazyNetto;
    private int _stanMinimalny;
    private decimal _wagaKg;

    public int IdKategorii { get; set; }
    public int IdProducenta { get; set; }
    public bool Aktywny { get; set; } = true;

    public string NazwaKategorii { get; set; } = string.Empty;
    public string NazwaProducenta { get; set; } = string.Empty;
    public int LacznyStan { get; set; }

    public string Nazwa
    {
        get => _nazwa;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nazwa produktu nie może być pusta.");
            _nazwa = value.Trim();
        }
    }

    public string Sku
    {
        get => _sku;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kod SKU jest wymagany.");
            _sku = value.Trim().ToUpperInvariant();
        }
    }

    public decimal CenaZakupuNetto
    {
        get => _cenaZakupuNetto;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Cena zakupu musi być większa od 0.");
            _cenaZakupuNetto = Math.Round(value, 2);
        }
    }

    public decimal CenaSprzedazyNetto
    {
        get => _cenaSprzedazyNetto;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Cena sprzedaży musi być większa od 0.");
            if (value < _cenaZakupuNetto)
                throw new ArgumentException("Cena sprzedaży nie może być niższa niż cena zakupu.");
            _cenaSprzedazyNetto = Math.Round(value, 2);
        }
    }

    public int StanMinimalny
    {
        get => _stanMinimalny;
        set
        {
            if (value < 0)
                throw new ArgumentException("Stan minimalny nie może być ujemny.");
            _stanMinimalny = value;
        }
    }

    public decimal WagaKg
    {
        get => _wagaKg;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Waga musi być większa od 0.");
            _wagaKg = Math.Round(value, 3);
        }
    }

    public string TypAsortymentu => PobierzTypAsortymentu();
    public decimal MarzaNetto => CenaSprzedazyNetto - CenaZakupuNetto;
    public decimal CenaBrutto => ObliczCeneBrutto();
    public bool CzyNiskiStan => LacznyStan < StanMinimalny;

    protected ProduktBazowy(
        int id, int idKategorii, int idProducenta,
        string nazwa, string sku,
        decimal cenaZakupuNetto, decimal cenaSprzedazyNetto,
        int stanMinimalny, decimal wagaKg, bool aktywny)
    {
        Id = id;
        IdKategorii = idKategorii;
        IdProducenta = idProducenta;
        Nazwa = nazwa;
        Sku = sku;
        CenaZakupuNetto = cenaZakupuNetto;
        CenaSprzedazyNetto = cenaSprzedazyNetto;
        StanMinimalny = stanMinimalny;
        WagaKg = wagaKg;
        Aktywny = aktywny;
    }

    public abstract string PobierzTypAsortymentu();

    public virtual bool CzyWymagaSpecjalnegoSkladowania() => false;

    public virtual decimal ObliczCeneBrutto(decimal stawkaVat = 0.23m)
        => Math.Round(CenaSprzedazyNetto * (1 + stawkaVat), 2);

    public override string PobierzPodsumowanie()
        => $"[{Sku}] {Nazwa} | {TypAsortymentu} | Netto: {CenaSprzedazyNetto:F2} zł | Stan: {LacznyStan} szt.";
}

public class ElementWentylacyjny : ProduktBazowy
{
    public ElementWentylacyjny(int id, int idKat, int idProd, string nazwa, string sku,
        decimal cenaZak, decimal cenaSprz, int stanMin, decimal waga, bool aktywny)
        : base(id, idKat, idProd, nazwa, sku, cenaZak, cenaSprz, stanMin, waga, aktywny) { }

    public override string PobierzTypAsortymentu() => "Wentylacja / Spiro";

    public override bool CzyWymagaSpecjalnegoSkladowania()
        => WagaKg >= 1.5m || Nazwa.Contains("Spiro", StringComparison.OrdinalIgnoreCase);
}

public class ElementKominowy : ProduktBazowy
{
    public ElementKominowy(int id, int idKat, int idProd, string nazwa, string sku,
        decimal cenaZak, decimal cenaSprz, int stanMin, decimal waga, bool aktywny)
        : base(id, idKat, idProd, nazwa, sku, cenaZak, cenaSprz, stanMin, waga, aktywny) { }

    public override string PobierzTypAsortymentu() => "System kominowy";

    public override bool CzyWymagaSpecjalnegoSkladowania() => true;
}

public class WyrobMetalowy : ProduktBazowy
{
    public WyrobMetalowy(int id, int idKat, int idProd, string nazwa, string sku,
        decimal cenaZak, decimal cenaSprz, int stanMin, decimal waga, bool aktywny)
        : base(id, idKat, idProd, nazwa, sku, cenaZak, cenaSprz, stanMin, waga, aktywny) { }

    public override string PobierzTypAsortymentu() => "Wyrób metalowy / akcesoria";
}