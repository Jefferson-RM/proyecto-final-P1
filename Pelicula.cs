using System;

// Clase Pelicula: guarda los datos de una película.
// Tiene un Genero y una Valoracion (son objetos de las otras clases).
class Pelicula
{
    private string titulo = "";
    private int anio;

    public int Id { get; }
    public string Director { get; set; }
    public Genero Genero { get; set; }
    public Valoracion Valoracion { get; set; }

    // El título no puede estar vacío
    public string Titulo
    {
        get { return titulo; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El título no puede estar vacío.");
            }
            titulo = value.Trim();
        }
    }

    // El año debe ser razonable
    public int Anio
    {
        get { return anio; }
        set
        {
            if (value < 1888 || value > DateTime.Now.Year + 5)
            {
                throw new ArgumentException("El año no es válido.");
            }
            anio = value;
        }
    }

    // Constructor
    public Pelicula(int id, string titulo, string director, int anio, Genero genero, Valoracion valoracion)
    {
        Id = id;
        Titulo = titulo;
        Director = director;
        Anio = anio;
        Genero = genero;
        Valoracion = valoracion;
    }

    // Texto que se muestra cuando se imprime la película
    public override string ToString()
    {
        return "[" + Id + "] " + Titulo + " (" + Anio + ")"
            + " - Director: " + Director
            + " - Género: " + Genero.Nombre
            + " - Valoración: " + Valoracion;
    }
}