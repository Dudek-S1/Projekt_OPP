
using Pro.Data;
using Projekt_OPP.Data;
using Projekt_OPP.Models;
using System;
using System.Collections.Generic;

namespace Projekt_OPP.Data;

public class StanMagazynowyRepository : IRepository<StanMagazynowy>
{
    private readonly DatabaseContext _db;
    public StanMagazynowyRepository(DatabaseContext db) => _db = db;

    public List<StanMagazynowy> PobierzWszystkie() => PobierzFiltrowane(false);

    public List<StanMagazynowy> PobierzFiltrowane(bool tylkoPonizejMin)
    {
        var lista = new List<StanMagazynowy>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT s.id_stanu, s.id_produktu, s.id_lokalizacji, s.ilosc, s.data_ostatniej_zmiany,
                   p.nazwa AS nazwa_produktu, p.sku, p.stan_minimalny,
                   (l.sektor || '-' || l.regal || '-' || l.polka) AS kod_lokalizacji
            FROM Stany_Magazynowe s
            JOIN Produkty p ON p.id_produktu = s.id_produktu
            JOIN Lokalizacje_Magazynowe l ON l.id_lokalizacji = s.id_lokalizacji " +
            (tylkoPonizejMin ? "WHERE s.ilosc < p.stan_minimalny " : "") +
            "ORDER BY p.nazwa, kod_lokalizacji;";

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new StanMagazynowy
            {
                Id = Convert.ToInt32(r["id_stanu"]),
                IdProduktu = Convert.ToInt32(r["id_produktu"]),
                IdLokalizacji = Convert.ToInt32(r["id_lokalizacji"]),
                Ilosc = Convert.ToInt32(r["ilosc"]),
                DataOstatniejZmiany = Convert.ToString(r["data_ostatniej_zmiany"]) ?? string.Empty,
                NazwaProduktu = Convert.ToString(r["nazwa_produktu"]) ?? string.Empty,
                Sku = Convert.ToString(r["sku"]) ?? string.Empty,
                StanMinimalny = Convert.ToInt32(r["stan_minimalny"]),
                KodLokalizacji = Convert.ToString(r["kod_lokalizacji"]) ?? string.Empty
            });
        }
        return lista;
    }

    public StanMagazynowy? PobierzPoId(int id)
        => PobierzWszystkie().Find(s => s.Id == id);

    public int Dodaj(StanMagazynowy s)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Stany_Magazynowe (id_produktu, id_lokalizacji, ilosc, data_ostatniej_zmiany)
            VALUES (@p, @l, @i, CURRENT_TIMESTAMP);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@p", s.IdProduktu);
        cmd.Parameters.AddWithValue("@l", s.IdLokalizacji);
        cmd.Parameters.AddWithValue("@i", s.Ilosc);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Aktualizuj(StanMagazynowy s)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Stany_Magazynowe
            SET id_produktu = @p, id_lokalizacji = @l, ilosc = @i, data_ostatniej_zmiany = CURRENT_TIMESTAMP
            WHERE id_stanu = @id;";
        cmd.Parameters.AddWithValue("@id", s.Id);
        cmd.Parameters.AddWithValue("@p", s.IdProduktu);
        cmd.Parameters.AddWithValue("@l", s.IdLokalizacji);
        cmd.Parameters.AddWithValue("@i", s.Ilosc);
        cmd.ExecuteNonQuery();
    }

    public void Usun(int id)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Stany_Magazynowe WHERE id_stanu = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}