using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICUObtenerUsuarioPorId
{
    DTOUsuario? ObtenerPorId(int id);
}
