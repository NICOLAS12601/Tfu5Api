namespace Tfu5Api.Exceptions;

// Se lanza cuando no existe el recurso pedido. El middleware la traduce a 404.
public class NotFoundException : Exception
{
    public NotFoundException(string mensaje) : base(mensaje) { }
}
