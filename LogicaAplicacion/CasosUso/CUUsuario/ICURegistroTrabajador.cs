using DTOs.DTOUsuarios;

namespace LogicaAplicacion.CasosUso.CUUsuario;

public interface ICURegistroTrabajador
{
    DTOTrabajador RegistrarTrabajador(DTORegistroTrabajador dto);
}
