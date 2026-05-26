using DTOs.DTOArchivos;
using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUArchivo;

public interface ICUObtenerCvActivoPorTrabajador
{
    DTOCvArchivo? Obtener(int trabajadorId);
}
