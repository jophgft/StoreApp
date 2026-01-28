using StoreApp.Domain.Enums;
using StoreApp.Domain.Exceptions;

namespace StoreApp.Domain.Entities;

public class Producto
{
    public int Codigo { get; private set; }
    public string Nombre { get; private set; }
    public double Precio { get; private set; }
    public int Stock { get; private set; }
    public EstadoProducto Estado { get; private set; }

    // Constructor privado para EF Core
    private Producto() { }

    public Producto(string nombre, double precio, int stock)
    {
        if (precio <= 0)
            throw new ReglaNegocioException("El precio del producto no puede ser menor o igual a cero");

        if (stock < 0)
            throw new ReglaNegocioException("El stock del producto no puede ser menor que cero");

        Codigo = GenerarCodigo();
        Nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
        Precio = precio;
        Stock = stock;
        Estado = EstadoProducto.DISPONIBLE;
    }

    public void ActualizarPrecio(double nuevoPrecio)
    {
        if (nuevoPrecio <= 0)
            throw new ReglaNegocioException($"El precio del producto {Nombre} no puede ser menor o igual que cero");

        Precio = nuevoPrecio;
    }

    public void AgregarAlStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException($"La cantidad para agregar al stock del producto {Nombre} no puede ser menor o igual que cero");

        Stock += cantidad;
        
        if (Stock > 0 && Estado == EstadoProducto.AGOTADO)
            Estado = EstadoProducto.DISPONIBLE;
    }

    public void RemoverDelStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException("La cantidad a remover debe ser mayor a cero");

        if (Stock < cantidad)
            throw new ReglaNegocioException($"La cantidad a remover del stock del producto {Nombre} no puede ser mayor al stock actual ({Stock})");

        Stock -= cantidad;

        if (Stock == 0)
            Estado = EstadoProducto.AGOTADO;
    }

    public void CambiarEstado(EstadoProducto nuevoEstado)
    {
        Estado = nuevoEstado;
    }

    private static int GenerarCodigo()
    {
        return Random.Shared.Next(100000, 1000000);
    }

    public override string ToString()
    {
        return $"ID: {Codigo} | Nombre: {Nombre} | Precio: ${Precio:N0} | Stock: {Stock} | Estado: {Estado}";
    }
}
