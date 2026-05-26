using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUObtenerOfertaPorId
{
    DTOOfertaLaboral? ObtenerPorId(int id);
}
