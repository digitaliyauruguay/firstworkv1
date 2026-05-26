using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public interface ICUObtenerPostulacionesPorOferta
{
    IEnumerable<DTOPostulacion> ObtenerPorOferta(int ofertaLaboralId);
}
