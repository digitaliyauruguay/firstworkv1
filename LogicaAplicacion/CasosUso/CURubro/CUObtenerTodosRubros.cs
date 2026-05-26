using DTOs.DTOOfertas;
using DTOs.Mappers;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CURubro;

public class CUObtenerTodosRubros : ICUObtenerTodosRubros
{
    public IRepositorioRubro Repositorio { get; set; }

    public CUObtenerTodosRubros(IRepositorioRubro repositorio)
    {
        Repositorio = repositorio;
    }

    public IEnumerable<DTORubro> ObtenerTodos()
    {
        return Repositorio.FindAll().Select(MapperOferta.RubroToDto).ToList();
    }
}
