using Tfu5Api.Models;

namespace Tfu5Api.Repositories;

public interface INotificacionRepository
{
    IEnumerable<Notificacion> ObtenerTodos();
    Notificacion? ObtenerPorId(int id);
    Notificacion Agregar(Notificacion notificacion);
    void Actualizar(Notificacion notificacion);
}
