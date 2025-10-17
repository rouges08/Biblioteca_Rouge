using System;

public class Libro
{
    public string titolo { get; set; } // Titolo del libro

    // Costruttore
    public Libro(string titolo)
    {
        this.titolo = titolo;
    }

    // Restituisce il titolo del libro
    public string GetTitolo()
    {
        return titolo;
    }
}
