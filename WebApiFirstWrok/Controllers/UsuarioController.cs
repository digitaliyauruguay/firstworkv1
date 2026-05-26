using DTOs.DTOUsuarios;
using LogicaAplicacion.CasosUso.CUUsuario;
using LogicaNegocio.Excepciones.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiFirstWrok.Token;

namespace WebApiFirsWork.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    public ICULoginUsuario CULoginUsuario { get; set; }
    public ICURegistroTrabajador CURegistroTrabajador { get; set; }
    public ICURegistroEmpresa CURegistroEmpresa { get; set; }
    public ICURegistroAdministrador CURegistroAdministrador { get; set; }
    public ICUObtenerUsuarioPorId CUObtenerUsuarioPorId { get; set; }
    public ICUObtenerTodosUsuarios CUObtenerTodosUsuarios { get; set; }
    public ICUDeshabilitarUsuario CUDeshabilitarUsuario { get; set; }
    public ICUObtenerEmpresasPendientes CUObtenerEmpresasPendientes { get; set; }
    public ICUAprobarEmpresa CUAprobarEmpresa { get; set; }
    public ICURechazarEmpresa CURechazarEmpresa { get; set; }

    public UsuarioController(
        ICULoginUsuario cuLoginUsuario,
        ICURegistroTrabajador cuRegistroTrabajador,
        ICURegistroEmpresa cuRegistroEmpresa,
        ICURegistroAdministrador cuRegistroAdministrador,
        ICUObtenerUsuarioPorId cuObtenerUsuarioPorId,
        ICUObtenerTodosUsuarios cuObtenerTodosUsuarios,
        ICUDeshabilitarUsuario cuDeshabilitarUsuario,
        ICUObtenerEmpresasPendientes cuObtenerEmpresasPendientes,
        ICUAprobarEmpresa cuAprobarEmpresa,
        ICURechazarEmpresa cuRechazarEmpresa)
    {
        CULoginUsuario = cuLoginUsuario;
        CURegistroTrabajador = cuRegistroTrabajador;
        CURegistroEmpresa = cuRegistroEmpresa;
        CURegistroAdministrador = cuRegistroAdministrador;
        CUObtenerUsuarioPorId = cuObtenerUsuarioPorId;
        CUObtenerTodosUsuarios = cuObtenerTodosUsuarios;
        CUDeshabilitarUsuario = cuDeshabilitarUsuario;
        CUObtenerEmpresasPendientes = cuObtenerEmpresasPendientes;
        CUAprobarEmpresa = cuAprobarEmpresa;
        CURechazarEmpresa = cuRechazarEmpresa;
    }

    [HttpPost("Login")]
    public IActionResult Login([FromBody] DTOUsuarioLoginRequest dto)
    {
        try
        {
            DTOUsuarioLoginResponse? usuario = CULoginUsuario.BuscarUsuarioParaLogin(dto);

            if (usuario == null)
                return Unauthorized("Email o contraseña incorrectos.");

            usuario.Token = ManejadorToken.CrearToken(usuario);

            return Ok(usuario);
        }
        catch (UsuarioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("RegistrarTrabajador")]
    public IActionResult RegistrarTrabajador([FromBody] DTORegistroTrabajador dto)
    {
        try
        {
            return Ok(CURegistroTrabajador.RegistrarTrabajador(dto));
        }
        catch (UsuarioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("RegistrarEmpresa")]
    public IActionResult RegistrarEmpresa([FromBody] DTORegistroEmpresa dto)
    {
        try
        {
            return Ok(CURegistroEmpresa.RegistrarEmpresa(dto));
        }
        catch (UsuarioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("RegistrarAdministrador")]
    public IActionResult RegistrarAdministrador([FromBody] DTORegistroAdministrador dto)
    {
        try
        {
            return Ok(CURegistroAdministrador.RegistrarAdministrador(dto));
        }
        catch (UsuarioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("{id}")]
    public IActionResult ObtenerPorId(int id)
    {
        try
        {
            var usuario = CUObtenerUsuarioPorId.ObtenerPorId(id);

            if (usuario == null)
                return NotFound("Usuario no encontrado.");

            return Ok(usuario);
        }
        catch (UsuarioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet]
    public IActionResult ObtenerTodos()
    {
        try
        {
            return Ok(CUObtenerTodosUsuarios.ObtenerTodos());
        }
        catch (UsuarioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        try
        {
            CUDeshabilitarUsuario.Eliminar(id);
            return Ok("Usuario eliminado correctamente.");
        }
        catch (UsuarioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [Authorize(Roles = "Administrador")]
    [HttpGet("Empresas/Pendientes")]
    public IActionResult ObtenerEmpresasPendientes()
    {
        try
        {
            return Ok(CUObtenerEmpresasPendientes.ObtenerPendientes());
        }
        catch (EmpresaException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPut("Empresas/{empresaId}/Aprobar")]
    public IActionResult AprobarEmpresa(int empresaId, [FromQuery] bool publicacionLibre = false)
    {
        try
        {
            return Ok(CUAprobarEmpresa.Aprobar(empresaId, publicacionLibre));
        }
        catch (EmpresaException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPut("Empresas/{empresaId}/Rechazar")]
    public IActionResult RechazarEmpresa(int empresaId)
    {
        try
        {
            return Ok(CURechazarEmpresa.Rechazar(empresaId));
        }
        catch (EmpresaException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}