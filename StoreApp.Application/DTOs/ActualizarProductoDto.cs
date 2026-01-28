using StoreApp.Domain.Enums;

namespace StoreApp.Application.DTOs;

public record ActualizarProductoDto(
    double? Precio,
    int? AgregarStock,
    int? RemoverStock,
    EstadoProducto? Estado
);
