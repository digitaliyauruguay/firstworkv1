using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICUAprobarEmpresa
{
    DTOEmpresa Aprobar(int empresaId, bool publicacionLibre);
}
