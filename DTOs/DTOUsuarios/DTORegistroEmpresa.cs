namespace DTOs.DTOUsuarios;

public class DTORegistroEmpresa
{
    public string Email { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string? FotoPerfilUrl { get; set; }
    public string NombreEmpresa { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Localidad { get; set; } = string.Empty;
    public string? Rut { get; set; }
    public string DescripcionEmpresa { get; set; } = string.Empty;
}
