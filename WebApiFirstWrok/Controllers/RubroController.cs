using DTOs.DTOOfertas;
using LogicaAplicacion.CasosUso.CURubro;
using LogicaNegocio.Excepciones.Ofertas;
using Microsoft.AspNetCore.Mvc;

namespace WebApiFirsWork.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RubroController : ControllerBase
{
    public ICUCrearRubro CUCrearRubro { get; set; }
    public ICUObtenerRubroPorId CUObtenerRubroPorId { get; set; }
    public ICUObtenerTodosRubros CUObtenerTodosRubros { get; set; }
    public ICUEliminarRubro CUEliminarRubro { get; set; }

    public RubroController(ICUCrearRubro cuCrearRubro, ICUObtenerRubroPorId cuObtenerRubroPorId, ICUObtenerTodosRubros cuObtenerTodosRubros, ICUEliminarRubro cuEliminarRubro)
    {
        CUCrearRubro = cuCrearRubro;
        CUObtenerRubroPorId = cuObtenerRubroPorId;
        CUObtenerTodosRubros = cuObtenerTodosRubros;
        CUEliminarRubro = cuEliminarRubro;
    }

    [HttpPost]
    public IActionResult Crear([FromBody] DTOAltaRubro dto)
    {
        try { return Ok(CUCrearRubro.Crear(dto)); }
        catch (RubroException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet]
    public IActionResult ObtenerTodos()
    {
        try { return Ok(CUObtenerTodosRubros.ObtenerTodos()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("{id}")]
    public IActionResult ObtenerPorId(int id)
    {
        try
        {
            var rubro = CUObtenerRubroPorId.ObtenerPorId(id);
            return rubro == null ? NotFound("Rubro no encontrado.") : Ok(rubro);
        }
        catch (RubroException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        try
        {
            CUEliminarRubro.Eliminar(id);
            return Ok("Rubro eliminado correctamente.");
        }
        catch (RubroException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
}
