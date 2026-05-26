namespace DTOs.DTOUsuarios;

public class DTORegistroAdministrador
{
    public string Email { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string? FotoPerfilUrl { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public bool PuedeAprobarEmpresas { get; set; } = true;
    public bool PuedeAprobarOfertasLaborales { get; set; } = true;
    public bool PuedeBloquearCuentas { get; set; } = true;
    public bool PuedeModerarPublicaciones { get; set; } = true;
}
