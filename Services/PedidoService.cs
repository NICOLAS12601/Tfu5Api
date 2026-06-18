using Tfu5Api.Dtos;
using Tfu5Api.Exceptions;
using Tfu5Api.Factories;
using Tfu5Api.Models;
using Tfu5Api.Repositories;

namespace Tfu5Api.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidos;
    private readonly IProductoRepository _productos;
    private readonly IPagoRepository _pagos;
    private readonly INotificacionService _notificaciones;
    private readonly PedidoFactory _factory;

    public PedidoService(
        IPedidoRepository pedidos,
        IProductoRepository productos,
        IPagoRepository pagos,
        INotificacionService notificaciones,
        PedidoFactory factory)
    {
        _pedidos = pedidos;
        _productos = productos;
        _pagos = pagos;
        _notificaciones = notificaciones;
        _factory = factory;
    }

    public IEnumerable<PedidoDto> ObtenerTodos() => _pedidos.ObtenerTodos().Select(MapToDto);

    public PedidoDto ObtenerPorId(int id) => MapToDto(BuscarOError(id));

    public PedidoDto Crear(CrearPedidoRequest request)
    {
        var pedido = _factory.Crear(request);
        _pedidos.Agregar(pedido);
        // La factory ya validó stock suficiente; acá lo descontamos del catálogo.
        AjustarStock(pedido, signo: -1);
        return MapToDto(pedido);
    }

    public PedidoDto Confirmar(int id) => AplicarTransicion(id, p => p.Confirmar());

    public PedidoDto Preparar(int id) => AplicarTransicion(id, p => p.MarcarEnPreparacion());

    public PedidoDto Entregar(int id) => AplicarTransicion(id, p => p.MarcarEntregado());

    public PedidoDto Cancelar(int id)
    {
        var pedido = BuscarOError(id);
        pedido.Cancelar();
        _pedidos.Actualizar(pedido);
        // Al cancelar, el stock reservado vuelve al catálogo.
        AjustarStock(pedido, signo: +1);
        return MapToDto(pedido);
    }

    public PedidoDto MarcarListo(int id)
    {
        var pedido = BuscarOError(id);
        pedido.MarcarListo();
        _pedidos.Actualizar(pedido);

        // Al quedar listo, se genera la notificación para avisar al cliente.
        _notificaciones.Crear(new CrearNotificacionRequest(
            pedido.Id, $"El pedido {pedido.Numero} está listo para retirar"));

        return MapToDto(pedido);
    }

    private PedidoDto AplicarTransicion(int id, Action<Pedido> transicion)
    {
        var pedido = BuscarOError(id);
        transicion(pedido);
        _pedidos.Actualizar(pedido);
        return MapToDto(pedido);
    }

    // Ajusta el stock de los productos del pedido: signo -1 descuenta (al crear),
    // signo +1 repone (al cancelar). Centralizado para no repetir el recorrido.
    private void AjustarStock(Pedido pedido, int signo)
    {
        foreach (var item in pedido.Items)
        {
            var producto = _productos.ObtenerPorId(item.ProductoId);
            if (producto is null) continue;
            producto.ActualizarStock(signo * item.Cantidad);
            _productos.Actualizar(producto);
        }
    }

    private Pedido BuscarOError(int id) =>
        _pedidos.ObtenerPorId(id) ?? throw new NotFoundException($"No existe el pedido {id}");

    private PedidoDto MapToDto(Pedido pedido)
    {
        var items = pedido.Items.Select(i => new ItemPedidoDto(
            i.ProductoId,
            _productos.ObtenerPorId(i.ProductoId)?.Nombre ?? "(producto eliminado)",
            i.Cantidad,
            i.PrecioUnitario,
            i.Subtotal)).ToList();

        var pago = _pagos.ObtenerPorPedido(pedido.Id);
        var pagoDto = pago is null
            ? null
            : new PagoDto(pago.Id, pago.PedidoId, pago.MedioPago, pago.Monto, pago.Estado, pago.Fecha);

        return new PedidoDto(
            pedido.Id,
            pedido.Numero,
            pedido.NombreCliente,
            pedido.Estado,
            pedido.FechaCreacion,
            pedido.Total,
            items,
            pagoDto);
    }
}
