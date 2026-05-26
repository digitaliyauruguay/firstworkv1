using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public class CUObtenerPuestosPorRubro : ICUObtenerPuestosPorRubro
{
    public IRepositorioPuesto RepoPuestos { get; set; }

    public CUObtenerPuestosPorRubro(IRepositorioPuesto repoPuestos)
    {
        RepoPuestos = repoPuestos;
    }

    public IEnumerable<DTOPuesto> ObtenerPorRubro(int rubroId)
    {
        return RepoPuestos.ObtenerPorRubro(rubroId).Select(MapperOferta.PuestoToDto).ToList();
    }
}
