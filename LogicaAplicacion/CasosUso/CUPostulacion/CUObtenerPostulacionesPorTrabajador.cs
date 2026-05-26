using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUPostulacion;

public class CUObtenerPostulacionesPorTrabajador : ICUObtenerPostulacionesPorTrabajador
{
    public IRepositorioPostulacion RepoPostulaciones { get; set; }

    public CUObtenerPostulacionesPorTrabajador(IRepositorioPostulacion repoPostulaciones)
    {
        RepoPostulaciones = repoPostulaciones;
    }

    public IEnumerable<DTOPostulacion> ObtenerPorTrabajador(int trabajadorId)
    {
        return RepoPostulaciones.ObtenerPorTrabajador(trabajadorId).Select(MapperOferta.PostulacionToDto).ToList();
    }
}
