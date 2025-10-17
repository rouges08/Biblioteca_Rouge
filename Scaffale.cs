using System;

public class Scaffale
{
    string codice { get; set; }// Codice identificativo dello scaffale
    private Libro[] libri; // Array di libri presenti nello scaffale
    private int count;     // Numero di libri attualmente presenti

    // Costruttore
    public Scaffale(string codice)
    {
        this.codice = codice;
        libri = new Libro[10]; 
        count = 0;
    }

    // Aggiunge un libro in una posizione specifica dello scaffale
    public void AggiungiLibroPosizione(Libro libro, int posizione)
    {
        if (posizione >= 0 && posizione < libri.Length)
        {
            if (libri[posizione] == null)
            {
                libri[posizione] = libro;
                count++;
            }
            else
            {
                Console.WriteLine("Posizione già occupata.");
            }
        }
        else
        {
            Console.WriteLine("Posizione non valida.");
        }
    }

    // Verifica se un libro è presente nello scaffale
    public bool LibroCè(string titolo)
    {
        for (int i = 0; i < count; i++)
        {
            string GetTitolo = libri[i].GetTitolo();
            if (GetTitolo == titolo)
            {
                Console.WriteLine("Il libro è presente nello scaffale.");
                return true;
            }
        }
        Console.WriteLine("Il libro non è presente nello scaffale.");
        return false;
    }

    //Trova la posizione del libro
    public int TrovaLibro(string titolo)
    {
        if(LibroCè(titolo) == true)
        {
            for(int i = 0;i < count; i++)
            {
                string GetTitolo = libri[i].GetTitolo();
                if ( GetTitolo == titolo)
                {
                    Console.WriteLine("Il libro è alla posizione :" + i);
                    return i;
                }
            }
            return -1;
        }
        else
        {
            Console.WriteLine("Il libro non è presente nello scaffale.");
            return -1;
        }
    }

    // Rimuove un libro da una posizione specifica dello scaffale
    public void RimuoviLibroPosizione(int posizione)
    {
        if (posizione >= 0 && posizione < libri.Length)
        {
            if (libri[posizione] != null)
            {
                libri[posizione] = null;
                count--;
            }
            else
            {
                Console.WriteLine("Nessun libro in questa posizione.");
            }
        }
        else
        {
            Console.WriteLine("Posizione non valida.");
        }
    }

    // Rimuove un libro dallo scaffale
    public void RimuoviLibro(Libro libro)
    {
        for (int i = 0; i < count; i++)
        {
            if (libri[i] == libro)
            {
                libri[i] = null;
                count--;
            }
        }
    }

    // Aggiunge un libro allo scaffale
    public void AggiungiLibro(Libro libro)
    {
        libri[count] = libro;
        count++;
    }

    // Mostra tutti i libri presenti nello scaffale
    public void MostraLibri()
    {
        Console.WriteLine($"Scaffale {codice}");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(libri[i].GetTitolo());
        }
    }
}
