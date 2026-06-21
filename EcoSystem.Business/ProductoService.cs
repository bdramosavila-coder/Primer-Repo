using Microsoft.EntityFrameworkCore;
using EcoSystem.Data;
using EcoSystem.Data.Models;
using EcoSystem.Business.Interfaces;

namespace EcoSystem.Business.Services
{
    public class ProductoService : IProductoService
    {
        private readonly AppDbContext _context;

        public ProductoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ObtenerTodos()
        {
            return await _context.Productos.ToListAsync();
        }

        public async Task<Producto?> ObtenerPorId(int id)
        {
            return await _context.Productos.FindAsync(id);
        }

        public async Task<Producto> Crear(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task Actualizar(int id, Producto producto)
        {
            producto.Id = id;

            _context.Entry(producto).State =
                EntityState.Modified;

            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(int id)
        {
            var producto =
                await _context.Productos.FindAsync(id);

            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
            }
        }
    }
}