using Tfu5Api.Models.Enums;

namespace Tfu5Api.Dtos;

public record PagoDto(
    int Id,
    int PedidoId,
    MedioPago MedioPago,
    decimal Monto,
    EstadoPago Estado,
    DateTime Fecha);

public record CrearPagoRequest(
    int PedidoId,
    MedioPago MedioPago);
