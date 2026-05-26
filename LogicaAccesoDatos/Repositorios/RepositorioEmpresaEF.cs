using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Entidades.Usuarios;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.Repositorios;

public class RepositorioEmpresaEF : IRepositorioEmpresa
{
    public FirstWorkContext Contexto { get; set; }

    public RepositorioEmpresaEF(FirstWorkContext contexto)
    {
        Contexto = contexto;
    }

    public void Add(Empresa item)
    {
        if (item == null)
            throw new EmpresaException("La empresa no puede ser nula.");

        if (BuscarPorEmail(item.Email.Email) != null)
            throw new EmpresaException("Ya existe una empresa con ese email.");

        Contexto.Empresas.Add(item);
        Contexto.SaveChanges();
    }

    public void Update(Empresa item)
    {
        if (item == null)
            throw new EmpresaException("La empresa no puede ser nula.");

        if (FindByIdSinFiltroActivo(item.Id) == null)
            throw new EmpresaException("No existe una empresa con ese id.");

        Contexto.Empresas.Update(item);
        Contexto.SaveChanges();
    }

    public void Delete(int id)
    {
        Empresa? empresa = FindByIdSinFiltroActivo(id);

        if (empresa == null)
            throw new EmpresaException("No existe una empresa con ese id.");

        empresa.Activo = false;
        Contexto.SaveChanges();
    }

    public IEnumerable<Empresa> FindAll()
    {
        return Contexto.Empresas
            .Include(e => e.OfertasLaborales)
            .Where(e => e.Activo)
            .ToList();
    }

    public Empresa? FindById(int? id)
    {
        if (id == null)
            throw new EmpresaException("Se debe proporcionar un id válido.");

        return Contexto.Empresas
            .Include(e => e.OfertasLaborales)
            .FirstOrDefault(e => e.Id == id.Value && e.Activo);
    }

    public Empresa? FindByIdSinFiltroActivo(int? id)
    {
        if (id == null)
            throw new EmpresaException("Se debe proporcionar un id válido.");

        return Contexto.Empresas
            .Include(e => e.OfertasLaborales)
            .FirstOrDefault(e => e.Id == id.Value);
    }

    public Empresa? BuscarPorEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        string normalizado = email.Trim().ToLower();

        return Contexto.Empresas
            .FirstOrDefault(e => e.Email.Email.ToLower() == normalizado);
    }

    public IEnumerable<Empresa> ObtenerPendientesAprobacion()
    {
        return Contexto.Empresas
            .Where(e => e.EstadoCuenta == EstadoCuenta.PendienteAprobacion)
            .ToList();
    }
}