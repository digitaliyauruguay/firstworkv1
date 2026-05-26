using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioPostulacionEF : IRepositorioPostulacion
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioPostulacionEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public void Add(Postulacion item)
    {
        if (item == null) throw new PostulacionException("La postulación no puede ser nula.");
        if (ExistePostulacionActiva(item.TrabajadorId, item.OfertaLaboralId)) throw new PostulacionException("El trabajador ya se postuló a esta oferta.");

        var oferta = Contexto.OfertasLaborales.FirstOrDefault(o => o.Id == item.OfertaLaboralId);
        if (oferta == null || !oferta.Activa || oferta.EstadoOfertaLaboral != EstadoOfertaLaboral.Activa)
            throw new PostulacionException("Solo se puede postular a ofertas activas.");

        if (!Contexto.Trabajadores.Any(t => t.Id == item.TrabajadorId && t.Activo))
            throw new PostulacionException("El trabajador no existe o está inactivo.");

        Contexto.Postulaciones.Add(item);
        Contexto.SaveChanges();
    }

    public void Update(Postulacion item)
    {
        if (item == null) throw new PostulacionException("La postulación no puede ser nula.");
        if (FindById(item.Id) == null) throw new PostulacionException("No existe una postulación con ese id.");

        if (item.EstadoPostulacion == EstadoPostulacion.Contratado)
            item.FueContratado = true;

        Contexto.Postulaciones.Update(item);
        Contexto.SaveChanges();
    }

    public void Delete(int id)
    {
        Postulacion? postulacion = FindById(id);
        if (postulacion == null) throw new PostulacionException("No existe una postulación con ese id.");

        postulacion.Activa = false;
        postulacion.EstadoPostulacion = EstadoPostulacion.CanceladaPorTrabajador;
        Contexto.SaveChanges();
    }

    public IEnumerable<Postulacion> FindAll()
    {
        return IncluirDatosBase(Contexto.Postulaciones).ToList();
    }

    public Postulacion? FindById(int? id)
    {
        if (id == null) throw new PostulacionException("Se debe proporcionar un id válido.");
        return IncluirDatosBase(Contexto.Postulaciones).FirstOrDefault(p => p.Id == id.Value);
    }

    public bool ExistePostulacionActiva(int trabajadorId, int ofertaLaboralId)
    {
        return Contexto.Postulaciones.Any(p => p.Activa && p.TrabajadorId == trabajadorId && p.OfertaLaboralId == ofertaLaboralId);
    }

    public IEnumerable<Postulacion> ObtenerPorOferta(int ofertaLaboralId)
    {
        return IncluirDatosBase(Contexto.Postulaciones)
            .Where(p => p.OfertaLaboralId == ofertaLaboralId && p.Activa)
            .ToList();
    }

    public IEnumerable<Postulacion> ObtenerPorTrabajador(int trabajadorId)
    {
        return IncluirDatosBase(Contexto.Postulaciones)
            .Where(p => p.TrabajadorId == trabajadorId && p.Activa)
            .ToList();
    }

    private static IQueryable<Postulacion> IncluirDatosBase(IQueryable<Postulacion> query)
    {
        return query
            .Include(p => p.OfertaLaboral)
            .ThenInclude(o => o.Empresa)
            .Include(p => p.Trabajador);
    }
}
