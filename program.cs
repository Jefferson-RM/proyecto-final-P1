using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

// Registro de Películas Favoritas (versión con POO)
// Jefferson Del Rosario Matos - Programación 1
//
// Program.cs solo se encarga del menú y de pedir/mostrar datos.
// La lógica está en las clases RegistroPeliculas, Pelicula, Genero y Valoracion.

class Program
{
    // Cadena de conexión a SQL Server
    const string CadenaConexion =
        "Server=MSI\\SQLEXPRESS;Database=PeliculasFavoritas;Trusted_Connection=True;TrustServerCertificate=True;";

    // Objeto que administra todo
    static RegistroPeliculas registro = new RegistroPeliculas(CadenaConexion);

    static void Main()
    {
        // Primero se comprueba que la base de datos responda
        try
        {
            registro.ProbarConexion();
        }
        catch (Exception ex)
        {
            Console.WriteLine("No se pudo conectar a SQL Server: " + ex.Message);
            Console.WriteLine("Revise la cadena de conexión y que el script SQL ya se haya ejecutado.");
            Console.Write("Presione Enter para cerrar...");
            Console.ReadLine();
            return;
        }

        bool salir = false;

        // El programa no se cierra hasta que el usuario elija salir
        while (!salir)
        {
            try
            {
                Console.WriteLine();
                Console.WriteLine("===== PELÍCULAS FAVORITAS =====");
                Console.WriteLine("1. Agregar película");
                Console.WriteLine("2. Listar películas");
                Console.WriteLine("3. Buscar película");
                Console.WriteLine("4. Modificar película");
                Console.WriteLine("5. Eliminar película");
                Console.WriteLine("0. Salir");

                int opcion = PedirNumero("Elija una opción: ", 0, 5);

                switch (opcion)
                {
                    case 1: Agregar(); break;
                    case 2: Listar(); break;
                    case 3: Buscar(); break;
                    case 4: Modificar(); break;
                    case 5: Eliminar(); break;
                    case 0:
                        Console.Write("¿Seguro que quiere salir? (s/n): ");
                        string? respuesta = Console.ReadLine();
                        if (respuesta != null && respuesta.Trim().ToLower() == "s")
                        {
                            salir = true;
                        }
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                // Errores que lanzan las clases (por ejemplo, puntuación fuera de rango)
                Console.WriteLine("Dato no válido: " + ex.Message);
            }
            catch (SqlException ex)
            {
                // Errores de la base de datos (conexión caída, título repetido, etc.)
                Console.WriteLine("Error de base de datos: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
        }

        Console.WriteLine("Programa finalizado.");
    }

    // ---------- Métodos para pedir datos ----------
    static int PedirNumero(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            int numero;

            if (!int.TryParse(texto, out numero))
            {
                Console.WriteLine("Error: tiene que escribir un número.");
            }
            else if (numero < minimo || numero > maximo)
            {
                Console.WriteLine("Error: el número debe estar entre " + minimo + " y " + maximo + ".");
            }
            else
            {
                return numero;
            }
        }
    }

    static string PedirTexto(string mensaje, bool obligatorio)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();
            if (texto == null) texto = "";
            texto = texto.Trim();

            if (texto != "" || !obligatorio)
            {
                return texto;
            }
            Console.WriteLine("Error: no puede dejar este campo vacío.");
        }
    }

    static int PedirGenero()
    {
        Console.WriteLine("Géneros:");
        foreach (Genero g in registro.ObtenerGeneros())
        {
            Console.WriteLine("  " + g);
        }

        while (true)
        {
            int id = PedirNumero("Número del género: ", 1, 100);
            if (registro.ExisteGenero(id))
            {
                return id;
            }
            Console.WriteLine("Error: ese género no existe.");
        }
    }

