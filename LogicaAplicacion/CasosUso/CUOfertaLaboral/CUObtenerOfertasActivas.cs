using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUObtenerOfertasActivas : ICUObtenerOfertasActivas
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUObtenerOfertasActivas(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public IEnumerable<DTOOfertaLaboral> ObtenerActivas()
    {
        return RepoOfertas.ObtenerActivasCatalogo().Select(MapperOferta.OfertaToDto).ToList();
    }
}
