using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Excepciones.Usuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public class CURegistroTrabajador : ICURegistroTrabajador
{
    public IRepositorioTrabajador Repositorio { get; set; }

    public CURegistroTrabajador(IRepositorioTrabajador repositorio)
    {
        Repositorio = repositorio;
    }

    public DTOTrabajador RegistrarTrabajador(DTORegistroTrabajador dto)
    {
        if (dto == null) throw new TrabajadorException("Datos inválidos.");

        dto.Contrasena = BCrypt.Net.BCrypt.HashPassword(dto.Contrasena);

        var entidad = MapperUsuario.RegistroTrabajadorToEntity(dto);
        Repositorio.Add(entidad);
        return MapperUsuario.TrabajadorToDto(entidad);
    }
}
