namespace DTOs.DTOUsuarios;

public class DTOUsuarioLoginResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string TipoUsuario { get; set; } = string.Empty;
    public string EstadoCuenta { get; set; } = string.Empty;
    public bool EmailVerificado { get; set; }
    public bool Activo { get; set; }
    public string? Token { get; set; }
}
