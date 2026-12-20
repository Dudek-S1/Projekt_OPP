using System;
using System.Collections.Generic;
using System.Text;
using Projekt_OPP.Models;

namespace Projekt_OPP.Data
{
    public class CechaRepository : IRepository<CechaTechniczna>
    {
        private readonly DatabaseContext _db;
        public CechaRepository(DatabaseContext db) => _db = db;

        public List<CechaTechniczna> PobierzWszystkie()
        {
            var lista = new List<CechaTechniczna>();
            using var conn = _db.UtworzPolaczenie();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id_cechy, nazwa_cechy, jednostka FROM Cechy_Techniczne ORDER BY nazwa_cechy;";

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new CechaTechniczna
                {
                    Id = r.GetInt32(0),
                    NazwaCechy = r.GetString(1),
                    Jednostka = r.IsDBNull(2) ? null : r.GetString(2)
                });
            }
            return lista;
        }

        public CechaTechniczna? PobierzPoId(int id)
        {
            using var conn = _db.UtworzPolaczenie();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id_cechy, nazwa_cechy, jednostka FROM Cechy_Techniczne WHERE id_cechy = @id;";
            cmd.Parameters.AddWithValue("@id", id);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new CechaTechniczna
            {
                Id = r.GetInt32(0),
                NazwaCechy = r.GetString(1),
                Jednostka = r.IsDBNull(2) ? null : r.GetString(2)
            };
        }

        public int Dodaj(CechaTechniczna c)
        {
            using var conn = _db.UtworzPolaczenie();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            INSERT INTO Cechy_Techniczne (nazwa_cechy, jednostka)
            VALUES (@nazwa, @jednostka);
            SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@nazwa", c.NazwaCechy);
            cmd.Parameters.AddWithValue("@jednostka", (object?)c.Jednostka ?? DBNull.Value);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Aktualizuj(CechaTechniczna c)
        {
            using var conn = _db.UtworzPolaczenie();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            UPDATE Cechy_Techniczne
            SET nazwa_cechy = @nazwa, jednostka = @jednostka
            WHERE id_cechy = @id;";
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.Parameters.AddWithValue("@nazwa", c.NazwaCechy);
            cmd.Parameters.AddWithValue("@jednostka", (object?)c.Jednostka ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Usun(int id)
        {
            using var conn = _db.UtworzPolaczenie();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Cechy_Techniczne WHERE id_cechy = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<ProduktCecha> PobierzCechyProduktu(int idProduktu)
        {
            var lista = new List<ProduktCecha>();
            using var conn = _db.UtworzPolaczenie();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            SELECT pc.id_produktu, pc.id_cechy, pc.wartosc,
                   c.nazwa_cechy, c.jednostka
            FROM Produkt_Cechy pc
            JOIN Cechy_Techniczne c ON c.id_cechy = pc.id_cechy
            WHERE pc.id_produktu = @idp
            ORDER BY c.nazwa_cechy;";
            cmd.Parameters.AddWithValue("@idp", idProduktu);

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new ProduktCecha
                {
                    IdProduktu = r.GetInt32(0),
                    IdCechy = r.GetInt32(1),
                    Wartosc = r.GetString(2),
                    NazwaCechy = r.GetString(3),
                    Jednostka = r.IsDBNull(4) ? null : r.GetString(4)
                });
            }
            return lista;
        }

        public void ZapiszCecheProduktu(int idProduktu, int idCechy, string wartosc)
        {
            var pc = new ProduktCecha
            {
                IdProduktu = idProduktu,
                IdCechy = idCechy,
                Wartosc = wartosc
            };

            using var conn = _db.UtworzPolaczenie();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            INSERT INTO Produkt_Cechy (id_produktu, id_cechy, wartosc)
            VALUES (@idp, @idc, @wartosc)
            ON CONFLICT(id_produktu, id_cechy)
            DO UPDATE SET wartosc = excluded.wartosc;";
            cmd.Parameters.AddWithValue("@idp", pc.IdProduktu);
            cmd.Parameters.AddWithValue("@idc", pc.IdCechy);
            cmd.Parameters.AddWithValue("@wartosc", pc.Wartosc);
            cmd.ExecuteNonQuery();
        }

        public void UsunCecheProduktu(int idProduktu, int idCechy)
        {
            using var conn = _db.UtworzPolaczenie();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Produkt_Cechy WHERE id_produktu = @idp AND id_cechy = @idc;";
            cmd.Parameters.AddWithValue("@idp", idProduktu);
            cmd.Parameters.AddWithValue("@idc", idCechy);
            cmd.ExecuteNonQuery();
        }
    }
}
