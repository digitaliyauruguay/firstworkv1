using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICUObtenerTodosUsuarios
{
    IEnumerable<DTOUsuario> ObtenerTodos();
}
