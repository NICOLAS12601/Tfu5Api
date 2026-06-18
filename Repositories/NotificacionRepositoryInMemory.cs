using Tfu5Api.Models;

namespace Tfu5Api.Repositories;

public class NotificacionRepositoryInMemory : INotificacionRepository
{
    private readonly List<Notificacion> _notificaciones = new();
    private int _siguienteId = 1;

    public IEnumerable<Notificacion> ObtenerTodos() => _notificaciones;

    public Notificacion? ObtenerPorId(int id) => _notificaciones.FirstOrDefault(n => n.Id == id);

    public Notificacion Agregar(Notificacion notificacion)
    {
        notificacion.Id = _siguienteId++;
        _notificaciones.Add(notificacion);
        return notificacion;
    }

    public void Actualizar(Notificacion notificacion)
    {
        var indice = _notificaciones.FindIndex(n => n.Id == notificacion.Id);
        if (indice >= 0)
            _notificaciones[indice] = notificacion;
    }
}
