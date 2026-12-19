using Projekt_OPP.Models;
using Pro.Data;
using System;
using System.Collections.Generic;

namespace Projekt_OPP.Data;

public class SlownikRepository
{
    private readonly DatabaseContext _db;
    public SlownikRepository(DatabaseContext db) => _db = db;

    public List<Kategoria> PobierzKategorie()
    {
        var lista = new List<Kategoria>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id_kategorii, nazwa, opis FROM Kategorie ORDER BY nazwa;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new Kategoria
            {
                Id = r.GetInt32(0),
                Nazwa = r.GetString(1),
                Opis = r.IsDBNull(2) ? null : r.GetString(2)
            });
        }
        return lista;
    }

    public List<Producent> PobierzProducentow()
    {
        var lista = new List<Producent>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id_producenta, nazwa, kraj, email_kontaktowy, telefon FROM Producenci ORDER BY nazwa;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new Producent
            {
                Id = r.GetInt32(0),
                Nazwa = r.GetString(1),
                Kraj = r.GetString(2),
                EmailKontaktowy = r.IsDBNull(3) ? null : r.GetString(3),
                Telefon = r.IsDBNull(4) ? null : r.GetString(4)
            });
        }
        return lista;
    }

    public List<LokalizacjaMagazynowa> PobierzLokalizacje()
    {
        var lista = new List<LokalizacjaMagazynowa>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id_lokalizacji, sektor, regal, polka, opis_lokalizacji FROM Lokalizacje_Magazynowe ORDER BY sektor, regal, polka;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new LokalizacjaMagazynowa
            {
                Id = r.GetInt32(0),
                Sektor = r.GetString(1),
                Regal = r.GetString(2),
                Polka = r.GetString(3),
                OpisLokalizacji = r.IsDBNull(4) ? null : r.GetString(4)
            });
        }
        return lista;
    }
}