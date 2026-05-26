using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUFinalizarOfertaLaboral : ICUFinalizarOfertaLaboral
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUFinalizarOfertaLaboral(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public DTOOfertaLaboral Finalizar(int ofertaId)
    {
        var oferta = RepoOfertas.FindById(ofertaId);
        if (oferta == null) throw new OfertaLaboralException("No existe una oferta laboral con ese id.");

        oferta.EstadoOfertaLaboral = EstadoOfertaLaboral.Finalizada;
        oferta.Activa = false;
        RepoOfertas.Update(oferta);

        return MapperOferta.OfertaToDto(oferta);
    }
}
