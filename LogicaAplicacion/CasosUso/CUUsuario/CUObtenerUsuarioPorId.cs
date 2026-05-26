using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CUObtenerUsuarioPorId : ICUObtenerUsuarioPorId
{
    public IRepositorioUsuario RepoUsuarios { get; set; }

    public CUObtenerUsuarioPorId(IRepositorioUsuario repoUsuarios)
    {
        RepoUsuarios = repoUsuarios;
    }

    public DTOUsuario? ObtenerPorId(int id)
    {
        var usuario = RepoUsuarios.FindById(id);
        return usuario == null ? null : MapperUsuario.UsuarioToDto(usuario);
    }
}
