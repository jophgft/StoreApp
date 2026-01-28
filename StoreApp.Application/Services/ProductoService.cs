using StoreApp.Application.DTOs;
using StoreApp.Application.Interfaces;
using StoreApp.Domain.Entities;
using StoreApp.Domain.Exceptions;
using StoreApp.Domain.Repositories;

namespace StoreApp.Application.Services;



public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(IProductoRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductoResponseDto> CrearProductoAsync(CrearProductoDto dto)
    {
        try
        {
            var producto = new Producto(dto.Nombre, dto.Precio, dto.Stock);
            await _repository.CrearAsync(producto);

            return new ProductoResponseDto(
                true,
                "Producto creado exitosamente",
                MapearADto(producto)
            );
        }
        catch (ReglaNegocioException ex)
        {
            return new ProductoResponseDto(false, ex.Message);
        }
        catch (Exception ex)
        {
            return new ProductoResponseDto(false, $"Error al crear el producto: {ex.Message}");
        }
    }

    public async Task<ProductoResponseDto> ObtenerProductoPorCodigoAsync(int codigo)
    {
        try
        {
            var producto = await _repository.ObtenerPorCodigoAsync(codigo);
            
            if (producto == null)
                return new ProductoResponseDto(false, $"Producto con código {codigo} no encontrado");

            return new ProductoResponseDto(
                true,
                "Producto encontrado",
                MapearADto(producto)
            );
        }
        catch (Exception ex)
        {
            return new ProductoResponseDto(false, $"Error al obtener el producto: {ex.Message}");
        }
    }

    public async Task<ProductosResponseDto> ObtenerTodosLosProductosAsync()
    {
        try
        {
            var productos = await _repository.ObtenerTodosAsync();
            var productosDto = productos.Select(MapearADto);

            return new ProductosResponseDto(
                true,
                "Productos obtenidos exitosamente",
                productosDto
            );
        }
        catch (Exception ex)
        {
            return new ProductosResponseDto(false, $"Error al obtener los productos: {ex.Message}");
        }
    }

    public async Task<ProductoResponseDto> ActualizarProductoAsync(int codigo, ActualizarProductoDto dto)
    {
        try
        {
            var producto = await _repository.ObtenerPorCodigoAsync(codigo);
            
            if (producto == null)
                return new ProductoResponseDto(false, $"Producto con código {codigo} no encontrado");

            if (dto.Precio.HasValue)
                producto.ActualizarPrecio(dto.Precio.Value);

            if (dto.AgregarStock.HasValue)
                producto.AgregarAlStock(dto.AgregarStock.Value);

            if (dto.RemoverStock.HasValue)
                producto.RemoverDelStock(dto.RemoverStock.Value);

            if (dto.Estado.HasValue)
                producto.CambiarEstado(dto.Estado.Value);

            await _repository.ActualizarAsync(producto);

            return new ProductoResponseDto(
                true,
                "Producto actualizado exitosamente",
                MapearADto(producto)
            );
        }
        catch (ReglaNegocioException ex)
        {
            return new ProductoResponseDto(false, ex.Message);
        }
        catch (Exception ex)
        {
            return new ProductoResponseDto(false, $"Error al actualizar el producto: {ex.Message}");
        }
    }

    public async Task<ProductoResponseDto> EliminarProductoAsync(int codigo)
    {
        try
        {
            var existe = await _repository.ExisteAsync(codigo);
            
            if (!existe)
                return new ProductoResponseDto(false, $"Producto con código {codigo} no encontrado");

            await _repository.EliminarAsync(codigo);

            return new ProductoResponseDto(true, "Producto eliminado exitosamente");
        }
        catch (Exception ex)
        {
            return new ProductoResponseDto(false, $"Error al eliminar el producto: {ex.Message}");
        }
    }

    private static ProductoDto MapearADto(Producto producto)
    {
        return new ProductoDto(
            producto.Codigo,
            producto.Nombre,
            producto.Precio,
            producto.Stock,
            producto.Estado
        );
    }
}
