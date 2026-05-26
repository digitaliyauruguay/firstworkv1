using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Usuarios;
using LogicaNegocio.Excepciones.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioTrabajadorEF : IRepositorioTrabajador
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioTrabajadorEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public void Add(Trabajador item)
    {
        if (item == null) throw new TrabajadorException("El trabajador no puede ser nulo.");
        if (BuscarPorEmail(item.Email.Email) != null) throw new TrabajadorException("Ya existe un trabajador con ese email.");
        if (BuscarPorCedula(item.Cedula.Cedula) != null) throw new TrabajadorException("Ya existe un trabajador con esa cédula.");

        Contexto.Trabajadores.Add(item);
        Contexto.SaveChanges();
    }

    public void Update(Trabajador item)
    {
        if (item == null) throw new TrabajadorException("El trabajador no puede ser nulo.");
        if (FindById(item.Id) == null) throw new TrabajadorException("No existe un trabajador con ese id.");

        Contexto.Trabajadores.Update(item);
        Contexto.SaveChanges();
    }

    public void Delete(int id)
    {
        Trabajador? trabajador = FindById(id);
        if (trabajador == null) throw new TrabajadorException("No existe un trabajador con ese id.");

        trabajador.Activo = false;
        Contexto.SaveChanges();
    }

    public IEnumerable<Trabajador> FindAll()
    {
        return Contexto.Trabajadores
            .Include(t => t.CvArchivo)
            .Where(t => t.Activo)
            .ToList();
    }

    public Trabajador? FindById(int? id)
    {
        if (id == null) throw new TrabajadorException("Se debe proporcionar un id válido.");

        return Contexto.Trabajadores
            .Include(t => t.CvArchivo)
            .Include(t => t.Postulaciones)
            .FirstOrDefault(t => t.Id == id.Value && t.Activo);
    }

    public Trabajador? BuscarPorEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        string normalizado = email.Trim().ToLower();
        return Contexto.Trabajadores.FirstOrDefault(t => t.Activo && t.Email.Email.ToLower() == normalizado);
    }

    public Trabajador? BuscarPorCedula(string cedula)
    {
        if (string.IsNullOrWhiteSpace(cedula)) return null;
        string normalizado = cedula.Trim();
        return Contexto.Trabajadores.FirstOrDefault(t => t.Activo && t.Cedula.Cedula == normalizado);
    }
}
