using Tfu5Api.Models;

namespace Tfu5Api.Repositories;

public interface IPagoRepository
{
    IEnumerable<Pago> ObtenerTodos();
    Pago? ObtenerPorId(int id);
    Pago? ObtenerPorPedido(int pedidoId);
    Pago Agregar(Pago pago);
}
