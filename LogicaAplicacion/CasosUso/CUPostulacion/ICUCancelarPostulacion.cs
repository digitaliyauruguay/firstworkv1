using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public interface ICUCancelarPostulacion
{
    DTOPostulacion Cancelar(int postulacionId);
}
