using DTOs.DTOOfertas;
using LogicaAplicacion.CasosUso.CUPuesto;
using LogicaNegocio.Excepciones.Ofertas;
using Microsoft.AspNetCore.Mvc;

namespace WebApiFirsWork.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PuestoController : ControllerBase
{
    public ICUCrearPuesto CUCrearPuesto { get; set; }
    public ICUObtenerPuestoPorId CUObtenerPuestoPorId { get; set; }
    public ICUObtenerTodosPuestos CUObtenerTodosPuestos { get; set; }
    public ICUObtenerPuestosPorRubro CUObtenerPuestosPorRubro { get; set; }
    public ICUEliminarPuesto CUEliminarPuesto { get; set; }

    public PuestoController(ICUCrearPuesto cuCrearPuesto, ICUObtenerPuestoPorId cuObtenerPuestoPorId, ICUObtenerTodosPuestos cuObtenerTodosPuestos, ICUObtenerPuestosPorRubro cuObtenerPuestosPorRubro, ICUEliminarPuesto cuEliminarPuesto)
    {
        CUCrearPuesto = cuCrearPuesto;
        CUObtenerPuestoPorId = cuObtenerPuestoPorId;
        CUObtenerTodosPuestos = cuObtenerTodosPuestos;
        CUObtenerPuestosPorRubro = cuObtenerPuestosPorRubro;
        CUEliminarPuesto = cuEliminarPuesto;
    }

    [HttpPost]
    public IActionResult Crear([FromBody] DTOAltaPuesto dto)
    {
        try { return Ok(CUCrearPuesto.Crear(dto)); }
        catch (PuestoException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet]
    public IActionResult ObtenerTodos()
    {
        try { return Ok(CUObtenerTodosPuestos.ObtenerTodos()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("{id}")]
    public IActionResult ObtenerPorId(int id)
    {
        try
        {
            var puesto = CUObtenerPuestoPorId.ObtenerPorId(id);
            return puesto == null ? NotFound("Puesto no encontrado.") : Ok(puesto);
        }
        catch (PuestoException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("Rubro/{rubroId}")]
    public IActionResult ObtenerPorRubro(int rubroId)
    {
        try { return Ok(CUObtenerPuestosPorRubro.ObtenerPorRubro(rubroId)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        try
        {
            CUEliminarPuesto.Eliminar(id);
            return Ok("Puesto eliminado correctamente.");
        }
        catch (PuestoException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
}
