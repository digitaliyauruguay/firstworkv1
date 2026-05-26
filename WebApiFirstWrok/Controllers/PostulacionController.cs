using DTOs.DTOOfertas;
using LogicaAplicacion.CasosUso.CUPostulacion;
using LogicaNegocio.Excepciones.Ofertas;
using Microsoft.AspNetCore.Mvc;

namespace WebApiFirsWork.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostulacionController : ControllerBase
{
    public ICUPostularTrabajador CUPostularTrabajador { get; set; }
    public ICUObtenerPostulacionesPorOferta CUObtenerPorOferta { get; set; }
    public ICUObtenerPostulacionesPorTrabajador CUObtenerPorTrabajador { get; set; }
    public ICUCambiarEstadoPostulacion CUCambiarEstado { get; set; }
    public ICUCancelarPostulacion CUCancelarPostulacion { get; set; }

    public PostulacionController(
        ICUPostularTrabajador cuPostularTrabajador,
        ICUObtenerPostulacionesPorOferta cuObtenerPorOferta,
        ICUObtenerPostulacionesPorTrabajador cuObtenerPorTrabajador,
        ICUCambiarEstadoPostulacion cuCambiarEstado,
        ICUCancelarPostulacion cuCancelarPostulacion)
    {
        CUPostularTrabajador = cuPostularTrabajador;
        CUObtenerPorOferta = cuObtenerPorOferta;
        CUObtenerPorTrabajador = cuObtenerPorTrabajador;
        CUCambiarEstado = cuCambiarEstado;
        CUCancelarPostulacion = cuCancelarPostulacion;
    }

    [HttpPost]
    public IActionResult Postular([FromBody] DTOAltaPostulacion dto)
    {
        try { return Ok(CUPostularTrabajador.Postular(dto)); }
        catch (PostulacionException ex) { return BadRequest(ex.Message); }
        catch (OfertaLaboralException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("Oferta/{ofertaLaboralId}")]
    public IActionResult ObtenerPorOferta(int ofertaLaboralId)
    {
        try { return Ok(CUObtenerPorOferta.ObtenerPorOferta(ofertaLaboralId)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("Trabajador/{trabajadorId}")]
    public IActionResult ObtenerPorTrabajador(int trabajadorId)
    {
        try { return Ok(CUObtenerPorTrabajador.ObtenerPorTrabajador(trabajadorId)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPut("CambiarEstado")]
    public IActionResult CambiarEstado([FromBody] DTOCambioEstadoPostulacion dto)
    {
        try { return Ok(CUCambiarEstado.CambiarEstado(dto)); }
        catch (PostulacionException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPut("{postulacionId}/Cancelar")]
    public IActionResult Cancelar(int postulacionId)
    {
        try { return Ok(CUCancelarPostulacion.Cancelar(postulacionId)); }
        catch (PostulacionException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
}
