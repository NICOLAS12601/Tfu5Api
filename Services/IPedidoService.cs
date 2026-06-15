using Tfu5Api.Dtos;

namespace Tfu5Api.Services;

public interface IPedidoService
{
    IEnumerable<PedidoDto> ObtenerTodos();
    PedidoDto ObtenerPorId(int id);
    PedidoDto Crear(CrearPedidoRequest request);
    PedidoDto Confirmar(int id);
    PedidoDto Preparar(int id);
    PedidoDto MarcarListo(int id);
    PedidoDto Entregar(int id);
    PedidoDto Cancelar(int id);
}
