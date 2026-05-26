using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public interface ICUObtenerTodosPuestos
{
    IEnumerable<DTOPuesto> ObtenerTodos();
}
