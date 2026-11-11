// Clase Genero: representa un género de película (Acción, Drama, etc.)
class Genero
{
    // Solo se puede dar valor al Id cuando se crea el objeto
    public int Id { get; }
    public string Nombre { get; set; }

    // Constructor
    public Genero(int id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }

    public override string ToString()
    {
        return Id + ". " + Nombre;
    }
}