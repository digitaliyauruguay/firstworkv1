namespace DTOs.DTOUsuarios;

public class DTORegistroTrabajador
{
    public string Email { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string? FotoPerfilUrl { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Localidad { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string DisponibilidadHoraria { get; set; } = string.Empty;
    public string? ExperienciaPrevia { get; set; }
    public string? CartaPresentacion { get; set; }
}
