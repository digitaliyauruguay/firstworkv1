using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Ofertas;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioRubro : IRepAdd<Rubro>, IRepUpdate<Rubro>, IRepDelete<Rubro>, IRepFindAll<Rubro>, IRepFindById<Rubro>
{
    Rubro? BuscarPorNombre(string nombre);
}
