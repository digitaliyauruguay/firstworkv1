namespace DTOs.DTOUsuarios;

public class DTOTrabajador : DTOUsuario
{
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Cedula { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public int Edad { get; set; }
    public string? DisponibilidadHoraria { get; set; }
    public string? ExperienciaPrevia { get; set; }
    public string? CartaPresentacion { get; set; }
    public DTOCvArchivo? CvArchivo { get; set; }
}
