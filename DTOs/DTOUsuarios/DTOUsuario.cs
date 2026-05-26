namespace DTOs.DTOUsuarios;

public class DTOUsuario
{
    public int Id { get; set; }
    public string? Email { get; set; }
    public string? FotoPerfilUrl { get; set; }
    public bool EmailVerificado { get; set; }
    public bool Activo { get; set; }
    public string? EstadoCuenta { get; set; }
    public string? TipoUsuario { get; set; }
}
