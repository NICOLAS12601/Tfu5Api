using Tfu5Api.Models;

namespace Tfu5Api.Repositories;

public interface IPedidoRepository
{
    IEnumerable<Pedido> ObtenerTodos();
    Pedido? ObtenerPorId(int id);
    Pedido Agregar(Pedido pedido);
    void Actualizar(Pedido pedido);
}
