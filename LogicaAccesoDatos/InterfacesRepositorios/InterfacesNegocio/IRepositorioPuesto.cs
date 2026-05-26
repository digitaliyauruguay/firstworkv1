using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Ofertas;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioPuesto : IRepAdd<Puesto>, IRepUpdate<Puesto>, IRepDelete<Puesto>, IRepFindAll<Puesto>, IRepFindById<Puesto>
{
    Puesto? BuscarPorNombreYRubro(string nombre, int rubroId);
    IEnumerable<Puesto> ObtenerPorRubro(int rubroId);
}
