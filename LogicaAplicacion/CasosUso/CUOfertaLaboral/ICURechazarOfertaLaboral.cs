using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public interface ICURechazarOfertaLaboral
{
    DTOOfertaLaboral Rechazar(int ofertaId);
}
