using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CUDeshabilitarUsuario : ICUDeshabilitarUsuario
{
    public IRepositorioUsuario RepoUsuarios { get; set; }

    public CUDeshabilitarUsuario(IRepositorioUsuario repoUsuarios)
    {
        RepoUsuarios = repoUsuarios;
    }

    public void Eliminar(int id)
    {
        RepoUsuarios.Delete(id);
    }
}
