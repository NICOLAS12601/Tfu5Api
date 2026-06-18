using Microsoft.AspNetCore.Mvc;
using Tfu5Api.Dtos;
using Tfu5Api.Services;

namespace Tfu5Api.Controllers;

[ApiController]
[Route("api/notificaciones")]
public class NotificacionesController : ControllerBase
{
    private readonly INotificacionService _service;

    public NotificacionesController(INotificacionService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<NotificacionDto>> Listar() => Ok(_service.ObtenerTodos());

    [HttpGet("{id:int}")]
    public ActionResult<NotificacionDto> Obtener(int id) => Ok(_service.ObtenerPorId(id));

    [HttpPost]
    public ActionResult<NotificacionDto> Crear(CrearNotificacionRequest request)
    {
        var notificacion = _service.Crear(request);
        return CreatedAtAction(nameof(Obtener), new { id = notificacion.Id }, notificacion);
    }

    [HttpPost("{id:int}/marcar-enviada")]
    public ActionResult<NotificacionDto> MarcarEnviada(int id) => Ok(_service.MarcarEnviada(id));
}
