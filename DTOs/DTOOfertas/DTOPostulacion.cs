namespace DTOs.DTOOfertas;

public class DTOPostulacion
{
    public int Id { get; set; }
    public int OfertaLaboralId { get; set; }
    public string? TituloOferta { get; set; }
    public int TrabajadorId { get; set; }
    public string? NombreTrabajador { get; set; }
    public string? ApellidoTrabajador { get; set; }
    public string? MensajePresentacion { get; set; }
    public string? EstadoPostulacion { get; set; }
    public bool FueContratado { get; set; }
    public bool Activa { get; set; }
}
