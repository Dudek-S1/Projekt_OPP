using Projekt_OPP.Models;
using System;

namespace Projekt_OPP.Models;

public abstract class KlientBazowy : EncjaBazowa
{
    private string _nazwaLubImie = string.Empty;
    private string _email = string.Empty;
    private string? _nip;

    public string NazwaLubImie
    {
        get => _nazwaLubImie;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nazwa lub imię i nazwisko jest wymagane.");
            _nazwaLubImie = value.Trim();
        }
    }

    public string? Nip
    {
        get => _nip;
        set
        {
            string? wyczyszczony = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            WalidujNip(wyczyszczony);
            _nip = wyczyszczony;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Podaj poprawny adres e-mail.");
            _email = value.Trim();
        }
    }

    public string? Telefon { get; set; }

    public abstract string TypKlienta { get; }
    public abstract decimal StawkaRabatu { get; }

    protected KlientBazowy(int id, string nazwaLubImie, string? nip, string email, string? telefon)
    {
        Id = id;
        NazwaLubImie = nazwaLubImie;
        Nip = nip;
        Email = email;
        Telefon = string.IsNullOrWhiteSpace(telefon) ? null : telefon.Trim();
    }

    protected virtual void WalidujNip(string? nip) { }

    public abstract decimal ObliczRabat(decimal wartoscNetto);

    public override string PobierzPodsumowanie()
        => $"{NazwaLubImie} ({TypKlienta}, rabat {StawkaRabatu * 100:0}%)";
}

public class KlientDetaliczny : KlientBazowy
{
    public KlientDetaliczny(int id, string nazwa, string? nip, string email, string? telefon)
        : base(id, nazwa, nip, email, telefon) { }

    public override string TypKlienta => "DETAL";
    public override decimal StawkaRabatu => 0m;
    public override decimal ObliczRabat(decimal wartoscNetto) => 0m;
}

public class KlientInstalator : KlientBazowy
{
    public KlientInstalator(int id, string nazwa, string? nip, string email, string? telefon)
        : base(id, nazwa, nip, email, telefon) { }

    public override string TypKlienta => "INSTALATOR";
    public override decimal StawkaRabatu => 0.08m;

    protected override void WalidujNip(string? nip)
    {
        if (string.IsNullOrWhiteSpace(nip))
            throw new ArgumentException("Klient typu INSTALATOR musi posiadać numer NIP.");
    }

    public override decimal ObliczRabat(decimal wartoscNetto)
        => Math.Round(wartoscNetto * StawkaRabatu, 2);
}

public class KlientFirma : KlientBazowy
{
    public KlientFirma(int id, string nazwa, string? nip, string email, string? telefon)
        : base(id, nazwa, nip, email, telefon) { }

    public override string TypKlienta => "FIRMA";
    public override decimal StawkaRabatu => 0.12m;

    protected override void WalidujNip(string? nip)
    {
        if (string.IsNullOrWhiteSpace(nip))
            throw new ArgumentException("Klient typu FIRMA musi posiadać numer NIP.");
    }

    public override decimal ObliczRabat(decimal wartoscNetto)
        => Math.Round(wartoscNetto * StawkaRabatu, 2);
}