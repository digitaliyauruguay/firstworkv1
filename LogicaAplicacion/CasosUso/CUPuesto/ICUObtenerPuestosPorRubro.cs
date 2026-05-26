using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public interface ICUObtenerPuestosPorRubro
{
    IEnumerable<DTOPuesto> ObtenerPorRubro(int rubroId);
}
