namespace DTOs.DTOOfertas;

public class DTOOfertaLaboral
{
    public int Id { get; set; }
    public string? Titulo { get; set; }
    public string? Descripcion { get; set; }
    public string? Requisitos { get; set; }
    public decimal? SueldoMinimo { get; set; }
    public decimal? SueldoMaximo { get; set; }
    public string? Ubicacion { get; set; }
    public string? Localidad { get; set; }
    public string? ModalidadTrabajo { get; set; }
    public string? JornadaTrabajo { get; set; }
    public string? TurnoTrabajo { get; set; }
    public string? TipoContrato { get; set; }
    public int RubroId { get; set; }
    public string? NombreRubro { get; set; }
    public int PuestoId { get; set; }
    public string? NombrePuesto { get; set; }
    public int EmpresaId { get; set; }
    public string? NombreEmpresa { get; set; }
    public string? EstadoOfertaLaboral { get; set; }
    public bool RequiereExperiencia { get; set; }
    public bool AptaPrimerEmpleo { get; set; }
    public int Vacantes { get; set; }
    public DateTime FechaPublicacion { get; set; }
    public DateTime? FechaFinalizacion { get; set; }
    public bool Activa { get; set; }
}
