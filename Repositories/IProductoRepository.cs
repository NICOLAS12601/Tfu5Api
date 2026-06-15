using Tfu5Api.Models;

namespace Tfu5Api.Repositories;

public interface IProductoRepository
{
    IEnumerable<Producto> ObtenerTodos();
    Producto? ObtenerPorId(int id);
    Producto Agregar(Producto producto);
    void Actualizar(Producto producto);
    void Eliminar(int id);
}
