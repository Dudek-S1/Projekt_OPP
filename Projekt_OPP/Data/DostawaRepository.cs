using System;
using System.Collections.Generic;
using System.Globalization;
using Projekt_OPP.Models;

namespace Projekt_OPP.Data;

public class DostawaRepository
{
    private readonly DatabaseContext _db;
    public DostawaRepository(DatabaseContext db) => _db = db;

    public List<DostawaPZ> PobierzWszystkie()
    {
        var lista = new List<DostawaPZ>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT d.id_dostawy, d.id_producenta, d.numer_pz, d.data_przyjecia, d.uwagi,
                   pr.nazwa AS nazwa_producenta,
                   COALESCE((SELECT SUM(pd.ilosc_przyjeta * pd.cena_zakupu_netto)
                             FROM Pozycje_Dostawy pd
                             WHERE pd.id_dostawy = d.id_dostawy), 0) AS suma_poz
            FROM Dostawy_PZ d
            JOIN Producenci pr ON pr.id_producenta = d.id_producenta
            ORDER BY d.id_dostawy DESC;";

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            DateTime.TryParse(Convert.ToString(r["data_przyjecia"]), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt);
            lista.Add(new DostawaPZ
            {
                Id = Convert.ToInt32(r["id_dostawy"]),
                IdProducenta = Convert.ToInt32(r["id_producenta"]),
                NumerDokumentu = Convert.ToString(r["numer_pz"]) ?? string.Empty,
                DataDokumentu = dt == DateTime.MinValue ? DateTime.Now : dt,
                Uwagi = DatabaseContext.PobierzTekstLubNull(r, "uwagi"),
                NazwaProducenta = Convert.ToString(r["nazwa_producenta"]) ?? string.Empty,
                SumaPozycjiNetto = DatabaseContext.PobierzDecimal(r, "suma_poz")
            });
        }
        return lista;
    }

    public int PrzyjmijDostaweZPozycja(
        int idProducenta, string numerPz, DateTime dataPrzyjecia, string? uwagi,
        int idProduktu, int idLokalizacji, int ilosc, decimal cenaZakupu)
    {
        if (string.IsNullOrWhiteSpace(numerPz)) throw new ArgumentException("Numer PZ jest wymagany.");
        if (ilosc <= 0) throw new ArgumentException("Ilość musi być większa od 0.");
        if (cenaZakupu <= 0) throw new ArgumentException("Cena zakupu musi być większa od 0.");

        using var conn = _db.UtworzPolaczenie();
        using var tx = conn.BeginTransaction();

        int idDostawy;
        using (var cmdD = conn.CreateCommand())
        {
            cmdD.Transaction = tx;
            cmdD.CommandText = @"
                INSERT INTO Dostawy_PZ (id_producenta, numer_pz, data_przyjecia, uwagi)
                VALUES (@prod, @nr, @data, @uwagi);
                SELECT last_insert_rowid();";
            cmdD.Parameters.AddWithValue("@prod", idProducenta);
            cmdD.Parameters.AddWithValue("@nr", numerPz.Trim());
            cmdD.Parameters.AddWithValue("@data", dataPrzyjecia.ToString("yyyy-MM-dd"));
            cmdD.Parameters.AddWithValue("@uwagi", string.IsNullOrWhiteSpace(uwagi) ? DBNull.Value : uwagi.Trim());
            idDostawy = Convert.ToInt32(cmdD.ExecuteScalar());
        }

        using (var cmdPoz = conn.CreateCommand())
        {
            cmdPoz.Transaction = tx;
            cmdPoz.CommandText = @"
                INSERT INTO Pozycje_Dostawy (id_dostawy, id_produktu, id_lokalizacji, ilosc_przyjeta, cena_zakupu_netto)
                VALUES (@d, @p, @l, @i, @cena);";
            cmdPoz.Parameters.AddWithValue("@d", idDostawy);
            cmdPoz.Parameters.AddWithValue("@p", idProduktu);
            cmdPoz.Parameters.AddWithValue("@l", idLokalizacji);
            cmdPoz.Parameters.AddWithValue("@i", ilosc);
            cmdPoz.Parameters.AddWithValue("@cena", cenaZakupu);
            cmdPoz.ExecuteNonQuery();
        }

        using (var cmdStan = conn.CreateCommand())
        {
            cmdStan.Transaction = tx;
            cmdStan.CommandText = @"
                INSERT INTO Stany_Magazynowe (id_produktu, id_lokalizacji, ilosc, data_ostatniej_zmiany)
                VALUES (@p, @l, @i, CURRENT_TIMESTAMP)
                ON CONFLICT(id_produktu, id_lokalizacji)
                DO UPDATE SET ilosc = ilosc + excluded.ilosc, data_ostatniej_zmiany = CURRENT_TIMESTAMP;";
            cmdStan.Parameters.AddWithValue("@p", idProduktu);
            cmdStan.Parameters.AddWithValue("@l", idLokalizacji);
            cmdStan.Parameters.AddWithValue("@i", ilosc);
            cmdStan.ExecuteNonQuery();
        }

        tx.Commit();
        return idDostawy;
    }
}