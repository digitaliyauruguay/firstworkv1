using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CURechazarEmpresa : ICURechazarEmpresa
{
    public IRepositorioEmpresa RepoEmpresas { get; set; }

    public CURechazarEmpresa(IRepositorioEmpresa repoEmpresas)
    {
        RepoEmpresas = repoEmpresas;
    }

    public DTOEmpresa Rechazar(int empresaId)
    {
        var empresa = RepoEmpresas.FindById(empresaId);
        if (empresa == null) throw new EmpresaException("No existe una empresa con ese id.");

        empresa.EstadoCuenta = EstadoCuenta.Rechazada;
        empresa.PublicacionLibre = false;
        RepoEmpresas.Update(empresa);

        return MapperUsuario.EmpresaToDto(empresa);
    }
}
