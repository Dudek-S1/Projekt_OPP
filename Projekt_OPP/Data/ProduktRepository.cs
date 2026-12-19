using Projekt_OPP.Models;
using Microsoft.Data.Sqlite;
using Pro.Data;
using Projekt_OPP.Data;
using Projekt_OPP.Models;
using System;
using System.Collections.Generic;

namespace Projekt_OPP.Data;

public class ProduktRepository : IRepository<ProduktBazowy>
{
    private readonly DatabaseContext _db;
    public ProduktRepository(DatabaseContext db) => _db = db;

    public List<ProduktBazowy> PobierzWszystkie() => PobierzFiltrowane(null, null);

    public List<ProduktBazowy> PobierzFiltrowane(string? szukaj, int? idKategorii)
    {
        var lista = new List<ProduktBazowy>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT p.id_produktu, p.id_kategorii, p.id_producenta, p.nazwa, p.sku,
                   p.cena_zakupu_netto, p.cena_sprzedazy_netto, p.stan_minimalny, p.waga_kg, p.aktywny,
                   k.nazwa AS nazwa_kategorii, pr.nazwa AS nazwa_producenta,
                   COALESCE((SELECT SUM(s.ilosc) FROM Stany_Magazynowe s WHERE s.id_produktu = p.id_produktu), 0) AS laczny_stan
            FROM Produkty p
            JOIN Kategorie k ON k.id_kategorii = p.id_kategorii
            JOIN Producenci pr ON pr.id_producenta = p.id_producenta
            WHERE (@szukaj IS NULL OR p.nazwa LIKE '%' || @szukaj || '%' OR p.sku LIKE '%' || @szukaj || '%')
              AND (@idKat IS NULL OR p.id_kategorii = @idKat)
            ORDER BY p.id_produktu;";

        cmd.Parameters.AddWithValue("@szukaj", string.IsNullOrWhiteSpace(szukaj) ? DBNull.Value : szukaj.Trim());
        cmd.Parameters.AddWithValue("@idKat", idKategorii.HasValue && idKategorii.Value > 0 ? idKategorii.Value : DBNull.Value);

        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(Mapuj(r));

        return lista;
    }

    public ProduktBazowy? PobierzPoId(int id)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT p.id_produktu, p.id_kategorii, p.id_producenta, p.nazwa, p.sku,
                   p.cena_zakupu_netto, p.cena_sprzedazy_netto, p.stan_minimalny, p.waga_kg, p.aktywny,
                   k.nazwa AS nazwa_kategorii, pr.nazwa AS nazwa_producenta,
                   COALESCE((SELECT SUM(s.ilosc) FROM Stany_Magazynowe s WHERE s.id_produktu = p.id_produktu), 0) AS laczny_stan
            FROM Produkty p
            JOIN Kategorie k ON k.id_kategorii = p.id_kategorii
            JOIN Producenci pr ON pr.id_producenta = p.id_producenta
            WHERE p.id_produktu = @id;";
        cmd.Parameters.AddWithValue("@id", id);

        using var r = cmd.ExecuteReader();
        return r.Read() ? Mapuj(r) : null;
    }

    public int Dodaj(ProduktBazowy p)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Produkty (id_kategorii, id_producenta, nazwa, sku, cena_zakupu_netto, cena_sprzedazy_netto, stan_minimalny, waga_kg, aktywny)
            VALUES (@kat, @prod, @nazwa, @sku, @czak, @csprz, @smin, @waga, @akt);
            SELECT last_insert_rowid();";
        WypelnijParametry(cmd, p);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Aktualizuj(ProduktBazowy p)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Produkty
            SET id_kategorii = @kat, id_producenta = @prod, nazwa = @nazwa, sku = @sku,
                cena_zakupu_netto = @czak, cena_sprzedazy_netto = @csprz,
                stan_minimalny = @smin, waga_kg = @waga, aktywny = @akt
            WHERE id_produktu = @id;";
        WypelnijParametry(cmd, p);
        cmd.Parameters.AddWithValue("@id", p.Id);
        cmd.ExecuteNonQuery();
    }

    public void Usun(int id)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Produkty WHERE id_produktu = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static void WypelnijParametry(SqliteCommand cmd, ProduktBazowy p)
    {
        cmd.Parameters.AddWithValue("@kat", p.IdKategorii);
        cmd.Parameters.AddWithValue("@prod", p.IdProducenta);
        cmd.Parameters.AddWithValue("@nazwa", p.Nazwa);
        cmd.Parameters.AddWithValue("@sku", p.Sku);
        cmd.Parameters.AddWithValue("@czak", p.CenaZakupuNetto);
        cmd.Parameters.AddWithValue("@csprz", p.CenaSprzedazyNetto);
        cmd.Parameters.AddWithValue("@smin", p.StanMinimalny);
        cmd.Parameters.AddWithValue("@waga", p.WagaKg);
        cmd.Parameters.AddWithValue("@akt", p.Aktywny ? 1 : 0);
    }

    private static ProduktBazowy Mapuj(SqliteDataReader r)
    {
        var p = ProduktFactory.Utworz(
            Convert.ToInt32(r["id_produktu"]),
            Convert.ToInt32(r["id_kategorii"]),
            Convert.ToInt32(r["id_producenta"]),
            Convert.ToString(r["nazwa"]) ?? string.Empty,
            Convert.ToString(r["sku"]) ?? string.Empty,
            DatabaseContext.PobierzDecimal(r, "cena_zakupu_netto"),
            DatabaseContext.PobierzDecimal(r, "cena_sprzedazy_netto"),
            Convert.ToInt32(r["stan_minimalny"]),
            DatabaseContext.PobierzDecimal(r, "waga_kg"),
            Convert.ToInt32(r["aktywny"]) == 1
        );
        p.NazwaKategorii = Convert.ToString(r["nazwa_kategorii"]) ?? string.Empty;
        p.NazwaProducenta = Convert.ToString(r["nazwa_producenta"]) ?? string.Empty;
        p.LacznyStan = Convert.ToInt32(r["laczny_stan"]);
        return p;
    }
}