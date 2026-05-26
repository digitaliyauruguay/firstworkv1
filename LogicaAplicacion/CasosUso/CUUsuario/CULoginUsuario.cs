using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CULoginUsuario : ICULoginUsuario
{
    public IRepositorioUsuario RepoUsuarios { get; set; }

    public CULoginUsuario(IRepositorioUsuario repoUsuarios)
    {
        RepoUsuarios = repoUsuarios;
    }

    public DTOUsuarioLoginResponse? BuscarUsuarioParaLogin(DTOUsuarioLoginRequest request)
    {
        if (request == null)
            return null;

        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Contrasena))
            return null;

        var usuario = RepoUsuarios.BuscarPorEmail(request.Email);

        if (usuario == null)
            return null;

        bool passwordOk;

        try
        {
            passwordOk = BCrypt.Net.BCrypt.Verify(
                request.Contrasena,
                usuario.Contrasena.Contrasena
            );
        }
        catch
        {
            passwordOk = usuario.Contrasena.Contrasena == request.Contrasena;
        }

        if (!passwordOk)
            return null;

        return MapperUsuario.UsuarioToLoginResponse(usuario, token: null);
    }
}