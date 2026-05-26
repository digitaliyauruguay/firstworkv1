using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CUObtenerEmpresasPendientes : ICUObtenerEmpresasPendientes
{
    public IRepositorioEmpresa RepoEmpresas { get; set; }

    public CUObtenerEmpresasPendientes(IRepositorioEmpresa repoEmpresas)
    {
        RepoEmpresas = repoEmpresas;
    }

    public IEnumerable<DTOEmpresa> ObtenerPendientes()
    {
        return RepoEmpresas.ObtenerPendientesAprobacion().Select(MapperUsuario.EmpresaToDto).ToList();
    }
}
