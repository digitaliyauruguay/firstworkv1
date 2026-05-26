using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CUAprobarEmpresa : ICUAprobarEmpresa
{
    public IRepositorioEmpresa RepoEmpresas { get; set; }

    public CUAprobarEmpresa(IRepositorioEmpresa repoEmpresas)
    {
        RepoEmpresas = repoEmpresas;
    }

    public DTOEmpresa Aprobar(int empresaId, bool publicacionLibre)
    {
        var empresa = RepoEmpresas.FindById(empresaId);
        if (empresa == null) throw new EmpresaException("No existe una empresa con ese id.");

        empresa.EstadoCuenta = EstadoCuenta.Aprobada;
        empresa.PublicacionLibre = publicacionLibre;
        empresa.Activo = true;
        RepoEmpresas.Update(empresa);

        return MapperUsuario.EmpresaToDto(empresa);
    }
}
