using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUObtenerOfertasPendientes : ICUObtenerOfertasPendientes
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUObtenerOfertasPendientes(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public IEnumerable<DTOOfertaLaboral> ObtenerPendientes()
    {
        return RepoOfertas.ObtenerPendientesAprobacion().Select(MapperOferta.OfertaToDto).ToList();
    }
}
