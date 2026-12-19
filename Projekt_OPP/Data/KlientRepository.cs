
using Microsoft.Data.Sqlite;
using Pro.Data;
using Projekt_OPP.Data;
using Projekt_OPP.Models;
using System;
using System.Collections.Generic;

namespace Projekt_OPP.Data;

public class KlientRepository : IRepository<KlientBazowy>
{
    private readonly DatabaseContext _db;
    public KlientRepository(DatabaseContext db) => _db = db;

    public List<KlientBazowy> PobierzWszystkie()
    {
        var lista = new List<KlientBazowy>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id_klienta, nazwa_lub_imie, nip, email, telefon, typ_klienta FROM Klienci ORDER BY id_klienta;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(Mapuj(r));
        return lista;
    }

    public KlientBazowy? PobierzPoId(int id)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id_klienta, nazwa_lub_imie, nip, email, telefon, typ_klienta FROM Klienci WHERE id_klienta = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Mapuj(r) : null;
    }

    public int Dodaj(KlientBazowy k)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Klienci (nazwa_lub_imie, nip, email, telefon, typ_klienta)
            VALUES (@nazwa, @nip, @email, @tel, @typ);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@nazwa", k.NazwaLubImie);
        cmd.Parameters.AddWithValue("@nip", (object?)k.Nip ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", k.Email);
        cmd.Parameters.AddWithValue("@tel", (object?)k.Telefon ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@typ", k.TypKlienta);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Aktualizuj(KlientBazowy k)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Klienci
            SET nazwa_lub_imie = @nazwa, nip = @nip, email = @email, telefon = @tel, typ_klienta = @typ
            WHERE id_klienta = @id;";
        cmd.Parameters.AddWithValue("@id", k.Id);
        cmd.Parameters.AddWithValue("@nazwa", k.NazwaLubImie);
        cmd.Parameters.AddWithValue("@nip", (object?)k.Nip ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", k.Email);
        cmd.Parameters.AddWithValue("@tel", (object?)k.Telefon ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@typ", k.TypKlienta);
        cmd.ExecuteNonQuery();
    }

    public void Usun(int id)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Klienci WHERE id_klienta = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Adres> PobierzAdresyKlienta(int idKlienta)
    {
        var lista = new List<Adres>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id_adresu, id_klienta, ulica, kod_pocztowy, miasto, kraj FROM Adresy WHERE id_klienta = @id ORDER BY id_adresu;";
        cmd.Parameters.AddWithValue("@id", idKlienta);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            lista.Add(new Adres
            {
                Id = r.GetInt32(0),
                IdKlienta = r.GetInt32(1),
                Ulica = r.GetString(2),
                KodPocztowy = r.GetString(3),
                Miasto = r.GetString(4),
                Kraj = r.GetString(5)
            });
        }
        return lista;
    }

    public int DodajAdres(Adres a)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Adresy (id_klienta, ulica, kod_pocztowy, miasto, kraj)
            VALUES (@idk, @ulica, @kod, @miasto, @kraj);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@idk", a.IdKlienta);
        cmd.Parameters.AddWithValue("@ulica", a.Ulica.Trim());
        cmd.Parameters.AddWithValue("@kod", a.KodPocztowy.Trim());
        cmd.Parameters.AddWithValue("@miasto", a.Miasto.Trim());
        cmd.Parameters.AddWithValue("@kraj", string.IsNullOrWhiteSpace(a.Kraj) ? "Polska" : a.Kraj.Trim());
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static KlientBazowy Mapuj(SqliteDataReader r)
    {
        return KlientFactory.Utworz(
            Convert.ToInt32(r["id_klienta"]),
            Convert.ToString(r["typ_klienta"]) ?? "DETAL",
            Convert.ToString(r["nazwa_lub_imie"]) ?? string.Empty,
            DatabaseContext.PobierzTekstLubNull(r, "nip"),
            Convert.ToString(r["email"]) ?? string.Empty,
            DatabaseContext.PobierzTekstLubNull(r, "telefon")
        );
    }
}