using Tfu5Api.Dtos;
using Tfu5Api.Exceptions;
using Tfu5Api.Models;
using Tfu5Api.Models.Enums;
using Tfu5Api.Repositories;

namespace Tfu5Api.Services;

public class PagoService : IPagoService
{
    private readonly IPagoRepository _pagos;
    private readonly IPedidoRepository _pedidos;

    public PagoService(IPagoRepository pagos, IPedidoRepository pedidos)
    {
        _pagos = pagos;
        _pedidos = pedidos;
    }

    public IEnumerable<PagoDto> ObtenerTodos() => _pagos.ObtenerTodos().Select(MapToDto);

    public PagoDto ObtenerPorId(int id) =>
        MapToDto(_pagos.ObtenerPorId(id) ?? throw new NotFoundException($"No existe el pago {id}"));

    public PagoDto Crear(CrearPagoRequest request)
    {
        var pedido = _pedidos.ObtenerPorId(request.PedidoId)
            ?? throw new NotFoundException($"No existe el pedido {request.PedidoId}");

        if (pedido.Estado != EstadoPedido.PendienteDePago)
            throw new InvalidOperationException(
                $"El pedido {pedido.Numero} no está pendiente de pago (estado: {pedido.Estado})");

        // El pago por el total se aprueba y eso confirma el pedido.
        var pago = new Pago(pedido.Id, request.MedioPago, pedido.Total);
        pago.Aprobar();
        _pagos.Agregar(pago);

        pedido.Confirmar();
        _pedidos.Actualizar(pedido);

        return MapToDto(pago);
    }

    private static PagoDto MapToDto(Pago p) =>
        new(p.Id, p.PedidoId, p.MedioPago, p.Monto, p.Estado, p.Fecha);
}
