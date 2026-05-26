using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CURubro;

public interface ICUObtenerRubroPorId
{
    DTORubro? ObtenerPorId(int id);
}
