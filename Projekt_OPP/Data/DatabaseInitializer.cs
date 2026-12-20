using Projekt_OPP.Data;
using System;
using System.IO;

namespace Projekt_OPP.Data;

public static class DatabaseInitializer
{
    public static void Inicjalizuj(DatabaseContext context)
    {
        bool czyNowaBaza = !File.Exists(context.SciezkaBazy);
        if (!czyNowaBaza) return;

        string schemaPath = Path.Combine(AppContext.BaseDirectory, "Sql", "schema.sql");
        string seedPath = Path.Combine(AppContext.BaseDirectory, "Sql", "seed.sql");

        if (!File.Exists(schemaPath) || !File.Exists(seedPath))
            throw new FileNotFoundException(
                "Nie znaleziono plików Sql/schema.sql lub Sql/seed.sql obok pliku .exe. " +
                "Ustaw 'Copy to Output Directory = PreserveNewest' w projekcie.");

        try
        {
            using var conn = context.UtworzPolaczenie();
            using var tx = conn.BeginTransaction();

            using (var cmdSchema = conn.CreateCommand())
            {
                cmdSchema.Transaction = tx;
                cmdSchema.CommandText = File.ReadAllText(schemaPath);
                cmdSchema.ExecuteNonQuery();
            }

            using (var cmdSeed = conn.CreateCommand())
            {
                cmdSeed.Transaction = tx;
                cmdSeed.CommandText = File.ReadAllText(seedPath);
                cmdSeed.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            if (File.Exists(context.SciezkaBazy))
                File.Delete(context.SciezkaBazy);
            throw;
        }
    }
}