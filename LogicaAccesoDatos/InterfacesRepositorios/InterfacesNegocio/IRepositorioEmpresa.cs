using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Usuarios;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioEmpresa : IRepAdd<Empresa>, IRepUpdate<Empresa>, IRepDelete<Empresa>, IRepFindAll<Empresa>, IRepFindById<Empresa>
{
    Empresa? BuscarPorEmail(string email);
    IEnumerable<Empresa> ObtenerPendientesAprobacion();
}
