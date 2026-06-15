namespace Tfu5Api.Dtos;

public record ProductoDto(
    int Id,
    string Nombre,
    string Descripcion,
    decimal Precio,
    int Stock,
    bool Disponible);

public record CrearProductoRequest(
    string Nombre,
    string Descripcion,
    decimal Precio,
    int Stock);

public record ActualizarProductoRequest(
    decimal Precio,
    int Stock,
    bool Activo);
