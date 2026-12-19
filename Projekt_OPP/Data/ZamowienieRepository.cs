
using Pro.Data;
using Projekt_OPP.Data;
using Projekt_OPP.Models;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Projekt_OPP.Data;

public class ZamowienieRepository
{
    private readonly DatabaseContext _db;
    public ZamowienieRepository(DatabaseContext db) => _db = db;

    public List<Zamowienie> PobierzWszystkie()
    {
        var lista = new List<Zamowienie>();
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT z.id_zamowienia, z.id_klienta, z.id_adresu_dostawy, z.data_zlozenia,
                   z.status_zamowienia, z.koszt_wysylki,
                   k.nazwa_lub_imie, k.nip, k.email, k.telefon, k.typ_klienta,
                   (a.ulica || ', ' || a.kod_pocztowy || ' ' || a.miasto) AS adres_pelny,
                   COALESCE((SELECT SUM(pz.ilosc * pz.cena_jednostkowa_netto)
                             FROM Pozycje_Zamowienia pz
                             WHERE pz.id_zamowienia = z.id_zamowienia), 0) AS suma_poz
            FROM Zamowienia z
            JOIN Klienci k ON k.id_klienta = z.id_klienta
            JOIN Adresy a ON a.id_adresu = z.id_adresu_dostawy
            ORDER BY z.id_zamowienia DESC;";

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var klient = KlientFactory.Utworz(
                Convert.ToInt32(r["id_klienta"]),
                Convert.ToString(r["typ_klienta"]) ?? "DETAL",
                Convert.ToString(r["nazwa_lub_imie"]) ?? string.Empty,
                DatabaseContext.PobierzTekstLubNull(r, "nip"),
                Convert.ToString(r["email"]) ?? string.Empty,
                DatabaseContext.PobierzTekstLubNull(r, "telefon")
            );
            decimal sumaPoz = DatabaseContext.PobierzDecimal(r, "suma_poz");
            string dataTxt = Convert.ToString(r["data_zlozenia"]) ?? string.Empty;
            DateTime.TryParse(dataTxt, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt);

            lista.Add(new Zamowienie
            {
                Id = Convert.ToInt32(r["id_zamowienia"]),
                IdKlienta = klient.Id,
                IdAdresuDostawy = Convert.ToInt32(r["id_adresu_dostawy"]),
                NumerDokumentu = $"ZAM/{Convert.ToInt32(r["id_zamowienia"]):0000}",
                DataDokumentu = dt == DateTime.MinValue ? DateTime.Now : dt,
                StatusZamowienia = Convert.ToString(r["status_zamowienia"]) ?? "NOWE",
                KosztWysylki = DatabaseContext.PobierzDecimal(r, "koszt_wysylki"),
                NazwaKlienta = klient.NazwaLubImie,
                TypKlienta = klient.TypKlienta,
                AdresPelny = Convert.ToString(r["adres_pelny"]) ?? string.Empty,
                SumaPozycjiNetto = sumaPoz,
                RabatNetto = klient.ObliczRabat(sumaPoz)
            });
        }
        return lista;
    }

    public int UtworzZamowienieZPozycja(int idKlienta, int idAdresu, decimal kosztWysylki, int idProduktu, int ilosc)
    {
        if (ilosc <= 0) throw new ArgumentException("Ilość musi być większa od 0.");
        if (kosztWysylki < 0) throw new ArgumentException("Koszt wysyłki nie może być ujemny.");

        using var conn = _db.UtworzPolaczenie();
        using var tx = conn.BeginTransaction();

        decimal cenaNetto;
        using (var cmdCena = conn.CreateCommand())
        {
            cmdCena.Transaction = tx;
            cmdCena.CommandText = "SELECT cena_sprzedazy_netto FROM Produkty WHERE id_produktu = @p;";
            cmdCena.Parameters.AddWithValue("@p", idProduktu);
            var wynik = cmdCena.ExecuteScalar() ?? throw new InvalidOperationException("Nie znaleziono produktu.");
            cenaNetto = Convert.ToDecimal(wynik, CultureInfo.InvariantCulture);
        }

        int idStanu;
        using (var cmdStan = conn.CreateCommand())
        {
            cmdStan.Transaction = tx;
            cmdStan.CommandText = @"
                SELECT id_stanu FROM Stany_Magazynowe
                WHERE id_produktu = @p AND ilosc >= @ilosc
                ORDER BY ilosc DESC LIMIT 1;";
            cmdStan.Parameters.AddWithValue("@p", idProduktu);
            cmdStan.Parameters.AddWithValue("@ilosc", ilosc);
            var wynik = cmdStan.ExecuteScalar()
                ?? throw new InvalidOperationException("Brak wystarczającego stanu tego produktu w pojedynczej lokalizacji.");
            idStanu = Convert.ToInt32(wynik);
        }

        using (var cmdOdejmij = conn.CreateCommand())
        {
            cmdOdejmij.Transaction = tx;
            cmdOdejmij.CommandText = @"
                UPDATE Stany_Magazynowe
                SET ilosc = ilosc - @ilosc, data_ostatniej_zmiany = CURRENT_TIMESTAMP
                WHERE id_stanu = @ids;";
            cmdOdejmij.Parameters.AddWithValue("@ilosc", ilosc);
            cmdOdejmij.Parameters.AddWithValue("@ids", idStanu);
            cmdOdejmij.ExecuteNonQuery();
        }

        int idZamowienia;
        using (var cmdZam = conn.CreateCommand())
        {
            cmdZam.Transaction = tx;
            cmdZam.CommandText = @"
                INSERT INTO Zamowienia (id_klienta, id_adresu_dostawy, data_zlozenia, status_zamowienia, koszt_wysylki)
                VALUES (@k, @a, CURRENT_TIMESTAMP, 'NOWE', @kw);
                SELECT last_insert_rowid();";
            cmdZam.Parameters.AddWithValue("@k", idKlienta);
            cmdZam.Parameters.AddWithValue("@a", idAdresu);
            cmdZam.Parameters.AddWithValue("@kw", kosztWysylki);
            idZamowienia = Convert.ToInt32(cmdZam.ExecuteScalar());
        }

        using (var cmdPoz = conn.CreateCommand())
        {
            cmdPoz.Transaction = tx;
            cmdPoz.CommandText = @"
                INSERT INTO Pozycje_Zamowienia (id_zamowienia, id_produktu, ilosc, cena_jednostkowa_netto)
                VALUES (@z, @p, @ilosc, @cena);";
            cmdPoz.Parameters.AddWithValue("@z", idZamowienia);
            cmdPoz.Parameters.AddWithValue("@p", idProduktu);
            cmdPoz.Parameters.AddWithValue("@ilosc", ilosc);
            cmdPoz.Parameters.AddWithValue("@cena", cenaNetto);
            cmdPoz.ExecuteNonQuery();
        }

        tx.Commit();
        return idZamowienia;
    }

    public void ZmienStatus(int idZamowienia, string nowyStatus)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE Zamowienia SET status_zamowienia = @s WHERE id_zamowienia = @id;";
        cmd.Parameters.AddWithValue("@s", nowyStatus);
        cmd.Parameters.AddWithValue("@id", idZamowienia);
        cmd.ExecuteNonQuery();
    }

    public void Usun(int idZamowienia)
    {
        using var conn = _db.UtworzPolaczenie();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Zamowienia WHERE id_zamowienia = @id;";
        cmd.Parameters.AddWithValue("@id", idZamowienia);
        cmd.ExecuteNonQuery();
    }
}