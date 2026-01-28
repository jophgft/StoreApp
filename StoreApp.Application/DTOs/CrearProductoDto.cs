namespace StoreApp.Application.DTOs;

public record CrearProductoDto(
    string Nombre,
    double Precio,
    int Stock
);
