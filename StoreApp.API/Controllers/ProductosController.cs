using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.DTOs;
using StoreApp.Application.Interfaces;
using StoreApp.Application.Services;

namespace StoreApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    /// <summary>
    /// Obtiene todos los productos
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ProductosResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductosResponseDto>> ObtenerTodos()
    {
        var resultado = await _productoService.ObtenerTodosLosProductosAsync();
        return Ok(resultado);
    }

    /// <summary>
    /// Obtiene un producto por su código
    /// </summary>
    [HttpGet("{codigo}")]
    [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoResponseDto>> ObtenerPorCodigo(int codigo)
    {
        var resultado = await _productoService.ObtenerProductoPorCodigoAsync(codigo);
        
        if (!resultado.Exito)
            return NotFound(resultado);

        return Ok(resultado);
    }

    /// <summary>
    /// Crea un nuevo producto
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductoResponseDto>> Crear([FromBody] CrearProductoDto dto)
    {
        var resultado = await _productoService.CrearProductoAsync(dto);
        
        if (!resultado.Exito)
            return BadRequest(resultado);

        return CreatedAtAction(
            nameof(ObtenerPorCodigo),
            new { codigo = resultado.Producto!.Codigo },
            resultado
        );
    }

    /// <summary>
    /// Actualiza un producto existente
    /// </summary>
    [HttpPut("{codigo}")]
    [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoResponseDto>> Actualizar(
        int codigo,
        [FromBody] ActualizarProductoDto dto)
    {
        var resultado = await _productoService.ActualizarProductoAsync(codigo, dto);
        
        if (!resultado.Exito)
        {
            if (resultado.Mensaje.Contains("no encontrado"))
                return NotFound(resultado);
            
            return BadRequest(resultado);
        }

        return Ok(resultado);
    }

    /// <summary>
    /// Elimina un producto
    /// </summary>
    [HttpDelete("{codigo}")]
    [ProducesResponseType(typeof(ProductoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoResponseDto>> Eliminar(int codigo)
    {
        var resultado = await _productoService.EliminarProductoAsync(codigo);
        
        if (!resultado.Exito)
            return NotFound(resultado);

        return Ok(resultado);
    }
}
