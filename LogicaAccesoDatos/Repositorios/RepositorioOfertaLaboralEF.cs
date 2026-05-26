using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Ofertas;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioOfertaLaboralEF : IRepositorioOfertaLaboral
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioOfertaLaboralEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public void Add(OfertaLaboral item)
    {
        if (item == null) throw new OfertaLaboralException("La oferta laboral no puede ser nula.");
        if (!Contexto.Empresas.Any(e => e.Id == item.EmpresaId && e.Activo)) throw new OfertaLaboralException("La empresa no existe o está inactiva.");
        if (!Contexto.Rubros.Any(r => r.Id == item.RubroId && r.Activo)) throw new OfertaLaboralException("El rubro no existe o está inactivo.");
        if (!Contexto.Puestos.Any(p => p.Id == item.PuestoId && p.Activo)) throw new OfertaLaboralException("El puesto no existe o está inactivo.");

        Contexto.OfertasLaborales.Add(item);
        Contexto.SaveChanges();
    }

    public void Update(OfertaLaboral item)
    {
        if (item == null) throw new OfertaLaboralException("La oferta laboral no puede ser nula.");
        if (FindById(item.Id) == null) throw new OfertaLaboralException("No existe una oferta laboral con ese id.");

        Contexto.OfertasLaborales.Update(item);
        Contexto.SaveChanges();
    }

    public void Delete(int id)
    {
        OfertaLaboral? oferta = FindById(id);
        if (oferta == null) throw new OfertaLaboralException("No existe una oferta laboral con ese id.");

        oferta.Activa = false;
        oferta.EstadoOfertaLaboral = EstadoOfertaLaboral.Finalizada;
        Contexto.SaveChanges();
    }

    public IEnumerable<OfertaLaboral> FindAll()
    {
        return IncluirDatosBase(Contexto.OfertasLaborales).ToList();
    }

    public OfertaLaboral? FindById(int? id)
    {
        if (id == null) throw new OfertaLaboralException("Se debe proporcionar un id válido.");

        return IncluirDatosBase(Contexto.OfertasLaborales)
            .FirstOrDefault(o => o.Id == id.Value);
    }

    public IEnumerable<OfertaLaboral> ObtenerActivasCatalogo()
    {
        return IncluirDatosBase(Contexto.OfertasLaborales)
            .Where(o => o.Activa && o.EstadoOfertaLaboral == EstadoOfertaLaboral.Activa)
            .OrderByDescending(o => o.FechaPublicacion.FechaPublicacion)
            .ToList();
    }

    public IEnumerable<OfertaLaboral> ObtenerPorEmpresa(int empresaId)
    {
        return IncluirDatosBase(Contexto.OfertasLaborales)
            .Where(o => o.EmpresaId == empresaId)
            .OrderByDescending(o => o.FechaPublicacion.FechaPublicacion)
            .ToList();
    }

    public IEnumerable<OfertaLaboral> ObtenerPendientesAprobacion()
    {
        return IncluirDatosBase(Contexto.OfertasLaborales)
            .Where(o => o.EstadoOfertaLaboral == EstadoOfertaLaboral.PendienteAprobacion)
            .ToList();
    }

    public IEnumerable<OfertaLaboral> Filtrar(string? texto, int? rubroId, int? puestoId, string? localidad, ModalidadTrabajo? modalidad, JornadaTrabajo? jornada, TurnoTrabajo? turno, decimal? sueldoMinimo, bool? aptaPrimerEmpleo)
    {
        IQueryable<OfertaLaboral> query = IncluirDatosBase(Contexto.OfertasLaborales)
            .Where(o => o.Activa && o.EstadoOfertaLaboral == EstadoOfertaLaboral.Activa);

        if (!string.IsNullOrWhiteSpace(texto))
        {
            string t = texto.Trim().ToLower();
            query = query.Where(o => o.Titulo.Titulo.ToLower().Contains(t) || o.Descripcion.Descripcion.ToLower().Contains(t));
        }

        if (rubroId.HasValue) query = query.Where(o => o.RubroId == rubroId.Value);
        if (puestoId.HasValue) query = query.Where(o => o.PuestoId == puestoId.Value);
        if (!string.IsNullOrWhiteSpace(localidad)) query = query.Where(o => o.Localidad.Localidad.ToLower() == localidad.Trim().ToLower());
        if (modalidad.HasValue) query = query.Where(o => o.ModalidadTrabajo == modalidad.Value);
        if (jornada.HasValue) query = query.Where(o => o.JornadaTrabajo == jornada.Value);
        if (turno.HasValue) query = query.Where(o => o.TurnoTrabajo == turno.Value);
        if (sueldoMinimo.HasValue) query = query.Where(o => o.SueldoMaximo != null && o.SueldoMaximo.SueldoMaximo >= sueldoMinimo.Value);
        if (aptaPrimerEmpleo.HasValue) query = query.Where(o => o.AptaPrimerEmpleo == aptaPrimerEmpleo.Value);

        return query.OrderByDescending(o => o.FechaPublicacion.FechaPublicacion).ToList();
    }

    private static IQueryable<OfertaLaboral> IncluirDatosBase(IQueryable<OfertaLaboral> query)
    {
        return query
            .Include(o => o.Empresa)
            .Include(o => o.Rubro)
            .Include(o => o.Puesto)
            .Include(o => o.Postulaciones);
    }
}
