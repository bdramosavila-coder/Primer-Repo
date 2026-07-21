using EcoSystem.API;
using EcoSystem.Business.Interfaces;
using EcoSystem.Business.Services;
using EcoSystem.Data;
using EcoSystem.Data.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token JWT en el formato: Bearer {token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddAuthorization();

var jwtSettingsConfig = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? new JwtSettings();

builder.Services.AddSingleton(jwtSettingsConfig);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettingsConfig.SecretKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettingsConfig.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettingsConfig.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

var useInMemory = builder.Configuration.GetValue<bool>("UseInMemoryDatabase");
if (useInMemory)
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("EcoSystemInMemory"));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));
}

builder.Services.AddScoped<IProductoService, ProductoService>();

var app = builder.Build();
var useInMemoryDbAtRuntime = app.Configuration.GetValue<bool>("UseInMemoryDatabase");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    try
    {
        if (useInMemoryDbAtRuntime)
        {
            db.Database.EnsureCreated();
        }
        else if (await db.Database.CanConnectAsync())
        {
            db.Database.Migrate();
        }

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

        if (!db.Users.Any())
        {
            var demoUser = new User
            {
                Username = "admin",
                PasswordHash = "admin123",
                Role = "Admin"
            };

            db.Users.Add(demoUser);
            db.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "No se pudo inicializar la base de datos. Continuando sin migración.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new { Message = "API en ejecución. Usa /api/productos para listar productos." }));
app.MapControllers();

app.Run();



