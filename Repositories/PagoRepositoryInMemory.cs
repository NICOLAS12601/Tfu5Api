using Tfu5Api.Models;

namespace Tfu5Api.Repositories;

public class PagoRepositoryInMemory : IPagoRepository
{
    private readonly List<Pago> _pagos = new();
    private int _siguienteId = 1;

    public IEnumerable<Pago> ObtenerTodos() => _pagos;

    public Pago? ObtenerPorId(int id) => _pagos.FirstOrDefault(p => p.Id == id);

    public Pago? ObtenerPorPedido(int pedidoId) => _pagos.FirstOrDefault(p => p.PedidoId == pedidoId);

    public Pago Agregar(Pago pago)
    {
        pago.Id = _siguienteId++;
        _pagos.Add(pago);
        return pago;
    }
}
