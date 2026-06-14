namespace Tfu5Api.Models;

public class ItemPedido
{   
    //Lo determina la base al persistirlo por eso el set público
    public int Id { get ; set; }

    public int  ProductoId { get; private set; }
    public int Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    
    public decimal Subtotal => Cantidad * PrecioUnitario; 

    public ItemPedido(int productoId, int cantidad, 
                     decimal precioUnitario)
    {
        if(cantidad <= 0)
            throw new ArgumentException("La cantidad del producto debe ser mayor a ser 0", nameof(cantidad));
        
        if(precioUnitario<=0)
            throw new ArgumentException("El precio debe ser mayor a cero", nameof(precioUnitario));

        ProductoId =  productoId;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
    }
}