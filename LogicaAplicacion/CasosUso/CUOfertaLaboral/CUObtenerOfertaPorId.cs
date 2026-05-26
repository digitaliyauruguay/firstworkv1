using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUObtenerOfertaPorId : ICUObtenerOfertaPorId
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUObtenerOfertaPorId(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public DTOOfertaLaboral? ObtenerPorId(int id)
    {
        var oferta = RepoOfertas.FindById(id);
        return oferta == null ? null : MapperOferta.OfertaToDto(oferta);
    }
}
