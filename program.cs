//Jefferson Del Rosario
using System;
using System.Collections.Generic;

class Program
{
    // ----- Listas individuales (películas) -----
    static List<string> titulos = new List<string>();
    static List<string> directores = new List<string>();
    static List<int> anios = new List<int>();
    static List<int> idGeneros = new List<int>();
    static List<int> valoraciones = new List<int>();   // de 1 a 10

    // ----- Diccionario (géneros) -----
    static Dictionary<int, string> generos = new Dictionary<int, string>
    {
        { 1, "Acción" },
        { 2, "Comedia" },
        { 3, "Drama" },
        { 4, "Ciencia ficción" },
        { 5, "Terror" }
    };

    // =====================================================================
    // PROGRAMA PRINCIPAL
    // =====================================================================
    static void Main()
    {
        bool salir = false;

        // El programa no se cierra hasta que el usuario elija salir
        while (!salir)
        {
            try
            {
                Console.WriteLine("\n===== REGISTRO DE PELÍCULAS FAVORITAS =====");
                Console.WriteLine("1. Agregar película");
                Console.WriteLine("2. Listar películas");
                Console.WriteLine("3. Buscar películas");
                Console.WriteLine("4. Modificar película");
                Console.WriteLine("5. Eliminar película");
                Console.WriteLine("0. Salir");

                int opcion = LeerEntero("Seleccione una opción: ", 0, 5);

                switch (opcion)
                {
                    case 1: Agregar(); break;
                    case 2: Listar(); break;
                    case 3: Buscar(); break;
                    case 4: Modificar(); break;
                    case 5: Eliminar(); break;
                    case 0:
                        Console.Write("¿Seguro que desea salir? (s/n): ");
                        string r = (Console.ReadLine() ?? "").Trim().ToLower();
                        if (r == "s") salir = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error inesperado: " + ex.Message);
            }
        }

        Console.WriteLine("Programa finalizado.");
    }

    // =====================================================================
    // FUNCIONES DE ENTRADA (con manejo de errores)
    // =====================================================================
    static int LeerEntero(string mensaje, int min, int max)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();

            if (!int.TryParse(texto, out int valor))
            {
                Console.WriteLine("Error: debe escribir un número entero.");
            }
            else if (valor < min || valor > max)
            {
                Console.WriteLine("Error: el valor debe estar entre " + min + " y " + max + ".");
            }
            else
            {
                return valor;
            }
        }
    }

    static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();

            if (texto != "") return texto;
            Console.WriteLine("Error: este campo no puede estar vacío.");
        }
    }

    static int PedirGenero()
    {
        Console.WriteLine("Géneros disponibles:");
        foreach (KeyValuePair<int, string> g in generos)
        {
            Console.WriteLine("  " + g.Key + ". " + g.Value);
        }

        while (true)
        {
            int id = LeerEntero("Número del género: ", 1, 1000);
            if (generos.ContainsKey(id)) return id;
            Console.WriteLine("Error: ese género no existe.");
        }
    }

    // =====================================================================
    // MOSTRAR
    // =====================================================================
    static void MostrarPelicula(int i)
    {
        Console.WriteLine((i + 1) + ". " + titulos[i] + " (" + anios[i] + ")"
            + " | Director: " + directores[i]
            + " | Género: " + generos[idGeneros[i]]
            + " | Valoración: " + valoraciones[i] + "/10");
    }

    // =====================================================================
    // AGREGAR
    // =====================================================================
    static void Agregar()
    {
        Console.WriteLine("\n--- Agregar película ---");

        string titulo = LeerTexto("Título: ");

        // Validar que no esté repetida
        if (titulos.Contains(titulo))
        {
            Console.WriteLine("Error: esa película ya está registrada.");
            return;
        }

        string director = LeerTexto("Director: ");
        int anio = LeerEntero("Año de estreno: ", 1888, DateTime.Now.Year + 5);
        int genero = PedirGenero();
        int valoracion = LeerEntero("Valoración (1-10): ", 1, 10);

        titulos.Add(titulo);
        directores.Add(director);
        anios.Add(anio);
        idGeneros.Add(genero);
        valoraciones.Add(valoracion);

        Console.WriteLine("Película agregada correctamente.");
    }

    // =====================================================================
    // LISTAR
    // =====================================================================
    static void Listar()
    {
        Console.WriteLine("\n--- Lista de películas ---");

        if (titulos.Count == 0)
        {
            Console.WriteLine("No hay películas registradas.");
            return;
        }

        for (int i = 0; i < titulos.Count; i++)
        {
            MostrarPelicula(i);
        }
    }

    // =====================================================================
    // BUSCAR (por varios criterios)
    // =====================================================================
    static void Buscar()
    {
        Console.WriteLine("\n--- Buscar películas ---");

        if (titulos.Count == 0)
        {
            Console.WriteLine("No hay películas registradas.");
            return;
        }

        Console.WriteLine("1. Por título");
        Console.WriteLine("2. Por director");
        Console.WriteLine("3. Por género");
        Console.WriteLine("4. Por año");
        Console.WriteLine("5. Por valoración mínima");
        int criterio = LeerEntero("Criterio de búsqueda: ", 1, 5);

        int encontradas = 0;

        switch (criterio)
        {
            case 1:
                string t = LeerTexto("Título (o parte): ").ToLower();
                for (int i = 0; i < titulos.Count; i++)
                {
                    if (titulos[i].ToLower().Contains(t))
                    {
                        MostrarPelicula(i);
                        encontradas++;
                    }
                }
                break;

            case 2:
                string d = LeerTexto("Director (o parte): ").ToLower();
                for (int i = 0; i < titulos.Count; i++)
                {
                    if (directores[i].ToLower().Contains(d))
                    {
                        MostrarPelicula(i);
                        encontradas++;
                    }
                }
                break;

            case 3:
                int g = PedirGenero();
                for (int i = 0; i < titulos.Count; i++)
                {
                    if (idGeneros[i] == g)
                    {
                        MostrarPelicula(i);
                        encontradas++;
                    }
                }
                break;

            case 4:
                int a = LeerEntero("Año: ", 1888, DateTime.Now.Year + 5);
                for (int i = 0; i < titulos.Count; i++)
                {
                    if (anios[i] == a)
                    {
                        MostrarPelicula(i);
                        encontradas++;
                    }
                }
                break;

            case 5:
                int minimo = LeerEntero("Valoración mínima (1-10): ", 1, 10);
                for (int i = 0; i < titulos.Count; i++)
                {
                    if (valoraciones[i] >= minimo)
                    {
                        MostrarPelicula(i);
                        encontradas++;
                    }
                }
                break;
        }

        if (encontradas == 0)
        {
            Console.WriteLine("No se encontraron resultados.");
        }
    }

    // =====================================================================
    // MODIFICAR
    // =====================================================================
    static void Modificar()
    {
        Console.WriteLine("\n--- Modificar película ---");

        if (titulos.Count == 0)
        {
            Console.WriteLine("No hay películas registradas.");
            return;
        }

        Listar();
        int numero = LeerEntero("Número de la película a modificar: ", 1, titulos.Count);
        int i = numero - 1;

        Console.WriteLine("¿Qué desea modificar?");
        Console.WriteLine("1. Título");
        Console.WriteLine("2. Director");
        Console.WriteLine("3. Año");
        Console.WriteLine("4. Género");
        Console.WriteLine("5. Valoración");
        int campo = LeerEntero("Opción: ", 1, 5);

        switch (campo)
        {
            case 1: titulos[i] = LeerTexto("Nuevo título: "); break;
            case 2: directores[i] = LeerTexto("Nuevo director: "); break;
            case 3: anios[i] = LeerEntero("Nuevo año: ", 1888, DateTime.Now.Year + 5); break;
            case 4: idGeneros[i] = PedirGenero(); break;
            case 5: valoraciones[i] = LeerEntero("Nueva valoración (1-10): ", 1, 10); break;
        }

        Console.WriteLine("Película modificada correctamente.");
    }

    // =====================================================================
    // ELIMINAR
    // =====================================================================
    static void Eliminar()
    {
        Console.WriteLine("\n--- Eliminar película ---");

        if (titulos.Count == 0)
        {
            Console.WriteLine("No hay películas registradas.");
            return;
        }

        Listar();
        int numero = LeerEntero("Número de la película a eliminar: ", 1, titulos.Count);
        int i = numero - 1;

        Console.Write("¿Eliminar '" + titulos[i] + "'? (s/n): ");
        string r = (Console.ReadLine() ?? "").Trim().ToLower();

        if (r == "s")
        {
            // Se elimina la misma posición en TODAS las listas
            titulos.RemoveAt(i);
            directores.RemoveAt(i);
            anios.RemoveAt(i);
            idGeneros.RemoveAt(i);
            valoraciones.RemoveAt(i);
            Console.WriteLine("Película eliminada correctamente.");
        }
        else
        {
            Console.WriteLine("Operación cancelada.");
        }
    }
}