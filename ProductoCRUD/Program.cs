using Microsoft.EntityFrameworkCore;
using ProductoCRUD.Data;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("¡API de Productos funcionando!");

        // Aquí puedes agregar tu lógica de CRUD
        using (var context = new AppDbContext())
        {
            // Crear la base de datos si no existe
            context.Database.EnsureCreated();
            Console.WriteLine("Base de datos inicializada.");
        }
    }
}
