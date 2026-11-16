using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

// Clase RegistroPeliculas: ahora guarda y lee los datos en SQL Server.
// Los métodos públicos se llaman igual que antes, pero por dentro usan SQL.
// Todas las consultas usan parámetros (@titulo, @id...) para evitar inyección SQL.
class RegistroPeliculas
{
    private string cadenaConexion;

    // Constructor: recibe la cadena de conexión
    public RegistroPeliculas(string cadenaConexion)
    {
        this.cadenaConexion = cadenaConexion;
    }

    // Abre una conexión nueva a la base de datos
    private SqlConnection AbrirConexion()
    {
        SqlConnection conexion = new SqlConnection(cadenaConexion);
        conexion.Open();
        return conexion;
    }

    // Comprueba que se pueda conectar y que las tablas existan (si falla, lanza error)
    public void ProbarConexion()
    {
        using (SqlConnection conexion = AbrirConexion())
        using (SqlCommand comando = new SqlCommand("SELECT COUNT(*) FROM Generos", conexion))
        {
            comando.ExecuteScalar();
        }
    }

    // ----- Géneros -----
    public List<Genero> ObtenerGeneros()
    {
        List<Genero> lista = new List<Genero>();

        using (SqlConnection conexion = AbrirConexion())
        using (SqlCommand comando = new SqlCommand("SELECT Id, Nombre FROM Generos ORDER BY Id", conexion))
        using (SqlDataReader lector = comando.ExecuteReader())
        {
            while (lector.Read())
            {
                lista.Add(new Genero((int)lector["Id"], (string)lector["Nombre"]));
            }
        }
        return lista;
    }

    public bool ExisteGenero(int id)
    {
        using (SqlConnection conexion = AbrirConexion())
        using (SqlCommand comando = new SqlCommand("SELECT COUNT(*) FROM Generos WHERE Id = @id", conexion))
        {
            comando.Parameters.AddWithValue("@id", id);
            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }
    }

    public Genero ObtenerGenero(int id)
    {
        using (SqlConnection conexion = AbrirConexion())
        using (SqlCommand comando = new SqlCommand("SELECT Id, Nombre FROM Generos WHERE Id = @id", conexion))
        {
            comando.Parameters.AddWithValue("@id", id);
            using (SqlDataReader lector = comando.ExecuteReader())
            {
                if (lector.Read())
                {
                    return new Genero((int)lector["Id"], (string)lector["Nombre"]);
                }
            }
        }
        throw new ArgumentException("No existe un género con el Id " + id + ".");
    }

    // ----- Películas -----
    public int Cantidad()
    {
        using (SqlConnection conexion = AbrirConexion())
        using (SqlCommand comando = new SqlCommand("SELECT COUNT(*) FROM Peliculas", conexion))
        {
            return Convert.ToInt32(comando.ExecuteScalar());
        }
    }

    // Método de apoyo: ejecuta el SELECT de películas con una condición (WHERE)
    // y convierte cada fila en un objeto Pelicula.
    private List<Pelicula> ConsultarPeliculas(string condicion, params SqlParameter[] parametros)
    {
        List<Pelicula> lista = new List<Pelicula>();

        string sql = "SELECT p.Id, p.Titulo, p.Director, p.Anio, " +
                     "g.Id AS IdGenero, g.Nombre AS NombreGenero, " +
                     "v.Puntuacion, v.Comentario " +
                     "FROM Peliculas p " +
                     "INNER JOIN Generos g ON g.Id = p.IdGenero " +
                     "INNER JOIN Valoraciones v ON v.IdPelicula = p.Id " +
                     condicion + " ORDER BY p.Id";

        using (SqlConnection conexion = AbrirConexion())
        using (SqlCommand comando = new SqlCommand(sql, conexion))
        {
            comando.Parameters.AddRange(parametros);

            using (SqlDataReader lector = comando.ExecuteReader())
            {
                while (lector.Read())
                {
                    Genero genero = new Genero((int)lector["IdGenero"], (string)lector["NombreGenero"]);
                    Valoracion valoracion = new Valoracion((int)lector["Puntuacion"], (string)lector["Comentario"]);
                    lista.Add(new Pelicula((int)lector["Id"], (string)lector["Titulo"],
                        (string)lector["Director"], (int)lector["Anio"], genero, valoracion));
                }
            }
        }
        return lista;
    }

    public List<Pelicula> ObtenerPeliculas()
    {
        return ConsultarPeliculas("");
    }

    public bool ExisteTitulo(string titulo)
    {
        using (SqlConnection conexion = AbrirConexion())
        using (SqlCommand comando = new SqlCommand("SELECT COUNT(*) FROM Peliculas WHERE Titulo = @titulo", conexion))
        {
            comando.Parameters.AddWithValue("@titulo", titulo.Trim());
            return Convert.ToInt32(comando.ExecuteScalar()) > 0;
        }
    }

