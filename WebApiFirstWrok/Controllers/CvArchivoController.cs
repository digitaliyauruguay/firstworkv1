using LogicaAplicacion.CasosUso.CUArchivo;
using LogicaNegocio.Excepciones.Archivos;
using Microsoft.AspNetCore.Mvc;

namespace WebApiFirsWork.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CvArchivoController : ControllerBase
{
    public ICUObtenerCvActivoPorTrabajador CUObtenerCvActivoPorTrabajador { get; set; }
    public ICUEliminarCvArchivo CUEliminarCvArchivo { get; set; }

    public CvArchivoController(ICUObtenerCvActivoPorTrabajador cuObtenerCvActivoPorTrabajador, ICUEliminarCvArchivo cuEliminarCvArchivo)
    {
        CUObtenerCvActivoPorTrabajador = cuObtenerCvActivoPorTrabajador;
        CUEliminarCvArchivo = cuEliminarCvArchivo;
    }

    [HttpGet("Trabajador/{trabajadorId}")]
    public IActionResult ObtenerActivoPorTrabajador(int trabajadorId)
    {
        try
        {
            var cv = CUObtenerCvActivoPorTrabajador.Obtener(trabajadorId);
            return cv == null ? NotFound("El trabajador no tiene un CV activo.") : Ok(cv);
        }
        catch (CvArchivoException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        try
        {
            CUEliminarCvArchivo.Eliminar(id);
            return Ok("CV eliminado correctamente.");
        }
        catch (CvArchivoException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
}
