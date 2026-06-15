using Tfu5Api.Models.Enums;
namespace Tfu5Api.Models;

public class Pago
{
    public int Id { get; set; }
    public int PedidoId { get; private set; }
    public MedioPago MedioPago { get; private set; }
    public decimal Monto { get; private set; }
    public EstadoPago Estado { get; private set; }
    public DateTime Fecha { get; private set; }

    public Pago(int pedidoId, MedioPago medioPago, decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser mayor a cero", nameof(monto));

        PedidoId = pedidoId;
        MedioPago = medioPago;
        Monto = monto;
        Estado = EstadoPago.Pendiente;
        Fecha = DateTime.UtcNow;
    }

    public void Aprobar()
    {
        if (Estado != EstadoPago.Pendiente)
            throw new InvalidOperationException($"No se puede aprobar un pago en estado {Estado}");

        Estado = EstadoPago.Aprobado;
    }

    public void Rechazar()
    {
        if (Estado != EstadoPago.Pendiente)
            throw new InvalidOperationException($"No se puede rechazar un pago en estado {Estado}");

        Estado = EstadoPago.Rechazado;
    }

    public void Devolver()
    {
        if (Estado != EstadoPago.Aprobado)
            throw new InvalidOperationException($"No se puede devolver un pago en estado {Estado}");

        Estado = EstadoPago.Devuelto;
    }
}
