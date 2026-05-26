using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUAprobarOfertaLaboral : ICUAprobarOfertaLaboral
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUAprobarOfertaLaboral(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public DTOOfertaLaboral Aprobar(int ofertaId)
    {
        var oferta = RepoOfertas.FindById(ofertaId);
        if (oferta == null) throw new OfertaLaboralException("No existe una oferta laboral con ese id.");

        oferta.EstadoOfertaLaboral = EstadoOfertaLaboral.Activa;
        oferta.Activa = true;
        RepoOfertas.Update(oferta);

        return MapperOferta.OfertaToDto(oferta);
    }
}
