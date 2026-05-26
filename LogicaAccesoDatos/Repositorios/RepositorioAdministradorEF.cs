using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Usuarios;
using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioAdministradorEF : IRepositorioAdministrador
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioAdministradorEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public void Add(Administrador item)
    {
        if (item == null) throw new AdministradorException("El administrador no puede ser nulo.");
        if (BuscarPorEmail(item.Email.Email) != null) throw new AdministradorException("Ya existe un administrador con ese email.");

        Contexto.Administradores.Add(item);
        Contexto.SaveChanges();
    }

    public void Update(Administrador item)
    {
        if (item == null) throw new AdministradorException("El administrador no puede ser nulo.");
        if (FindById(item.Id) == null) throw new AdministradorException("No existe un administrador con ese id.");

        Contexto.Administradores.Update(item);
        Contexto.SaveChanges();
    }

    public void Delete(int id)
    {
        Administrador? administrador = FindById(id);
        if (administrador == null) throw new AdministradorException("No existe un administrador con ese id.");

        administrador.Activo = false;
        Contexto.SaveChanges();
    }

    public IEnumerable<Administrador> FindAll()
    {
        return Contexto.Administradores.Where(a => a.Activo).ToList();
    }

    public Administrador? FindById(int? id)
    {
        if (id == null) throw new AdministradorException("Se debe proporcionar un id válido.");
        return Contexto.Administradores.FirstOrDefault(a => a.Id == id.Value && a.Activo);
    }

    public Administrador? BuscarPorEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        string normalizado = email.Trim().ToLower();
        return Contexto.Administradores.FirstOrDefault(a => a.Activo && a.Email.Email.ToLower() == normalizado);
    }
}
