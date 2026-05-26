namespace DTOs.DTOUsuarios;

public class DTOCvArchivo
{
    public int Id { get; set; }
    public string? NombreArchivo { get; set; }
    public string? RutaArchivo { get; set; }
    public string? ContentType { get; set; }
    public long TamanoBytes { get; set; }
    public int TrabajadorId { get; set; }
    public bool Activo { get; set; }
}
