using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUObtenerOfertasPendientes
{
    IEnumerable<DTOOfertaLaboral> ObtenerPendientes();
}
