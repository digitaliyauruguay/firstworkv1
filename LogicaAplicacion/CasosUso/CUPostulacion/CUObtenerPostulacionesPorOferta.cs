using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public class CUObtenerPostulacionesPorOferta : ICUObtenerPostulacionesPorOferta
{
    public IRepositorioPostulacion RepoPostulaciones { get; set; }

    public CUObtenerPostulacionesPorOferta(IRepositorioPostulacion repoPostulaciones)
    {
        RepoPostulaciones = repoPostulaciones;
    }

    public IEnumerable<DTOPostulacion> ObtenerPorOferta(int ofertaLaboralId)
    {
        return RepoPostulaciones.ObtenerPorOferta(ofertaLaboralId).Select(MapperOferta.PostulacionToDto).ToList();
    }
}
