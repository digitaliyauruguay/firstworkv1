using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public interface ICUObtenerPuestoPorId
{
    DTOPuesto? ObtenerPorId(int id);
}
