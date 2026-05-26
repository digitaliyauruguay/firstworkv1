using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public class CUObtenerPuestoPorId : ICUObtenerPuestoPorId
{
    public IRepositorioPuesto Repositorio { get; set; }

    public CUObtenerPuestoPorId(IRepositorioPuesto repositorio)
    {
        Repositorio = repositorio;
    }

    public DTOPuesto? ObtenerPorId(int id)
    {
        var entidad = Repositorio.FindById(id);
        return entidad == null ? null : MapperOferta.PuestoToDto(entidad);
    }
}
