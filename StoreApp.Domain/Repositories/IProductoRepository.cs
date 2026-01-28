using StoreApp.Domain.Entities;

namespace StoreApp.Domain.Repositories;

public interface IProductoRepository
{
    Task<Producto?> ObtenerPorCodigoAsync(int codigo);
    Task<IEnumerable<Producto>> ObtenerTodosAsync();
    Task<Producto> CrearAsync(Producto producto);
    Task ActualizarAsync(Producto producto);
    Task EliminarAsync(int codigo);
    Task<bool> ExisteAsync(int codigo);
}
