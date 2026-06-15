using Tfu5Api.Dtos;
using Tfu5Api.Exceptions;
using Tfu5Api.Models;
using Tfu5Api.Repositories;

namespace Tfu5Api.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _productos;

    public ProductoService(IProductoRepository productos) => _productos = productos;

    public IEnumerable<ProductoDto> ObtenerTodos() =>
        _productos.ObtenerTodos().Select(MapToDto);

    public ProductoDto ObtenerPorId(int id) => MapToDto(BuscarOError(id));

    public ProductoDto Crear(CrearProductoRequest request)
    {
        var producto = new Producto(request.Nombre, request.Descripcion, request.Precio, request.Stock);
        _productos.Agregar(producto);
        return MapToDto(producto);
    }

    public ProductoDto Actualizar(int id, ActualizarProductoRequest request)
    {
        var producto = BuscarOError(id);

        producto.ActualizarPrecio(request.Precio);
        producto.ActualizarStock(request.Stock - producto.Stock);
        if (request.Activo) producto.Activar(); else producto.Desactivar();

        _productos.Actualizar(producto);
        return MapToDto(producto);
    }

    public void Eliminar(int id)
    {
        BuscarOError(id);
        _productos.Eliminar(id);
    }

    private Producto BuscarOError(int id) =>
        _productos.ObtenerPorId(id) ?? throw new NotFoundException($"No existe el producto {id}");

    private static ProductoDto MapToDto(Producto p) =>
        new(p.Id, p.Nombre, p.Descripcion, p.Precio, p.Stock, p.Disponible);
}
