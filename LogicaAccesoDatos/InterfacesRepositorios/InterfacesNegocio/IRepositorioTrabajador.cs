using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Usuarios;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioTrabajador : IRepAdd<Trabajador>, IRepUpdate<Trabajador>, IRepDelete<Trabajador>, IRepFindAll<Trabajador>, IRepFindById<Trabajador>
{
    Trabajador? BuscarPorEmail(string email);
    Trabajador? BuscarPorCedula(string cedula);
}
