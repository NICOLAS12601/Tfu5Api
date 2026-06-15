using Tfu5Api.Dtos;
using Tfu5Api.Exceptions;
using Tfu5Api.Models;
using Tfu5Api.Repositories;

namespace Tfu5Api.Factories;

// Factory simple: centraliza la creación de un Pedido a partir del request.
// Resuelve cada producto, valida disponibilidad y arma los ItemPedido con el
// precio real del producto (el cliente no decide el precio).
public class PedidoFactory
{
    private readonly IProductoRepository _productos;

    public PedidoFactory(IProductoRepository productos) => _productos = productos;

    public Pedido Crear(CrearPedidoRequest request)
    {
        if (request.Items is null || request.Items.Count == 0)
            throw new ArgumentException("El pedido debe tener al menos un item", nameof(request));

        var items = new List<ItemPedido>();
        foreach (var linea in request.Items)
        {
            var producto = _productos.ObtenerPorId(linea.ProductoId)
                ?? throw new NotFoundException($"No existe el producto {linea.ProductoId}");

            if (!producto.Disponible)
                throw new ArgumentException($"El producto '{producto.Nombre}' no está disponible");

            if (linea.Cantidad > producto.Stock)
                throw new ArgumentException(
                    $"Stock insuficiente de '{producto.Nombre}': hay {producto.Stock}, se pidieron {linea.Cantidad}");

            items.Add(new ItemPedido(producto.Id, linea.Cantidad, producto.Precio));
        }

        return new Pedido(request.NombreCliente, items);
    }
}
