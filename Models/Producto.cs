    namespace Tfu5Api.Models;

public class Producto 
{   
    //Lo determina la base al persistirlo por eso el set público
    public int Id { get; set; }

    public string Nombre { get; private set; }
    public string Descripcion { get; private set; }
    public decimal Precio { get; private set; }
    public int Stock { get; private set; }
    public bool Activo { get; private set; }

    public bool Disponible => Activo && Stock > 0;

    public Producto(string nombre, string descripcion, decimal precio, int stock)
    {
        if(string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio", nameof(nombre));
        if(precio<=0)
            throw new ArgumentException("El precio debe ser mayor a cero",nameof(precio));    
        if(stock<0)
            throw new ArgumentException("El stock no puede ser negativo",nameof(stock));

        Nombre = nombre;
        Descripcion = descripcion;
        Precio = precio;
        Stock = stock;
        Activo = true;

    }

    public void ActualizarPrecio(decimal nuevoPrecio){
        if(nuevoPrecio<=0)
            throw new ArgumentException("El precio debe ser mayor a cero", nameof(nuevoPrecio));

        Precio = nuevoPrecio;
    }

    public void ActualizarStock(int cantidad){
        if(Stock + cantidad < 0){
            throw new InvalidOperationException("Esta restando más unidades de las disponibles");
        }
        
        Stock += cantidad;
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;
}