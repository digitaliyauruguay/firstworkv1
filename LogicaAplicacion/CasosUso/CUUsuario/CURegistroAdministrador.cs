using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CURegistroAdministrador : ICURegistroAdministrador
{
    public IRepositorioAdministrador Repositorio { get; set; }

    public CURegistroAdministrador(IRepositorioAdministrador repositorio)
    {
        Repositorio = repositorio;
    }

    public DTOAdministrador RegistrarAdministrador(DTORegistroAdministrador dto)
    {
        if (dto == null) throw new AdministradorException("Datos inválidos.");

        dto.Contrasena = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena);

        var entidad = MapperUsuario.RegistroAdministradorToEntity(dto);
        Repositorio.Add(entidad);
        return MapperUsuario.AdministradorToDto(entidad);
    }
}
