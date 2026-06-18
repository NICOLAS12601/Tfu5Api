using Tfu5Api.Models.Enums;
namespace Tfu5Api.Models;

public class Pedido{

    public int Id { get; set; }
    public string Numero { get; private set; }
    public string CodigoQR { get; private set; }
    public EstadoPedido Estado {get ; private set; }
    public DateTime FechaCreacion { get; private set; }
    public decimal Total { get; private set; }
    public string NombreCliente { get; private set; }

    private readonly List<ItemPedido> _items;
    public IReadOnlyCollection<ItemPedido> Items => _items;

    public Pedido(string nombreCliente, List<ItemPedido> items)
    {
        if(string.IsNullOrWhiteSpace(nombreCliente))
         throw new ArgumentException("El nombre del cliente es obligatorio", nameof(nombreCliente));

        if(items.Count == 0)
         throw new ArgumentException("La lista de pedido no puede estar vacia", nameof(items));

        NombreCliente =  nombreCliente;
        _items = items;
        Total = items.Sum(i => i.Subtotal);
        FechaCreacion = DateTime.UtcNow;
        Estado = EstadoPedido.PendienteDePago;
        Numero = Guid.NewGuid().ToString("N")[..8].ToUpper();
        CodigoQR = Guid.NewGuid().ToString();
    }

    public void Confirmar()
    {
        if(Estado != EstadoPedido.PendienteDePago)
         throw new InvalidOperationException(
            $"No se puede confirmar un pedido en estado {Estado}");

        Estado = EstadoPedido.Confirmado;
    }

    public void MarcarEnPreparacion()
    {
        if(Estado != EstadoPedido.Confirmado)
         throw new InvalidOperationException(
            $"No se puede enviar a preparar un pedido en estado {Estado}");

        Estado = EstadoPedido.EnPreparacion;
    }

    // Acepta desde Confirmado (flujo directo de la consigna) o desde EnPreparacion
    // (flujo enriquecido del frontend). El paso de preparación es opcional.
    public void MarcarListo()
    {
        if(Estado != EstadoPedido.Confirmado && Estado != EstadoPedido.EnPreparacion)
         throw new InvalidOperationException(
            $"No se puede marcar como listo un pedido en estado {Estado}");

        Estado = EstadoPedido.Listo;
    }

    public void MarcarEntregado()
    {
        if(Estado != EstadoPedido.Listo)
         throw new InvalidOperationException(
            $"No se puede marcar como entregado un pedido en estado {Estado}");

        Estado = EstadoPedido.Entregado;
    }

    public void Cancelar ()
    {
        if(Estado != EstadoPedido.PendienteDePago 
           && Estado != EstadoPedido.Confirmado 
           && Estado != EstadoPedido.EnPreparacion)
         throw new InvalidOperationException(
            $"No se puede cancelar un pedido en estado {Estado}");

        Estado = EstadoPedido.Cancelado; 
    }
}