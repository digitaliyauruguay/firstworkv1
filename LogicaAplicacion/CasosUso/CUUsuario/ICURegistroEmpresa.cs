using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICURegistroEmpresa
{
    DTOEmpresa RegistrarEmpresa(DTORegistroEmpresa dto);
}
