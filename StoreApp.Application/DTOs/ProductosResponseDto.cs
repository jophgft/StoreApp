namespace StoreApp.Application.DTOs;


public record ProductosResponseDto(
    bool Exito,
    string Mensaje,
    IEnumerable<ProductoDto>? Productos = null
);
