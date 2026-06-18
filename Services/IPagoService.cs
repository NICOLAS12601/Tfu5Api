using Tfu5Api.Dtos;

namespace Tfu5Api.Services;

public interface IPagoService
{
    IEnumerable<PagoDto> ObtenerTodos();
    PagoDto ObtenerPorId(int id);
    PagoDto Crear(CrearPagoRequest request);
}
