using System;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Projekt_OPP.Data;

public class DatabaseContext
{
    public string SciezkaBazy { get; }
    private readonly string _connectionString;

    public DatabaseContext(string nazwaPliku = "magazyn.db")
    {
        SciezkaBazy = Path.Combine(AppContext.BaseDirectory, nazwaPliku);
        _connectionString = $"Data Source={SciezkaBazy}";
    }

    public SqliteConnection UtworzPolaczenie()
    {
        var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();
        return conn;
    }

    public static decimal PobierzDecimal(SqliteDataReader reader, string kolumna)
        => Convert.ToDecimal(reader[kolumna], CultureInfo.InvariantCulture);

    public static string? PobierzTekstLubNull(SqliteDataReader reader, string kolumna)
    {
        int ordinal = reader.GetOrdinal(kolumna);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }
}