using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUPausarOfertaLaboral
{
    DTOOfertaLaboral Pausar(int ofertaId);
}
