using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CUObtenerTodosUsuarios : ICUObtenerTodosUsuarios
{
    public IRepositorioUsuario RepoUsuarios { get; set; }

    public CUObtenerTodosUsuarios(IRepositorioUsuario repoUsuarios)
    {
        RepoUsuarios = repoUsuarios;
    }

    public IEnumerable<DTOUsuario> ObtenerTodos()
    {
        return RepoUsuarios.FindAll().Select(MapperUsuario.UsuarioToDto).ToList();
    }
}
