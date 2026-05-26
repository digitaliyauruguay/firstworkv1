using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Ofertas;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioPostulacion : IRepAdd<Postulacion>, IRepUpdate<Postulacion>, IRepDelete<Postulacion>, IRepFindAll<Postulacion>, IRepFindById<Postulacion>
{
    bool ExistePostulacionActiva(int trabajadorId, int ofertaLaboralId);
    IEnumerable<Postulacion> ObtenerPorOferta(int ofertaLaboralId);
    IEnumerable<Postulacion> ObtenerPorTrabajador(int trabajadorId);
}
