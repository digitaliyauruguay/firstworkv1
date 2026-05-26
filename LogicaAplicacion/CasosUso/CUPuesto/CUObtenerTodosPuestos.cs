using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public class CUObtenerTodosPuestos : ICUObtenerTodosPuestos
{
    public IRepositorioPuesto Repositorio { get; set; }

    public CUObtenerTodosPuestos(IRepositorioPuesto repositorio)
    {
        Repositorio = repositorio;
    }

    public IEnumerable<DTOPuesto> ObtenerTodos()
    {
        return Repositorio.FindAll().Select(MapperOferta.PuestoToDto).ToList();
    }
}
