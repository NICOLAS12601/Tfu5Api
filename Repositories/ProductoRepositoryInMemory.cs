using Tfu5Api.Models;

namespace Tfu5Api.Repositories;

public class ProductoRepositoryInMemory : IProductoRepository
{
    private readonly List<Producto> _productos = new();
    private int _siguienteId = 1;

    public IEnumerable<Producto> ObtenerTodos() => _productos;

    public Producto? ObtenerPorId(int id) => _productos.FirstOrDefault(p => p.Id == id);

    public Producto Agregar(Producto producto)
    {
        producto.Id = _siguienteId++;
        _productos.Add(producto);
        return producto;
    }

    public void Actualizar(Producto producto)
    {
        var indice = _productos.FindIndex(p => p.Id == producto.Id);
        if (indice >= 0)
            _productos[indice] = producto;
    }

    public void Eliminar(int id) => _productos.RemoveAll(p => p.Id == id);
}
