using System;
using System.Collections.Generic;

// Clase RegistroPeliculas: administra las películas y los géneros.
// Aquí está la lógica (agregar, buscar, eliminar). No usa Console.
class RegistroPeliculas
{
    // Los datos son privados: solo se tocan usando los métodos de esta clase
    private Dictionary<int, Genero> generos = new Dictionary<int, Genero>();
    private List<Pelicula> peliculas = new List<Pelicula>();
    private int siguienteId = 1;

    // Constructor: deja unos géneros listos para usar
    public RegistroPeliculas()
    {
        string[] iniciales = { "Acción", "Comedia", "Drama", "Ciencia ficción", "Terror" };
        for (int i = 0; i < iniciales.Length; i++)
        {
            generos.Add(i + 1, new Genero(i + 1, iniciales[i]));
        }
    }

    // ----- Géneros -----
    public List<Genero> ObtenerGeneros()
    {
        return new List<Genero>(generos.Values);
    }

    public bool ExisteGenero(int id)
    {
        return generos.ContainsKey(id);
    }

    public Genero ObtenerGenero(int id)
    {
        return generos[id];
    }

    // ----- Películas -----
    public int Cantidad()
    {
        return peliculas.Count;
    }

    public List<Pelicula> ObtenerPeliculas()
    {
        return new List<Pelicula>(peliculas);
    }

    public bool ExisteTitulo(string titulo)
    {
        foreach (Pelicula p in peliculas)
        {
            if (p.Titulo.ToLower() == titulo.Trim().ToLower())
            {
                return true;
            }
        }
        return false;
    }

    public Pelicula Agregar(string titulo, string director, int anio, int idGenero, int puntuacion, string comentario)
    {
        Valoracion valoracion = new Valoracion(puntuacion, comentario);
        Pelicula nueva = new Pelicula(siguienteId, titulo, director, anio, generos[idGenero], valoracion);
        peliculas.Add(nueva);
        siguienteId++;
        return nueva;
    }

    // Devuelve la película o null si no existe
    public Pelicula? BuscarPorId(int id)
    {
        foreach (Pelicula p in peliculas)
        {
            if (p.Id == id)
            {
                return p;
            }
        }
        return null;
    }

    public List<Pelicula> BuscarPorTitulo(string texto)
    {
        List<Pelicula> resultado = new List<Pelicula>();
        foreach (Pelicula p in peliculas)
        {
            if (p.Titulo.ToLower().Contains(texto.ToLower()))
            {
                resultado.Add(p);
            }
        }
        return resultado;
    }

    public List<Pelicula> BuscarPorDirector(string texto)
    {
        List<Pelicula> resultado = new List<Pelicula>();
        foreach (Pelicula p in peliculas)
        {
            if (p.Director.ToLower().Contains(texto.ToLower()))
            {
                resultado.Add(p);
            }
        }
        return resultado;
    }

    public List<Pelicula> BuscarPorGenero(int idGenero)
    {
        List<Pelicula> resultado = new List<Pelicula>();
        foreach (Pelicula p in peliculas)
        {
            if (p.Genero.Id == idGenero)
            {
                resultado.Add(p);
            }
        }
        return resultado;
    }

    public List<Pelicula> BuscarPorAnio(int anio)
    {
        List<Pelicula> resultado = new List<Pelicula>();
        foreach (Pelicula p in peliculas)
        {
            if (p.Anio == anio)
            {
                resultado.Add(p);
            }
        }
        return resultado;
    }

    public List<Pelicula> BuscarPorValoracionMinima(int minimo)
    {
        List<Pelicula> resultado = new List<Pelicula>();
        foreach (Pelicula p in peliculas)
        {
            if (p.Valoracion.Puntuacion >= minimo)
            {
                resultado.Add(p);
            }
        }
        return resultado;
    }

    // Devuelve true si se eliminó, false si no existía
    public bool Eliminar(int id)
    {
        Pelicula? p = BuscarPorId(id);
        if (p == null)
        {
            return false;
        }
        peliculas.Remove(p);
        return true;
    }
}