using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICUObtenerEmpresasPendientes
{
    IEnumerable<DTOEmpresa> ObtenerPendientes();
}
