using EcoSystem.Data.Models;

namespace EcoSystem.Business.Interfaces
{
    public interface IProductoService
    {
        Task<List<Producto>> ObtenerTodos();

        Task<Producto?> ObtenerPorId(int id);

        Task<Producto> Crear(Producto producto);

        Task Actualizar(int id, Producto producto);

        Task Eliminar(int id);
    }
}