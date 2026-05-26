using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Usuarios;
using LogicaNegocio.Excepciones.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioUsuarioEF : IRepositorioUsuario
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioUsuarioEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public IEnumerable<Usuario> FindAll()
    {
        return Contexto.Usuarios.Where(u => u.Activo).ToList();
    }

    public Usuario? FindById(int? id)
    {
        if (id == null)
            throw new UsuarioException("Se debe proporcionar un id válido.");

        return Contexto.Usuarios.Find(id);
    }

    public Usuario? BuscarPorEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        string normalizado = email.Trim().ToLower();
        return Contexto.Usuarios.FirstOrDefault(u => u.Activo && u.Email.Email.ToLower() == normalizado);
    }

    public Usuario? BuscarUsuarioParaLogin(string email, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(contrasena)) return null;
        return Contexto.Usuarios.FirstOrDefault(u =>
            u.Activo &&
            u.Email.Email.ToLower() == email.Trim().ToLower() &&
            u.Contrasena.Contrasena == contrasena);
    }

    public void Delete(int id)
    {
        Usuario? usuario = FindById(id);
        if (usuario == null)
            throw new UsuarioException("No existe un usuario con ese id.");

        usuario.Activo = false;
        Contexto.SaveChanges();
    }
}
