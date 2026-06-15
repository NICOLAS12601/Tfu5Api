using Microsoft.AspNetCore.Mvc;
using Tfu5Api.Dtos;
using Tfu5Api.Services;

namespace Tfu5Api.Controllers;

[ApiController]
[Route("api/pagos")]
public class PagosController : ControllerBase
{
    private readonly IPagoService _service;

    public PagosController(IPagoService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<PagoDto>> Listar() => Ok(_service.ObtenerTodos());

    [HttpGet("{id:int}")]
    public ActionResult<PagoDto> Obtener(int id) => Ok(_service.ObtenerPorId(id));

    [HttpPost]
    public ActionResult<PagoDto> Crear(CrearPagoRequest request)
    {
        var pago = _service.Crear(request);
        return CreatedAtAction(nameof(Obtener), new { id = pago.Id }, pago);
    }
}
