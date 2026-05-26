using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public class CUCrearPuesto : ICUCrearPuesto
{
    public IRepositorioPuesto Repositorio { get; set; }

    public CUCrearPuesto(IRepositorioPuesto repositorio)
    {
        Repositorio = repositorio;
    }

    public DTOPuesto Crear(DTOAltaPuesto dto)
    {
        if (dto == null) throw new PuestoException("Datos inválidos.");

        var entidad = MapperOferta.AltaPuestoToEntity(dto);
        Repositorio.Add(entidad);
        return MapperOferta.PuestoToDto(entidad);
    }
}
