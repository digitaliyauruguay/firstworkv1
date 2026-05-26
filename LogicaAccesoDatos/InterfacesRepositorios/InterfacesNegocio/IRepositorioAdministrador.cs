using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Usuarios;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioAdministrador : IRepAdd<Administrador>, IRepUpdate<Administrador>, IRepDelete<Administrador>, IRepFindAll<Administrador>, IRepFindById<Administrador>
{
    Administrador? BuscarPorEmail(string email);
}
