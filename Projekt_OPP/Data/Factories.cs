using Projekt_OPP.Models;
using System;

namespace Projekt_OPP.Data;

public static class ProduktFactory
{
    public static ProduktBazowy Utworz(
        int id, int idKategorii, int idProducenta,
        string nazwa, string sku,
        decimal cenaZakupuNetto, decimal cenaSprzedazyNetto,
        int stanMinimalny, decimal wagaKg, bool aktywny)
    {
        return idKategorii switch
        {
            1 or 2 => new ElementWentylacyjny(id, idKategorii, idProducenta, nazwa, sku,
                cenaZakupuNetto, cenaSprzedazyNetto, stanMinimalny, wagaKg, aktywny),
            3 or 4 or 5 => new ElementKominowy(id, idKategorii, idProducenta, nazwa, sku,
                cenaZakupuNetto, cenaSprzedazyNetto, stanMinimalny, wagaKg, aktywny),
            _ => new WyrobMetalowy(id, idKategorii, idProducenta, nazwa, sku,
                cenaZakupuNetto, cenaSprzedazyNetto, stanMinimalny, wagaKg, aktywny)
        };
    }
}

public static class KlientFactory
{
    public static KlientBazowy Utworz(
        int id, string typKlienta, string nazwaLubImie, string? nip, string email, string? telefon)
    {
        return typKlienta.ToUpperInvariant() switch
        {
            "DETAL" => new KlientDetaliczny(id, nazwaLubImie, nip, email, telefon),
            "INSTALATOR" => new KlientInstalator(id, nazwaLubImie, nip, email, telefon),
            "FIRMA" => new KlientFirma(id, nazwaLubImie, nip, email, telefon),
            _ => throw new ArgumentException($"Nieznany typ klienta: {typKlienta}")
        };
    }
}