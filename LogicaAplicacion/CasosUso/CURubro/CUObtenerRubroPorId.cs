using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CURubro;

public class CUObtenerRubroPorId : ICUObtenerRubroPorId
{
    public IRepositorioRubro Repositorio { get; set; }

    public CUObtenerRubroPorId(IRepositorioRubro repositorio)
    {
        Repositorio = repositorio;
    }

    public DTORubro? ObtenerPorId(int id)
    {
        var entidad = Repositorio.FindById(id);
        return entidad == null ? null : MapperOferta.RubroToDto(entidad);
    }
}
