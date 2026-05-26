using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICUFinalizarOfertaLaboral
{
    DTOOfertaLaboral Finalizar(int ofertaId);
}
