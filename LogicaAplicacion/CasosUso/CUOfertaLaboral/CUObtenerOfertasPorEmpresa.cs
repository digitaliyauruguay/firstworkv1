using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUOfertaLaboral;

public class CUObtenerOfertasPorEmpresa : ICUObtenerOfertasPorEmpresa
{
    public IRepositorioOfertaLaboral RepoOfertas { get; set; }

    public CUObtenerOfertasPorEmpresa(IRepositorioOfertaLaboral repoOfertas)
    {
        RepoOfertas = repoOfertas;
    }

    public IEnumerable<DTOOfertaLaboral> ObtenerPorEmpresa(int empresaId)
    {
        return RepoOfertas.ObtenerPorEmpresa(empresaId).Select(MapperOferta.OfertaToDto).ToList();
    }
}
