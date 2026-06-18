using Tfu5Api.Dtos;

namespace Tfu5Api.Services;

public interface INotificacionService
{
    IEnumerable<NotificacionDto> ObtenerTodos();
    NotificacionDto ObtenerPorId(int id);
    NotificacionDto Crear(CrearNotificacionRequest request);
    NotificacionDto MarcarEnviada(int id);
}
