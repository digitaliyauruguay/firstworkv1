namespace DTOs.DTOOfertas;

public class DTOAltaOfertaLaboral
{
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Requisitos { get; set; } = string.Empty;
    public decimal? SueldoMinimo { get; set; }
    public decimal? SueldoMaximo { get; set; }
    public string Ubicacion { get; set; } = string.Empty;
    public string Localidad { get; set; } = string.Empty;
    public string ModalidadTrabajo { get; set; } = string.Empty;
    public string JornadaTrabajo { get; set; } = string.Empty;
    public string TurnoTrabajo { get; set; } = string.Empty;
    public string TipoContrato { get; set; } = string.Empty;
    public int RubroId { get; set; }
    public int PuestoId { get; set; }
    public int EmpresaId { get; set; }
    public bool RequiereExperiencia { get; set; }
    public bool AptaPrimerEmpleo { get; set; } = true;
    public int Vacantes { get; set; } = 1;
    public DateTime FechaPublicacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaFinalizacion { get; set; }
}
