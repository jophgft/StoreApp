namespace StoreApp.Application.DTOs;


public record ProductoResponseDto(
    bool Exito,
    string Mensaje,
    ProductoDto? Producto = null
);