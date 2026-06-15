using Tfu5Api.Models.Enums;

namespace Tfu5Api.Dtos;

public record NotificacionDto(
    int Id,
    int PedidoId,
    string Mensaje,
    DateTime FechaEnvio,
    EstadoNotificacion Estado);

public record CrearNotificacionRequest(
    int PedidoId,
    string Mensaje);
