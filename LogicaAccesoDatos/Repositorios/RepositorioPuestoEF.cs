using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Excepciones.Ofertas;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioPuestoEF : IRepositorioPuesto
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioPuestoEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public void Add(Puesto item)
    {
        if (item == null) throw new PuestoException("El puesto no puede ser nulo.");
        if (!Contexto.Rubros.Any(r => r.Id == item.RubroId && r.Activo)) throw new PuestoException("El rubro no existe o está inactivo.");
        if (BuscarPorNombreYRubro(item.Nombre.Nombre, item.RubroId) != null) throw new PuestoException("Ya existe un puesto con ese nombre para ese rubro.");

        Contexto.Puestos.Add(item);
        Contexto.SaveChanges();
    }

    public void Update(Puesto item)
    {
        if (item == null) throw new PuestoException("El puesto no puede ser nulo.");
        if (FindById(item.Id) == null) throw new PuestoException("No existe un puesto con ese id.");

        Contexto.Puestos.Update(item);
        Contexto.SaveChanges();
    }

    public void Delete(int id)
    {
        Puesto? puesto = FindById(id);
        if (puesto == null) throw new PuestoException("No existe un puesto con ese id.");

        puesto.Activo = false;
        Contexto.SaveChanges();
    }

    public IEnumerable<Puesto> FindAll()
    {
        return Contexto.Puestos.Include(p => p.Rubro).Where(p => p.Activo).ToList();
    }

    public Puesto? FindById(int? id)
    {
        if (id == null) throw new PuestoException("Se debe proporcionar un id válido.");
        return Contexto.Puestos.Include(p => p.Rubro).FirstOrDefault(p => p.Id == id.Value && p.Activo);
    }

    public Puesto? BuscarPorNombreYRubro(string nombre, int rubroId)
    {
        if (string.IsNullOrWhiteSpace(nombre)) return null;
        string normalizado = nombre.Trim().ToLower();
        return Contexto.Puestos.FirstOrDefault(p => p.Activo && p.RubroId == rubroId && p.Nombre.Nombre.ToLower() == normalizado);
    }

    public IEnumerable<Puesto> ObtenerPorRubro(int rubroId)
    {
        return Contexto.Puestos.Where(p => p.Activo && p.RubroId == rubroId).ToList();
    }
}