    public Pelicula Agregar(string titulo, string director, int anio, int idGenero, int puntuacion, string comentario)
    {
        Genero genero = ObtenerGenero(idGenero);

        // Se crean los objetos primero: si algún dato no es válido, las clases lanzan el error
        Valoracion valoracion = new Valoracion(puntuacion, comentario);
        Pelicula prueba = new Pelicula(0, titulo, director, anio, genero, valoracion);

        using (SqlConnection conexion = AbrirConexion())
        using (SqlTransaction transaccion = conexion.BeginTransaction())
        {
            try
            {
                // 1) Guardar la película y recibir el Id que le asignó SQL Server
                int nuevoId;
                using (SqlCommand cmdPelicula = new SqlCommand(
                    "INSERT INTO Peliculas (Titulo, Director, Anio, IdGenero) " +
                    "OUTPUT INSERTED.Id VALUES (@titulo, @director, @anio, @idGenero)",
                    conexion, transaccion))
                {
                    cmdPelicula.Parameters.AddWithValue("@titulo", prueba.Titulo);
                    cmdPelicula.Parameters.AddWithValue("@director", director);
                    cmdPelicula.Parameters.AddWithValue("@anio", anio);
                    cmdPelicula.Parameters.AddWithValue("@idGenero", idGenero);
                    nuevoId = Convert.ToInt32(cmdPelicula.ExecuteScalar());
                }

                // 2) Guardar su valoración
                using (SqlCommand cmdValoracion = new SqlCommand(
                    "INSERT INTO Valoraciones (IdPelicula, Puntuacion, Comentario) " +
                    "VALUES (@idPelicula, @puntuacion, @comentario)",
                    conexion, transaccion))
                {
                    cmdValoracion.Parameters.AddWithValue("@idPelicula", nuevoId);
                    cmdValoracion.Parameters.AddWithValue("@puntuacion", puntuacion);
                    cmdValoracion.Parameters.AddWithValue("@comentario", comentario);
                    cmdValoracion.ExecuteNonQuery();
                }

                // Si todo salió bien, se confirman los dos INSERT juntos
                transaccion.Commit();
                return new Pelicula(nuevoId, prueba.Titulo, director, anio, genero, valoracion);
            }
            catch
            {
                // Si algo falla, se deshace todo para no dejar datos a medias
                transaccion.Rollback();
                throw;
            }
        }
    }

    // Guarda en la base de datos los cambios hechos a una película
    public void Actualizar(Pelicula p)
    {
        using (SqlConnection conexion = AbrirConexion())
        using (SqlTransaction transaccion = conexion.BeginTransaction())
        {
            try
            {
                using (SqlCommand cmdPelicula = new SqlCommand(
                    "UPDATE Peliculas SET Titulo = @titulo, Director = @director, " +
                    "Anio = @anio, IdGenero = @idGenero WHERE Id = @id",
                    conexion, transaccion))
                {
                    cmdPelicula.Parameters.AddWithValue("@titulo", p.Titulo);
                    cmdPelicula.Parameters.AddWithValue("@director", p.Director);
                    cmdPelicula.Parameters.AddWithValue("@anio", p.Anio);
                    cmdPelicula.Parameters.AddWithValue("@idGenero", p.Genero.Id);
                    cmdPelicula.Parameters.AddWithValue("@id", p.Id);
                    cmdPelicula.ExecuteNonQuery();
                }

                using (SqlCommand cmdValoracion = new SqlCommand(
                    "UPDATE Valoraciones SET Puntuacion = @puntuacion, Comentario = @comentario " +
                    "WHERE IdPelicula = @id",
                    conexion, transaccion))
                {
                    cmdValoracion.Parameters.AddWithValue("@puntuacion", p.Valoracion.Puntuacion);
                    cmdValoracion.Parameters.AddWithValue("@comentario", p.Valoracion.Comentario);
                    cmdValoracion.Parameters.AddWithValue("@id", p.Id);
                    cmdValoracion.ExecuteNonQuery();
                }

                transaccion.Commit();
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }
    }

    // Devuelve la película o null si no existe
    public Pelicula? BuscarPorId(int id)
    {
        List<Pelicula> lista = ConsultarPeliculas("WHERE p.Id = @id", new SqlParameter("@id", id));
        if (lista.Count == 0)
        {
            return null;
        }
        return lista[0];
    }

    public List<Pelicula> BuscarPorTitulo(string texto)
    {
        return ConsultarPeliculas("WHERE p.Titulo LIKE @texto", new SqlParameter("@texto", "%" + texto + "%"));
    }

    public List<Pelicula> BuscarPorDirector(string texto)
    {
        return ConsultarPeliculas("WHERE p.Director LIKE @texto", new SqlParameter("@texto", "%" + texto + "%"));
    }

    public List<Pelicula> BuscarPorGenero(int idGenero)
    {
        return ConsultarPeliculas("WHERE p.IdGenero = @idGenero", new SqlParameter("@idGenero", idGenero));
    }

    public List<Pelicula> BuscarPorAnio(int anio)
    {
        return ConsultarPeliculas("WHERE p.Anio = @anio", new SqlParameter("@anio", anio));
    }

    public List<Pelicula> BuscarPorValoracionMinima(int minimo)
    {
        return ConsultarPeliculas("WHERE v.Puntuacion >= @minimo", new SqlParameter("@minimo", minimo));
    }

    // Devuelve true si se eliminó, false si no existía.
    // La valoración se borra sola (ON DELETE CASCADE en la base de datos).
    public bool Eliminar(int id)
    {
        using (SqlConnection conexion = AbrirConexion())
        using (SqlCommand comando = new SqlCommand("DELETE FROM Peliculas WHERE Id = @id", conexion))
        {
            comando.Parameters.AddWithValue("@id", id);
            return comando.ExecuteNonQuery() > 0;
        }
    }
}