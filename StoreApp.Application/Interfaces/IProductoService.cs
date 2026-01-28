using StoreApp.Application.DTOs;

namespace StoreApp.Application.Interfaces;

public interface IProductoService
{
    Task<ProductoResponseDto> CrearProductoAsync(CrearProductoDto dto);
    Task<ProductoResponseDto> ObtenerProductoPorCodigoAsync(int codigo);
    Task<ProductosResponseDto> ObtenerTodosLosProductosAsync();
    Task<ProductoResponseDto> ActualizarProductoAsync(int codigo, ActualizarProductoDto dto);
    Task<ProductoResponseDto> EliminarProductoAsync(int codigo);
}
