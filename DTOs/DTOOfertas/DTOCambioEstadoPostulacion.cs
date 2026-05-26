namespace DTOs.DTOOfertas;

public class DTOCambioEstadoPostulacion
{
    public int PostulacionId { get; set; }
    public string EstadoPostulacion { get; set; } = string.Empty;
    public bool FueContratado { get; set; }
}
