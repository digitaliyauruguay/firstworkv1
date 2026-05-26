using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICULoginUsuario
{
    DTOUsuarioLoginResponse? BuscarUsuarioParaLogin(DTOUsuarioLoginRequest request);
}
