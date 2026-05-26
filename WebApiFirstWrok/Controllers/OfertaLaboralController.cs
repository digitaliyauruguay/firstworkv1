using DTOs.DTOOfertas;
using LogicaAplicacion.CasosUso.CUOfertaLaboral;
using LogicaNegocio.Excepciones.Ofertas;
using Microsoft.AspNetCore.Mvc;

namespace WebApiFirsWork.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OfertaLaboralController : ControllerBase
{
    public ICUCrearOfertaLaboral CUCrearOferta { get; set; }
    public ICUObtenerOfertaPorId CUObtenerOfertaPorId { get; set; }
    public ICUObtenerOfertasActivas CUObtenerOfertasActivas { get; set; }
    public ICUObtenerOfertasPorEmpresa CUObtenerOfertasPorEmpresa { get; set; }
    public ICUObtenerOfertasPendientes CUObtenerOfertasPendientes { get; set; }
    public ICUFiltrarOfertas CUFiltrarOfertas { get; set; }
    public ICUAprobarOfertaLaboral CUAprobarOferta { get; set; }
    public ICURechazarOfertaLaboral CURechazarOferta { get; set; }
    public ICUPausarOfertaLaboral CUPausarOferta { get; set; }
    public ICUFinalizarOfertaLaboral CUFinalizarOferta { get; set; }
    public ICUEliminarOfertaLaboral CUEliminarOferta { get; set; }

    public OfertaLaboralController(
        ICUCrearOfertaLaboral cuCrearOferta,
        ICUObtenerOfertaPorId cuObtenerOfertaPorId,
        ICUObtenerOfertasActivas cuObtenerOfertasActivas,
        ICUObtenerOfertasPorEmpresa cuObtenerOfertasPorEmpresa,
        ICUObtenerOfertasPendientes cuObtenerOfertasPendientes,
        ICUFiltrarOfertas cuFiltrarOfertas,
        ICUAprobarOfertaLaboral cuAprobarOferta,
        ICURechazarOfertaLaboral cuRechazarOferta,
        ICUPausarOfertaLaboral cuPausarOferta,
        ICUFinalizarOfertaLaboral cuFinalizarOferta,
        ICUEliminarOfertaLaboral cuEliminarOferta)
    {
        CUCrearOferta = cuCrearOferta;
        CUObtenerOfertaPorId = cuObtenerOfertaPorId;
        CUObtenerOfertasActivas = cuObtenerOfertasActivas;
        CUObtenerOfertasPorEmpresa = cuObtenerOfertasPorEmpresa;
        CUObtenerOfertasPendientes = cuObtenerOfertasPendientes;
        CUFiltrarOfertas = cuFiltrarOfertas;
        CUAprobarOferta = cuAprobarOferta;
        CURechazarOferta = cuRechazarOferta;
        CUPausarOferta = cuPausarOferta;
        CUFinalizarOferta = cuFinalizarOferta;
        CUEliminarOferta = cuEliminarOferta;
    }

    [HttpPost]
    public IActionResult Crear([FromBody] DTOAltaOfertaLaboral dto)
    {
        try { return Ok(CUCrearOferta.Crear(dto)); }
        catch (OfertaLaboralException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("{id}")]
    public IActionResult ObtenerPorId(int id)
    {
        try
        {
            var oferta = CUObtenerOfertaPorId.ObtenerPorId(id);
            return oferta == null ? NotFound("Oferta no encontrada.") : Ok(oferta);
        }
        catch (OfertaLaboralException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("Activas")]
    public IActionResult ObtenerActivas()
    {
        try { return Ok(CUObtenerOfertasActivas.ObtenerActivas()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("Empresa/{empresaId}")]
    public IActionResult ObtenerPorEmpresa(int empresaId)
    {
        try { return Ok(CUObtenerOfertasPorEmpresa.ObtenerPorEmpresa(empresaId)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("Pendientes")]
    public IActionResult ObtenerPendientes()
    {
        try { return Ok(CUObtenerOfertasPendientes.ObtenerPendientes()); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpGet("Filtrar")]
    public IActionResult Filtrar([FromQuery] string? texto, [FromQuery] int? rubroId, [FromQuery] int? puestoId, [FromQuery] string? localidad, [FromQuery] string? modalidad, [FromQuery] string? jornada, [FromQuery] string? turno, [FromQuery] decimal? sueldoMinimo, [FromQuery] bool? aptaPrimerEmpleo)
    {
        try { return Ok(CUFiltrarOfertas.Filtrar(texto, rubroId, puestoId, localidad, modalidad, jornada, turno, sueldoMinimo, aptaPrimerEmpleo)); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPut("{id}/Aprobar")]
    public IActionResult Aprobar(int id)
    {
        try { return Ok(CUAprobarOferta.Aprobar(id)); }
        catch (OfertaLaboralException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPut("{id}/Rechazar")]
    public IActionResult Rechazar(int id)
    {
        try { return Ok(CURechazarOferta.Rechazar(id)); }
        catch (OfertaLaboralException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPut("{id}/Pausar")]
    public IActionResult Pausar(int id)
    {
        try { return Ok(CUPausarOferta.Pausar(id)); }
        catch (OfertaLaboralException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpPut("{id}/Finalizar")]
    public IActionResult Finalizar(int id)
    {
        try { return Ok(CUFinalizarOferta.Finalizar(id)); }
        catch (OfertaLaboralException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        try
        {
            CUEliminarOferta.Eliminar(id);
            return Ok("Oferta eliminada correctamente.");
        }
        catch (OfertaLaboralException ex) { return BadRequest(ex.Message); }
        catch (Exception ex) { return StatusCode(500, ex.Message); }
    }
}