    static void MostrarLista(List<Pelicula> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("No se encontró ninguna película.");
            return;
        }
        foreach (Pelicula p in lista)
        {
            Console.WriteLine(p);
        }
    }

    // ---------- Opciones del menú ----------
    static void Agregar()
    {
        Console.WriteLine("\n--- Agregar película ---");

        string titulo = PedirTexto("Título: ", true);

        if (registro.ExisteTitulo(titulo))
        {
            Console.WriteLine("Error: esa película ya está registrada.");
            return;
        }

        string director = PedirTexto("Director: ", true);
        int anio = PedirNumero("Año de estreno: ", 1888, DateTime.Now.Year + 5);
        int genero = PedirGenero();
        int puntuacion = PedirNumero("Valoración del 1 al 10: ", 1, 10);
        string comentario = PedirTexto("Comentario (puede dejarlo vacío): ", false);

        registro.Agregar(titulo, director, anio, genero, puntuacion, comentario);
        Console.WriteLine("Película agregada.");
    }

    static void Listar()
    {
        Console.WriteLine("\n--- Lista de películas ---");

        if (registro.Cantidad() == 0)
        {
            Console.WriteLine("No hay películas registradas.");
            return;
        }
        MostrarLista(registro.ObtenerPeliculas());
    }

    static void Buscar()
    {
        Console.WriteLine("\n--- Buscar película ---");

        if (registro.Cantidad() == 0)
        {
            Console.WriteLine("No hay películas registradas.");
            return;
        }

        Console.WriteLine("Buscar por:");
        Console.WriteLine("1. Título");
        Console.WriteLine("2. Director");
        Console.WriteLine("3. Género");
        Console.WriteLine("4. Año");
        Console.WriteLine("5. Valoración mínima");
        int criterio = PedirNumero("Elija el criterio: ", 1, 5);

        List<Pelicula> resultado = new List<Pelicula>();

        switch (criterio)
        {
            case 1:
                resultado = registro.BuscarPorTitulo(PedirTexto("Título (o parte): ", true));
                break;
            case 2:
                resultado = registro.BuscarPorDirector(PedirTexto("Director (o parte): ", true));
                break;
            case 3:
                resultado = registro.BuscarPorGenero(PedirGenero());
                break;
            case 4:
                resultado = registro.BuscarPorAnio(PedirNumero("Año: ", 1888, DateTime.Now.Year + 5));
                break;
            case 5:
                resultado = registro.BuscarPorValoracionMinima(PedirNumero("Valoración mínima (1-10): ", 1, 10));
                break;
        }

        MostrarLista(resultado);
    }

    static void Modificar()
    {
        Console.WriteLine("\n--- Modificar película ---");

        if (registro.Cantidad() == 0)
        {
            Console.WriteLine("No hay películas registradas.");
            return;
        }

        MostrarLista(registro.ObtenerPeliculas());
        int id = PedirNumero("Id de la película que quiere modificar: ", 1, int.MaxValue);
        Pelicula? pelicula = registro.BuscarPorId(id);

        if (pelicula == null)
        {
            Console.WriteLine("Error: no existe una película con ese Id.");
            return;
        }

        Console.WriteLine("¿Qué quiere cambiar?");
        Console.WriteLine("1. Título");
        Console.WriteLine("2. Director");
        Console.WriteLine("3. Año");
        Console.WriteLine("4. Género");
        Console.WriteLine("5. Puntuación");
        Console.WriteLine("6. Comentario");
        int campo = PedirNumero("Opción: ", 1, 6);

        switch (campo)
        {
            case 1:
                string nuevoTitulo = PedirTexto("Nuevo título: ", true);
                if (nuevoTitulo.ToLower() != pelicula.Titulo.ToLower() && registro.ExisteTitulo(nuevoTitulo))
                {
                    Console.WriteLine("Error: ya existe una película con ese título.");
                    return;
                }
                pelicula.Titulo = nuevoTitulo;
                break;
            case 2:
                pelicula.Director = PedirTexto("Nuevo director: ", true);
                break;
            case 3:
                pelicula.Anio = PedirNumero("Nuevo año: ", 1888, DateTime.Now.Year + 5);
                break;
            case 4:
                pelicula.Genero = registro.ObtenerGenero(PedirGenero());
                break;
            case 5:
                pelicula.Valoracion.Puntuacion = PedirNumero("Nueva puntuación (1-10): ", 1, 10);
                break;
            case 6:
                pelicula.Valoracion.Comentario = PedirTexto("Nuevo comentario: ", false);
                break;
        }

        registro.Actualizar(pelicula);
        Console.WriteLine("Película modificada.");
    }

    static void Eliminar()
    {
        Console.WriteLine("\n--- Eliminar película ---");

        if (registro.Cantidad() == 0)
        {
            Console.WriteLine("No hay películas registradas.");
            return;
        }

        MostrarLista(registro.ObtenerPeliculas());
        int id = PedirNumero("Id de la película que quiere eliminar: ", 1, int.MaxValue);
        Pelicula? pelicula = registro.BuscarPorId(id);

        if (pelicula == null)
        {
            Console.WriteLine("Error: no existe una película con ese Id.");
            return;
        }

        Console.Write("¿Seguro que quiere eliminar '" + pelicula.Titulo + "'? (s/n): ");
        string? respuesta = Console.ReadLine();

        if (respuesta != null && respuesta.Trim().ToLower() == "s")
        {
            registro.Eliminar(id);
            Console.WriteLine("Película eliminada.");
        }
        else
        {
            Console.WriteLine("No se eliminó nada.");
        }
    }
}