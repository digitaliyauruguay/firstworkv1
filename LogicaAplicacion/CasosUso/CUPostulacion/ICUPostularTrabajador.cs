using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public interface ICUPostularTrabajador
{
    DTOPostulacion Postular(DTOAltaPostulacion dto);
}
