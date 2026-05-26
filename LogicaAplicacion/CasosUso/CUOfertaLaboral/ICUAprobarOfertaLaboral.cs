using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUAprobarOfertaLaboral
{
    DTOOfertaLaboral Aprobar(int ofertaId);
}
