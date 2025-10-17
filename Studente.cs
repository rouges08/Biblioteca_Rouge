using System;

public class Studente
{
    private string nome;
    private string cognome;
    private int età;

    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }

    public string Cognome
    {
        get { return cognome; }
        set { cognome = value; }
    }

    public int Età
    {
        get { return età; }
        set { età = value; }
    }

    //Costruttore
    public Studente(string nome, string cognome, int età)
    {
        if (età < 0)
        {
            throw new ArgumentException("L'età non può essere negativa.");
        }
        else
        {
            this.età = età;
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Il nome non può essere vuoto.");
        }
        else
        {
            this.nome = nome;
        }

        if (string.IsNullOrWhiteSpace(cognome))
        {
            throw new ArgumentException("Il cognome non può essere vuoto.");
        }
        else
        {
            this.cognome = cognome;
        }
    }
}
