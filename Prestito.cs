using System;

public class  Prestito
{
    private int id;
    private Libro libro;
    private Studente studente;
    private DateTime dataPrestito;

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public Libro Libro
    {
        get { return libro; }
        set { libro = value; }
    }

    public Studente Studente
    {
        get { return studente; }
        set { studente = value; }
    }

    /*public DateTime DataPrestito
    {
        get { return dataPrestito; }
        set { dataPrestito = value; }
    }*/
    //Costruttore
    public Prestito(int id, Libro libro, Studente studente)
    {
        this.id = id;
        this.libro = libro;
        this.studente = studente;
        //this.dataPrestito = DateTime.Now;
    }
}
