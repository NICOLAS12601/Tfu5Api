using Tfu5Api.Models.Enums;

namespace Tfu5Api.Dtos;

public record ItemPedidoDto(
    int ProductoId,
    string NombreProducto,
    int Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal);

public record PedidoDto(
    int Id,
    string Numero,
    string NombreCliente,
    EstadoPedido Estado,
    DateTime FechaCreacion,
    decimal Total,
    IReadOnlyCollection<ItemPedidoDto> Items,
    PagoDto? Pago);

public record CrearPedidoRequest(
    string NombreCliente,
    List<ItemPedidoRequest> Items);

public record ItemPedidoRequest(
    int ProductoId,
    int Cantidad);
