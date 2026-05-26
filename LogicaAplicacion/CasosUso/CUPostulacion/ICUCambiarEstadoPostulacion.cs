using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public interface ICUCambiarEstadoPostulacion
{
    DTOPostulacion CambiarEstado(DTOCambioEstadoPostulacion dto);
}
