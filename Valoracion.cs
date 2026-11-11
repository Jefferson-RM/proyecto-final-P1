using System;

// Clase Valoracion: la puntuación (1 a 10) y el comentario de una película
class Valoracion
{
    private int puntuacion;

    // Encapsulamiento: la puntuación solo se acepta si está entre 1 y 10
    public int Puntuacion
    {
        get { return puntuacion; }
        set
        {
            if (value < 1 || value > 10)
            {
                throw new ArgumentException("La puntuación debe estar entre 1 y 10.");
            }
            puntuacion = value;
        }
    }

    public string Comentario { get; set; }

    // Constructor
    public Valoracion(int puntuacion, string comentario)
    {
        Puntuacion = puntuacion;
        Comentario = comentario;
    }

    public override string ToString()
    {
        if (Comentario == "")
        {
            return Puntuacion + "/10";
        }
        return Puntuacion + "/10 (" + Comentario + ")";
    }
}