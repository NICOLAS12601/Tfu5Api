using Tfu5Api.Dtos;
using Tfu5Api.Exceptions;
using Tfu5Api.Models;
using Tfu5Api.Repositories;

namespace Tfu5Api.Services;

public class NotificacionService : INotificacionService
{
    private readonly INotificacionRepository _notificaciones;

    public NotificacionService(INotificacionRepository notificaciones) => _notificaciones = notificaciones;

    public IEnumerable<NotificacionDto> ObtenerTodos() =>
        _notificaciones.ObtenerTodos().Select(MapToDto);

    public NotificacionDto ObtenerPorId(int id) => MapToDto(BuscarOError(id));

    public NotificacionDto Crear(CrearNotificacionRequest request)
    {
        var notificacion = new Notificacion(request.PedidoId, request.Mensaje);
        _notificaciones.Agregar(notificacion);
        return MapToDto(notificacion);
    }

    public NotificacionDto MarcarEnviada(int id)
    {
        var notificacion = BuscarOError(id);
        notificacion.MarcarEnviada();
        _notificaciones.Actualizar(notificacion);
        return MapToDto(notificacion);
    }

    private Notificacion BuscarOError(int id) =>
        _notificaciones.ObtenerPorId(id) ?? throw new NotFoundException($"No existe la notificación {id}");

    private static NotificacionDto MapToDto(Notificacion n) =>
        new(n.Id, n.PedidoId, n.Mensaje, n.FechaEnvio, n.Estado);
}
