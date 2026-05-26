using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUObtenerOfertasActivas
{
    IEnumerable<DTOOfertaLaboral> ObtenerActivas();
}
