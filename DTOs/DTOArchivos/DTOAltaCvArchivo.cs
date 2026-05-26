namespace DTOs.DTOArchivos;

public class DTOAltaCvArchivo
{
    public string NombreArchivo { get; set; } = string.Empty;
    public string RutaArchivo { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long TamanoBytes { get; set; }
    public int TrabajadorId { get; set; }
}
