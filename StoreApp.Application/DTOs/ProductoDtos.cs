using StoreApp.Domain.Enums;

namespace StoreApp.Application.DTOs;

public record ProductoDto(
    int Codigo,
    string Nombre,
    double Precio,
    int Stock,
    EstadoProducto Estado
);




