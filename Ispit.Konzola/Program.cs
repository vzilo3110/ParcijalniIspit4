using Ispit.Model;
using Ispit.Model.Klase;

namespace Ispit.Konzola;

internal class Program
{
    static void Main()
    {
        Podaci podaci = new Podaci();

        var GrupirajPremaBanci = podaci.ListaKlijenata
            .Where(stanje => stanje.Stanje >= 1_000_000)
            .GroupBy(simbol => simbol.Banka)
            .Select(g => new GrupiraniMilijunasi
            {
                Banka = g.Key,
                Milijunasi = g.Select(k => k.ImePrezime)
            });

        foreach(var banka in GrupirajPremaBanci)
        {
            Console.Write($"{banka.Banka}:");
            Console.WriteLine();
            foreach (var imePrezime in banka.Milijunasi)
            {
                Console.Write($" {imePrezime} ");
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        var IzvjestajMilijunasa = podaci.ListaKlijenata.Where(stanje => stanje.Stanje >= 1_000_000)
            .ToList();

        foreach (var klijent in IzvjestajMilijunasa)
        {
            var banka = podaci.ListaBanki.FirstOrDefault(b => b.Simbol == klijent.Banka);
            Console.WriteLine($"{klijent.ImePrezime} je u {banka.Naziv}");
        }
    }
}
