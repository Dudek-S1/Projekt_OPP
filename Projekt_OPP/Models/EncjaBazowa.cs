using System;

namespace Projekt_OPP.Models;

public abstract class EncjaBazowa
{
    private int _id;

    public int Id
    {
        get => _id;
        set
        {
            if (value < 0)
                throw new ArgumentException("Identyfikator nie może być ujemny.");
            _id = value;
        }
    }

    public abstract string PobierzPodsumowanie();

    public override string ToString() => PobierzPodsumowanie();
}