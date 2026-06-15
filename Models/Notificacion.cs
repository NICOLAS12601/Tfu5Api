using Tfu5Api.Models.Enums;
namespace Tfu5Api.Models;

public class Notificacion
{
    public int Id { get; set; }
    public int PedidoId { get; private set; }
    public string Mensaje { get; private set; }
    public DateTime FechaEnvio { get; private set; }
    public EstadoNotificacion Estado { get; private set; }

    public Notificacion(int pedidoId, string mensaje)
    {
        if (string.IsNullOrWhiteSpace(mensaje))
            throw new ArgumentException("El mensaje es obligatorio", nameof(mensaje));

        PedidoId = pedidoId;
        Mensaje = mensaje;
        FechaEnvio = DateTime.UtcNow;
        Estado = EstadoNotificacion.Pendiente;
    }

    public void MarcarEnviada()
    {
        if (Estado != EstadoNotificacion.Pendiente)
            throw new InvalidOperationException($"No se puede enviar una notificación en estado {Estado}");

        Estado = EstadoNotificacion.Enviada;
    }

    public void MarcarFallida()
    {
        if (Estado != EstadoNotificacion.Pendiente)
            throw new InvalidOperationException($"No se puede marcar como fallida una notificación en estado {Estado}");

        Estado = EstadoNotificacion.Fallida;
    }
}
