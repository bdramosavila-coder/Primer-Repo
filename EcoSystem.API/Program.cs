using EcoSystem.Business.Interfaces;
using EcoSystem.Business.Services;
using EcoSystem.Data;
using EcoSystem.Data.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));

builder.Services.AddScoped<IProductoService, ProductoService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Categorias.Any())
    {
        var categorias = new[]
        {
            new Categoria { Nombre = "Tecnología" },
            new Categoria { Nombre = "Electrónica" },
            new Categoria { Nombre = "Hogar" }
        };

        db.Categorias.AddRange(categorias);
        db.SaveChanges();

        var productos = new[]
        {
            new Producto { Nombre = "Laptop Gamer", Precio = 1599.99m, Stock = 10, CategoriaId = categorias[0].Id },
            new Producto { Nombre = "Smartphone OLED", Precio = 899.90m, Stock = 25, CategoriaId = categorias[1].Id },
            new Producto { Nombre = "Auriculares Bluetooth", Precio = 129.50m, Stock = 40, CategoriaId = categorias[1].Id },
            new Producto { Nombre = "Televisor 4K", Precio = 1199.99m, Stock = 8, CategoriaId = categorias[1].Id },
            new Producto { Nombre = "Cafetera Espresso", Precio = 249.00m, Stock = 20, CategoriaId = categorias[2].Id },
            new Producto { Nombre = "Aspiradora Robot", Precio = 399.99m, Stock = 15, CategoriaId = categorias[2].Id },
            new Producto { Nombre = "Microondas Digital", Precio = 149.95m, Stock = 18, CategoriaId = categorias[2].Id },
            new Producto { Nombre = "Teclado Mecánico", Precio = 89.99m, Stock = 35, CategoriaId = categorias[0].Id },
            new Producto { Nombre = "Monitor Curvo", Precio = 299.99m, Stock = 12, CategoriaId = categorias[0].Id },
            new Producto { Nombre = "SSD NVMe 1TB", Precio = 159.99m, Stock = 30, CategoriaId = categorias[0].Id },
            new Producto { Nombre = "Cámara DSLR", Precio = 749.00m, Stock = 7, CategoriaId = categorias[1].Id },
            new Producto { Nombre = "Lámpara Inteligente", Precio = 49.99m, Stock = 50, CategoriaId = categorias[2].Id },
            new Producto { Nombre = "Router WiFi 6", Precio = 129.99m, Stock = 22, CategoriaId = categorias[0].Id },
            new Producto { Nombre = "Impresora Láser", Precio = 279.99m, Stock = 10, CategoriaId = categorias[2].Id },
            new Producto { Nombre = "Smartwatch", Precio = 199.99m, Stock = 30, CategoriaId = categorias[1].Id }
        };

        db.Productos.AddRange(productos);
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new { Message = "API en ejecución. Usa /api/productos para listar productos." }));
app.MapControllers();

app.Run();



