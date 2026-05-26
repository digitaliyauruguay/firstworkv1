using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CURechazarOfertaLaboral : ICURechazarOfertaLaboral
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CURechazarOfertaLaboral(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public DTOOfertaLaboral Rechazar(int ofertaId)
    {
        var oferta = RepoOfertas.FindById(ofertaId);
        if (oferta == null) throw new OfertaLaboralException("No existe una oferta laboral con ese id.");

        oferta.EstadoOfertaLaboral = EstadoOfertaLaboral.Rechazada;
        oferta.Activa = false;
        RepoOfertas.Update(oferta);

        return MapperOferta.OfertaToDto(oferta);
    }
}
