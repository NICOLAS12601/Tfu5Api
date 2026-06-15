using Microsoft.AspNetCore.Mvc;
using Tfu5Api.Dtos;
using Tfu5Api.Services;

namespace Tfu5Api.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<ProductoDto>> Listar() => Ok(_service.ObtenerTodos());

    [HttpGet("{id:int}")]
    public ActionResult<ProductoDto> Obtener(int id) => Ok(_service.ObtenerPorId(id));

    [HttpPost]
    public ActionResult<ProductoDto> Crear(CrearProductoRequest request)
    {
        var producto = _service.Crear(request);
        return CreatedAtAction(nameof(Obtener), new { id = producto.Id }, producto);
    }

    [HttpPut("{id:int}")]
    public ActionResult<ProductoDto> Actualizar(int id, ActualizarProductoRequest request) =>
        Ok(_service.Actualizar(id, request));

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id)
    {
        _service.Eliminar(id);
        return NoContent();
    }
}
