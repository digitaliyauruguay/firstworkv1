using LogicaAccesoDatos.InterfacesRepositorios.InterfacesGenericas;
using LogicaNegocio.Entidades.Usuarios;

namespace LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

public interface IRepositorioUsuario : IRepFindAll<Usuario>, IRepFindById<Usuario>, IRepDelete<Usuario>
{
    Usuario? BuscarPorEmail(string email);
    Usuario? BuscarUsuarioParaLogin(string email, string contrasena);
}
