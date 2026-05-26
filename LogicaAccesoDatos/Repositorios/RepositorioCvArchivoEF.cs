using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Archivos;
using LogicaNegocio.Excepciones.Archivos;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioCvArchivoEF : IRepositorioCvArchivo
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioCvArchivoEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public void Add(CvArchivo item)
    {
        if (item == null) throw new CvArchivoException("El archivo CV no puede ser nulo.");
        if (!Contexto.Trabajadores.Any(t => t.Id == item.TrabajadorId && t.Activo)) throw new CvArchivoException("El trabajador no existe o está inactivo.");

        CvArchivo? cvAnterior = ObtenerActivoPorTrabajador(item.TrabajadorId);
        if (cvAnterior != null) cvAnterior.Activo = false;

        Contexto.CvArchivos.Add(item);
        Contexto.SaveChanges();
    }

    public void Update(CvArchivo item)
    {
        if (item == null) throw new CvArchivoException("El archivo CV no puede ser nulo.");
        if (FindById(item.Id) == null) throw new CvArchivoException("No existe un archivo CV con ese id.");

        Contexto.CvArchivos.Update(item);
        Contexto.SaveChanges();
    }

    public void Delete(int id)
    {
        CvArchivo? cv = FindById(id);
        if (cv == null) throw new CvArchivoException("No existe un archivo CV con ese id.");

        cv.Activo = false;
        Contexto.SaveChanges();
    }

    public IEnumerable<CvArchivo> FindAll()
    {
        return Contexto.CvArchivos.Include(c => c.Trabajador).Where(c => c.Activo).ToList();
    }

    public CvArchivo? FindById(int? id)
    {
        if (id == null) throw new CvArchivoException("Se debe proporcionar un id válido.");
        return Contexto.CvArchivos.Include(c => c.Trabajador).FirstOrDefault(c => c.Id == id.Value && c.Activo);
    }

    public CvArchivo? ObtenerActivoPorTrabajador(int trabajadorId)
    {
        return Contexto.CvArchivos.FirstOrDefault(c => c.TrabajadorId == trabajadorId && c.Activo);
    }
}
