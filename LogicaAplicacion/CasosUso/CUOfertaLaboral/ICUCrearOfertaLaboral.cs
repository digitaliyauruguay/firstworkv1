using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUCrearOfertaLaboral
{
    DTOOfertaLaboral Crear(DTOAltaOfertaLaboral dto);
}
