using Ispit.Model.Klase;
namespace Ispit.Model;

public class Podaci
{
    public List<Banka> ListaBanki = new List<Banka>
    {
        new Banka { Naziv = "Banka lipa", Simbol = "L$" },
        new Banka { Naziv = "Nezagrebačka banka", Simbol ="N!=" },
        new Banka { Naziv = "Prva savska banka", Simbol = "1." },
        new Banka { Naziv = "Moja banka", Simbol="M!" }
    };

    public List<Klijent> ListaKlijenata = new List<Klijent>
    {
        new Klijent { ImePrezime = "Programer Programerić", Stanje = 1_000_000, Banka = "M!" },
        new Klijent { ImePrezime = "Dizajner Dizajnerić", Stanje = 18_000_000, Banka = "L$" },
        new Klijent { ImePrezime = "Sistem Sistemić", Stanje = 1_000, Banka = "N!=" },
        new Klijent { ImePrezime = "Tester Testerić", Stanje = 1_000_000, Banka = "M!" },
        new Klijent { ImePrezime = "Menadžer Menadžerić", Stanje = 1_000, Banka = "M!" },
        new Klijent { ImePrezime = "Analitičar Analitičarić", Stanje = 1_000, Banka = "L$" },
        new Klijent { ImePrezime = "Prodavač Prodavačić", Stanje = 1_000, Banka = "1." },
        new Klijent { ImePrezime = "Računovođa Računovođić", Stanje = 2_000_998, Banka = "1." },
        new Klijent { ImePrezime = "Direktor Direktorić", Stanje = 1_000, Banka = "N!=" },
        new Klijent { ImePrezime = "Tajnica Tajničić", Stanje = 3_599_999, Banka = "N!=" },
        new Klijent { ImePrezime = "Ceo Ceoić", Stanje = 100_000_000, Banka = "1." },
    };

}
