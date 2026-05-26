using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUObtenerOfertasPorEmpresa
{
    IEnumerable<DTOOfertaLaboral> ObtenerPorEmpresa(int empresaId);
}
