using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICURechazarEmpresa
{
    DTOEmpresa Rechazar(int empresaId);
}
