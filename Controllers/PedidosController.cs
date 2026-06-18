using Microsoft.AspNetCore.Mvc;
using Tfu5Api.Dtos;
using Tfu5Api.Services;

namespace Tfu5Api.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _service;

    public PedidosController(IPedidoService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<PedidoDto>> Listar() => Ok(_service.ObtenerTodos());

    [HttpGet("{id:int}")]
    public ActionResult<PedidoDto> Obtener(int id) => Ok(_service.ObtenerPorId(id));

    [HttpPost]
    public ActionResult<PedidoDto> Crear(CrearPedidoRequest request)
    {
        var pedido = _service.Crear(request);
        return CreatedAtAction(nameof(Obtener), new { id = pedido.Id }, pedido);
    }

    [HttpPost("{id:int}/confirmar")]
    public ActionResult<PedidoDto> Confirmar(int id) => Ok(_service.Confirmar(id));

    [HttpPost("{id:int}/preparar")]
    public ActionResult<PedidoDto> Preparar(int id) => Ok(_service.Preparar(id));

    // Ruta canónica pedida por la consigna; "/listo" se mantiene como alias para el frontend.
    [HttpPost("{id:int}/marcar-listo")]
    [HttpPost("{id:int}/listo")]
    public ActionResult<PedidoDto> MarcarListo(int id) => Ok(_service.MarcarListo(id));

    [HttpPost("{id:int}/entregar")]
    public ActionResult<PedidoDto> Entregar(int id) => Ok(_service.Entregar(id));

    [HttpPost("{id:int}/cancelar")]
    public ActionResult<PedidoDto> Cancelar(int id) => Ok(_service.Cancelar(id));
}
