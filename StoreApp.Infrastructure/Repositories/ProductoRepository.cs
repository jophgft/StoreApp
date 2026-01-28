using Microsoft.EntityFrameworkCore;
using StoreApp.Domain.Entities;
using StoreApp.Domain.Repositories;
using StoreApp.Infrastructure.Data;

namespace StoreApp.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly ApplicationDbContext _context;

    public ProductoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Producto?> ObtenerPorCodigoAsync(int codigo)
    {
        return await _context.Productos
            .FirstOrDefaultAsync(p => p.Codigo == codigo);
    }

    public async Task<IEnumerable<Producto>> ObtenerTodosAsync()
    {
        return await _context.Productos
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<Producto> CrearAsync(Producto producto)
    {
        // Verificar que el código no exista
        while (await ExisteAsync(producto.Codigo))
        {
            // Si el código ya existe, generar uno nuevo
            var nuevoProducto = new Producto(producto.Nombre, producto.Precio, producto.Stock);
            producto = nuevoProducto;
        }

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return producto;
    }

    public async Task ActualizarAsync(Producto producto)
    {
        _context.Entry(producto).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int codigo)
    {
        var producto = await ObtenerPorCodigoAsync(codigo);
        if (producto != null)
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExisteAsync(int codigo)
    {
        return await _context.Productos
            .AnyAsync(p => p.Codigo == codigo);
    }
}
