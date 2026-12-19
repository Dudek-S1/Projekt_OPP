using System.Collections.Generic;

namespace Projekt_OPP.Data;

public interface IRepository<T>
{
    List<T> PobierzWszystkie();
    T? PobierzPoId(int id);
    int Dodaj(T encja);
    void Aktualizuj(T encja);
    void Usun(int id);
}