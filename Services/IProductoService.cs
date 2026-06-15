using Tfu5Api.Dtos;

namespace Tfu5Api.Services;

public interface IProductoService
{
    IEnumerable<ProductoDto> ObtenerTodos();
    ProductoDto ObtenerPorId(int id);
    ProductoDto Crear(CrearProductoRequest request);
    ProductoDto Actualizar(int id, ActualizarProductoRequest request);
    void Eliminar(int id);
}
