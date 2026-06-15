using Tfu5Api.Dtos;
using Tfu5Api.Models;
using Tfu5Api.Repositories;
using Tfu5Api.Services;

namespace Tfu5Api;

// Carga datos iniciales para poder probar la API sin tener que crear todo a mano.
public static class SeedData
{
    public static void Inicializar(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var productos = sp.GetRequiredService<IProductoRepository>();
        if (productos.ObtenerTodos().Any())
            return;

        productos.Agregar(new Producto("Hamburguesa clásica", "Carne, lechuga, tomate y queso", 850, 20));
        productos.Agregar(new Producto("Papas fritas", "Porción grande", 450, 35));
        productos.Agregar(new Producto("Pancho completo", "Con todos los aderezos", 600, 0));
        productos.Agregar(new Producto("Gaseosa 500ml", "Línea Coca-Cola", 400, 50));
        productos.Agregar(new Producto("Wrap veggie", "Vegetales grillados y hummus", 780, 12));

        var pedidos = sp.GetRequiredService<IPedidoService>();
        pedidos.Crear(new CrearPedidoRequest("Cliente Demo", new List<ItemPedidoRequest>
        {
            new(1, 2),
            new(4, 1)
        }));
    }
}
