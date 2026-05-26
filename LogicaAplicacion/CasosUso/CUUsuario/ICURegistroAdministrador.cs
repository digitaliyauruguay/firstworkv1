using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICURegistroAdministrador
{
    DTOAdministrador RegistrarAdministrador(DTORegistroAdministrador dto);
}
