using System;
using System.Collections.Generic;
using System.Text;

namespace Projekt_OPP.Models
{
    public class CechaTechniczna : EncjaBazowa
    {
        private string _nazwaCechy = string.Empty;
        private string? _jednostka;

        public string NazwaCechy
        {
            get => _nazwaCechy;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nazwa cechy technicznej jest wymagana.");
                _nazwaCechy = value.Trim();
            }
        }

        public string? Jednostka
        {
            get => _jednostka;
            set => _jednostka = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public string Etykieta => string.IsNullOrWhiteSpace(Jednostka)
            ? NazwaCechy
            : $"{NazwaCechy} [{Jednostka}]";

        public override string PobierzPodsumowanie() => Etykieta;
    }

    public class ProduktCecha : EncjaBazowa
    {
        private string _wartosc = string.Empty;

        public int IdProduktu { get; set; }
        public int IdCechy { get; set; }
        public string NazwaCechy { get; set; } = string.Empty;
        public string? Jednostka { get; set; }

        public string Wartosc
        {
            get => _wartosc;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Wartość cechy nie może być pusta.");
                _wartosc = value.Trim();
            }
        }

        public string WartoscZJednostka => string.IsNullOrWhiteSpace(Jednostka)
            ? Wartosc
            : $"{Wartosc} {Jednostka}";

        public override string PobierzPodsumowanie()
            => $"{NazwaCechy}: {WartoscZJednostka}";
    }
}
