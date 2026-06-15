using Tfu5Api.Models;

namespace Tfu5Api.Repositories;

public class PedidoRepositoryInMemory : IPedidoRepository
{
    private readonly List<Pedido> _pedidos = new();
    private int _siguienteId = 1;

    public IEnumerable<Pedido> ObtenerTodos() => _pedidos;

    public Pedido? ObtenerPorId(int id) => _pedidos.FirstOrDefault(p => p.Id == id);

    public Pedido Agregar(Pedido pedido)
    {
        pedido.Id = _siguienteId++;
        _pedidos.Add(pedido);
        return pedido;
    }

    public void Actualizar(Pedido pedido)
    {
        var indice = _pedidos.FindIndex(p => p.Id == pedido.Id);
        if (indice >= 0)
            _pedidos[indice] = pedido;
    }
}
