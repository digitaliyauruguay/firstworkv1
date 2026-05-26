using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Excepciones.Ofertas;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioRubroEF : IRepositorioRubro
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioRubroEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public void Add(Rubro item)
    {
        if (item == null) throw new RubroException("El rubro no puede ser nulo.");
        if (BuscarPorNombre(item.Nombre.Nombre) != null) throw new RubroException("Ya existe un rubro con ese nombre.");

        Contexto.Rubros.Add(item);
        Contexto.SaveChanges();
    }

    public void Update(Rubro item)
    {
        if (item == null) throw new RubroException("El rubro no puede ser nulo.");
        if (FindById(item.Id) == null) throw new RubroException("No existe un rubro con ese id.");

        Contexto.Rubros.Update(item);
        Contexto.SaveChanges();
    }

    public void Delete(int id)
    {
        Rubro? rubro = FindById(id);
        if (rubro == null) throw new RubroException("No existe un rubro con ese id.");

        rubro.Activo = false;
        Contexto.SaveChanges();
    }

    public IEnumerable<Rubro> FindAll()
    {
        return Contexto.Rubros.Include(r => r.Puestos).Where(r => r.Activo).ToList();
    }

    public Rubro? FindById(int? id)
    {
        if (id == null) throw new RubroException("Se debe proporcionar un id válido.");
        return Contexto.Rubros.Include(r => r.Puestos).FirstOrDefault(r => r.Id == id.Value && r.Activo);
    }

    public Rubro? BuscarPorNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) return null;
        string normalizado = nombre.Trim().ToLower();
        return Contexto.Rubros.FirstOrDefault(r => r.Activo && r.Nombre.Nombre.ToLower() == normalizado);
    }
}
