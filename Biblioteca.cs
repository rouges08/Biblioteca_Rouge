using System;

public class Biblioteca
{
    private Scaffale[] scaffali; // Array di scaffali
    private Prestito[] prestiti; // Array di prestiti
    private int countScaffali;   // Numero di scaffali attualmente presenti
    private int countPrestiti;   // Numero di prestiti attualmente presenti

    // Costruttore
    public Biblioteca()
    {
        scaffali = new Scaffale[5]; 
        countScaffali = 0;
    }

    // Aggiunge uno scaffale alla biblioteca
    public void AggiungiScaffale(Scaffale scaffale)
    {
        scaffali[countScaffali] = scaffale;
        countScaffali++;
    }

    // Rimuove uno scaffale dalla biblioteca in base all'indice
    public void RimuoviScaffale(int index)
    {
        if (index < 0 || index >= countScaffali)
        {
            Console.WriteLine("Indice non valido.");
            return;
        }
        for (int i = index; i < countScaffali - 1; i++)
        {
            scaffali[i] = scaffali[i + 1];
        }
        scaffali[countScaffali - 1] = null;
        countScaffali--;
    }

    // Aggiunge un libro a uno scaffale specifico in una posizione specifica
    public void AggiungiLibroAScaffale(Libro libro, int scaffaleIndex, int posizione)
    {
        if (scaffaleIndex < 0 || scaffaleIndex >= countScaffali)
        {
            Console.WriteLine("Indice dello scaffale non valido.");
            return;
        }
        scaffali[scaffaleIndex].AggiungiLibroPosizione(libro, posizione);
    }

    // Cerca un libro in uno scaffale specifico
    public void CercaLibroInScaffale(string titolo, int scaffaleIndex)
    {
        if (scaffaleIndex < 0 || scaffaleIndex >= countScaffali)
        {
            Console.WriteLine("Indice dello scaffale non valido.");
            return;
        }
        scaffali[scaffaleIndex].LibroCè(titolo);
    }

    // Aggiunge un prestito alla biblioteca
    public void AggiungiPrestito(Prestito prestito)
    {
        prestiti[countPrestiti] = prestito;
        countPrestiti++;
    }

    // Rimuove un prestito dalla biblioteca
    public void RimuoviPrestito(Prestito prestito)
    {
        for(int i = 0; i < countPrestiti; i++)
        {
            if(prestiti[i] == prestito)
            {
                for(int j = i; j < countPrestiti - 1; j++)
                {
                    prestiti[j] = prestiti[j + 1];
                }
                prestiti[countPrestiti - 1] = null;
                countPrestiti--;
                return;
            }
        }
        Console.WriteLine("Prestito non trovato.");
    }

    // Cerca un prestito in base all'ID
    public Prestito CercaPrestito(int id)
    {
        for(int i = 0; i < countPrestiti; i++)
        {
            int idPrestito = prestiti[i].Id;
            if (idPrestito == id)
            {
                return prestiti[i];
            }
        }
        Console.WriteLine("Prestito non trovato.");
        return null;
    }


    // Mostra i libri di presenti nella biblioteca
    public void MostraLibri()
    {
        for (int i = 0; i < countScaffali; i++)
        {
            scaffali[i].MostraLibri();
        }
    }
}