using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CURegistroEmpresa : ICURegistroEmpresa
{
    public IRepositorioEmpresa Repositorio { get; set; }

    public CURegistroEmpresa(IRepositorioEmpresa repositorio)
    {
        Repositorio = repositorio;
    }

    public DTOEmpresa RegistrarEmpresa(DTORegistroEmpresa dto)
    {
        if (dto == null) throw new EmpresaException("Datos inválidos.");

        dto.Contrasena = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena);

        var entidad = MapperUsuario.RegistroEmpresaToEntity(dto);
        Repositorio.Add(entidad);
        return MapperUsuario.EmpresaToDto(entidad);
    }
}
