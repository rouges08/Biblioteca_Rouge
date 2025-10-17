using System;

class Program
{
    static void Main(string[] args)
    {
        Biblioteca biblioteca = new Biblioteca();
        Scaffale scaffale = new Scaffale("A1");
        Libro libro = new Libro("Il Nome della Rosa");
        Libro libro2 = new Libro("1984");
        Studente studente = new Studente("Mario", "Rossi", 20);
        Studente studente2 = new Studente("Luca", "Bianchi", 22);
        Prestito prestito = new Prestito(11111, libro, studente );
        Prestito prestito2 = new Prestito(22222, libro2, studente2 );
        biblioteca.AggiungiScaffale(new Scaffale("A1"));
        biblioteca.RimuoviScaffale(1);
        scaffale.AggiungiLibro(libro);
        bool result = scaffale.LibroCè("Il Nome della Rosa");
        Console.WriteLine("Il libro c'è:" + result);
        int posizione = scaffale.TrovaLibro("Il Nome della Rosa");
        Console.WriteLine("Posizione del libro:" + posizione);
        scaffale.RimuoviLibro(libro);
        scaffale.AggiungiLibroPosizione(libro, 0);
        scaffale.AggiungiLibroPosizione(libro2, 1);
        scaffale.RimuoviLibroPosizione(0);
        scaffale.MostraLibri();
        biblioteca.AggiungiPrestito(prestito);
        biblioteca.AggiungiPrestito(prestito2);
        biblioteca.RimuoviPrestito(prestito);
        Prestito prestititoDaCercare = biblioteca.CercaPrestito(prestito2.Id);
        Console.WriteLine(prestititoDaCercare);
        Console.WriteLine("Programma terminato.");

    }
}