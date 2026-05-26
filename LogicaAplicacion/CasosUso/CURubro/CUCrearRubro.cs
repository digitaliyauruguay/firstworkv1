using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaAplicacion.CasosUso.CURubro;

public class CUCrearRubro : ICUCrearRubro
{
    public IRepositorioRubro Repositorio { get; set; }

    public CUCrearRubro(IRepositorioRubro repositorio)
    {
        Repositorio = repositorio;
    }

    public DTORubro Crear(DTOAltaRubro dto)
    {
        if (dto == null) throw new RubroException("Datos inválidos.");

        var entidad = MapperOferta.AltaRubroToEntity(dto);
        Repositorio.Add(entidad);
        return MapperOferta.RubroToDto(entidad);
    }
}
