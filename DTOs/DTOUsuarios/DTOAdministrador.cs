namespace DTOs.DTOUsuarios;

public class DTOAdministrador : DTOUsuario
{
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public bool PuedeAprobarEmpresas { get; set; }
    public bool PuedeAprobarOfertasLaborales { get; set; }
    public bool PuedeBloquearCuentas { get; set; }
    public bool PuedeModerarPublicaciones { get; set; }
}
