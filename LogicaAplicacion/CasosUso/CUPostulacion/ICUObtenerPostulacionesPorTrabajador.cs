using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public interface ICUObtenerPostulacionesPorTrabajador
{
    IEnumerable<DTOPostulacion> ObtenerPorTrabajador(int trabajadorId);
}
